using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace HiddenRoom.Game.UI
{  
    public class ItemsToSearchPanelUI : MonoBehaviour
    {
        [Inject]
        private readonly GameLogic gameLogic;
        [Inject]
        private DiContainer diContainer;

        public Transform spawnPlace;
        public PanelItemUI itemPrefab;

        private List<PanelItemUI> spawnedItems = new();

        private void Start()
        {
            UpdateUI();
            gameLogic.OnDataUpdated += UpdateUI;
        }

        private void OnDestroy()
        {
            gameLogic.OnDataUpdated -= UpdateUI;
        }

        private void DeleteOld()
        {
            foreach (var item in spawnedItems)
            {
                Destroy(item.gameObject);
            }

            spawnedItems.Clear();
        }

        public void UpdateUI()
        {
            DeleteOld();

            var currentItems = gameLogic.GetCurrentIngameItems();

            foreach (var item in currentItems)
            {
                var spawnedPrefab = diContainer.InstantiatePrefab(itemPrefab).GetComponent<PanelItemUI>();
                spawnedPrefab.transform.SetParent(spawnPlace, false);
                spawnedPrefab.InitItem(item);
                spawnedItems.Add(spawnedPrefab);
            }
        }
    }
}
