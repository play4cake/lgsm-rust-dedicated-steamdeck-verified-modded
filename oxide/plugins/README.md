# 🧩 Oxide plugins

The `.cs` files here are third-party plugins. They are copied as we run them, and each one keeps its own license
(see the file header or the plugin page). Plugins that are paid or have an unclear license are **not** in this
folder. Their configs are kept in `../config/` so you can drop the plugin in later.

| Plugin | Author | Version | Source | In repo |
| --- | --- | --- | --- | --- |
| Bradley Guards | Bazz3l | 1.6.6 | [uMod](https://umod.org/plugins/bradley-guards) | ✅ |
| Chinook Drop Randomizer | shinnova / Arainrr | 1.5.1 | [uMod](https://umod.org/plugins/chinook-drop-randomizer) | ✅ |
| Clear Repair | Clearshot | 1.3.0 | [uMod](https://umod.org/plugins/clear-repair) | ✅ |
| Copy Paste | misticos | 4.2.0 | [uMod](https://umod.org/plugins/copy-paste) | ✅ |
| Furnace Splitter | FastBurst | 2.5.2 | [uMod](https://umod.org/plugins/furnace-splitter) | ✅ |
| Gather Manager | Mughisi | 2.2.78 | [uMod](https://umod.org/plugins/gather-manager) | ✅ |
| Heli Sams | WhiteThunder & Whispers88 | 2.1.3 | [uMod](https://umod.org/plugins/heli-sams) | ✅ |
| Inbound | Substrata | 0.6.8 | [uMod](https://umod.org/plugins/inbound) | ✅ |
| Loot Scanner | Sorrow | 0.4.0 | [uMod](https://umod.org/plugins/loot-scanner) | ✅ |
| Night Zombies | 0x89A | 3.4.2 | [uMod](https://umod.org/plugins/night-zombies) | ✅ |
| Perfect Repair | The Friendly Chap | 1.1.2 | MIT, license text in the file | ✅ |
| Radio Station Manager | Whispers88 | 1.0.4 | [uMod](https://umod.org/plugins/radio-station-manager) | ✅ |
| Save Announcer | Ryan | 1.0.4 | [uMod](https://umod.org/plugins/save-announcer) | ✅ |
| Simple Kill Feed | Krungh Crow | 2.2.8 | [uMod](https://umod.org/plugins/simple-kill-feed) | ✅ |
| Simple Time | MadKingCraig | 1.1.2 | [uMod](https://umod.org/plugins/simple-time) | ✅ |
| Stack Modifier | Khan / Mabel | 2.0.5 | [uMod](https://umod.org/plugins/stack-modifier) | ✅ |
| Timed Events | Orange | 1.1.5 | [uMod](https://umod.org/plugins/timed-events) | ✅ |
| Update Notice | Psystec, patched by us | 3.2.4-fixed-chatonly | [uMod](https://umod.org/plugins/update-notice) (original) | ✅ modified: SteamCMD.net + Steam News API, chat only, no Discord, no GUI |
| Vanish | Whispers88 | 1.8.0 | [uMod](https://umod.org/plugins/vanish) | ✅ |
| Welcomer | Dana | 2.1.0 | [uMod](https://umod.org/plugins/welcomer) | ✅ |
| Wipe Info | dFxPhoeniX | 1.2.8 | [uMod](https://umod.org/plugins/wipe-info) | ✅ |
| ZLevels Remastered | nivex | 3.2.0 | [uMod](https://umod.org/plugins/zlevels-remastered) | ✅ |
| Raidable Bases | nivex | 2.9.2 | paid: [Codefling](https://codefling.com/plugins/raidable-bases) / lone.design, free older build: [uMod](https://umod.org/plugins/raidable-bases) | ❌ paid, bases sold separately |
| Bradley Tiers | Krungh Crow | 1.3.2 | [Codefling](https://codefling.com/plugins/bradley-tiers) | ❌ license not clear |
| Food Grill | Dana | — | search on uMod / Codefling | ❌ source not clear |
| Mount Logger | BaronVonFinchus | 1.6 | search on uMod | ❌ source not clear |
| Supply Alert | Ultra | 1.1.2 | search on uMod | ❌ source not clear |
| NConnectMessages | North | 1.0.3 | unknown | ❌ source not clear |
| NSupplySpeed | North | 0.0.1 | unknown | ❌ source not clear |

To add a missing plugin: put its `.cs` into `data/serverfiles/oxide/plugins/`. Oxide loads it on the fly.
Our config for it (if there is one) is already in `data/serverfiles/oxide/config/`.
