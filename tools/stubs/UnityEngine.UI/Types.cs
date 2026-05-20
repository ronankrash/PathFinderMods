using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.EventSystems
{
    public class EventSystem : Behaviour
    {
        public static EventSystem current { get; }
        public void RaycastAll(PointerEventData eventData, List<RaycastResult> resultAppendList) { }
    }
    public class PointerEventData
    {
        public Vector3 position { get; set; }
        public PointerEventData(EventSystem eventSystem) { }
    }
    public struct RaycastResult
    {
        public GameObject gameObject;
    }
}
