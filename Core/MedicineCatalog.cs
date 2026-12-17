using System.Collections.Generic;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Medicines a Duplicant can take by themselves: prefabs tagged Medicine with a
    /// MedicinalPillWorkable (doctor-station supplies have neither), excluding deprecated content.
    /// Built lazily, so medicines added by other mods are included.
    /// </summary>
    public static class MedicineCatalog
    {
        private static List<Tag> all;

        public static IReadOnlyList<Tag> All
        {
            get
            {
                if (all == null)
                    Build();
                return all;
            }
        }

        private static void Build()
        {
            var found = new List<MedicinalPillWorkable>();
            foreach (var go in Assets.GetPrefabsWithTag(GameTags.Medicine))
            {
                if (go == null)
                    continue;
                var kpid = go.GetComponent<KPrefabID>();
                var workable = go.GetComponent<MedicinalPillWorkable>();
                if (kpid == null || workable == null || workable.pill == null)
                    continue;
                if (kpid.HasTag(GameTags.DeprecatedContent))
                    continue;
                if (!string.IsNullOrEmpty(workable.pill.info.doctorStationId))
                    continue;
                found.Add(workable);
            }
            found.Sort((a, b) =>
            {
                int c = a.MajorOrder.CompareTo(b.MajorOrder);
                return c != 0 ? c : string.CompareOrdinal(a.ConsumableId, b.ConsumableId);
            });
            all = new List<Tag>(found.Count);
            foreach (var w in found)
                all.Add(w.PrefabID());
            Log.Info("Carryable medicines: " + string.Join(", ", all));
        }

        /// <summary>True if the medicine exists for the DLC set of the current save.</summary>
        public static bool IsActive(Tag tag)
        {
            var prefab = Assets.TryGetPrefab(tag);
            if (prefab == null)
                return false;
            var kpid = prefab.GetComponent<KPrefabID>();
            return kpid != null && Game.IsCorrectDlcActiveForCurrentSave(kpid);
        }

        public static bool Contains(Tag tag)
        {
            foreach (var t in All)
                if (t == tag)
                    return true;
            return false;
        }

        public static MedicineInfo InfoFor(Tag tag)
        {
            var prefab = Assets.TryGetPrefab(tag);
            return prefab != null ? prefab.GetComponent<MedicinalPill>()?.info : null;
        }

        public static string NameOf(Tag tag)
        {
            var prefab = Assets.TryGetPrefab(tag);
            return prefab != null ? prefab.GetProperName() : tag.ToString();
        }
    }
}
