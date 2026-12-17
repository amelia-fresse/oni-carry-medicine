using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Carries the medkit and its settings across MinionStorage serialization: base-game rocket
    /// Command Capsules, Spaced Out drop modules, and any other place the game stores a Duplicant
    /// as a StoredMinionIdentity. Same approach as BionicMinionStorageExtension.
    /// </summary>
    public class MedkitStoredMinionExtension : KMonoBehaviour, StoredMinionIdentity.IStoredMinionExtension
    {
        public void AddStoredMinionGameObjectRequirements(GameObject storedMinionGameObject)
        {
            MedkitSetup.ConfigureStoredMinion(storedMinionGameObject);
        }

        /// <summary>Live Duplicant to stored copy.</summary>
        public void PushTo(StoredMinionIdentity destination)
        {
            var target = destination.gameObject;
            MedkitSetup.ConfigureStoredMinion(target);
            Move(GetComponent<MedkitStorage>(), target.GetComponent<MedkitStorage>(), true);
            target.GetComponent<MedkitLoadout>()?.CopyFrom(GetComponent<MedkitLoadout>());
        }

        /// <summary>Stored copy back to a live Duplicant.</summary>
        public void PullFrom(StoredMinionIdentity source)
        {
            // BionicMinionStorageExtension matches every storage by storageID, so for a bionic
            // Duplicant it may already have moved the pills: Move is a no-op when empty.
            Move(source.GetComponent<MedkitStorage>(), GetComponent<MedkitStorage>(), false);
            GetComponent<MedkitLoadout>()?.CopyFrom(source.GetComponent<MedkitLoadout>());
        }

        private static void Move(MedkitStorage from, MedkitStorage to, bool blockEvents)
        {
            if (from == null || to == null || from == to || from.Count == 0)
                return;
            from.Transfer(to, blockEvents, true);
        }
    }
}
