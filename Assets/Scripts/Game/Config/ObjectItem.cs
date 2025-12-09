using UnityEngine;
namespace HiddenRoom.Game.Data
{
    [System.Serializable]
    public class ObjectItem 
    {
        public bool IsAvailable;
        public int Order;
        public string Id;
        public string ObjectName;
        public Sprite ObjectImage;
    }
}
