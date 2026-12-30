<p align="center"><img src="docs/banner.png" alt="Rust dedicated server · LinuxGSM" width="100%"></p>

<p align="center"><a href="#english">🇬🇧 English</a> · <a href="#russian">🇷🇺 Русский</a></p>

<p align="center">
  <a href="https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded/releases"><img src="https://img.shields.io/github/v/release/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded?style=flat-square&amp;color=7cc4ff&amp;labelColor=231b4a" alt="Release"></a>
  <a href="https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded/ci.yml?branch=main&amp;label=CI&amp;style=flat-square&amp;labelColor=231b4a" alt="CI"></a>
  <a href="LICENSE"><img src="https://img.shields.io/github/license/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded?style=flat-square&amp;color=a99be0&amp;labelColor=231b4a" alt="License: MIT"></a>
  <img src="https://img.shields.io/badge/LinuxGSM-rustserver-e8893f?style=flat-square&amp;labelColor=231b4a" alt="LinuxGSM">
  <img src="https://img.shields.io/badge/Docker-compose-2496ED?logo=docker&amp;logoColor=white&amp;style=flat-square&amp;labelColor=231b4a" alt="Docker">
  <img src="https://img.shields.io/badge/Podman-Quadlet-892CA0?logo=podman&amp;logoColor=white&amp;style=flat-square&amp;labelColor=231b4a" alt="Podman">
  <img src="https://img.shields.io/badge/Oxide-22_plugins-6b8e23?style=flat-square&amp;labelColor=231b4a" alt="Oxide plugins">
  <img src="https://img.shields.io/badge/Steam_Deck-friendly-1a9fff?logo=steamdeck&amp;logoColor=white&amp;style=flat-square&amp;labelColor=231b4a" alt="Steam Deck">
</p>

<p align="center">
  <img src="docs/badges/steam-deck.svg" alt="EAC is off, Steam Deck and Linux players can join">
  <img src="docs/badges/gather.svg" alt="Double resources from gathering">
  <img src="docs/badges/night-zombies.svg" alt="Zombies at night">
  <img src="docs/badges/health-check.svg" alt="Health check of the game process">
  <img src="docs/badges/languages.svg" alt="Documentation in English and Russian">
</p>

<a id="contents"></a>

## 📖 Contents · Содержание

| 🇬🇧 English | 🇷🇺 Русский |
| --- | --- |
| [🛢️ Rust dedicated server: Steam Deck friendly, modded](#english) | [🛢️ Выделенный сервер Rust: для Steam Deck, с модами](#russian) |
| [✨ What you get](#en-what-you-get) | [✨ Что внутри](#ru-what-you-get) |
| [📦 What you need](#en-what-you-need) | [📦 Что нужно](#ru-what-you-need) |
| [🚀 Quick start: Docker](#en-quick-start-docker) | [🚀 Быстрый старт: Docker](#ru-quick-start-docker) |
| [🦭 Quick start: Podman](#en-quick-start-podman) | [🦭 Быстрый старт: Podman](#ru-quick-start-podman) |
| [🧰 Without compose: docker run, podman run](#en-without-compose) | [🧰 Без compose: docker run, podman run](#ru-without-compose) |
| [⚙️ Settings](#en-settings) | [⚙️ Настройки](#ru-settings) |
| [🧩 Plugins](#en-plugins) | [🧩 Плагины](#ru-plugins) |
| [🔄 Updates and wipes](#en-updates-and-wipes) | [🔄 Обновления и вайпы](#ru-updates-and-wipes) |
| [🛟 Backups](#en-backups) | [🛟 Бэкапы](#ru-backups) |
| [🎮 Steam Deck](#en-steam-deck) | [🎮 Steam Deck](#ru-steam-deck) |
| [🙏 Credits](#en-credits) | [🙏 Благодарности](#ru-credits) |

<a id="english"></a>

# 🛢️ Rust dedicated server: Steam Deck friendly, modded

A ready Rust server for Linux. It runs in a container with [LinuxGSM](https://linuxgsm.com),
on Docker or Podman.

The settings and the plugin pack are the ones we use on our own server. Fill in a name and a password,
start it, and play.

| | At a glance |
| --- | --- |
| 🎮 Who can join | PC, Linux and Steam Deck players: Easy Anti-Cheat and VAC are off |
| 🧩 Mods | Oxide with 22 plugins: night zombies, ×2 gathering, bigger stacks, skills, kill feed, events |
| 🗺️ World | procedural map, 2500 m, 16 players by default |
| 🐳 Runs on | LinuxGSM image `gameserver:rust` with Docker compose, `docker run`, `podman run` or Podman Quadlet |
| 💾 Needs | 4+ CPU cores, 8+ GB of RAM, 25+ GB of disk |

<a id="en-what-you-get"></a>
## ✨ What you get

- 🎮 **Steam Deck and Linux players can join.** Easy Anti-Cheat is off (see [Steam Deck](#en-steam-deck)).
- 🧩 **22 Oxide plugins with our configs**, plus our configs for 3 more you can add yourself.
- 🔄 **Updates on start.** LinuxGSM updates Rust every time the container starts.
- 🩺 **Health check** that watches the server process.
- 🐳 **Docker Compose** and 🦭 **Podman Quadlet** files, same settings for both.
- 🔒 **No secrets in git.** Your name, password and ports live in `.env`, which is not committed.

<p align="center"><img src="docs/how-it-works.png" alt="How it works: setup.sh turns .env, the config and the Oxide plugins into the data folder, the LinuxGSM container runs Rust with Oxide from it, players connect over UDP 28015; below are the five steps of the first start" width="100%"></p>

<p align="center"><img src="docs/events-and-boosts.png" alt="Values from our configs: cargo ship, cargo plane, patrol helicopter, Bradley and Chinook come every 125 to 160 minutes, 750 zombies are on the map from 15:30 to 03:30 in-game time, gathering x2, resource stacks x190, skill levels up to 33, locked crate in 22 seconds" width="100%"></p>

**Plugins in the pack:**

| Group | Plugins |
| --- | --- |
| ⚔️ Gameplay | Night Zombies, Bradley Guards, Heli Sams, ZLevels Remastered, Gather Manager, Stack Modifier |
| 🛠️ Quality of life | Furnace Splitter, Clear Repair, Perfect Repair, Loot Scanner, Radio Station Manager |
| 📢 Events and messages | Timed Events, Chinook Drop Randomizer, Inbound, Simple Kill Feed, Save Announcer, Welcomer, Wipe Info, Simple Time, Update Notice |
| 🛡️ Admin | Vanish, Copy Paste |

Full list with authors and links: [oxide/plugins/README.md](oxide/plugins/README.md).

<a id="en-what-you-need"></a>
## 📦 What you need

- A Linux server with **4+ CPU cores, 8+ GB RAM** (12 GB is more comfortable) and **25+ GB** free disk.
- Docker with the compose plugin, **or** Podman 4.4+ with systemd.
- Open ports: **28015/udp** (game), **28017/udp** (server list), **28082/tcp** (Rust+ app).
  RCON **28016/tcp** only for your admin IPs.

<a id="en-quick-start-docker"></a>
## 🚀 Quick start: Docker

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git
cd lgsm-rust-dedicated-steamdeck-verified-modded
cp .env.example .env
nano .env
sudo ./setup.sh
docker compose up -d
docker compose logs -f
```

- In `.env` set `SERVER_NAME` and `RCON_PASSWORD`.
- `setup.sh` prepares `./data`.
- `docker compose logs -f` shows the log. The first start downloads about 10 GB, give it time.

Then install Oxide once, see [Plugins](#en-plugins).

<p align="center"><img src="docs/terminal-setup.svg" alt="Animated terminal: setup.sh --dry-run shows the settings, setup.sh prepares the data folder, docker compose starts the server, mods-install adds Oxide" width="100%"></p>

<a id="en-quick-start-podman"></a>
## 🦭 Quick start: Podman

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git /opt/lgsm-rust
cd /opt/lgsm-rust
cp .env.example .env
nano .env
sudo ./setup.sh --podman
sudo systemctl start lgsm-rust
journalctl -u lgsm-rust -f
```

- In `.env` set `SERVER_NAME`, `RCON_PASSWORD` and `DATA_DIR=/opt/lgsm-rust/data`.
- `setup.sh --podman` prepares the data folder and installs the Quadlet unit.

The unit starts on boot by itself. To keep the image fresh, turn on `podman-auto-update.timer`.

> 💡 Not sure? Run `./setup.sh --dry-run` first. It only shows what it would do.

<a id="en-without-compose"></a>
## 🧰 Without compose: docker run, podman run

`podman compose up -d` works with the same `compose.yaml` (Podman needs `podman-compose` or the Docker compose plugin for that).

No compose at all? This is the same container in one command. `.env` and `setup.sh` stay as they are:

```bash
sudo ./setup.sh
set -a; . ./.env; set +a
docker run -d --name "${CONTAINER_NAME:-lgsm-rust}" --restart unless-stopped \
  -e TZ="${TZ:-Etc/UTC}" \
  -p "${GAME_PORT:-28015}:${GAME_PORT:-28015}/udp" -p "${QUERY_PORT:-28017}:${QUERY_PORT:-28017}/udp" \
  -p "${RCON_PORT:-28016}:${RCON_PORT:-28016}/tcp" -p "${APP_PORT:-28082}:${APP_PORT:-28082}/tcp" \
  -v "$(readlink -m "${DATA_DIR:-./data}"):/data" \
  --health-cmd "pgrep -f '[R]ustDedicated' | xargs -r ps -o stat= -p | grep -qv Z" \
  --health-interval 90s --health-timeout 10s --health-start-period 60m --health-retries 4 \
  --stop-timeout 120 \
  "${IMAGE:-docker.io/gameservermanagers/gameserver:rust}"
```

- `setup.sh` prepares `./data`, as above.
- `set -a; . ./.env; set +a` loads the same `.env` that compose uses into your shell.

Then install Oxide once, see [Plugins](#en-plugins).

- 🦭 **Podman:** the same command with `sudo podman run`. On SELinux systems (Fedora, RHEL, Rocky) write `/data:Z` instead of `/data`. After a reboot a `podman run` container starts again only with `podman-restart.service` turned on, so for a server the Quadlet unit above is better.
- 📜 Logs: `docker logs -f lgsm-rust`. Stop and remove: `docker rm -f lgsm-rust` (the game stays in `DATA_DIR`). Update the image: `docker pull` the same image, `docker rm -f lgsm-rust` and run the command again.

<a id="en-settings"></a>
## ⚙️ Settings

All settings are in `.env`. After a change run `sudo ./setup.sh` again and restart the container.

| Variable | Default | What it means |
| --- | --- | --- |
| `SERVER_NAME` | My Rust Server | Name in the server browser |
| `RCON_PASSWORD` | change-me-please | Admin password for RCON. **Change it** |
| `MAX_PLAYERS` | 16 | Player slots |
| `WORLD_SIZE` | 2500 | Map size in meters (1000-6000) |
| `SEED` / `SALT` | 173334 | Map seed. Same seed = same map |
| `SERVER_LEVEL` | Procedural Map | Map type |
| `SAVE_INTERVAL` | 1800 | Auto-save every N seconds |
| `TICKRATE` / `FPS` | 10 / 30 | Server speed. Low values keep CPU use down |
| `EAC` / `SECURE` | 0 / 0 | Anti-cheat off, needed for Steam Deck |
| `DESPAWN` | 270 | Seconds before dropped items vanish |
| `HACKABLE_CRATE_SECONDS` | 22 | Time to hack a locked crate (game default 900) |
| `GAME_PORT` / `QUERY_PORT` | 28015 / 28017 | UDP ports |
| `RCON_PORT` / `APP_PORT` | 28016 / 28082 | TCP ports |
| `DATA_DIR` | ./data | Where the server files live |

Other Rust settings (description, radio stations, idle kick) are in
`data/serverfiles/server/rustserver/cfg/server.cfg`.

<a id="en-plugins"></a>
## 🧩 Plugins

<p align="center"><img src="docs/plugins.png" alt="The 22 plugins in four groups: gameplay, quality of life, events and messages, admin" width="100%"></p>

The plugins run on [Oxide (uMod)](https://umod.org). Install it once after the first start:

```bash
docker exec -it -u linuxgsm lgsm-rust ./rustserver mods-install
docker restart lgsm-rust
```

In the list pick `rustoxide`. With Podman, use `sudo podman exec` and `sudo systemctl restart lgsm-rust`.

What players see:

<p align="center"><img src="docs/chat-messages.png" alt="Chat messages of nine plugins, the kill feed in the corner and the answer to /gather" width="100%"></p>

<p align="center"><sub>The texts are the real ones from the plugins, player names, places and numbers are examples.</sub></p>

Where things are:

| What | Where |
| --- | --- |
| Plugins (`.cs`) | `data/serverfiles/oxide/plugins/` |
| Plugin configs (`.json`) | `data/serverfiles/oxide/config/` |
| LinuxGSM config | `data/config-lgsm/rustserver/rustserver.cfg` |

`setup.sh` does not overwrite plugin files you already have. Use `--force` to reset them to the repo versions.

Raidable Bases, Bradley Tiers and a few small plugins are **not** in the repo: they are paid or the license
is not clear. Our configs for Raidable Bases, Food Grill and Mount Logger are included, so for these three just drop
the `.cs` file in.

> 🔎 **Privacy:** Welcomer looks up the country of a player who joins: it sends the player's IP address to
> `ip-api.com` over plain HTTP. If you do not want that, delete `Welcomer.cs` from `data/serverfiles/oxide/plugins/`
> and do not copy it back with `--force`.

<a id="en-updates-and-wipes"></a>
## 🔄 Updates and wipes

- 🆕 **Rust** updates by itself on every container start (`updateonstart="on"`).
  Monthly force wipe? Just restart the container after the Rust update is out.
- 🧩 **Oxide** breaks after a Rust update until it's updated too:
  `docker exec -u linuxgsm lgsm-rust ./rustserver mods-update`, then restart.
- 🗺️ **Wipe the map:** stop the server, delete `data/serverfiles/server/rustserver/*.map` and `*.sav*`, start again.
  To get a new map, change `SEED` too.

<a id="en-backups"></a>
## 🛟 Backups

```bash
docker exec -u linuxgsm lgsm-rust ./rustserver backup
```

LinuxGSM keeps the 4 newest backups inside `data/` (`./rustserver details` shows the exact folder).
You can also copy the whole `data/` folder while the server is stopped.

<a id="en-steam-deck"></a>
## 🎮 Steam Deck

Rust players on Steam Deck or Linux use Proton, and Easy Anti-Cheat does not let them join most servers.
This server turns EAC and VAC off (`EAC=0`, `SECURE=0`), so they can play.

⚠️ **The trade-off:** no anti-cheat. Keep the server private, or with friends you trust,
or watch it with admin tools (Vanish and RCON).

<a id="en-credits"></a>
## 🙏 Credits

- [LinuxGSM](https://linuxgsm.com) and its [Docker images](https://github.com/GameServerManagers/docker-gameserver)
- [Oxide / uMod](https://umod.org)
- Plugin authors, listed in [oxide/plugins/README.md](oxide/plugins/README.md). Each plugin keeps its own license.
- Rust is made by [Facepunch Studios](https://facepunch.com). This project is not affiliated with them.

Our own files are under the [MIT license](LICENSE). Third-party files: [THIRD-PARTY.md](THIRD-PARTY.md).

<p align="right"><a href="#contents">⬆️ Contents</a></p>

---

<a id="russian"></a>

# 🛢️ Выделенный сервер Rust: для Steam Deck, с модами

Готовый сервер Rust для Linux. Работает в контейнере с [LinuxGSM](https://linuxgsm.com),
в Docker или в Podman.

Настройки и набор плагинов те же, что на нашем сервере. Впишите название и пароль,
запустите и играйте.

| | Коротко |
| --- | --- |
| 🎮 Кто может зайти | игроки с ПК, Linux и Steam Deck: Easy Anti-Cheat и VAC выключены |
| 🧩 Моды | Oxide и 22 плагина: ночные зомби, добыча ×2, большие стаки, навыки, лента убийств, события |
| 🗺️ Мир | процедурная карта 2500 м, по умолчанию 16 игроков |
| 🐳 Где работает | образ LinuxGSM `gameserver:rust`: Docker compose, `docker run`, `podman run` или Podman Quadlet |
| 💾 Что нужно | от 4 ядер, от 8 ГБ памяти, от 25 ГБ на диске |

<a id="ru-what-you-get"></a>
## ✨ Что внутри

- 🎮 **Можно играть со Steam Deck и с Linux.** Easy Anti-Cheat выключен (см. [Steam Deck](#ru-steam-deck)).
- 🧩 **22 плагина Oxide с нашими настройками** и наши конфиги ещё для 3 плагинов, которые можно добавить самому.
- 🔄 **Обновление при запуске.** LinuxGSM обновляет Rust при каждом старте контейнера.
- 🩺 **Проверка здоровья**: следит, что процесс сервера жив.
- 🐳 **Docker Compose** и 🦭 **Podman Quadlet**, настройки у обоих одинаковые.
- 🔒 **В git нет секретов.** Название, пароль и порты лежат в `.env`, а он в git не попадает.

<p align="center"><img src="docs/how-it-works.png" alt="Как устроено: setup.sh собирает папку данных из .env, конфигов и плагинов Oxide, контейнер LinuxGSM запускает из неё Rust с Oxide, игроки подключаются по UDP 28015; внизу пять шагов первого запуска" width="100%"></p>

<p align="center"><img src="docs/events-and-boosts.png" alt="Значения из наших конфигов: корабль, самолёт, патрульный вертолёт, Bradley и Chinook приходят каждые 125–160 минут, 750 зомби на карте с 15:30 до 03:30 игрового времени, добыча x2, стаки ресурсов x190, навыки до 33 уровня, закрытый ящик за 22 секунды" width="100%"></p>

**Плагины в наборе:**

| Группа | Плагины |
| --- | --- |
| ⚔️ Геймплей | Night Zombies, Bradley Guards, Heli Sams, ZLevels Remastered, Gather Manager, Stack Modifier |
| 🛠️ Удобство | Furnace Splitter, Clear Repair, Perfect Repair, Loot Scanner, Radio Station Manager |
| 📢 События и сообщения | Timed Events, Chinook Drop Randomizer, Inbound, Simple Kill Feed, Save Announcer, Welcomer, Wipe Info, Simple Time, Update Notice |
| 🛡️ Админам | Vanish, Copy Paste |

Полный список с авторами и ссылками: [oxide/plugins/README.md](oxide/plugins/README.md).

<a id="ru-what-you-need"></a>
## 📦 Что нужно

- Сервер на Linux: **от 4 ядер, от 8 ГБ ОЗУ** (с 12 ГБ спокойнее) и **от 25 ГБ** на диске.
- Docker с плагином compose **или** Podman 4.4+ с systemd.
- Открытые порты: **28015/udp** (игра), **28017/udp** (список серверов), **28082/tcp** (приложение Rust+).
  RCON **28016/tcp** открывайте только для своих адресов.

<a id="ru-quick-start-docker"></a>
## 🚀 Быстрый старт: Docker

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git
cd lgsm-rust-dedicated-steamdeck-verified-modded
cp .env.example .env
nano .env
sudo ./setup.sh
docker compose up -d
docker compose logs -f
```

- В `.env` впишите `SERVER_NAME` и `RCON_PASSWORD`.
- `setup.sh` готовит `./data`.
- `docker compose logs -f` показывает лог. При первом запуске скачивается около 10 ГБ, подождите.

Потом один раз поставьте Oxide, см. [Плагины](#ru-plugins).

<p align="center"><img src="docs/terminal-setup.svg" alt="Анимированный терминал: setup.sh --dry-run показывает настройки, setup.sh готовит папку данных, docker compose запускает сервер, mods-install ставит Oxide" width="100%"></p>

<a id="ru-quick-start-podman"></a>
## 🦭 Быстрый старт: Podman

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git /opt/lgsm-rust
cd /opt/lgsm-rust
cp .env.example .env
nano .env
sudo ./setup.sh --podman
sudo systemctl start lgsm-rust
journalctl -u lgsm-rust -f
```

- В `.env` впишите `SERVER_NAME`, `RCON_PASSWORD` и `DATA_DIR=/opt/lgsm-rust/data`.
- `setup.sh --podman` готовит папку данных и ставит юнит Quadlet.

Юнит сам запускается при загрузке. Чтобы образ обновлялся, включите `podman-auto-update.timer`.

> 💡 Сомневаетесь? Сначала запустите `./setup.sh --dry-run`. Он только покажет, что сделает.

<a id="ru-without-compose"></a>
## 🧰 Без compose: docker run, podman run

`podman compose up -d` работает с тем же `compose.yaml` (Podman'у для этого нужен `podman-compose` или плагин Docker compose).

Совсем без compose? Это тот же контейнер одной командой. `.env` и `setup.sh` остаются как есть:

```bash
sudo ./setup.sh
set -a; . ./.env; set +a
docker run -d --name "${CONTAINER_NAME:-lgsm-rust}" --restart unless-stopped \
  -e TZ="${TZ:-Etc/UTC}" \
  -p "${GAME_PORT:-28015}:${GAME_PORT:-28015}/udp" -p "${QUERY_PORT:-28017}:${QUERY_PORT:-28017}/udp" \
  -p "${RCON_PORT:-28016}:${RCON_PORT:-28016}/tcp" -p "${APP_PORT:-28082}:${APP_PORT:-28082}/tcp" \
  -v "$(readlink -m "${DATA_DIR:-./data}"):/data" \
  --health-cmd "pgrep -f '[R]ustDedicated' | xargs -r ps -o stat= -p | grep -qv Z" \
  --health-interval 90s --health-timeout 10s --health-start-period 60m --health-retries 4 \
  --stop-timeout 120 \
  "${IMAGE:-docker.io/gameservermanagers/gameserver:rust}"
```

- `setup.sh` готовит `./data`, как выше.
- `set -a; . ./.env; set +a` загружает в вашу оболочку тот же `.env`, что и для compose.

Потом один раз поставьте Oxide, см. [Плагины](#ru-plugins).

- 🦭 **Podman:** та же команда с `sudo podman run`. На системах с SELinux (Fedora, RHEL, Rocky) пишите `/data:Z` вместо `/data`. Контейнер из `podman run` после перезагрузки поднимется сам, только если включён `podman-restart.service`, поэтому для сервера лучше юнит Quadlet выше.
- 📜 Логи: `docker logs -f lgsm-rust`. Остановить и удалить: `docker rm -f lgsm-rust` (игра останется в `DATA_DIR`). Обновить образ: `docker pull` того же образа, `docker rm -f lgsm-rust` и снова команда выше.

<a id="ru-settings"></a>
## ⚙️ Настройки

Все настройки в `.env`. После изменений снова запустите `sudo ./setup.sh` и перезапустите контейнер.

| Переменная | По умолчанию | Что значит |
| --- | --- | --- |
| `SERVER_NAME` | My Rust Server | Название в списке серверов |
| `RCON_PASSWORD` | change-me-please | Пароль админа для RCON. **Обязательно смените** |
| `MAX_PLAYERS` | 16 | Слоты для игроков |
| `WORLD_SIZE` | 2500 | Размер карты в метрах (1000-6000) |
| `SEED` / `SALT` | 173334 | Сид карты. Одинаковый сид = одинаковая карта |
| `SERVER_LEVEL` | Procedural Map | Тип карты |
| `SAVE_INTERVAL` | 1800 | Автосохранение раз в N секунд |
| `TICKRATE` / `FPS` | 10 / 30 | Скорость сервера. Низкие значения берегут процессор |
| `EAC` / `SECURE` | 0 / 0 | Античит выключен, это нужно для Steam Deck |
| `DESPAWN` | 270 | Через сколько секунд исчезают выброшенные вещи |
| `HACKABLE_CRATE_SECONDS` | 22 | Время взлома запертого ящика (в игре по умолчанию 900) |
| `GAME_PORT` / `QUERY_PORT` | 28015 / 28017 | Порты UDP |
| `RCON_PORT` / `APP_PORT` | 28016 / 28082 | Порты TCP |
| `DATA_DIR` | ./data | Где лежат файлы сервера |

Остальные настройки Rust (описание, радиостанции, кик за бездействие) лежат в
`data/serverfiles/server/rustserver/cfg/server.cfg`.

<a id="ru-plugins"></a>
## 🧩 Плагины

<p align="center"><img src="docs/plugins.png" alt="22 плагина в четырёх группах: геймплей, удобство, события и сообщения, админам" width="100%"></p>

Плагины работают на [Oxide (uMod)](https://umod.org). Поставьте его один раз после первого запуска:

```bash
docker exec -it -u linuxgsm lgsm-rust ./rustserver mods-install
docker restart lgsm-rust
```

В списке выберите `rustoxide`. В Podman то же самое через `sudo podman exec` и `sudo systemctl restart lgsm-rust`.

Что видят игроки:

<p align="center"><img src="docs/chat-messages.png" alt="Сообщения девяти плагинов в чате, лента убийств в углу экрана и ответ на команду /gather" width="100%"></p>

<p align="center"><sub>Тексты настоящие, из плагинов; ники, места и числа для примера.</sub></p>

Где что лежит:

| Что | Где |
| --- | --- |
| Плагины (`.cs`) | `data/serverfiles/oxide/plugins/` |
| Конфиги плагинов (`.json`) | `data/serverfiles/oxide/config/` |
| Конфиг LinuxGSM | `data/config-lgsm/rustserver/rustserver.cfg` |

`setup.sh` не перезаписывает файлы плагинов, которые уже есть. С `--force` вернёт их к версии из репозитория.

Raidable Bases, Bradley Tiers и пара мелких плагинов в репозиторий **не** входят: они платные или у них
непонятная лицензия. Для Raidable Bases, Food Grill и Mount Logger есть наши конфиги, так что для этих трёх достаточно
положить файл `.cs`.

> 🔎 **Приватность:** Welcomer узнаёт страну игрока при входе: отправляет его IP-адрес на `ip-api.com` по обычному
> HTTP. Если это не нужно, удалите `Welcomer.cs` из `data/serverfiles/oxide/plugins/` и не возвращайте его
> запуском с `--force`.

<a id="ru-updates-and-wipes"></a>
## 🔄 Обновления и вайпы

- 🆕 **Rust** обновляется сам при каждом запуске контейнера (`updateonstart="on"`).
  Ежемесячный форс-вайп? Просто перезапустите контейнер, когда выйдет обновление Rust.
- 🧩 **Oxide** после обновления Rust не работает, пока его тоже не обновить:
  `docker exec -u linuxgsm lgsm-rust ./rustserver mods-update`, потом перезапуск.
- 🗺️ **Вайп карты:** остановите сервер, удалите `data/serverfiles/server/rustserver/*.map` и `*.sav*`, запустите снова.
  Для новой карты смените ещё и `SEED`.

<a id="ru-backups"></a>
## 🛟 Бэкапы

```bash
docker exec -u linuxgsm lgsm-rust ./rustserver backup
```

LinuxGSM хранит 4 последних бэкапа внутри `data/` (точную папку покажет `./rustserver details`).
Ещё можно просто скопировать всю папку `data/`, пока сервер остановлен.

<a id="ru-steam-deck"></a>
## 🎮 Steam Deck

Игроки со Steam Deck и с Linux запускают Rust через Proton, и Easy Anti-Cheat не пускает их на большинство серверов.
Здесь EAC и VAC выключены (`EAC=0`, `SECURE=0`), поэтому они могут играть.

⚠️ **Обратная сторона:** античита нет. Делайте сервер закрытым или для своих,
или присматривайте за ним через админские инструменты (Vanish и RCON).

<a id="ru-credits"></a>
## 🙏 Благодарности

- [LinuxGSM](https://linuxgsm.com) и его [Docker-образы](https://github.com/GameServerManagers/docker-gameserver)
- [Oxide / uMod](https://umod.org)
- Авторы плагинов, список в [oxide/plugins/README.md](oxide/plugins/README.md). У каждого плагина своя лицензия.
- Rust делает [Facepunch Studios](https://facepunch.com). Этот проект с ними не связан.

Наши собственные файлы под [лицензией MIT](LICENSE). Сторонние файлы: [THIRD-PARTY.md](THIRD-PARTY.md).

<p align="right"><a href="#contents">⬆️ К содержанию</a></p>
