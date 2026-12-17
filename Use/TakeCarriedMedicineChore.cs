using System;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Takes one dose from the Duplicant's own medkit. Same work and animation as the vanilla
    /// TakeMedicineChore, without the fetch: one unit is split off the medkit stack into the
    /// Duplicant's hands (where the vanilla fetch would leave it) and worked on there.
    /// </summary>
    public class TakeCarriedMedicineChore : Chore<TakeCarriedMedicineChore.StatesInstance>
    {
        public class StatesInstance : GameStateMachine<States, StatesInstance, TakeCarriedMedicineChore, object>.GameInstance
        {
            public StatesInstance(TakeCarriedMedicineChore master) : base(master) { }

            /// <summary>Moves one unit of a usable carried medicine into the Duplicant's hands.</summary>
            public bool PrepareDose()
            {
                var dupe = sm.eater.Get(this);
                if (dupe == null)
                    return false;
                Tag tag = Medkit.FindUsable(dupe);
                var kit = Medkit.KitOf(dupe);
                var hands = Medkit.MainStorageOf(dupe);
                if (!tag.IsValid || kit == null || hands == null)
                    return false;
                // Anything of this kind already in hands would be merged into the dose (and eaten
                // with it), so put it back in the medkit first.
                while (hands.FindFirst(tag) is GameObject loose && loose != null)
                    if (!hands.Transfer(loose, kit, false, true))
                        break;
                float moved = kit.Transfer(hands, tag, 1f, false, true);
                var dose = hands.FindFirst(tag);
                if (moved <= 0f || dose == null)
                    return false;
                sm.chunk.Set(dose, this);
                return true;
            }

            /// <summary>Puts an unfinished dose back in the medkit (chore interrupted or failed).</summary>
            public void ReturnDose()
            {
                var dose = sm.chunk.Get(this);
                sm.chunk.Set(null, this);
                var dupe = sm.eater.Get(this);
                if (dose == null || dupe == null)
                    return;
                var kit = Medkit.KitOf(dupe);
                var hands = Medkit.MainStorageOf(dupe);
                if (kit != null && hands != null && hands.items.Contains(dose))
                    hands.Transfer(dose, kit, false, true);
            }
        }

        public class States : GameStateMachine<States, StatesInstance, TakeCarriedMedicineChore>
        {
            public TargetParameter eater;
            public TargetParameter chunk;

            public State prepare;
            public State takemedicine;
            public State success;
            public State failure;

            public override void InitializeStates(out BaseState default_state)
            {
                default_state = prepare;
                Target(eater);
                root.Exit("ReturnDose", smi => smi.ReturnDose());
                prepare.Enter("PrepareDose", smi => smi.GoTo(smi.PrepareDose() ? (BaseState)takemedicine : failure));
                takemedicine
                    .ToggleAnims("anim_eat_floor_kanim")
                    .ToggleTag(GameTags.TakingMedicine)
                    .ToggleWork("TakeMedicine", smi =>
                    {
                        var workable = chunk.Get<MedicinalPillWorkable>(smi);
                        eater.Get<WorkerBase>(smi).StartWork(new WorkerBase.StartWorkInfo(workable));
                    }, smi => chunk.Get<MedicinalPill>(smi) != null, success, failure);
                // The finished dose is deleted at the end of the frame and still looks alive here:
                // forget it so the exit handler does not put an eaten pill back in the medkit.
                success.Enter("DoseTaken", smi => chunk.Set(null, smi)).ReturnSuccess();
                failure.ReturnFailure();
            }
        }

        public static readonly Precondition HasUsableCarriedMedicine = new Precondition
        {
            id = "PersonalMedkit.HasUsableCarriedMedicine",
            description = STRINGS.PRECONDITIONS.HAS_USABLE_CARRIED,
            fn = (ref Precondition.Context context, object data) => Medkit.FindUsable(context.consumerState.gameObject).IsValid,
            canExecuteOnAnyThread = false,
        };

        public TakeCarriedMedicineChore(IStateMachineTarget dupe)
            : base(Db.Get().ChoreTypes.TakeMedicine, dupe, dupe.GetComponent<ChoreProvider>(), false,
                  (Action<Chore>)null, (Action<Chore>)null, (Action<Chore>)null,
                  PriorityScreen.PriorityClass.personalNeeds, 5, false, true, 0, false,
                  ReportManager.ReportType.WorkTime)
        {
            smi = new StatesInstance(this);
            AddPrecondition(ChorePreconditions.instance.IsNotARobot);
            AddPrecondition(HasUsableCarriedMedicine);
        }

        public override void Begin(Precondition.Context context)
        {
            smi.sm.eater.Set(context.consumerState.gameObject, smi);
            base.Begin(context);
        }
    }
}
