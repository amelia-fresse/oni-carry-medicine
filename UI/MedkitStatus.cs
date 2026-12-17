namespace PersonalMedkit
{
    /// <summary>Shows "Medkit: 1 Curative Tablet, 2 Rad Pills" on the Duplicant while it carries anything.</summary>
    public class MedkitStatus : KMonoBehaviour, ISim4000ms
    {
        private static StatusItem carryingItem;

        [MyCmpGet]
        private KSelectable selectable;

        [MyCmpGet]
        private MedkitStorage kit;

        private bool shown;

        private static StatusItem CarryingItem
        {
            get
            {
                if (carryingItem == null)
                {
                    carryingItem = new StatusItem("PersonalMedkitCarrying",
                        STRINGS.DUPLICANTS.STATUSITEMS.CARRYING.NAME, STRINGS.DUPLICANTS.STATUSITEMS.CARRYING.TOOLTIP,
                        "", StatusItem.IconType.Info, NotificationType.Neutral, false, OverlayModes.None.ID);
                    carryingItem.resolveStringCallback = (str, data) =>
                        str.Replace("{Contents}", data is MedkitStorage storage ? Medkit.DescribeContents(storage) : "");
                    carryingItem.resolveTooltipCallback = carryingItem.resolveStringCallback;
                }
                return carryingItem;
            }
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Subscribe((int)GameHashes.OnStorageChange, _ => Refresh());
            Refresh();
        }

        public void Sim4000ms(float dt) => Refresh();

        private void Refresh()
        {
            if (selectable == null || kit == null)
                return;
            bool show = PersonalMedkitMod.Settings.ShowStatusItem && kit.Count > 0 && !gameObject.HasTag(GameTags.Dead);
            if (show != shown)
            {
                selectable.ToggleStatusItem(CarryingItem, show, kit);
                shown = show;
            }
        }
    }
}
