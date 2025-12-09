using System;
using TMPro;
using UnityEngine;
using Zenject;
namespace HiddenRoom.Game.UI
{
    public class UIManager : MonoBehaviour
    {
        [Inject]
        private GameLogic gameLogic;

        public GameObject MenuScreen;
        public GameObject YouWinScreen;
        public GameObject YouLoseScreen;
        public GameObject TimerPanel;

        public TextMeshProUGUI timerText;

        private void Start()
        {
            TimerPanel.SetActive(false);
            ShowMenu(true);
            gameLogic.OnGameTimerUpdated += GameTimerUpdated;
            gameLogic.OnGameWin += GameWon;
            gameLogic.OnGameLose += GameLost;
            gameLogic.OnExitToMenu += ExitToMenu;
        }

        private void OnDestroy()
        {
            gameLogic.OnGameTimerUpdated -= GameTimerUpdated;
            gameLogic.OnGameWin -= GameWon;
            gameLogic.OnGameLose -= GameLost;
            gameLogic.OnExitToMenu -= ExitToMenu;
        }

        public void ShowMenu(bool value)
        {
            MenuScreen.SetActive(value);
        }

        public void ShowYouWin(bool value)
        {
            YouWinScreen.SetActive(value);
            TimerPanel.SetActive(false);
        }

        public void ShowYouLose(bool value)
        {
            YouLoseScreen.SetActive(value);
            TimerPanel.SetActive(false);
        }

        public void StartGameClick()
        {
            ShowMenu(false);
            gameLogic.StartGame();
        }

        public void RestartClick()
        {
            ShowYouWin(false);
            ShowMenu(true);
        }

        private void GameWon()
        {
            ShowYouWin(true);
        }

        private void GameLost()
        {
            ShowYouLose(true);
        }

        private void ExitToMenu()
        {
            ShowMenu(true);
        }

        private void GameTimerUpdated(float value)
        {
            int secondsInt = (int)value;
            int minutes = secondsInt / 60;
            int seconds = secondsInt % 60;

            string niceTime = string.Format("{0:D2}:{1:D2}", minutes, seconds);
            SetTimerText(niceTime);
        }

        public void SetTimerText(string value)
        {
            if (!TimerPanel.activeSelf)
            {
                TimerPanel.SetActive(true);
            }

            timerText.text = value;
        }
    }
}
