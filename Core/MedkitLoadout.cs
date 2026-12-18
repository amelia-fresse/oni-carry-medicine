using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Per-Duplicant medkit configuration: how many units of each medicine to carry, and whether to
    /// restock only during Downtime. A Duplicant gets a copy of the colony defaults when first
    /// seen (newly printed, or already present when the mod was added); later changes to the
    /// defaults only affect new Duplicants, like vanilla food permissions.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public class MedkitLoadout : KMonoBehaviour
    {
        public const int MaxCarried = 10;

        [Serialize]
        private Dictionary<string, int> targets = new Dictionary<string, int>();

        [Serialize]
        private bool downtimeOnly = true;

        [Serialize]
        private bool initialized;

        public static int Clamp(int value) => Mathf.Clamp(value, 0, MaxCarried);

        public bool DowntimeOnly
        {
            get => downtimeOnly;
            set => downtimeOnly = value;
        }

        public int GetTarget(Tag tag)
        {
            if (targets != null && targets.TryGetValue(tag.Name, out int value))
                return value;
            // A medicine that appeared after this Duplicant was set up (e.g. from another mod).
            return MedkitSettings.DefaultTarget(tag);
        }

        public void SetTarget(Tag tag, int value)
        {
            if (targets == null)
                targets = new Dictionary<string, int>();
            targets[tag.Name] = Clamp(value);
            initialized = true;
        }

        /// <summary>Copies the colony defaults onto this Duplicant.</summary>
        public void ApplyDefaults()
        {
            if (targets == null)
                targets = new Dictionary<string, int>();
            targets.Clear();
            foreach (var tag in MedicineCatalog.All)
                targets[tag.Name] = MedkitSettings.DefaultTarget(tag);
            downtimeOnly = MedkitSettings.DefaultDowntimeOnly;
            initialized = true;
        }

        public void CopyFrom(MedkitLoadout other)
        {
            // A copy stored before the mod was added has nothing to give.
            if (other == null || other == this || !other.initialized)
                return;
            targets = other.targets != null ? new Dictionary<string, int>(other.targets) : new Dictionary<string, int>();
            downtimeOnly = other.downtimeOnly;
            initialized = other.initialized;
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            if (targets == null)
                targets = new Dictionary<string, int>();
            // Only live Duplicants: stored-minion copies receive their settings from the Duplicant.
            if (GetComponent<MinionIdentity>() == null)
                return;
            if (!initialized)
                ApplyDefaults();
            Subscribe((int)GameHashes.Died, OnDied);
        }

        /// <summary>Drops the pouch at the body right away, rather than when the corpse is buried.</summary>
        private void OnDied(object _)
        {
            var kit = GetComponent<MedkitStorage>();
            if (kit != null && kit.Count > 0)
                kit.DropAll();
        }
    }
}
