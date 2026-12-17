using System.Collections.Generic;
using HarmonyLib;
using PeterHan.PLib.UI;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>
    /// Side screen on a selected Duplicant: how many units of each medicine to carry (with +/-),
    /// what is carried right now, and buttons to reset to the defaults or drop the medkit.
    /// </summary>
    public class MedkitSideScreen : SideScreenContent
    {
        private sealed class Row
        {
            public GameObject root;
            public GameObject name;
            public GameObject count;
        }

        private readonly Dictionary<Tag, Row> rows = new Dictionary<Tag, Row>();
        private GameObject summary;
        private GameObject target;
        private MedkitLoadout loadout;
        private int storageHandle = -1;

        public override bool IsValidForTarget(GameObject candidate)
        {
            return candidate != null && candidate.GetComponent<MinionIdentity>() != null &&
                candidate.GetComponent<MedkitLoadout>() != null && !candidate.HasTag(GameTags.Dead);
        }

        public override string GetTitle() => STRINGS.UI.SIDESCREEN.TITLE;

        /// <summary>Shown above the errand list (higher sorts first).</summary>
        public override int GetSideScreenSortOrder() => 100;

        protected override void OnPrefabInit()
        {
            var text = PUITuning.Fonts.TextDarkStyle;
            var panel = new PPanel("MedkitPanel")
            {
                Direction = PanelDirection.Vertical,
                Alignment = TextAnchor.UpperLeft,
                Spacing = 4,
                Margin = new RectOffset(8, 8, 6, 6),
                FlexSize = Vector2.right,
            };
            panel.AddChild(new PLabel("Summary")
            {
                Text = "",
                TextStyle = text,
                TextAlignment = TextAnchor.UpperLeft,
                FlexSize = Vector2.right,
            }.AddOnRealize(go => summary = go));

            foreach (var tag in MedicineCatalog.All)
            {
                var row = new Row();
                var medicine = tag;
                var rowPanel = new PPanel("Row_" + tag.Name)
                {
                    Direction = PanelDirection.Horizontal,
                    Alignment = TextAnchor.MiddleLeft,
                    Spacing = 6,
                    FlexSize = Vector2.right,
                };
                rowPanel.AddChild(new PLabel("Name")
                {
                    Text = MedicineCatalog.NameOf(tag),
                    TextStyle = text,
                    TextAlignment = TextAnchor.MiddleLeft,
                    Sprite = Def.GetUISprite(tag).first,
                    SpriteSize = new Vector2(20f, 20f),
                    FlexSize = Vector2.right,
                }.AddOnRealize(go => row.name = go));
                rowPanel.AddChild(new PButton("Less")
                {
                    Text = "-",
                    ToolTip = STRINGS.UI.SIDESCREEN.LESS_TOOLTIP,
                    OnClick = _ => Change(medicine, -1),
                });
                rowPanel.AddChild(new PLabel("Count")
                {
                    Text = "0 / 0",
                    TextStyle = text,
                    TextAlignment = TextAnchor.MiddleCenter,
                    ToolTip = STRINGS.UI.SIDESCREEN.COUNT_TOOLTIP,
                }.AddOnRealize(go => row.count = go));
                rowPanel.AddChild(new PButton("More")
                {
                    Text = "+",
                    ToolTip = STRINGS.UI.SIDESCREEN.MORE_TOOLTIP,
                    OnClick = _ => Change(medicine, 1),
                });
                rowPanel.AddOnRealize(go => row.root = go);
                panel.AddChild(rowPanel);
                rows[tag] = row;
            }

            var buttons = new PPanel("Buttons")
            {
                Direction = PanelDirection.Horizontal,
                Alignment = TextAnchor.MiddleCenter,
                Spacing = 8,
                FlexSize = Vector2.right,
            };
            buttons.AddChild(new PButton("Defaults")
            {
                Text = STRINGS.UI.SIDESCREEN.DEFAULTS,
                ToolTip = STRINGS.UI.SIDESCREEN.DEFAULTS_TOOLTIP,
                OnClick = _ => loadout?.ResetToDefaults(),
            });
            buttons.AddChild(new PButton("Drop")
            {
                Text = STRINGS.UI.SIDESCREEN.DROP,
                ToolTip = STRINGS.UI.SIDESCREEN.DROP_TOOLTIP,
                OnClick = _ => Medkit.KitOf(target)?.DropAll(),
            }.SetKleiPinkStyle());
            panel.AddChild(buttons);

            panel.AddTo(gameObject);
            ContentContainer = gameObject;
            base.OnPrefabInit();
        }

        private void Change(Tag medicine, int delta)
        {
            if (loadout == null)
                return;
            loadout.SetTarget(medicine, loadout.GetTarget(medicine) + delta);
        }

        public override void SetTarget(GameObject newTarget)
        {
            Detach();
            target = newTarget;
            loadout = target != null ? target.GetComponent<MedkitLoadout>() : null;
            if (loadout != null)
                loadout.OnChanged += Refresh;
            if (target != null)
                storageHandle = target.Subscribe((int)GameHashes.OnStorageChange, OnStorageChanged);
            Refresh();
        }

        public override void ClearTarget()
        {
            Detach();
            base.ClearTarget();
        }

        protected override void OnCleanUp()
        {
            Detach();
            base.OnCleanUp();
        }

        private void Detach()
        {
            if (loadout != null)
                loadout.OnChanged -= Refresh;
            if (target != null && storageHandle != -1)
                target.Unsubscribe(storageHandle);
            storageHandle = -1;
            loadout = null;
            target = null;
        }

        private void OnStorageChanged(object _) => Refresh();

        private void Refresh()
        {
            if (target == null || loadout == null)
                return;
            foreach (var pair in rows)
            {
                Tag tag = pair.Key;
                var row = pair.Value;
                bool active = MedicineCatalog.IsActive(tag);
                if (row.root != null)
                    row.root.SetActive(active);
                if (!active)
                    continue;
                int carried = Medkit.CarriedCount(target, tag);
                int wanted = loadout.GetTarget(tag);
                bool permitted = Medkit.IsPermitted(target, tag);
                if (row.count != null)
                    PUIElements.SetText(row.count, carried + " / " + wanted);
                if (row.name != null)
                {
                    string name = MedicineCatalog.NameOf(tag);
                    if (!permitted)
                        name += " " + STRINGS.UI.SIDESCREEN.FORBIDDEN;
                    else if (loadout.IsOverridden(tag))
                        name += " *";
                    PUIElements.SetText(row.name, name);
                    PUIElements.SetToolTip(row.name, permitted
                        ? (string)STRINGS.UI.SIDESCREEN.NAME_TOOLTIP
                        : (string)STRINGS.UI.SIDESCREEN.FORBIDDEN_TOOLTIP);
                }
            }
            if (summary != null)
            {
                var kit = Medkit.KitOf(target);
                string contents = kit != null && kit.Count > 0 ? Medkit.DescribeContents(kit) : (string)STRINGS.UI.SIDESCREEN.EMPTY;
                PUIElements.SetText(summary, string.Format(STRINGS.UI.SIDESCREEN.SUMMARY, target.GetProperName(), contents));
            }
        }
    }

    [HarmonyPatch(typeof(DetailsScreen), "OnPrefabInit")]
    public static class DetailsScreen_OnPrefabInit_Patch
    {
        public static void Postfix(DetailsScreen __instance)
        {
            PUIUtils.AddSideScreenContent<MedkitSideScreen>();
            // Duplicants open on the Errands tab; PLib registers screens on the Config tab.
            var screens = Traverse.Create(__instance).Field<List<DetailsScreen.SideScreenRef>>("sideScreens").Value;
            if (screens == null)
                return;
            var errands = __instance.GetTabOfType(DetailsScreen.SidescreenTabTypes.Errands);
            if (errands == null || errands.bodyInstance == null)
                return;
            foreach (var screen in screens)
            {
                if (screen.name != nameof(MedkitSideScreen))
                    continue;
                screen.tab = DetailsScreen.SidescreenTabTypes.Errands;
                if (screen.screenInstance != null)
                    screen.screenInstance.transform.SetParent(errands.bodyInstance.transform, false);
            }
        }
    }
}
