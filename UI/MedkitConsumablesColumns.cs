using System;
using System.Collections.Generic;
using HarmonyLib;
using PeterHan.PLib.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PersonalMedkit
{
    /// <summary>
    /// Adds the medkit settings to the vanilla Consumables screen, after the vanilla columns:
    /// one "carry count" column per self-administered medicine, and a "Downtime only" checkbox
    /// column. Like the vanilla columns, the header cell changes every Duplicant, the Default row
    /// sets what newly printed Duplicants start with, and each row edits one Duplicant.
    /// Count cells: left-click +1, right-click −1.
    /// </summary>
    [HarmonyPatch(typeof(ConsumablesTableScreen), "OnActivate")]
    public static class ConsumablesTableScreen_OnActivate_Patch
    {
        private const string Scroller = "consumableScroller";

        public static void Postfix(ConsumablesTableScreen __instance)
        {
            try
            {
                var register = AccessTools.Method(typeof(TableScreen), "RegisterColumn");
                void Register(string id, TableColumn column) => register.Invoke(__instance, new object[] { id, column });

                var medicines = new List<IConsumableUIItem>();
                foreach (var tag in MedicineCatalog.All)
                {
                    if (!MedicineCatalog.IsActive(tag))
                        continue;
                    var item = Assets.TryGetPrefab(tag)?.GetComponent<MedicinalPillWorkable>();
                    if (item != null)
                        medicines.Add(item);
                }
                if (medicines.Count == 0)
                    return;

                Register("PersonalMedkit_Divider", new DividerColumn(() => true, Scroller));
                foreach (var item in medicines)
                    Register("PersonalMedkit_Count_" + item.ConsumableId, new MedkitCountColumn(item) { scrollerID = Scroller });
                Register("PersonalMedkit_DowntimeOnly", new MedkitDowntimeColumn { scrollerID = Scroller });
            }
            catch (Exception e)
            {
                Log.Warn("Could not add medkit columns to the Consumables screen: " + e);
            }
        }
    }

    /// <summary>Shared plumbing: row lookup, loadout lookup, an overlay label, right-click hook.</summary>
    public abstract class MedkitColumnBase : ConsumableInfoTableColumn
    {
        protected MedkitColumnBase(IConsumableUIItem item, Func<bool> revealTest)
            : base(item, null, null, null, null, null, null, null, _ => "", revealTest)
        {
            // A throw here would break the vanilla screen every frame, so contain it.
            on_load_action = (id, go) => Guard(() => Load(id, go));
            get_value_action = (_, __) => TableScreen.ResultValues.NotApplicable;
            on_press_action = go => Guard(() => Click(go, +1));
            on_set_action = (_, __) => { };
            sort_comparer = (_, __) => 0;
            on_tooltip = (id, go, tip) => Guard(() => Tooltip(id, go, tip));
            on_sort_tooltip = (_, __, tip) => tip.ClearMultiStringTooltip();
        }

        private static bool errorLogged;

        private static void Guard(System.Action action)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                if (!errorLogged)
                    Log.Warn("Consumables screen medkit column error: " + e);
                errorLogged = true;
            }
        }

        protected abstract void Load(IAssignableIdentity identity, GameObject widget);
        protected abstract void Click(GameObject widget, int delta);
        protected abstract void Tooltip(IAssignableIdentity identity, GameObject widget, ToolTip tooltip);

        public override GameObject GetMinionWidget(GameObject parent) => Decorate(base.GetMinionWidget(parent));

        public override GameObject GetDefaultWidget(GameObject parent) => Decorate(base.GetDefaultWidget(parent));

        /// <summary>Where the header count goes; the medkit badge takes the bottom-right corner.</summary>
        protected virtual TMPro.TextAlignmentOptions HeaderLabelAlignment => TMPro.TextAlignmentOptions.Bottom;

        public override GameObject GetHeaderWidget(GameObject parent)
        {
            var widget = base.GetHeaderWidget(parent);
            var refs = widget.GetComponent<HierarchyReferences>();
            var toggle = refs != null && refs.HasReference("Toggle") ? (refs.GetReference("Toggle") as MultiToggle)?.gameObject : null;
            AddRightClick(toggle != null ? toggle : widget, widget);
            DecorateHeader(widget);
            AddLabel(widget, HeaderLabelAlignment);
            return widget;
        }

        protected virtual void DecorateHeader(GameObject widget) { }

        private GameObject Decorate(GameObject widget)
        {
            AddRightClick(widget, widget);
            AddLabel(widget, TMPro.TextAlignmentOptions.Center);
            return widget;
        }

        private void AddRightClick(GameObject target, GameObject widget)
        {
            var handler = target.AddComponent<RightClickHandler>();
            handler.onRightClick = () => Guard(() =>
            {
                Click(widget, -1);
                // Left-click already sounds through MultiToggle; right-click does not.
                KMonoBehaviour.PlaySound(GlobalAssets.GetSound("HUD_Click_Deselect"));
            });
        }

        private const string LabelName = "MedkitValue";

        /// <summary>A plain stretched LocText child, ignored by layout and raycasts.</summary>
        private static void AddLabel(GameObject widget, TMPro.TextAlignmentOptions alignment)
        {
            var go = new GameObject(LabelName, typeof(RectTransform));
            go.layer = widget.layer;
            go.transform.SetParent(widget.transform, false);
            go.AddComponent<LayoutElement>().ignoreLayout = true;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            // LocText throws if added to an active object before its style is set.
            go.SetActive(false);
            var style = PUITuning.Fonts.TextDarkStyle;
            var text = go.AddComponent<LocText>();
            text.key = string.Empty;
            text.textStyleSetting = style;
            text.font = style.sdfFont;
            text.fontSize = style.fontSize;
            text.color = style.textColor;
            go.SetActive(true);
            text.alignment = alignment;
            text.raycastTarget = false;
            text.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            text.text = "";
        }

        protected static void SetText(GameObject widget, string text, Color? color = null)
        {
            var label = widget.transform.Find(LabelName)?.GetComponent<LocText>();
            if (label == null)
                return;
            label.text = text;
            if (color.HasValue)
                label.color = color.Value;
        }

        protected TableRow.RowType RowTypeOf(GameObject widget)
        {
            foreach (var pair in widgets_by_row)
                if (pair.Value == widget)
                    return pair.Key.rowType;
            return TableRow.RowType.WorldDivider;
        }

        protected IAssignableIdentity IdentityOf(GameObject widget)
        {
            foreach (var pair in widgets_by_row)
                if (pair.Value == widget)
                    return pair.Key.GetIdentity();
            return null;
        }

        protected static MedkitLoadout LoadoutOf(IAssignableIdentity identity) =>
            identity is KMonoBehaviour kmb && kmb != null ? kmb.GetComponent<MedkitLoadout>() : null;

        /// <summary>Loadouts of every Duplicant listed in the table, live or stored.</summary>
        protected IEnumerable<MedkitLoadout> AllLoadouts()
        {
            foreach (var row in widgets_by_row.Keys)
            {
                if (row.rowType != TableRow.RowType.Minion && row.rowType != TableRow.RowType.StoredMinon)
                    continue;
                var loadout = LoadoutOf(row.GetIdentity());
                if (loadout != null)
                    yield return loadout;
            }
        }

        protected bool PrepareWidget(GameObject widget)
        {
            if (!isRevealed)
            {
                widget.SetActive(false);
                return false;
            }
            if (!widget.activeSelf)
                widget.SetActive(true);
            var toggle = widget.GetComponent<MultiToggle>();
            if (toggle != null && RowTypeOf(widget) != TableRow.RowType.Header)
                toggle.ChangeState(0);
            return true;
        }

        protected static Image PortraitOf(GameObject widget) =>
            widget.GetComponent<HierarchyReferences>()?.GetReference("PortraitImage") as Image;

        protected static string Tr(LocString s) => s.ToString();
    }

    /// <summary>"How many units of this medicine to carry" column.</summary>
    public sealed class MedkitCountColumn : MedkitColumnBase
    {
        private static readonly Color Dimmed = new Color(0.55f, 0.55f, 0.55f);
        private readonly Tag medicine;

        public MedkitCountColumn(IConsumableUIItem item)
            : base(item, () => DebugHandler.InstantBuildMode || item.RevealTest())
        {
            medicine = item.ConsumableId.ToTag();
        }

        private string MedicineName => consumable_info.ConsumableName;

        protected override TMPro.TextAlignmentOptions HeaderLabelAlignment => TMPro.TextAlignmentOptions.BottomLeft;

        /// <summary>Medkit badge over the bottom-right of the medicine portrait.</summary>
        protected override void DecorateHeader(GameObject widget)
        {
            var portrait = PortraitOf(widget);
            var sprite = MedkitSprites.Badge;
            if (portrait == null || sprite == null)
                return;
            var go = new GameObject("MedkitBadge", typeof(RectTransform));
            go.layer = widget.layer;
            go.transform.SetParent(portrait.transform, false);
            go.AddComponent<LayoutElement>().ignoreLayout = true;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.offsetMin = new Vector2(2f, -2f);
            rect.offsetMax = new Vector2(2f, -2f);
            var image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        private static bool IsPermitted(IAssignableIdentity identity, Tag tag)
        {
            if (identity is MinionIdentity minion)
            {
                var consumer = minion.GetComponent<ConsumableConsumer>();
                return consumer == null || consumer.IsPermitted(tag.Name);
            }
            if (identity is StoredMinionIdentity stored)
                return stored.IsPermittedToConsume(tag.Name);
            return true;
        }

        private static int CarriedBy(IAssignableIdentity identity, Tag tag)
        {
            var kit = identity is KMonoBehaviour kmb && kmb != null ? kmb.GetComponent<MedkitStorage>() : null;
            return kit != null ? kit.CountOf(tag) : 0;
        }

        /// <summary>Common target of every listed Duplicant, or -1 if they differ (or none are listed).</summary>
        private int SharedTarget()
        {
            int shared = -1;
            foreach (var loadout in AllLoadouts())
            {
                int t = loadout.GetTarget(medicine);
                if (shared == -1)
                    shared = t;
                else if (shared != t)
                    return -1;
            }
            return shared;
        }

        protected override void Load(IAssignableIdentity identity, GameObject widget)
        {
            if (!PrepareWidget(widget))
                return;
            switch (RowTypeOf(widget))
            {
                case TableRow.RowType.Header:
                {
                    var image = PortraitOf(widget);
                    var prefab = Assets.TryGetPrefab(medicine);
                    var anim = prefab != null ? prefab.GetComponent<KBatchedAnimController>() : null;
                    if (image != null && anim != null && anim.AnimFiles.Length > 0)
                    {
                        image.sprite = Def.GetUISpriteFromMultiObjectAnim(anim.AnimFiles[0]);
                        image.color = Color.white;
                        bool inStock = ClusterManager.Instance.activeWorld.worldInventory.GetAmount(medicine, false) > 0f;
                        var widgets = Assets.UIPrefabs.TableScreenWidgets;
                        image.material = inStock ? widgets.DefaultUIMaterial : widgets.DesaturatedUIMaterial;
                    }
                    int shared = SharedTarget();
                    SetText(widget, shared >= 0 ? shared.ToString() : Tr(STRINGS.UI.CONSUMABLES.MIXED));
                    break;
                }
                case TableRow.RowType.Default:
                    SetText(widget, MedkitSettings.DefaultTarget(medicine).ToString(), PUITuning.Fonts.TextDarkStyle.textColor);
                    break;
                case TableRow.RowType.Minion:
                case TableRow.RowType.StoredMinon:
                {
                    var loadout = LoadoutOf(identity);
                    if (loadout == null)
                    {
                        SetText(widget, "");
                        break;
                    }
                    int target = loadout.GetTarget(medicine);
                    bool active = IsPermitted(identity, medicine) && target > 0;
                    SetText(widget, target.ToString(), active ? PUITuning.Fonts.TextDarkStyle.textColor : Dimmed);
                    break;
                }
            }
        }

        protected override void Click(GameObject widget, int delta)
        {
            switch (RowTypeOf(widget))
            {
                case TableRow.RowType.Header:
                    foreach (var loadout in AllLoadouts())
                        loadout.SetTarget(medicine, loadout.GetTarget(medicine) + delta);
                    break;
                case TableRow.RowType.Default:
                    MedkitSettings.SetDefaultTarget(medicine, MedkitSettings.DefaultTarget(medicine) + delta);
                    break;
                case TableRow.RowType.Minion:
                case TableRow.RowType.StoredMinon:
                {
                    var loadout = LoadoutOf(IdentityOf(widget));
                    if (loadout == null)
                        return;
                    loadout.SetTarget(medicine, loadout.GetTarget(medicine) + delta);
                    break;
                }
                default:
                    return;
            }
            MarkDirty();
        }

        protected override void Tooltip(IAssignableIdentity identity, GameObject widget, ToolTip tooltip)
        {
            tooltip.ClearMultiStringTooltip();
            string text;
            switch (RowTypeOf(widget))
            {
                case TableRow.RowType.Header:
                    text = string.Format(Tr(STRINGS.UI.CONSUMABLES.COUNT_HEADER_TOOLTIP), MedicineName, MedkitLoadout.MaxCarried);
                    break;
                case TableRow.RowType.Default:
                    text = string.Format(Tr(STRINGS.UI.CONSUMABLES.COUNT_DEFAULT_TOOLTIP), MedkitSettings.DefaultTarget(medicine), MedicineName);
                    break;
                case TableRow.RowType.Minion:
                case TableRow.RowType.StoredMinon:
                {
                    var loadout = LoadoutOf(identity);
                    if (loadout == null)
                        return;
                    text = string.Format(Tr(STRINGS.UI.CONSUMABLES.COUNT_MINION_TOOLTIP), identity.GetProperName(),
                        CarriedBy(identity, medicine), loadout.GetTarget(medicine), MedicineName);
                    if (!IsPermitted(identity, medicine))
                        text += "\n\n" + Tr(STRINGS.UI.CONSUMABLES.FORBIDDEN_TOOLTIP);
                    break;
                }
                default:
                    return;
            }
            tooltip.AddMultiStringTooltip(text + "\n\n" + Tr(STRINGS.UI.CONSUMABLES.CLICK_HINT), null);
        }
    }

    /// <summary>"Restock only during Downtime" checkbox column.</summary>
    public sealed class MedkitDowntimeColumn : MedkitColumnBase
    {
        private static readonly string[] SpriteNames = { "icon_category_morale", "ui_room_recreational", "icon_inventory_joyresponses" };

        public MedkitDowntimeColumn() : base(null, () => true) { }

        private int CountOn(out int total)
        {
            int on = 0;
            total = 0;
            foreach (var loadout in AllLoadouts())
            {
                total++;
                if (loadout.DowntimeOnly)
                    on++;
            }
            return on;
        }

        protected override void Load(IAssignableIdentity identity, GameObject widget)
        {
            if (!PrepareWidget(widget))
                return;
            var toggle = widget.GetComponent<MultiToggle>();
            switch (RowTypeOf(widget))
            {
                case TableRow.RowType.Header:
                {
                    var image = PortraitOf(widget);
                    if (image != null)
                    {
                        var custom = MedkitSprites.Restock;
                        if (custom != null)
                            image.sprite = custom;
                        else foreach (var name in SpriteNames)
                        {
                            var sprite = Assets.GetSprite(name);
                            if (sprite == null)
                                continue;
                            image.sprite = sprite;
                            break;
                        }
                        image.material = Assets.UIPrefabs.TableScreenWidgets.DefaultUIMaterial;
                        image.color = Color.white;
                    }
                    break;
                }
                case TableRow.RowType.Default:
                    toggle?.ChangeState(MedkitSettings.DefaultDowntimeOnly ? 1 : 0);
                    break;
                case TableRow.RowType.Minion:
                case TableRow.RowType.StoredMinon:
                {
                    var loadout = LoadoutOf(identity);
                    toggle?.ChangeState(loadout != null && loadout.DowntimeOnly ? 1 : 0);
                    break;
                }
            }
        }

        protected override void Click(GameObject widget, int delta)
        {
            switch (RowTypeOf(widget))
            {
                case TableRow.RowType.Header:
                {
                    // Like vanilla: if everyone has it on, turn it off for everyone; otherwise on.
                    int on = CountOn(out int total);
                    bool value = on < total;
                    foreach (var loadout in AllLoadouts())
                        loadout.DowntimeOnly = value;
                    break;
                }
                case TableRow.RowType.Default:
                    MedkitSettings.DefaultDowntimeOnly = !MedkitSettings.DefaultDowntimeOnly;
                    break;
                case TableRow.RowType.Minion:
                case TableRow.RowType.StoredMinon:
                {
                    var loadout = LoadoutOf(IdentityOf(widget));
                    if (loadout == null)
                        return;
                    loadout.DowntimeOnly = !loadout.DowntimeOnly;
                    break;
                }
                default:
                    return;
            }
            MarkDirty();
        }

        protected override void Tooltip(IAssignableIdentity identity, GameObject widget, ToolTip tooltip)
        {
            tooltip.ClearMultiStringTooltip();
            string text;
            switch (RowTypeOf(widget))
            {
                case TableRow.RowType.Header:
                {
                    int on = CountOn(out int total);
                    text = Tr(STRINGS.UI.CONSUMABLES.DOWNTIME_HEADER_TOOLTIP) + "\n\n" +
                           string.Format(Tr(STRINGS.UI.CONSUMABLES.DOWNTIME_COUNT), on, total);
                    break;
                }
                case TableRow.RowType.Default:
                    text = Tr(MedkitSettings.DefaultDowntimeOnly
                        ? STRINGS.UI.CONSUMABLES.DOWNTIME_DEFAULT_ON
                        : STRINGS.UI.CONSUMABLES.DOWNTIME_DEFAULT_OFF);
                    break;
                case TableRow.RowType.Minion:
                case TableRow.RowType.StoredMinon:
                {
                    var loadout = LoadoutOf(identity);
                    if (loadout == null)
                        return;
                    text = string.Format(Tr(loadout.DowntimeOnly
                        ? STRINGS.UI.CONSUMABLES.DOWNTIME_MINION_ON
                        : STRINGS.UI.CONSUMABLES.DOWNTIME_MINION_OFF), identity.GetProperName());
                    break;
                }
                default:
                    return;
            }
            tooltip.AddMultiStringTooltip(text, null);
        }
    }

    /// <summary>Forwards right-clicks; MultiToggle ignores them unless allowRightClick is set.</summary>
    public sealed class RightClickHandler : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        /// <summary>The handler under the mouse, if any; used to stop right-click closing the screen.</summary>
        public static RightClickHandler Hovered { get; private set; }

        public System.Action onRightClick;

        public void OnPointerEnter(PointerEventData eventData) => Hovered = this;

        public void OnPointerExit(PointerEventData eventData)
        {
            if (Hovered == this)
                Hovered = null;
        }

        private void OnDisable()
        {
            if (Hovered == this)
                Hovered = null;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
                onRightClick?.Invoke();
        }
    }

    /// <summary>
    /// Right-click closes management screens in ManagementMenu.OnKeyUp. ManagementMenu (sort key
    /// 21) sees input before the Consumables screen (sort key 0), so swallow the right-click there
    /// while the mouse is over a medkit cell. The cell itself still gets the Unity pointer click.
    /// </summary>
    [HarmonyPatch(typeof(ManagementMenu), nameof(ManagementMenu.OnKeyUp))]
    public static class ManagementMenu_OnKeyUp_Patch
    {
        public static void Prefix(KButtonEvent e)
        {
            var hovered = RightClickHandler.Hovered;
            if (hovered != null && hovered.isActiveAndEnabled && !e.Consumed && e.IsAction(Action.MouseRight))
                e.TryConsume(Action.MouseRight);
        }
    }

    /// <summary>
    /// Vanilla only enables horizontal scrolling once 12 foods are discovered; the medkit columns
    /// make the row wider, so enable it whenever the content overflows. Checked every frame after
    /// layout, since vanilla's refresh_scrollers runs before widths are known.
    /// </summary>
    [HarmonyPatch(typeof(ConsumablesTableScreen), nameof(ConsumablesTableScreen.ScreenUpdate))]
    public static class ConsumablesTableScreen_RefreshScrollers_Patch
    {
        private const string Scroller = "consumableScroller";

        // TableRow.GetScroller/GetScrollerBorder index a dictionary directly and throw for rows
        // without that scroller or border (e.g. the header), so read the dictionaries safely.
        private static readonly AccessTools.FieldRef<TableRow, Dictionary<string, GameObject>> Scrollers =
            AccessTools.FieldRefAccess<TableRow, Dictionary<string, GameObject>>("scrollers");
        private static readonly AccessTools.FieldRef<TableRow, Dictionary<string, GameObject>> Borders =
            AccessTools.FieldRefAccess<TableRow, Dictionary<string, GameObject>>("scrollerBorders");

        private static bool failed;

        public static void Postfix(ConsumablesTableScreen __instance)
        {
            if (failed)
                return;
            try
            {
                foreach (var row in __instance.rows)
                    EnableIfOverflowing(row);
            }
            catch (Exception e)
            {
                // Never break the vanilla screen; at worst the medkit columns need the vanilla scrollbar.
                failed = true;
                Log.Warn("Disabled Consumables scroll fix after an error: " + e);
            }
        }

        private static void EnableIfOverflowing(TableRow row)
        {
            if (row == null)
                return;
            var scrollers = Scrollers(row);
            if (scrollers == null || !scrollers.TryGetValue(Scroller, out var content) || content == null)
                return;
            var scrollRect = content.transform.parent != null ? content.transform.parent.GetComponent<ScrollRect>() : null;
            if (scrollRect == null || scrollRect.horizontal)
                return;
            var viewport = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
            var contentRect = content.GetComponent<RectTransform>();
            float needed = Mathf.Max(contentRect.rect.width, LayoutUtility.GetPreferredWidth(contentRect));
            if (viewport.rect.width <= 0f || needed <= viewport.rect.width + 1f)
                return;
            scrollRect.enabled = true;
            scrollRect.horizontal = true;
            // Same as vanilla refresh_scrollers: the scrollbar and border go together.
            if (scrollRect.horizontalScrollbar != null)
            {
                scrollRect.horizontalScrollbar.gameObject.SetActive(true);
                var borders = Borders(row);
                if (borders != null && borders.TryGetValue(Scroller, out var border) && border != null)
                    border.SetActive(true);
            }
        }
    }
}
