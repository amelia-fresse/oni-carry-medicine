using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Database;

namespace PersonalMedkit
{
    public sealed class PersonalMedkitMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            PUtil.InitLibrary(false);
            new PLocalization().RegisterFromCallingClass();
        }
    }

    internal static class Log
    {
        public static void Info(string msg) => Debug.Log("[PersonalMedkit] " + msg);
        public static void Warn(string msg) => Debug.LogWarning("[PersonalMedkit] " + msg);
    }
}
