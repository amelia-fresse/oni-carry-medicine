namespace PersonalMedkit
{
    /// <summary>
    /// Translatable strings. Keys are generated from the class path, e.g.
    /// "PersonalMedkit.STRINGS.OPTIONS.BASICCURE.NAME". Translations live in translations/&lt;code&gt;.po.
    /// </summary>
    public static class STRINGS
    {
        public static class OPTIONS
        {
            public static LocString CATEGORY_DEFAULTS = "Default medkit contents";
            public static LocString CATEGORY_BEHAVIOR = "Behavior";

            public static LocString DEFAULT_TOOLTIP = "How many units every Duplicant carries unless changed on their medkit side screen.\nA Duplicant only takes this medicine when they have the illness it cures.";
            public static LocString BOOSTER_TOOLTIP = "How many units every Duplicant carries unless changed on their medkit side screen.\nBoosters are taken again as soon as their effect wears off, so a carried booster keeps its effect up all the time and uses stock faster.";

            public static class BASICCURE
            {
                public static LocString NAME = "Curative Tablets";
            }

            public static class ANTIHISTAMINE
            {
                public static LocString NAME = "Allergy Medication";
            }

            public static class BASICBOOSTER
            {
                public static LocString NAME = "Vitamin Chews";
            }

            public static class INTERMEDIATEBOOSTER
            {
                public static LocString NAME = "Immuno Boosters";
            }

            public static class BASICRADPILL
            {
                public static LocString NAME = "Rad Pills";
            }

            public static class OTHER
            {
                public static LocString NAME = "Medicine from other mods";
                public static LocString TOOLTIP = "Default for any other self-administered medicine, such as medicine added by other mods.";
            }

            public static class DOWNTIMEONLY
            {
                public static LocString NAME = "Restock only during Downtime";
                public static LocString TOOLTIP = "When on, Duplicants refill their medkit only in Downtime schedule blocks.\nWhen off, they refill it whenever they are short, as a personal need.";
            }

            public static class SHOWSTATUS
            {
                public static LocString NAME = "Show medkit status";
                public static LocString TOOLTIP = "Show what each Duplicant carries in their status list.";
            }
        }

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
            public static class SIDESCREEN
            {
                public static LocString TITLE = "Personal Medkit";
                public static LocString SUMMARY = "{0} carries: {1}";
                public static LocString EMPTY = "nothing";
                public static LocString COUNT_TOOLTIP = "Carried / wanted";
                public static LocString LESS_TOOLTIP = "Carry one fewer";
                public static LocString MORE_TOOLTIP = "Carry one more";
                public static LocString NAME_TOOLTIP = "* marks a quantity changed from the default set in the mod options";
                public static LocString FORBIDDEN = "(forbidden)";
                public static LocString FORBIDDEN_TOOLTIP = "This medicine is forbidden for this Duplicant on the Consumables screen, so it is neither carried nor taken";
                public static LocString DEFAULTS = "Use defaults";
                public static LocString DEFAULTS_TOOLTIP = "Reset every quantity to the defaults from the mod options";
                public static LocString DROP = "Drop medkit";
                public static LocString DROP_TOOLTIP = "Drop everything in the medkit on the floor.\nAnything still wanted is picked up again at the next restock.";
            }
        }
    }
}
