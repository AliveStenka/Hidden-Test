using HiddenRoom.Game.UI;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
namespace HiddenRoom.Game
{
    public class InputManager : MonoBehaviour
    {
        [Inject]
        private GameLogic gameLogic;

        public Action<ActiveItem> OnItemClicked;


        public void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                gameLogic.EscapeGameRequest();
            }
        }

        public InputManager()
        {
            OnItemClicked += ItemClickedHandle;
        }


        private void ItemClickedHandle(ActiveItem item)
        {
            gameLogic.ItemClickedLogic(item);
        }

    }
}
