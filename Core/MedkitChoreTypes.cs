using HarmonyLib;

namespace PersonalMedkit
{
    public static class MedkitChoreTypes
    {
        public static ChoreType Restock { get; internal set; }
    }

    /// <summary>
    /// Registers the "Restock medkit" errand type. ChoreTypes.Add is private; it is called the
    /// same way the constructor does. The type is added last, so it has the lowest implicit
    /// priority: among personal needs, eating, medicine, etc. all come first. Its interrupt
    /// priority sits just below relaxing: it interrupts idling and work, never a relax session
    /// or anything more important.
    /// </summary>
    [HarmonyPatch(typeof(Database.ChoreTypes), MethodType.Constructor, typeof(ResourceSet))]
    public static class ChoreTypes_Constructor_Patch
    {
        public static void Postfix(Database.ChoreTypes __instance)
        {
            var add = AccessTools.Method(typeof(Database.ChoreTypes), "Add", new[]
            {
                typeof(string), typeof(string[]), typeof(string), typeof(string[]), typeof(string),
                typeof(string), typeof(string), typeof(bool), typeof(int), typeof(string),
            });
            var type = (ChoreType)add.Invoke(__instance, new object[]
            {
                "PersonalMedkitRestock",
                new string[0],
                "",
                new string[0],
                (string)STRINGS.CHORES.RESTOCK.NAME,
                (string)STRINGS.CHORES.RESTOCK.STATUS,
                (string)STRINGS.CHORES.RESTOCK.TOOLTIP,
                false,
                -1,
                null,
            });
            type.interruptPriority = __instance.Relax.interruptPriority - 50;
            MedkitChoreTypes.Restock = type;
        }
    }
}
