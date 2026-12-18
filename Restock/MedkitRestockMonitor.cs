using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// During the restock window (Downtime by default) offers a restock chore when the medkit is
    /// below its targets and a reachable source exists, and drops medicine above the targets.
    /// </summary>
    public class MedkitRestockMonitor : GameStateMachine<MedkitRestockMonitor, MedkitRestockMonitor.Instance, IStateMachineTarget, MedkitRestockMonitor.Def>
    {
        public class Def : BaseDef { }

        public new class Instance : GameInstance
        {
            public Chore chore;
            public bool hasSource;

            public Instance(IStateMachineTarget master, Def def) : base(master, def) { }

            public void Refresh()
            {
                hasSource = InRestockWindow(gameObject) && Medkit.FindRestock(gameObject, out _, out _, out _);
            }

            public bool ShouldRestock()
            {
                Refresh();
                return hasSource;
            }

            public bool CanStandDown()
            {
                if (chore != null && chore.InProgress())
                    return false;
                Refresh();
                return !hasSource;
            }

            public void DropExcessIfAllowed()
            {
                if (InRestockWindow(gameObject) && Medkit.HasExcess(gameObject))
                    Medkit.DropExcess(gameObject);
            }
        }

        public State idle;
        public State restocking;
        public State dead;

        public static bool InRestockWindow(GameObject dupe)
        {
            if (dupe == null || dupe.HasTag(GameTags.Dead))
                return false;
            var loadout = dupe.GetComponent<MedkitLoadout>();
            if (loadout != null && !loadout.DowntimeOnly)
                return true;
            var schedulable = dupe.GetComponent<Schedulable>();
            return schedulable == null || schedulable.IsAllowed(Db.Get().ScheduleBlockTypes.Recreation);
        }

        public override void InitializeStates(out BaseState default_state)
        {
            default_state = idle;
            root.TagTransition(GameTags.Dead, dead);
            idle
                .Enter(smi => smi.hasSource = false)
                .Update("DropExcess", (smi, dt) => smi.DropExcessIfAllowed(), UpdateRate.SIM_4000ms)
                .Transition(restocking, smi => smi.ShouldRestock(), UpdateRate.SIM_4000ms);
            restocking
                .ToggleChore(smi => new RestockMedkitChore(smi.master), (smi, chore) => smi.chore = chore, idle)
                .Transition(idle, smi => smi.CanStandDown(), UpdateRate.SIM_4000ms);
            dead.Enter(smi => smi.hasSource = false).DoNothing();
        }
    }
}
