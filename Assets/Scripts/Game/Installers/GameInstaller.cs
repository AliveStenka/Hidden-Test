using HiddenRoom.Game.Data;
using HiddenRoom.Game.UI;
using UnityEngine;
using Zenject;
namespace HiddenRoom.Game
{
    public class GameInstaller : MonoInstaller
    {
        public ObjectsData objectsData;
        public ActiveItemsManager activeItemsManager;
        public UIManager uIManager;
        public InputManager inputManager;

        public override void InstallBindings()
        {
            Container.Bind<ObjectsData>().FromInstance(objectsData).AsSingle();
            Container.Bind<ActiveItemsManager>().FromInstance(activeItemsManager).AsSingle();
            Container.Bind<InputManager>().FromInstance(inputManager).AsSingle();
            Container.Bind<GameLogic>().FromNew().AsSingle();
            Container.Bind<UIManager>().FromInstance(uIManager).AsSingle();
        }
    }
}
