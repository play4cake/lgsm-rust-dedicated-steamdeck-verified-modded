<p align="center"><img src="docs/banner.png" alt="Rust dedicated server · LinuxGSM" width="100%"></p>

<p align="center"><a href="README.md">English</a> · <b>Русский</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/LinuxGSM-rustserver-e8893f" alt="LinuxGSM">
  <img src="https://img.shields.io/badge/Docker-compose-2496ED?logo=docker&logoColor=white" alt="Docker">
  <img src="https://img.shields.io/badge/Podman-Quadlet-892CA0?logo=podman&logoColor=white" alt="Podman">
  <img src="https://img.shields.io/badge/Oxide-22_plugins-6b8e23" alt="Oxide plugins">
  <img src="https://img.shields.io/badge/Steam_Deck-friendly-1a9fff?logo=steamdeck&logoColor=white" alt="Steam Deck">
  <img src="https://img.shields.io/badge/license-MIT-lightgrey" alt="MIT">
</p>

# 🛢️ Выделенный сервер Rust: для Steam Deck, с модами

Готовый сервер Rust для Linux. Работает в контейнере с [LinuxGSM](https://linuxgsm.com),
в Docker или в Podman.

Настройки и набор плагинов те же, что на нашем сервере. Впишите название и пароль,
запустите и играйте.

## ✨ Что внутри

- 🎮 **Можно играть со Steam Deck и с Linux.** Easy Anti-Cheat выключен (см. [Steam Deck](#-steam-deck)).
- 🧩 **22 плагина Oxide с нашими настройками** и наши конфиги ещё для 3 плагинов, которые можно добавить самому.
- 🔄 **Обновление при запуске.** LinuxGSM обновляет Rust при каждом старте контейнера.
- 🩺 **Проверка здоровья**: следит, что процесс сервера жив.
- 🐳 **Docker Compose** и 🦭 **Podman Quadlet**, настройки у обоих одинаковые.
- 🔒 **В git нет секретов.** Название, пароль и порты лежат в `.env`, а он в git не попадает.

**Плагины в наборе:**

| Группа | Плагины |
| --- | --- |
| ⚔️ Геймплей | Night Zombies, Bradley Guards, Heli Sams, ZLevels Remastered, Gather Manager, Stack Modifier |
| 🛠️ Удобство | Furnace Splitter, Clear Repair, Perfect Repair, Loot Scanner, Radio Station Manager |
| 📢 События и сообщения | Timed Events, Chinook Drop Randomizer, Inbound, Simple Kill Feed, Save Announcer, Welcomer, Wipe Info, Simple Time, Update Notice |
| 🛡️ Админам | Vanish, Copy Paste |

Полный список с авторами и ссылками: [oxide/plugins/README.md](oxide/plugins/README.md).

## 📦 Что нужно

- Сервер на Linux: **от 4 ядер, от 8 ГБ ОЗУ** (с 12 ГБ спокойнее) и **от 25 ГБ** на диске.
- Docker с плагином compose **или** Podman 4.4+ с systemd.
- Открытые порты: **28015/udp** (игра), **28017/udp** (список серверов), **28082/tcp** (приложение Rust+).
  RCON **28016/tcp** открывайте только для своих адресов.

## 🚀 Быстрый старт: Docker

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git
cd lgsm-rust-dedicated-steamdeck-verified-modded
cp .env.example .env
nano .env                  # впишите SERVER_NAME и RCON_PASSWORD
sudo ./setup.sh            # подготовит папку ./data
docker compose up -d
docker compose logs -f     # первый запуск качает ~10 ГБ, подождите
```

Потом один раз поставьте Oxide, см. [Плагины](#-плагины).

## 🦭 Быстрый старт: Podman

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git /opt/lgsm-rust
cd /opt/lgsm-rust
cp .env.example .env
nano .env                  # SERVER_NAME, RCON_PASSWORD, DATA_DIR=/opt/lgsm-rust/data
sudo ./setup.sh --podman   # подготовит данные и поставит юнит Quadlet
sudo systemctl start lgsm-rust
journalctl -u lgsm-rust -f
```

Юнит сам запускается при загрузке. Чтобы образ обновлялся, включите `podman-auto-update.timer`.

> 💡 Сомневаетесь? Сначала запустите `./setup.sh --dry-run`. Он только покажет, что сделает.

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

## 🧩 Плагины

Плагины работают на [Oxide (uMod)](https://umod.org). Поставьте его один раз после первого запуска:

```bash
docker exec -it -u linuxgsm lgsm-rust ./rustserver mods-install    # выберите: rustoxide
docker restart lgsm-rust
```

В Podman то же самое через `podman exec` и `systemctl restart lgsm-rust`.

Где что лежит:

| Что | Где |
| --- | --- |
| Плагины (`.cs`) | `data/serverfiles/oxide/plugins/` |
| Конфиги плагинов (`.json`) | `data/serverfiles/oxide/config/` |
| Конфиг LinuxGSM | `data/config-lgsm/rustserver/rustserver.cfg` |

`setup.sh` не перезаписывает файлы плагинов, которые уже есть. С `--force` вернёт их к версии из репозитория.

Raidable Bases, Bradley Tiers и пара мелких плагинов в репозиторий **не** входят: они платные или у них
непонятная лицензия. Наши конфиги для них есть, так что достаточно положить файл `.cs`.

## 🔄 Обновления и вайпы

- 🆕 **Rust** обновляется сам при каждом запуске контейнера (`updateonstart="on"`).
  Вышел ежемесячный форс-вайп? Просто перезапустите контейнер.
- 🧩 **Oxide** после обновления Rust не работает, пока его тоже не обновить:
  `docker exec -u linuxgsm lgsm-rust ./rustserver mods-update`, потом перезапуск.
- 🗺️ **Вайп карты:** остановите сервер, удалите `data/serverfiles/server/rustserver/*.map` и `*.sav*`, запустите снова.
  Для новой карты смените ещё и `SEED`.

## 🛟 Бэкапы

```bash
docker exec -u linuxgsm lgsm-rust ./rustserver backup
```

LinuxGSM хранит 4 последних бэкапа внутри `data/` (точную папку покажет `./rustserver details`).
Ещё можно просто скопировать всю папку `data/`, пока сервер остановлен.

## 🎮 Steam Deck

Игроки со Steam Deck и с Linux запускают Rust через Proton, и Easy Anti-Cheat не пускает их на большинство серверов.
Здесь EAC и VAC выключены (`EAC=0`, `SECURE=0`), поэтому они могут играть.

⚠️ **Обратная сторона:** античита нет. Делайте сервер закрытым или для своих,
или присматривайте за ним через админские инструменты (Vanish и RCON).

## 🙏 Благодарности

- [LinuxGSM](https://linuxgsm.com) и его [Docker-образы](https://github.com/GameServerManagers/docker-gameserver)
- [Oxide / uMod](https://umod.org)
- Авторы плагинов, список в [oxide/plugins/README.md](oxide/plugins/README.md). У каждого плагина своя лицензия.
- Rust делает [Facepunch Studios](https://facepunch.com). Этот проект с ними не связан.

Наши собственные файлы под [лицензией MIT](LICENSE).
