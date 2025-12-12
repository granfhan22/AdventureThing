using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using UnityEngine.EventSystems;
using System;
using UnityEngine.LightTransport;
using UnityEditor.Events;
using Unity.VisualScripting;

public class InventoryMangaer : MonoBehaviour
{
    public static InventoryMangaer Instance;
    [SerializeField] List<ItemInventoryBase> _itemsInfo = new List<ItemInventoryBase>();
    public List<ItemInventoryBase> itemsInfo => _itemsInfo;
    public Transform GridLayput;
    List<Transform> _itemslots = new List<Transform>();
    public List<Transform> itemSlot => _itemslots;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
        }
    }
    private void Start()
    {
        _itemslots = GridLayput.GetComponentsInChildren<Transform>().ToList();
        _itemslots.RemoveAt(0);
        init();
        
    }

    void init()
    {
        int i = 0;
        foreach (ItemInventoryBase item in _itemsInfo)
        {
            EventTrigger g = Instantiate(item.gameObject, _itemslots[i]).GetComponent<EventTrigger>();


            // Khi nhấn chuột xuống
            var pDown = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerDown
            };
            pDown.callback.AddListener(eventData =>
            {
                ItemDrag.Instance.GetItemMoving(g.gameObject);
            });
            g.triggers.Add(pDown);

            // Khi thả chuột lên
            var pUp = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerUp
            };
            pUp.callback.AddListener(eventData =>
            {
                ItemDrag.Instance.RemoveItemMoving();
            });
            g.triggers.Add(pUp);

            i++;
        }
    }



}
