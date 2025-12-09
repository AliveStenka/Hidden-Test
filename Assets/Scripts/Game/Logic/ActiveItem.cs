using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace HiddenRoom.Game
{
    public class ActiveItem : MonoBehaviour, IPointerClickHandler
    {
        [Inject]
        private InputManager inputManager;

        public string Id;

        public Image img;

        private static float hideAnimationSpeed = 0.5f;

        private CancellationTokenSource hideToken;

        public void OnPointerClick(PointerEventData eventData)
        {
            inputManager.OnItemClicked?.Invoke(this);
        }

        public void Show()
        {
            hideToken?.Cancel();
            gameObject.SetActive(true);
            img.color = new Color(img.color.r, img.color.g, img.color.b, 1.0f);
        }

        public void PlayHideAnimation()
        {
            if (hideToken != null)
            {
                hideToken.Cancel();
            }

            hideToken = new();

            HideAnimation(hideToken.Token).Forget();
        }


        private async UniTask HideAnimation(CancellationToken token)
        {
            float a = 1.0f;
            while (a > 0.0f)
            {
                a -= hideAnimationSpeed * Time.deltaTime;
                img.color = new Color(img.color.r,img.color.g,img.color.b, a);
                await UniTask.WaitForEndOfFrame();
                if (token.IsCancellationRequested)
                    return;
            }

            gameObject.SetActive(false);
        }
    }
}
