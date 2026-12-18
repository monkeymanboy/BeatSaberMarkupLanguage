using System.Collections.Generic;
using System.Linq;
using BeatSaberMarkupLanguage.Components;
using BeatSaberMarkupLanguage.Components.Settings;
using BGLib.Polyglot;
using HMUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BeatSaberMarkupLanguage.Tags.Settings
{
    public class DropdownListSettingTag : BSMLTag
    {
        private GameObject safePrefab;

        public override string[] Aliases => new[] { "dropdown-list-setting" };

        public override void Initialize()
        {
            GameObject dropdownTemplate = DiContainer.Resolve<GameplaySetupViewController>()._environmentOverrideSettingsPanelController._elementsGO.transform.Find("NormalLevels").gameObject;
            safePrefab = Object.Instantiate(dropdownTemplate);
            safePrefab.SetActive(false);
            safePrefab.name = "BSMLDropdownListPrefab";
        }

        public override GameObject CreateObject(Transform parent)
        {
            GameObject gameObject = DiContainer.InstantiatePrefab(safePrefab, parent);
            gameObject.name = "BSMLDropdownList";
            SimpleTextDropdown dropdown = gameObject.GetComponentInChildren<SimpleTextDropdown>();
            dropdown.gameObject.SetActive(false);
            dropdown.name = "Dropdown";

            TextMeshProUGUI dropdownText = dropdown._text;
            dropdownText.overflowMode = TextOverflowModes.Ellipsis;
            dropdownText.textWrappingMode = TextWrappingModes.NoWrap;
            dropdownText.fontSizeMin = 2f;
            dropdownText.fontSizeMax = dropdownText.fontSize;
            dropdownText.enableAutoSizing = true;

            RectTransform dropdownTextTransform = dropdownText.rectTransform;
            dropdownTextTransform.anchorMin = Vector2.zero;
            dropdownTextTransform.anchorMax = Vector2.one;
            dropdownTextTransform.offsetMin = new Vector2(2, 0);
            dropdownTextTransform.offsetMax = new Vector2(-5, 0);

            foreach (TableView.CellsGroup group in dropdown._tableView._preallocatedCells)
            {
                foreach (SimpleTextTableCell cell in group.cells.Cast<SimpleTextTableCell>())
                {
                    TextMeshProUGUI cellText = cell._text;
                    cellText.overflowMode = TextOverflowModes.Ellipsis;
                    cellText.textWrappingMode = TextWrappingModes.NoWrap;
                    cellText.fontSizeMin = 2f;
                    cellText.fontSizeMax = dropdownText.fontSize;
                    cellText.enableAutoSizing = true;
                }
            }

            GameObject labelObject = gameObject.transform.Find("Label").gameObject;
            LocalizedTextMeshProUGUI localizedText = ConfigureLocalizedText(labelObject);

            CurvedTextMeshPro textMesh = labelObject.GetComponent<CurvedTextMeshPro>();
            textMesh.text = "Default Text";

            LayoutElement layoutElement = gameObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 8;
            layoutElement.preferredWidth = 90;

            List<Component> externalComponents = dropdown.gameObject.AddComponent<ExternalComponents>().Components;
            externalComponents.Add(textMesh);
            externalComponents.Add(localizedText);
            externalComponents.Add(layoutElement);

            DropDownListSetting dropDownListSetting = dropdown.gameObject.AddComponent<DropDownListSetting>();

            dropDownListSetting.Dropdown = dropdown;
            dropdown.gameObject.SetActive(true);
            gameObject.SetActive(true);
            return dropdown.gameObject;
        }
    }
}
