namespace PersonalMedkit
{
    /// <summary>
    /// Translatable strings. Keys are generated from the class path, e.g.
    /// "PersonalMedkit.STRINGS.CHORES.RESTOCK.NAME". Translations live in translations/&lt;code&gt;.po.
    /// </summary>
    public static class STRINGS
    {
        public static class CHORES
        {
            public static class RESTOCK
            {
                public static LocString NAME = "Restock Medkit";
                public static LocString STATUS = "Restocking medkit";
                public static LocString TOOLTIP = "This Duplicant is refilling their personal medkit";
            }
        }

        public static class PRECONDITIONS
        {
            public static LocString HAS_USABLE_CARRIED = "Has no usable medicine in medkit";
            public static LocString HAS_RESTOCK_SOURCE = "No reachable medicine to restock with";
            public static LocString IS_RESTOCK_TIME = "Not restocking time";
            public static LocString USES_CARRIED = "Uses the same medicine from their medkit";
        }

        public static class DUPLICANTS
        {
            public static class STATUSITEMS
            {
                public static class CARRYING
                {
                    public static LocString NAME = "Medkit: {Contents}";
                    public static LocString TOOLTIP = "This Duplicant carries {Contents} and takes it on the spot when needed";
                }
            }
        }

        public static class UI
        {
            public static class CONSUMABLES
            {
                public static LocString HEADER_LABEL = "Kit {0}";
                public static LocString MIXED = "~";
                public static LocString CLICK_HINT = "Left-click: carry one more\nRight-click: carry one fewer";
                public static LocString COUNT_HEADER_TOOLTIP = "How many {0} each Duplicant keeps in their personal medkit (up to {1}).\nClicking here changes every Duplicant at once.";
                public static LocString COUNT_DEFAULT_TOOLTIP = "Newly printed Duplicants will carry {0} {1}.";
                public static LocString COUNT_MINION_TOOLTIP = "{0} carries {1} of {2} {3}.";
                public static LocString FORBIDDEN_TOOLTIP = "This medicine is forbidden for this Duplicant, so it is neither carried nor taken.";
                public static LocString DOWNTIME_HEADER_TOOLTIP = "Restock medkit only during Downtime.\nWhen off, the Duplicant refills their medkit whenever it runs short, as a personal need.\nClicking here changes every Duplicant at once.";
                public static LocString DOWNTIME_COUNT = "{0} of {1} Duplicants restock only during Downtime.";
                public static LocString DOWNTIME_DEFAULT_ON = "Newly printed Duplicants will restock their medkit only during Downtime.";
                public static LocString DOWNTIME_DEFAULT_OFF = "Newly printed Duplicants will restock their medkit whenever it runs short.";
                public static LocString DOWNTIME_MINION_ON = "{0} restocks their medkit only during Downtime.";
                public static LocString DOWNTIME_MINION_OFF = "{0} restocks their medkit whenever it runs short.";
            }
        }
    }
}
