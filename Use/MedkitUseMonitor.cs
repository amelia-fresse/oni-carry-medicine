namespace PersonalMedkit
{
    /// <summary>Watches the medkit and the Duplicant's health; offers a take-medicine chore when a
    /// carried medicine is needed.</summary>
    public class MedkitUseMonitor : GameStateMachine<MedkitUseMonitor, MedkitUseMonitor.Instance, IStateMachineTarget, MedkitUseMonitor.Def>
    {
        public class Def : BaseDef { }

        public new class Instance : GameInstance
        {
            public Chore chore;

            public Instance(IStateMachineTarget master, Def def) : base(master, def) { }

            public bool NeedsCarriedMedicine() => Medkit.FindUsable(gameObject).IsValid;

            /// <summary>The dose leaves the medkit while being taken, so never cancel a started chore.</summary>
            public bool CanStandDown() => !NeedsCarriedMedicine() && (chore == null || !chore.InProgress());
        }

        public State satisfied;
        public State needsMedicine;
        public State dead;

        public override void InitializeStates(out BaseState default_state)
        {
            default_state = satisfied;
            root.TagTransition(GameTags.Dead, dead);
            satisfied.Transition(needsMedicine, smi => smi.NeedsCarriedMedicine(), UpdateRate.SIM_1000ms);
            needsMedicine
                .ToggleChore(smi => new TakeCarriedMedicineChore(smi.master), (smi, chore) => smi.chore = chore, satisfied)
                .Transition(satisfied, smi => smi.CanStandDown(), UpdateRate.SIM_1000ms);
            dead.DoNothing();
        }
    }
}
