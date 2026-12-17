using System.Collections.Generic;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>Shared queries about a Duplicant's medkit. Everything else codes against this.</summary>
    public static class Medkit
    {
        private static readonly List<Pickupable> pickupableBuffer = new List<Pickupable>();
        private static readonly HashSet<Tag> noExclusions = new HashSet<Tag>();

        public static MedkitStorage KitOf(GameObject dupe) => dupe != null ? dupe.GetComponent<MedkitStorage>() : null;

        public static MedkitLoadout LoadoutOf(GameObject dupe) => dupe != null ? dupe.GetComponent<MedkitLoadout>() : null;

        /// <summary>The Duplicant's regular hands-and-pockets storage (the first plain Storage).</summary>
        public static Storage MainStorageOf(GameObject dupe)
        {
            if (dupe == null)
                return null;
            foreach (var storage in dupe.GetComponents<Storage>())
                if (storage.GetType() == typeof(Storage))
                    return storage;
            return null;
        }

        public static bool IsPermitted(GameObject dupe, Tag tag)
        {
            var consumer = dupe.GetComponent<ConsumableConsumer>();
            return consumer == null || consumer.IsPermitted(tag.Name);
        }

        /// <summary>How many units the Duplicant wants to carry right now (0 if forbidden or unavailable).</summary>
        public static int TargetFor(GameObject dupe, Tag tag)
        {
            var loadout = LoadoutOf(dupe);
            if (loadout == null || !IsPermitted(dupe, tag) || !MedicineCatalog.IsActive(tag))
                return 0;
            return loadout.GetTarget(tag);
        }

        public static int CarriedCount(GameObject dupe, Tag tag)
        {
            var kit = KitOf(dupe);
            return kit != null ? kit.CountOf(tag) : 0;
        }

        /// <summary>A carried medicine the Duplicant needs and may take now, or Tag.Invalid.</summary>
        public static Tag FindUsable(GameObject dupe)
        {
            var kit = KitOf(dupe);
            if (kit == null || kit.Count == 0)
                return Tag.Invalid;
            foreach (var item in kit.items)
            {
                if (item == null)
                    continue;
                var workable = item.GetComponent<MedicinalPillWorkable>();
                if (workable == null)
                    continue;
                Tag tag = item.PrefabID();
                if (CanTakeNow(dupe, tag, workable))
                    return tag;
            }
            return Tag.Invalid;
        }

        /// <summary>True if the Duplicant carries this medicine and could take it now.</summary>
        public static bool CarriesUsable(GameObject dupe, Tag tag)
        {
            var kit = KitOf(dupe);
            if (kit == null || kit.Count == 0)
                return false;
            var item = kit.FindFirst(tag);
            return item != null && CanTakeNow(dupe, tag, item.GetComponent<MedicinalPillWorkable>());
        }

        private static bool CanTakeNow(GameObject dupe, Tag tag, MedicinalPillWorkable workable)
        {
            return workable != null && IsPermitted(dupe, tag) && workable.CanBeTakenBy(dupe)
                && Compat.AllowsTaking(dupe, tag);
        }

        /// <summary>The medicine with the largest shortfall that has a reachable source, if any.</summary>
        public static bool FindRestock(GameObject dupe, out Tag tag, out int deficit, out Pickupable source)
        {
            tag = Tag.Invalid;
            deficit = 0;
            source = null;
            if (KitOf(dupe) == null)
                return false;
            foreach (var candidate in MedicineCatalog.All)
            {
                int missing = TargetFor(dupe, candidate) - CarriedCount(dupe, candidate);
                if (missing <= deficit)
                    continue;
                var found = FindSource(dupe, candidate);
                if (found == null)
                    continue;
                tag = candidate;
                deficit = missing;
                source = found;
            }
            return source != null;
        }

        /// <summary>The closest reachable, unreserved stack of a medicine the Duplicant may pick up.</summary>
        public static Pickupable FindSource(GameObject dupe, Tag tag)
        {
            var world = dupe.GetMyWorld();
            var navigator = dupe.GetComponent<Navigator>();
            var main = MainStorageOf(dupe);
            if (world == null || world.worldInventory == null || navigator == null || main == null)
                return null;
            int dupeId = dupe.GetComponent<KPrefabID>().InstanceID;
            var required = new[] { tag };
            pickupableBuffer.Clear();
            var list = pickupableBuffer;
            world.worldInventory.GetPickupablesFromRelatedWorlds(tag, ref list);
            Pickupable best = null;
            int bestCost = int.MaxValue;
            foreach (var p in list)
            {
                if (p == null || p.KPrefabID == null || p.KPrefabID.HasTag(GameTags.StoredPrivate))
                    continue;
                if (p.storage != null && p.storage.gameObject == dupe)
                    continue;
                if (!FetchManager.IsFetchablePickup_Exclude(p.KPrefabID, p.storage, p.UnreservedFetchAmount, noExclusions, required, main))
                    continue;
                if (!p.CouldBePickedUpByMinion(dupeId))
                    continue;
                int cost = p.GetNavigationCost(navigator, p.cachedCell);
                if (cost >= 0 && cost < bestCost)
                {
                    best = p;
                    bestCost = cost;
                }
            }
            pickupableBuffer.Clear();
            return best;
        }

        /// <summary>Drops carried medicine above the current targets (lowered target, now forbidden...).</summary>
        public static void DropExcess(GameObject dupe)
        {
            var kit = KitOf(dupe);
            if (kit == null || kit.Count == 0)
                return;
            var tags = new HashSet<Tag>();
            foreach (var item in kit.items)
                if (item != null)
                    tags.Add(item.PrefabID());
            foreach (var tag in tags)
            {
                int excess = kit.CountOf(tag) - TargetFor(dupe, tag);
                if (excess > 0)
                    kit.DropSome(tag, excess, false, false, default, true, true);
            }
        }

        public static bool HasExcess(GameObject dupe)
        {
            var kit = KitOf(dupe);
            if (kit == null || kit.Count == 0)
                return false;
            foreach (var item in kit.items)
            {
                if (item == null)
                    continue;
                Tag tag = item.PrefabID();
                if (kit.CountOf(tag) > TargetFor(dupe, tag))
                    return true;
            }
            return false;
        }

        public static string DescribeContents(MedkitStorage kit)
        {
            var parts = new List<string>();
            var seen = new HashSet<Tag>();
            foreach (var item in kit.items)
            {
                if (item == null)
                    continue;
                Tag tag = item.PrefabID();
                if (seen.Add(tag))
                    parts.Add(kit.CountOf(tag) + " " + MedicineCatalog.NameOf(tag));
            }
            return string.Join(", ", parts);
        }
    }
}
