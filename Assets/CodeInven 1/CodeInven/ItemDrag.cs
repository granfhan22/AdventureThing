using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDrag : MonoBehaviour
{
    public static ItemDrag Instance;
    [SerializeField] GameObject _movingItem;
    private Transform _parent;
    private Transform TargetPos;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            return;
        }
        else Instance = this;
    }
    private void Update()
    {
        if (_movingItem == null) return;
        Vector2 mousepos = Input.mousePosition;
        _movingItem.transform.position = mousepos;

        foreach (Transform t in InventoryMangaer.Instance.itemSlot) 
        {
            if(Vector2.Distance(_movingItem.transform.position , t.position) <= 50f)
            {
                TargetPos = t;
                break;
            }
        }
    }
    

    public void GetItemMoving(GameObject g)
    {
        Debug.Log("Dragging: " + g.name);
        _movingItem = g;
        _parent = g.transform.parent;

        g.transform.SetParent(this.transform);


    }
    public void RemoveItemMoving()
    {
        if (_movingItem != null)
        {
            CheckTargetSlot();
        }
        _movingItem = null;
        TargetPos = null;
    }
    private void CheckTargetSlot()
    {
        if(TargetPos == null)
        {
            _movingItem.transform.SetParent(_parent);
            _movingItem.transform.localPosition = Vector3.zero;
            Debug.Log("Targerslot null");
            return;
            
        }
        ItemInventoryBase iteminslot = null;
        if (TargetPos != null && TargetPos.childCount != 0) iteminslot = TargetPos.GetComponentInChildren<ItemInventoryBase>();
        if(iteminslot == null )
        {
            _movingItem.transform.SetParent(TargetPos);
            _movingItem.transform.localPosition = Vector3.zero;
            Debug.Log("iteminslot null");
            return;
            
        }
        ItemInventoryBase movingItem = _movingItem.GetComponent<ItemInventoryBase>();
        if(iteminslot.Quantity + movingItem.Quantity <= iteminslot.MaxCapacity)
        {
            Destroy(_movingItem.gameObject);
            iteminslot.UpdateQuantity(iteminslot.Quantity + movingItem.Quantity);
            Debug.Log("++ ");
            return;
            

        }
        movingItem.UpdateQuantity((iteminslot.Quantity + movingItem.Quantity) - iteminslot.MaxCapacity);
        iteminslot.UpdateQuantity(iteminslot.MaxCapacity);
        _movingItem.transform.SetParent(_parent);
        _movingItem.transform.localPosition = Vector3.zero;
        Debug.Log("+ thua");

    }
    
    private bool IsPointerOverUIObject()
    {
        PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
        eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }
}
