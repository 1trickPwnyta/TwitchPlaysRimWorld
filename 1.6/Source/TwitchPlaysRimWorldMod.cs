using HarmonyLib;
using Verse;

namespace TwitchPlaysRimWorld
{
    public class TwitchPlaysRimWorldMod : Mod
    {
        public const string PACKAGE_ID = "twitchplaysrimworld.1trickPwnyta";
        public const string PACKAGE_NAME = "Twitch Plays RimWorld";

        public TwitchPlaysRimWorldMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony(PACKAGE_ID);
            harmony.PatchAll();

            Log.Info("Ready.");
        }
    }
}
