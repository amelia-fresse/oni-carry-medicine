using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Database;
using PeterHan.PLib.Options;

namespace PersonalMedkit
{
    public sealed class PersonalMedkitMod : UserMod2
    {
        public static MedkitOptions Settings { get; private set; } = new MedkitOptions();

        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            PUtil.InitLibrary(false);
            new PLocalization().RegisterFromCallingClass();
            new POptions().RegisterOptions(this, typeof(MedkitOptions));
            ReloadSettings();
        }

        /// <summary>Options are edited from the main menu, so re-read them each time a game is loaded.</summary>
        internal static void ReloadSettings()
        {
            Settings = POptions.ReadSettings<MedkitOptions>() ?? new MedkitOptions();
        }
    }

    internal static class Log
    {
        public static void Info(string msg) => Debug.Log("[PersonalMedkit] " + msg);
        public static void Warn(string msg) => Debug.LogWarning("[PersonalMedkit] " + msg);
    }
}
