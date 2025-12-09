using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace HiddenRoom.Game.Data 
{
    [CreateAssetMenu(fileName = "Objects Data", menuName = "Игра/Список Предметов")]
    public class ObjectsData : ScriptableObject
    {
        public List<ObjectItem> Objects => objects;
        [SerializeField]
        private List<ObjectItem> objects;

        public ObjectsShowType ShowType => showType;
        [SerializeField]
        private ObjectsShowType showType;

        public float Timer => timer;
        [SerializeField]
        private float timer = 120;

        public bool DisableTimer => disableTimer;
        [SerializeField]
        private bool disableTimer = false;
    }
}
