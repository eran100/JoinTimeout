using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Mirage.SocketLayer;
using NuclearOption.Networking;

[assembly: AssemblyTitle("JoinTimeout")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace JoinTimeout
{
    /// <summary>
    /// The game drops a player it has not heard from for 30 seconds. A very large custom map can
    /// freeze the game for longer than that while it loads, so joining fails. This raises the limit.
    /// It changes nothing else: not the game version, the build hash or any network message.
    /// </summary>
    [BepInPlugin(Id, "Join Timeout", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "eran.jointimeout";

        /// <summary>What the game sets itself (0.35.4). Anything else means the game or another mod changed it.</summary>
        public const float GameDefault = 30f;

        internal static ManualLogSource Log;
        internal static ConfigEntry<float> Seconds;

        private void Awake()
        {
            Log = Logger;
            try
            {
                Seconds = Config.Bind("General", "TimeoutSeconds", 120f, new ConfigDescription(
                    "How many seconds the game waits for a silent player before dropping them. The game's own limit is 30. "
                    + "The host and everyone joining should use the same value. Applies the next time you host or join.",
                    new AcceptableValueRange<float>(30f, 600f)));

                MethodInfo target = AccessTools.Method(typeof(NetworkManagerNuclearOption), "ConfigureNetwork",
                    new[] { typeof(SocketType), typeof(int) });
                if (target == null)
                {
                    Log.LogError("ConfigureNetwork was not found, so this game version isn't supported. The limit is unchanged.");
                    return;
                }

                new Harmony(Id).Patch(target, null, new HarmonyMethod(typeof(Plugin), "AfterConfigureNetwork"));
                Log.LogInfo("Ready. The limit will be " + Seconds.Value + " s when you host or join.");
            }
            catch (Exception e)
            {
                Log.LogError("Could not start, so the limit is unchanged: " + e);
            }
        }

        // Runs after the game has made its network settings and before the connection uses them.
        private static void AfterConfigureNetwork(NetworkManagerNuclearOption __instance)
        {
            try
            {
                Config server = __instance.Server.PeerConfig;
                Config client = __instance.Client.PeerConfig;
                Log.LogInfo((ReferenceEquals(server, client) ? "" : "Host: ") + Raise(server, Seconds.Value));
                // The game gives both sides the same object; only touch the second if that changes.
                if (!ReferenceEquals(server, client))
                    Log.LogInfo("Joining player: " + Raise(client, Seconds.Value));
            }
            catch (Exception e)
            {
                Log.LogError("Could not raise the limit: " + e);
            }
        }

        /// <summary>Raises the limit if it is the game's own 30 s, and says what it did.</summary>
        public static string Raise(Config config, float seconds)
        {
            if (config == null) return "No network settings found, limit unchanged.";
            float old = config.TimeoutDuration;
            if (Math.Abs(old - GameDefault) > 0.01f)
                return "Expected a limit of " + GameDefault + " s but found " + old + " s, so it was left alone.";
            config.TimeoutDuration = seconds;
            return "Limit raised from " + old + " s to " + seconds + " s.";
        }
    }
}
