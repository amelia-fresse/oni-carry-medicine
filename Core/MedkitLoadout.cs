using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Per-Duplicant medkit configuration: how many units of each medicine to carry.
    /// Only overrides of the global defaults (mod options) are stored, so changing a default applies
    /// to every Duplicant who was not customised.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public class MedkitLoadout : KMonoBehaviour
    {
        [Serialize]
        private Dictionary<string, int> overrides = new Dictionary<string, int>();

        public System.Action OnChanged;

        public bool HasOverrides => overrides != null && overrides.Count > 0;

        public int GetTarget(Tag tag)
        {
            if (overrides != null && overrides.TryGetValue(tag.Name, out int value))
                return value;
            return PersonalMedkitMod.Settings.DefaultFor(tag.Name);
        }

        public bool IsOverridden(Tag tag) => overrides != null && overrides.ContainsKey(tag.Name);

        public void SetTarget(Tag tag, int value)
        {
            value = Mathf.Clamp(value, 0, MedkitOptions.MaxCarried);
            if (overrides == null)
                overrides = new Dictionary<string, int>();
            if (value == PersonalMedkitMod.Settings.DefaultFor(tag.Name))
                overrides.Remove(tag.Name);
            else
                overrides[tag.Name] = value;
            OnChanged?.Invoke();
        }

        public void ResetToDefaults()
        {
            overrides?.Clear();
            OnChanged?.Invoke();
        }

        public void CopyFrom(MedkitLoadout other)
        {
            if (other == null || other == this)
                return;
            overrides = other.overrides != null
                ? new Dictionary<string, int>(other.overrides)
                : new Dictionary<string, int>();
            OnChanged?.Invoke();
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            if (overrides == null)
                overrides = new Dictionary<string, int>();
            // Only live Duplicants (not stored-minion copies) react to dying.
            if (GetComponent<MinionIdentity>() != null)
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
