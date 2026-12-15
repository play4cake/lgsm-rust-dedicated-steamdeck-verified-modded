<p align="center"><img src="docs/banner.png" alt="Rust dedicated server · LinuxGSM" width="100%"></p>

<p align="center"><b>English</b> · <a href="README.ru.md">Русский</a></p>

<p align="center">
  <img src="https://img.shields.io/badge/LinuxGSM-rustserver-e8893f" alt="LinuxGSM">
  <img src="https://img.shields.io/badge/Docker-compose-2496ED?logo=docker&logoColor=white" alt="Docker">
  <img src="https://img.shields.io/badge/Podman-Quadlet-892CA0?logo=podman&logoColor=white" alt="Podman">
  <img src="https://img.shields.io/badge/Oxide-22_plugins-6b8e23" alt="Oxide plugins">
  <img src="https://img.shields.io/badge/Steam_Deck-friendly-1a9fff?logo=steamdeck&logoColor=white" alt="Steam Deck">
  <img src="https://img.shields.io/badge/license-MIT-lightgrey" alt="MIT">
</p>

# 🛢️ Rust dedicated server: Steam Deck friendly, modded

A ready Rust server for Linux. It runs in a container with [LinuxGSM](https://linuxgsm.com),
on Docker or Podman.

The settings and the plugin pack are the ones we use on our own server. Fill in a name and a password,
start it, and play.

## ✨ What you get

- 🎮 **Steam Deck and Linux players can join.** Easy Anti-Cheat is off (see [Steam Deck](#-steam-deck)).
- 🧩 **22 Oxide plugins with our configs**, plus our configs for 3 more you can add yourself.
- 🔄 **Updates on start.** LinuxGSM updates Rust every time the container starts.
- 🩺 **Health check** that watches the server process.
- 🐳 **Docker Compose** and 🦭 **Podman Quadlet** files, same settings for both.
- 🔒 **No secrets in git.** Your name, password and ports live in `.env`, which is not committed.

**Plugins in the pack:**

| Group | Plugins |
| --- | --- |
| ⚔️ Gameplay | Night Zombies, Bradley Guards, Heli Sams, ZLevels Remastered, Gather Manager, Stack Modifier |
| 🛠️ Quality of life | Furnace Splitter, Clear Repair, Perfect Repair, Loot Scanner, Radio Station Manager |
| 📢 Events and messages | Timed Events, Chinook Drop Randomizer, Inbound, Simple Kill Feed, Save Announcer, Welcomer, Wipe Info, Simple Time, Update Notice |
| 🛡️ Admin | Vanish, Copy Paste |

Full list with authors and links: [oxide/plugins/README.md](oxide/plugins/README.md).

## 📦 What you need

- A Linux server with **4+ CPU cores, 8+ GB RAM** (12 GB is more comfortable) and **25+ GB** free disk.
- Docker with the compose plugin, **or** Podman 4.4+ with systemd.
- Open ports: **28015/udp** (game), **28017/udp** (server list), **28082/tcp** (Rust+ app).
  RCON **28016/tcp** only for your admin IPs.

## 🚀 Quick start: Docker

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git
cd lgsm-rust-dedicated-steamdeck-verified-modded
cp .env.example .env
nano .env                  # set SERVER_NAME and RCON_PASSWORD
sudo ./setup.sh            # prepares ./data
docker compose up -d
docker compose logs -f     # first start downloads ~10 GB, give it time
```

Then install Oxide once, see [Plugins](#-plugins).

## 🦭 Quick start: Podman

```bash
git clone https://github.com/play4cake/lgsm-rust-dedicated-steamdeck-verified-modded.git /opt/lgsm-rust
cd /opt/lgsm-rust
cp .env.example .env
nano .env                  # set SERVER_NAME, RCON_PASSWORD, DATA_DIR=/opt/lgsm-rust/data
sudo ./setup.sh --podman   # prepares data and installs the Quadlet unit
sudo systemctl start lgsm-rust
journalctl -u lgsm-rust -f
```

The unit starts on boot by itself. To keep the image fresh, turn on `podman-auto-update.timer`.

> 💡 Not sure? Run `./setup.sh --dry-run` first. It only shows what it would do.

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

## 🧩 Plugins

The plugins run on [Oxide (uMod)](https://umod.org). Install it once after the first start:

```bash
docker exec -it -u linuxgsm lgsm-rust ./rustserver mods-install    # pick: rustoxide
docker restart lgsm-rust
```

With Podman, use `podman exec` and `systemctl restart lgsm-rust`.

Where things are:

| What | Where |
| --- | --- |
| Plugins (`.cs`) | `data/serverfiles/oxide/plugins/` |
| Plugin configs (`.json`) | `data/serverfiles/oxide/config/` |
| LinuxGSM config | `data/config-lgsm/rustserver/rustserver.cfg` |

`setup.sh` does not overwrite plugin files you already have. Use `--force` to reset them to the repo versions.

Raidable Bases, Bradley Tiers and a few small plugins are **not** in the repo: they are paid or the license
is not clear. Our configs for them are included, so just drop the `.cs` file in.

## 🔄 Updates and wipes

- 🆕 **Rust** updates by itself on every container start (`updateonstart="on"`).
  Monthly force wipe? Just restart the container after the Rust update is out.
- 🧩 **Oxide** breaks after a Rust update until it's updated too:
  `docker exec -u linuxgsm lgsm-rust ./rustserver mods-update`, then restart.
- 🗺️ **Wipe the map:** stop the server, delete `data/serverfiles/server/rustserver/*.map` and `*.sav*`, start again.
  To get a new map, change `SEED` too.

## 🛟 Backups

```bash
docker exec -u linuxgsm lgsm-rust ./rustserver backup
```

LinuxGSM keeps the 4 newest backups inside `data/` (`./rustserver details` shows the exact folder).
You can also copy the whole `data/` folder while the server is stopped.

## 🎮 Steam Deck

Rust players on Steam Deck or Linux use Proton, and Easy Anti-Cheat does not let them join most servers.
This server turns EAC and VAC off (`EAC=0`, `SECURE=0`), so they can play.

⚠️ **The trade-off:** no anti-cheat. Keep the server private, or with friends you trust,
or watch it with admin tools (Vanish and RCON).

## 🙏 Credits

- [LinuxGSM](https://linuxgsm.com) and its [Docker images](https://github.com/GameServerManagers/docker-gameserver)
- [Oxide / uMod](https://umod.org)
- Plugin authors, listed in [oxide/plugins/README.md](oxide/plugins/README.md). Each plugin keeps its own license.
- Rust is made by [Facepunch Studios](https://facepunch.com). This project is not affiliated with them.

Our own files are under the [MIT license](LICENSE).
