using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Oxide.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ConsoleSystem;

namespace Oxide.Plugins
{
    [Info("Update Notice", "Psystec (patched)", "3.2.4-fixed-chatonly", ResourceId = 2837)]
    [Description("Notifies you when new Rust updates are released. (Patched: SteamCMD.net + Steam News API, no Discord, no GUI)")]
    internal sealed class UpdateNotice : RustPlugin
    {
        #region Fields

        private Configuration _configuration;
        private UpdateInfo _updateInfo = new UpdateInfo();

        private const string AdminPermission = "updatenotice.admin";

        private bool _initLoad = true;
        private int _checkingInterval = 300;

        private DateTime _lastApiErrorLog = DateTime.MinValue;

        #endregion

        #region Data Models

        private sealed class UpdateInfo
        {
            public string rustClient { get; set; }
            public string rustClientStaging { get; set; }
            public string rustServer { get; set; }

            public string newsgid { get; set; }
            public string newsurl { get; set; }
            public string newsdate { get; set; }
        }

        #endregion

        #region Configuration

        private sealed class Configuration
        {
            [JsonProperty("Only Notify Admin")]
            public bool OnlyNotifyAdmins { get; set; } = false;

            [JsonProperty("Enable Chat Notifications")]
            public bool EnableChatNotifications { get; set; } = true;

            [JsonProperty("Enable Server Version Notifications")]
            public bool EnableServer { get; set; } = true;

            [JsonProperty("Enable DevBlog Notifications")]
            public bool EnableDevBlog { get; set; } = true;

            [JsonProperty("Enable Client Version Notifications")]
            public bool EnableClient { get; set; } = true;

            [JsonProperty("Enable Staging Version Notifications")]
            public bool EnableStaging { get; set; } = false;

            [JsonProperty("Check Interval Seconds (>=180)")]
            public int CheckIntervalSeconds { get; set; } = 300;

            [JsonProperty("SteamCMD.net API Base URL")]
            public string SteamCmdApiBaseUrl { get; set; } = "https://api.steamcmd.net/v1/info/";

            [JsonProperty("Steam News API URL Template")]
            public string SteamNewsApiUrlTemplate { get; set; } =
                "https://api.steampowered.com/ISteamNews/GetNewsForApp/v0002/?appid={0}&count=1&maxlength=0&format=json";

            [JsonProperty("Rust Client AppID")]
            public int RustClientAppId { get; set; } = 252490;

            [JsonProperty("Rust Dedicated Server AppID")]
            public int RustServerAppId { get; set; } = 258550;

            [JsonProperty("Steam Branch (Client)")]
            public string ClientBranch { get; set; } = "public";

            [JsonProperty("Steam Branch (Server)")]
            public string ServerBranch { get; set; } = "public";

            [JsonProperty("Steam Branch (Staging)")]
            public string StagingBranch { get; set; } = "staging";

            [JsonProperty("Steam News AppID (DevBlog/Announcements)")]
            public int NewsAppId { get; set; } = 252490;

            [JsonProperty("API Error Log Throttle Seconds")]
            public int ApiErrorLogThrottleSeconds { get; set; } = 900; // 15 min
        }

        protected override void SaveConfig() => Config.WriteObject(_configuration, true);
        private void LoadNewConfig() => _configuration = Config.ReadObject<Configuration>();
        protected override void LoadDefaultConfig() => _configuration = new Configuration();

        protected override void LoadConfig()
        {
            base.LoadConfig();
            _configuration = Config.ReadObject<Configuration>();
            if (_configuration == null) _configuration = new Configuration();
        }

        #endregion

        #region Localization

        protected override void LoadDefaultMessages()
        {
            lang.RegisterMessages(new Dictionary<string, string>
            {
                ["ServerUpdated"] = "Server Update Released!",
                ["DevBlogUpdated"] = "DevBlog Update Released!",
                ["ClientUpdated"] = "Client Update Released!",
                ["ClientStagingUpdated"] = "Client Staging Update Released!",
                ["FailedToCheckUpdates"] = "Failed to check updates (API unreachable or invalid response).",
                ["NoPermission"] = "You do not have permission to use this command.",
                ["IntervalCheck"] = "Checking interval must be 180 seconds or greater! Auto adjusted to 300.",
                ["Help.Command"] = "COMMAND",
                ["Help.Description"] = "DESCRIPTION",
                ["Help.Current"] = "Display's all current versions",
                ["Help.Server"] = "Simulate Server update release",
                ["Help.DevBlog"] = "Simulate DevBlog update release",
                ["Help.Client"] = "Simulate Client update release",
                ["Help.Staging"] = "Simulate Staging update release",
                ["Help.All"] = "Simulate all updates released (depends on config)",
                ["Help.ForceCheck"] = "Forces a version check",
                ["Help.LoadConfig"] = "Reload the config file",
                ["Chat.Prefix"] = "<size=20><color=#ff0000>Update Notice</color></size>",
            }, this);
        }

        #endregion

        #region Hooks

        private void Init()
        {
            permission.RegisterPermission(AdminPermission, this);
        }

        private void Loaded()
        {
            _checkingInterval = _configuration.CheckIntervalSeconds;

            if (_checkingInterval < 180)
            {
                PrintWarning(Lang("IntervalCheck"));
                _checkingInterval = 300;
            }

            timer.Every(_checkingInterval, CompareVersions);
        }

        #endregion

        #region Commands / Testing

        [ConsoleCommand("updatenotice")]
        private void AdvertCommands(Arg arg)
        {
            if (arg.IsClientside && !HasPermission(arg.Player(), AdminPermission))
            {
                SendReply(arg, Lang("NoPermission"));
                return;
            }
            if (arg.Args.IsNullOrEmpty())
            {
                SendHelp(arg);
                return;
            }

            if (_updateInfo == null)
                _updateInfo = new UpdateInfo();

            var command = arg.Args[0].ToLower();

            switch (command)
            {
                case "current":
                    DisplayCurrentVersions(arg);
                    break;

                case "server":
                case "devblog":
                case "client":
                case "clientstaging":
                    TestUpdate(command);
                    break;

                case "all":
                    TestAllUpdates();
                    break;

                case "forcecheck":
                    Puts("Forcing Version Check");
                    CompareVersions();
                    break;

                case "loadconfig":
                    Puts("Loading Configuration File");
                    LoadNewConfig();
                    break;

                default:
                    SendHelp(arg);
                    break;
            }
        }

        private void TestUpdate(string type)
        {
            Puts($"Testing {type} Update");

            Interface.CallHook($"On{type}Update", "TestUpdate");

            if (_updateInfo == null) _updateInfo = new UpdateInfo();

            if (type == "server") _updateInfo.rustServer = "Simulating server update";
            if (type == "client") _updateInfo.rustClient = "Simulating client update";
            if (type == "clientstaging") _updateInfo.rustClientStaging = "Simulating staging update";
            if (type == "devblog") _updateInfo.newsgid = "Simulating devblog update";

            NotifyChat($"Simulated {type} update");
        }

        private void TestAllUpdates()
        {
            Puts("Testing All Updates");
            TestUpdate("server");
            TestUpdate("client");
            TestUpdate("clientstaging");
            TestUpdate("devblog");
        }

        private void DisplayCurrentVersions(Arg arg)
        {
            SendReply(arg, $"Update Notice (patched chat-only)\n" +
                           $"Server buildid: {_updateInfo?.rustServer ?? "n/a"}\n" +
                           $"DevBlog gid: {_updateInfo?.newsgid ?? "n/a"}\n" +
                           $"Client buildid: {_updateInfo?.rustClient ?? "n/a"}\n" +
                           $"Staging buildid: {_updateInfo?.rustClientStaging ?? "n/a"}\n" +
                           $"DevBlog url: {_updateInfo?.newsurl ?? "n/a"}\n" +
                           $"DevBlog date: {_updateInfo?.newsdate ?? "n/a"}");
        }

        private void SendHelp(Arg arg)
        {
            var width = 30;
            SendReply(arg, (Lang("Help.Command")).PadRight(width) + Lang("Help.Description"));
            SendReply(arg, ("updatenotice current").PadRight(width) + Lang("Help.Current"));
            SendReply(arg, ("updatenotice server").PadRight(width) + Lang("Help.Server"));
            SendReply(arg, ("updatenotice devblog").PadRight(width) + Lang("Help.DevBlog"));
            SendReply(arg, ("updatenotice client").PadRight(width) + Lang("Help.Client"));
            SendReply(arg, ("updatenotice clientstaging").PadRight(width) + Lang("Help.Staging"));
            SendReply(arg, ("updatenotice all").PadRight(width) + Lang("Help.All"));
            SendReply(arg, ("updatenotice forcecheck").PadRight(width) + Lang("Help.ForceCheck"));
            SendReply(arg, ("updatenotice loadconfig").PadRight(width) + Lang("Help.LoadConfig"));
        }

        #endregion

        #region Version Comparison

        private void CompareVersions()
        {
            var newData = new UpdateInfo();
            var pending = 0;

            void Done()
            {
                pending--;
                if (pending > 0) return;

                if (_initLoad)
                {
                    _updateInfo = newData;
                    _initLoad = false;
                    return;
                }

                if (_configuration.EnableClient)
                    UpdateCheck("Client", newData.rustClient, _updateInfo.rustClient, true);

                if (_configuration.EnableStaging)
                    UpdateCheck("ClientStaging", newData.rustClientStaging, _updateInfo.rustClientStaging, true);

                if (_configuration.EnableDevBlog)
                    UpdateCheck("DevBlog", newData.newsgid, _updateInfo.newsgid, true, newData.newsurl);

                if (_configuration.EnableServer)
                    UpdateCheck("Server", newData.rustServer, _updateInfo.rustServer, true);

                _updateInfo = newData;
            }

            if (_configuration.EnableClient)
            {
                pending++;
                FetchSteamBuildId(_configuration.RustClientAppId, _configuration.ClientBranch, (buildid) =>
                {
                    newData.rustClient = buildid ?? _updateInfo?.rustClient;
                    Done();
                });
            }

            if (_configuration.EnableStaging)
            {
                pending++;
                FetchSteamBuildId(_configuration.RustClientAppId, _configuration.StagingBranch, (buildid) =>
                {
                    newData.rustClientStaging = buildid ?? _updateInfo?.rustClientStaging;
                    Done();
                });
            }

            if (_configuration.EnableServer)
            {
                pending++;
                FetchSteamBuildId(_configuration.RustServerAppId, _configuration.ServerBranch, (buildid) =>
                {
                    newData.rustServer = buildid ?? _updateInfo?.rustServer;
                    Done();
                });
            }

            if (_configuration.EnableDevBlog)
            {
                pending++;
                FetchSteamNews(_configuration.NewsAppId, (gid, url, dateStr) =>
                {
                    newData.newsgid = gid ?? _updateInfo?.newsgid;
                    newData.newsurl = url ?? _updateInfo?.newsurl;
                    newData.newsdate = dateStr ?? _updateInfo?.newsdate;
                    Done();
                });
            }

            if (pending == 0) return;
        }

        private void FetchSteamBuildId(int appId, string branch, Action<string> callback)
        {
            branch = (branch ?? "public").Trim();
            var baseUrl = (_configuration.SteamCmdApiBaseUrl ?? "").Trim();
            if (!baseUrl.EndsWith("/")) baseUrl += "/";

            var url = $"{baseUrl}{appId}";

            webrequest.Enqueue(url, null, (code, response) =>
            {
                if (code != 200 || string.IsNullOrEmpty(response))
                {
                    LogApiError($"SteamCMD API failed (appid={appId})", code, response);
                    callback?.Invoke(null);
                    return;
                }

                try
                {
                    var j = JObject.Parse(response);
                    var buildid = j["data"]?[appId.ToString()]?["depots"]?["branches"]?[branch]?["buildid"]?.ToString();

                    if (string.IsNullOrEmpty(buildid))
                        buildid = j["data"]?[appId.ToString()]?["depots"]?["branches"]?["public"]?["buildid"]?.ToString();

                    callback?.Invoke(buildid);
                }
                catch (Exception ex)
                {
                    LogApiError($"SteamCMD API parse error (appid={appId})", code, ex.Message);
                    callback?.Invoke(null);
                }

            }, this);
        }

        private void FetchSteamNews(int appId, Action<string, string, string> callback)
        {
            var template = (_configuration.SteamNewsApiUrlTemplate ?? "").Trim();
            if (string.IsNullOrEmpty(template))
            {
                LogApiError("Steam News API template is empty", 0, "");
                callback?.Invoke(null, null, null);
                return;
            }

            var url = string.Format(template, appId);

            webrequest.Enqueue(url, null, (code, response) =>
            {
                if (code != 200 || string.IsNullOrEmpty(response))
                {
                    LogApiError($"Steam News API failed (appid={appId})", code, response);
                    callback?.Invoke(null, null, null);
                    return;
                }

                try
                {
                    var j = JObject.Parse(response);
                    var item = j["appnews"]?["newsitems"]?.FirstOrDefault();
                    var gid = item?["gid"]?.ToString();
                    var link = item?["url"]?.ToString();
                    var unix = item?["date"]?.ToObject<long?>();

                    string dateStr = null;
                    if (unix.HasValue)
                    {
                        var dt = DateTimeOffset.FromUnixTimeSeconds(unix.Value).UtcDateTime;
                        dateStr = dt.ToString("yyyy-MM-dd");
                    }

                    callback?.Invoke(gid, link, dateStr);
                }
                catch (Exception ex)
                {
                    LogApiError($"Steam News API parse error (appid={appId})", code, ex.Message);
                    callback?.Invoke(null, null, null);
                }

            }, this);
        }

        private void LogApiError(string prefix, int code, string message)
        {
            var throttle = Math.Max(30, _configuration.ApiErrorLogThrottleSeconds);
            if ((DateTime.UtcNow - _lastApiErrorLog).TotalSeconds < throttle) return;

            _lastApiErrorLog = DateTime.UtcNow;
            PrintWarning($"{prefix}\n{Lang("FailedToCheckUpdates")}\nError Code: {code} | Message: {message}");
        }

        private void UpdateCheck(string type, string newValue, string oldValue, bool enableFeature, string additionalInfo = null)
        {
            if (string.IsNullOrEmpty(newValue)) return;
            if (newValue == oldValue) return;

            Interface.CallHook($"On{type}Update", newValue);
            if (!enableFeature) return;

            var msg = Lang($"{type}Updated") + (additionalInfo != null ? $": {additionalInfo}" : "");
            Puts(msg);
            NotifyChat(msg);
        }

        #endregion

        #region Chat notify only

        private void NotifyChat(string message)
        {
            if (!_configuration.EnableChatNotifications) return;

            // Only admins (permission) OR broadcast
            if (_configuration.OnlyNotifyAdmins)
            {
                foreach (var player in BasePlayer.activePlayerList)
                {
                    if (!HasPermission(player, AdminPermission)) continue;
                    player.ChatMessage($"{Lang("Chat.Prefix")}\n{message}");
                }
                return;
            }

            rust.BroadcastChat(null, $"{Lang("Chat.Prefix")}\n{message}");
        }

        #endregion

        #region Helpers

        private string Lang(string key, string id = null, params object[] args)
            => string.Format(lang.GetMessage(key, this, id), args);

        private bool HasPermission(BasePlayer player, string perm)
        {
            if (player == null) return false;
            return permission.UserHasPermission(player.userID.ToString(), perm);
        }

        #endregion
    }
}
