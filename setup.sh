#!/usr/bin/env bash
# EN: Prepares the data folder for the LinuxGSM Rust container:
#     - renders config-lgsm/rustserver/rustserver.cfg from config/rustserver.cfg.template and .env
#     - copies server.cfg and the Oxide plugins/configs into serverfiles/
#     - with --podman also installs the Quadlet unit to /etc/containers/systemd/
#
#   Usage:
#     ./setup.sh               prepare data/ (run as root, or files will not be owned by uid 1000)
#     ./setup.sh --podman      same + install the Podman Quadlet unit (root)
#     ./setup.sh --dry-run     only print what would be done
#     ./setup.sh --force       overwrite server.cfg and Oxide files that already exist
#     ./setup.sh --env FILE    use another env file (default: .env)
# RU: Готовит папку данных для контейнера LinuxGSM с Rust:
#     - создаёт config-lgsm/rustserver/rustserver.cfg из config/rustserver.cfg.template и .env
#     - копирует server.cfg, плагины и конфиги Oxide в serverfiles/
#     - с --podman ещё и ставит юнит Quadlet в /etc/containers/systemd/
#
#   Запуск:
#     ./setup.sh               подготовить data/ (от root, иначе владельцем файлов не будет uid 1000)
#     ./setup.sh --podman      то же + установить юнит Podman Quadlet (от root)
#     ./setup.sh --dry-run     только показать, что будет сделано
#     ./setup.sh --force       перезаписать уже существующие server.cfg и файлы Oxide
#     ./setup.sh --env FILE    взять другой файл настроек (по умолчанию .env)
set -euo pipefail

HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ENV_FILE="${HERE}/.env"
DRY_RUN=0
PODMAN=0
FORCE=0

while [[ $# -gt 0 ]]; do
  case "$1" in
    --dry-run) DRY_RUN=1 ;;
    --podman) PODMAN=1 ;;
    --force) FORCE=1 ;;
    --env) ENV_FILE="$2"; shift ;;
    -h|--help)
      case ${LC_ALL:-${LC_MESSAGES:-${LANG:-}}} in ru*) l=RU ;; *) l=EN ;; esac
      awk -v l="$l:" 'NR > 1 && !/^#/ {exit} /^# (EN|RU): / {on = $2 == l; sub(/(EN|RU): /, "")} on {sub(/^# ?/, ""); print}' "$0"
      exit 0 ;;
    *) echo "Unknown option: $1" >&2; exit 2 ;;
  esac
  shift
done

log() { printf '\033[1;33m==>\033[0m %s\n' "$*"; }
run() { if [[ ${DRY_RUN} == 1 ]]; then echo "    [dry-run] $*"; else "$@"; fi; }
die() { printf 'ERROR: %s\n' "$*" >&2; exit 1; }

[[ -f "${ENV_FILE}" ]] || die "${ENV_FILE} not found. Run: cp .env.example .env and edit it."
set -a
# shellcheck disable=SC1090
source "${ENV_FILE}"
set +a

VARS=(CONTAINER_NAME IMAGE TZ SERVER_NAME RCON_PASSWORD SERVER_IP DISPLAY_IP GAME_PORT QUERY_PORT
      RCON_PORT APP_PORT GAMEMODE SERVER_LEVEL SEED SALT WORLD_SIZE MAX_PLAYERS SAVE_INTERVAL
      TICKRATE FPS TAGS EAC SECURE ANTIHACK ENCRYPTION PVE DESPAWN HACKABLE_CRATE_SECONDS)

# EN: Every value ends up inside "double quotes" of a bash-style LinuxGSM config.
# RU: Каждое значение попадает в "двойные кавычки" конфига LinuxGSM с синтаксисом bash.
for v in "${VARS[@]}"; do
  [[ -v ${v} ]] || die "${v} is missing in ${ENV_FILE}"
  case "${!v}" in *'"'*|*'`'*|*'$'*|*'\'*) die "${v} must not contain \" \` \$ or \\" ;; esac
done
[[ "${RCON_PASSWORD}" != "change-me-please" ]] || echo "WARNING: RCON_PASSWORD is still the default. Change it in ${ENV_FILE}."
[[ ${#RCON_PASSWORD} -ge 8 ]] || echo "WARNING: RCON_PASSWORD is shorter than 8 characters."

# EN: Data folder: relative paths are relative to this repo.
# RU: Папка данных: относительные пути считаются от этого репозитория.
DATA_DIR="${DATA_DIR:-./data}"
[[ "${DATA_DIR}" = /* ]] || DATA_DIR="${HERE}/${DATA_DIR#./}"

# EN: render <template> -> stdout, replaces @VAR@ with values from .env
# RU: render <шаблон> -> stdout, заменяет @VAR@ значениями из .env
render() {
  local text
  text="$(<"$1")"
  for v in "${VARS[@]}" DATA_DIR; do text="${text//@${v}@/${!v}}"; done
  printf '%s\n' "${text}"
}

put() {  # put <src> <dst>: copy unless dst exists (or --force) · put <src> <dst>: копировать, если dst ещё нет (или с --force)
  if [[ -e "$2" && ${FORCE} == 0 ]]; then
    echo "    keep $2 (exists, use --force to overwrite)"
  else
    run install -m 644 "$1" "$2"
  fi
}

CFG_DIR="${DATA_DIR}/config-lgsm/rustserver"
SRV_DIR="${DATA_DIR}/serverfiles"
SRVCFG_DIR="${SRV_DIR}/server/rustserver/cfg"
OXIDE_DIR="${SRV_DIR}/oxide"

log "Data folder: ${DATA_DIR}"
run mkdir -p "${CFG_DIR}" "${SRVCFG_DIR}" "${OXIDE_DIR}/plugins" "${OXIDE_DIR}/config"

log "LinuxGSM config: ${CFG_DIR}/rustserver.cfg"
if [[ ${DRY_RUN} == 1 ]]; then
  render "${HERE}/config/rustserver.cfg.template" | grep -E '^(servername|port|queryport|rconport|appport|maxplayers|worldsize|seed|eac|secure)=' | sed 's/^/    /'
else
  render "${HERE}/config/rustserver.cfg.template" > "${CFG_DIR}/rustserver.cfg"
  chmod 640 "${CFG_DIR}/rustserver.cfg"
fi

log "Rust server.cfg"
put "${HERE}/config/server.cfg" "${SRVCFG_DIR}/server.cfg"

log "Oxide plugins ($(ls "${HERE}"/oxide/plugins/*.cs | wc -l)) and configs ($(ls "${HERE}"/oxide/config/*.json | wc -l))"
for f in "${HERE}"/oxide/plugins/*.cs; do put "$f" "${OXIDE_DIR}/plugins/$(basename "$f")"; done
for f in "${HERE}"/oxide/config/*.json; do put "$f" "${OXIDE_DIR}/config/$(basename "$f")"; done

if [[ $(id -u) == 0 ]]; then
  log "Owner 1000:1000 (user linuxgsm inside the container)"
  run chown -R 1000:1000 "${DATA_DIR}"
else
  echo "NOTE: not root. Run: sudo chown -R 1000:1000 '${DATA_DIR}'"
fi

if [[ ${PODMAN} == 1 ]]; then
  UNIT="/etc/containers/systemd/${CONTAINER_NAME}.container"
  log "Podman Quadlet unit: ${UNIT}"
  if [[ ${DRY_RUN} == 1 ]]; then
    render "${HERE}/podman/lgsm-rust.container" | grep -E '^(ContainerName|Image|PublishPort|Volume)=' | sed 's/^/    /'
  else
    mkdir -p /etc/containers/systemd
    render "${HERE}/podman/lgsm-rust.container" > "${UNIT}"
    systemctl daemon-reload
  fi
fi

echo
log "Done. Next steps:"
if [[ ${PODMAN} == 1 ]]; then
  echo "    systemctl start ${CONTAINER_NAME}            # first start downloads ~10 GB"
  echo "    journalctl -u ${CONTAINER_NAME} -f"
else
  echo "    docker compose up -d                          # first start downloads ~10 GB"
  echo "    docker compose logs -f"
fi
echo "    Then install Oxide once (see README, 'Plugins'):"
echo "    docker exec -it -u linuxgsm ${CONTAINER_NAME} ./rustserver mods-install   # pick: rustoxide"
echo "    Open ports: ${GAME_PORT}/udp ${QUERY_PORT}/udp ${APP_PORT}/tcp (RCON ${RCON_PORT}/tcp only for admins)"
