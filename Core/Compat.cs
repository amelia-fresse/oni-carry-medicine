using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Optional integration with other mods that add conditions to taking a medicine. Vanilla
    /// conditions live in MedicinalPillWorkable.CanBeTakenBy, but mods usually add chore
    /// preconditions to TakeMedicineChore, which the medkit chore does not go through.
    /// </summary>
    internal static class Compat
    {
        private static bool initialized;
        private static Func<GameObject, bool> radPillBelowThreshold;

        /// <summary>False if another mod says this Duplicant should not take this medicine yet.</summary>
        public static bool AllowsTaking(GameObject dupe, Tag medicine)
        {
            if (!initialized)
                Init();
            if (radPillBelowThreshold != null && medicine == BasicRadPillConfig.ID.ToTag())
                return !radPillBelowThreshold(dupe);
            return true;
        }

        private static void Init()
        {
            initialized = true;
            try
            {
                // Better Rad Pill: only take Rad Pills above a configurable rad threshold.
                var type = AccessTools.TypeByName("RadPillThreshold.RadPill");
                var method = type?.GetMethod("IsBelowThreshold", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
                    null, new[] { typeof(GameObject) }, null);
                if (method != null && method.ReturnType == typeof(bool))
                {
                    radPillBelowThreshold = (Func<GameObject, bool>)Delegate.CreateDelegate(typeof(Func<GameObject, bool>), method);
                    Log.Info("Better Rad Pill detected: carried Rad Pills follow its rad threshold.");
                }
            }
            catch (Exception e)
            {
                Log.Warn("Compatibility check failed: " + e.Message);
            }
        }
    }
}
