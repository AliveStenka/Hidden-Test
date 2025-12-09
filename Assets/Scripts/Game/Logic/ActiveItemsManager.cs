using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
namespace HiddenRoom.Game
{
    public class ActiveItemsManager : MonoBehaviour
    {
        public List<ActiveItem> ActiveItems = new();

        public ActiveItem GetItemById(string id)
        {
            var item = ActiveItems.Find(x => x.Id == id);
            if (item == null)
            {
                Debug.LogError($"не найден предмет с id {id}");
                return null;
            }
            return item;
        }
    }
}
