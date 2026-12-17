using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// The personal medicine pouch. A dedicated subclass so the save file records it under its own
    /// type name: it never collides with the vanilla (or bionic, or other mods') Storage components,
    /// and its record is skipped cleanly if the mod is removed.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public class MedkitStorage : Storage
    {
        public static readonly Tag StorageId = TagManager.Create("PersonalMedkitStorage");

        /// <summary>Set on stored-minion copies: they sit at the map origin, so destroying one must
        /// delete the pills instead of dropping them in a corner of the map.</summary>
        public bool deleteContentsOnDestroy;

        public static MedkitStorage AddTo(GameObject go)
        {
            var storage = go.GetComponent<MedkitStorage>();
            if (storage != null)
                return storage;
            storage = go.AddComponent<MedkitStorage>();
            storage.storageID = StorageId;
            storage.capacityKg = 1000f;
            storage.allowItemRemoval = false;
            storage.showInUI = false;
            storage.showDescriptor = false;
            storage.fxPrefix = FXPrefix.PickedUp;
            storage.storageFilters = new List<Tag> { GameTags.Medicine };
            storage.SetDefaultStoredItemModifiers(new List<StoredItemModifier>
            {
                StoredItemModifier.Hide,
                StoredItemModifier.Preserve,
                StoredItemModifier.Seal,
                StoredItemModifier.Insulate,
            });
            return storage;
        }

        /// <summary>Units of the given medicine carried.</summary>
        public int CountOf(Tag tag) => Mathf.RoundToInt(GetAmountAvailable(tag));

        /// <summary>Destroys every stored item without dropping it.</summary>
        public void DeleteContents()
        {
            var copy = new List<GameObject>(items);
            foreach (var item in copy)
            {
                if (item == null)
                    continue;
                Remove(item, false);
                Util.KDestroyGameObject(item);
            }
            items.Clear();
        }
    }
}
