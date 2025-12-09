using HiddenRoom.Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
namespace HiddenRoom.Game.UI
{
    public class PanelItemUI : MonoBehaviour
    {
        [Inject]
        private GameLogic gameLogic;

        public Image ItemImage;
        public TextMeshProUGUI ItemText;
        public GameObject FoundState;

        private ObjectItem item;
        private bool isFound = false;
        public void InitItem(IngameItemData ingameItem)
        {
            item = ingameItem.item;
            isFound = ingameItem.IsFound;
            UpdateUI();
        }

        private void UpdateUI()
        {
            FoundState.SetActive(isFound);
            switch (gameLogic.ObjectsShowType)
            {
                case ObjectsShowType.text:
                    ItemImage.enabled = false;
                    ItemText.enabled = true;
                    ItemText.text = item.ObjectName;

                break;

                case ObjectsShowType.image:
                    ItemImage.enabled = true;
                    ItemText.enabled = false;
                    ItemImage.sprite = item.ObjectImage;
                    break;
            }
        }
    }
}
