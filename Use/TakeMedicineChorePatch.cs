using HarmonyLib;

namespace PersonalMedkit
{
    /// <summary>
    /// Stops Duplicants from walking to a medicine lying around the base when the same medicine is
    /// in their medkit and usable: the carried dose is taken instead.
    /// </summary>
    [HarmonyPatch(typeof(TakeMedicineChore), MethodType.Constructor, typeof(MedicinalPillWorkable))]
    public static class TakeMedicineChore_Constructor_Patch
    {
        private static readonly Chore.Precondition NotCoveredByMedkit = new Chore.Precondition
        {
            id = "PersonalMedkit.NotCoveredByMedkit",
            description = STRINGS.PRECONDITIONS.USES_CARRIED,
            fn = (ref Chore.Precondition.Context context, object data) =>
            {
                var medicine = data as MedicinalPillWorkable;
                return medicine == null || !Medkit.CarriesUsable(context.consumerState.gameObject, medicine.PrefabID());
            },
            canExecuteOnAnyThread = false,
        };

        public static void Postfix(TakeMedicineChore __instance, MedicinalPillWorkable master)
        {
            __instance.AddPrecondition(NotCoveredByMedkit, master);
        }
    }
}
