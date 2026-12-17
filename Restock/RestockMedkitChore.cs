using System;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Walks to the closest stack of a medicine the Duplicant is short of, picks up the missing
    /// amount and puts it in the medkit. Modelled on the bionic ReloadElectrobankChore fetch.
    /// </summary>
    public class RestockMedkitChore : Chore<RestockMedkitChore.StatesInstance>
    {
        public class StatesInstance : GameStateMachine<States, StatesInstance, RestockMedkitChore, object>.GameInstance
        {
            public StatesInstance(RestockMedkitChore master) : base(master) { }

            /// <summary>Moves what was picked up from the Duplicant's hands into the medkit.</summary>
            public void Stow()
            {
                var picked = sm.chunk.Get(this);
                sm.chunk.Set(null, this);
                var dupe = sm.dupe.Get(this);
                if (picked == null || dupe == null)
                    return;
                var kit = Medkit.KitOf(dupe);
                var hands = Medkit.MainStorageOf(dupe);
                if (kit != null && hands != null && hands.items.Contains(picked))
                    hands.Transfer(picked, kit, false, true);
            }
        }

        public class States : GameStateMachine<States, StatesInstance, RestockMedkitChore>
        {
            public TargetParameter dupe;
            public TargetParameter source;
            public TargetParameter chunk;
            public FloatParameter requested;
            public FloatParameter actual;

            public State start;
            public FetchSubState fetch;
            public State stow;
            public State lost;

            public override void InitializeStates(out BaseState default_state)
            {
                default_state = start;
                Target(dupe);
                // Interrupted after the pickup: keep what was collected rather than dropping it later.
                root.Exit("StowLeftovers", smi => smi.Stow());
                start.Enter("CheckSource", smi => smi.GoTo(source.Get(smi) != null ? (BaseState)fetch : lost));
                fetch.InitializeStates(dupe, source, chunk, requested, actual, stow, lost).OnTargetLost(source, lost);
                stow.Enter("Stow", smi => smi.Stow()).ReturnSuccess();
                lost.ReturnFailure();
            }
        }

        public static readonly Precondition HasRestockSource = new Precondition
        {
            id = "PersonalMedkit.HasRestockSource",
            description = STRINGS.PRECONDITIONS.HAS_RESTOCK_SOURCE,
            fn = (ref Precondition.Context context, object data) =>
            {
                var monitor = context.consumerState.gameObject.GetSMI<MedkitRestockMonitor.Instance>();
                return monitor != null && monitor.hasSource;
            },
            canExecuteOnAnyThread = false,
        };

        public static readonly Precondition IsRestockTime = new Precondition
        {
            id = "PersonalMedkit.IsRestockTime",
            description = STRINGS.PRECONDITIONS.IS_RESTOCK_TIME,
            fn = (ref Precondition.Context context, object data) => MedkitRestockMonitor.InRestockWindow(context.consumerState.gameObject),
            canExecuteOnAnyThread = false,
        };

        public RestockMedkitChore(IStateMachineTarget dupe)
            : base(MedkitChoreTypes.Restock, dupe, dupe.GetComponent<ChoreProvider>(), false,
                  (Action<Chore>)null, (Action<Chore>)null, (Action<Chore>)null,
                  PriorityScreen.PriorityClass.personalNeeds, 5, false, true, 0, false,
                  ReportManager.ReportType.PersonalTime)
        {
            smi = new StatesInstance(this);
            AddPrecondition(ChorePreconditions.instance.IsNotRedAlert);
            AddPrecondition(IsRestockTime);
            AddPrecondition(HasRestockSource);
        }

        public override void Begin(Precondition.Context context)
        {
            var dupe = context.consumerState.gameObject;
            smi.sm.dupe.Set(dupe, smi);
            if (Medkit.FindRestock(dupe, out _, out int deficit, out Pickupable source))
            {
                float perUnit = source.PrimaryElement != null ? source.PrimaryElement.MassPerUnit : 1f;
                float amount = Mathf.Min(deficit * perUnit, source.UnreservedFetchAmount);
                smi.sm.source.Set(source.gameObject, smi);
                smi.sm.requested.Set(amount, smi);
            }
            else
            {
                smi.sm.source.Set(null, smi);
            }
            base.Begin(context);
        }
    }
}
