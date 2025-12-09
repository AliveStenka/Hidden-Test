using Cysharp.Threading.Tasks;
using HiddenRoom.Game.Data;
using HiddenRoom.Game.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.Collections;
using UnityEngine;
using Zenject;

namespace HiddenRoom.Game
{
    public class GameLogic
    {
        [Inject]
        private ObjectsData objectsData;
        [Inject]
        private ActiveItemsManager activeItems;

        public const int OBJECTS_TO_FIND_COUNT = 3;

        public Action OnDataUpdated;
        public Action<float> OnGameTimerUpdated;
        public Action OnGameWin;
        public Action OnGameLose;
        public Action OnExitToMenu;

        public List<ObjectItem> ObjectsToPlay => objectsToPlay;
        private List<ObjectItem> objectsToPlay = new();

        private List<string> foundItems = new();

        public ObjectsShowType ObjectsShowType => objectsData.ShowType;

        private bool isGameRuning = false;

        private CancellationTokenSource gamePlayTimerToken;

        public void StartGame()
        {
            foundItems.Clear();
            objectsToPlay = GetObjectsToPlay();

            var objectsOnScene = activeItems.ActiveItems;

            foreach (var obj in objectsOnScene)
            {
                obj.Show();
            }

            isGameRuning = true;
            if (gamePlayTimerToken != null)
            {
                gamePlayTimerToken.Cancel();
            }
            gamePlayTimerToken = new CancellationTokenSource();

            if (!objectsData.DisableTimer)
                GamePlayTimer(gamePlayTimerToken.Token).Forget();
            
            OnDataUpdated?.Invoke();
        }

        public List<IngameItemData> GetCurrentIngameItems()
        {
            var toReturn = new List<IngameItemData>();

            foreach (var item in objectsToPlay)
            {
                var data = new IngameItemData();
                data.item = item;
                data.IsFound = foundItems.Contains(item.Id);
                toReturn.Add(data);
            }

            return toReturn;
        }

        private List<ObjectItem> GetObjectsToPlay()
        {
            var toReturn = new List<ObjectItem>();

            var availableObjects = objectsData.Objects.Where(x => x.IsAvailable).ToList();

            if (availableObjects.Count < OBJECTS_TO_FIND_COUNT)
            {
                Debug.LogError("недостаточно включенных объектов для игры!");
                return null;
            }

            int neededObjectsLeft = OBJECTS_TO_FIND_COUNT;

            while (neededObjectsLeft > 0)
            {
                var randomObject = availableObjects[UnityEngine.Random.Range(0, availableObjects.Count)];
                toReturn.Add(randomObject);
                availableObjects.Remove(randomObject);
                neededObjectsLeft--;
            }

            toReturn = toReturn.OrderBy(x => x.Order).ToList();

            return toReturn;
        }

        public void ItemClickedLogic(ActiveItem item)
        {
            if (!isGameRuning)
                return;

            //клик на объект который не нужно искать
            if (objectsToPlay.Find(x => x.Id == item.Id) == null)
                return;
            
            if (foundItems.Contains(item.Id))
                return;


            foundItems.Add(item.Id);

            item.PlayHideAnimation();
            OnDataUpdated?.Invoke();

            if (foundItems.Count == OBJECTS_TO_FIND_COUNT)
            {
                isGameRuning = false;
                gamePlayTimerToken.Cancel();
                OnGameWin?.Invoke();
            }
        }

        public void EscapeGameRequest()
        {
            if (!isGameRuning)
                return;

            isGameRuning = false;
            gamePlayTimerToken.Cancel();
            OnExitToMenu?.Invoke();
            objectsToPlay.Clear();
            OnDataUpdated?.Invoke();
        }


        private async UniTask GamePlayTimer(CancellationToken token)
        {
            float timer = objectsData.Timer;

            while (timer > 0 && !token.IsCancellationRequested)
            {
                timer -= Time.deltaTime;
                OnGameTimerUpdated?.Invoke(timer);
                await UniTask.WaitForEndOfFrame();
            }

            if (isGameRuning)
            {
                isGameRuning = false;
                OnGameLose?.Invoke();
            }
        }
    }
}
