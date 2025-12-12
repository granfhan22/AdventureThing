//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.EventSystems;

//public class ItemEventHandler : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
//{
//    [SerializeField] private ItemInventoryBase _movingItem;
    
//    public void setup(ItemInventoryBase g)
//    {
//        _movingItem = g;
//    }

//    public void OnPointerDown(PointerEventData data)
//    {
//        Debug.Log("Item down: " + gameObject.name);
//        InventoryMangaer.Instance.NotifyOnItemDown(_movingItem);
//    }

//    public void OnPointerUp(PointerEventData data)
//    {
//        Debug.Log("Item up: " + gameObject.name);
//        InventoryMangaer.Instance.NotifyOnItemUp(_movingItem);
//    }
//}
