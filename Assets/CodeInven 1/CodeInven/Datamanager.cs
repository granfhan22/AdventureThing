using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;


public class Datamanager : MonoBehaviour
{
    public static Datamanager Instance;
    [Header("---------------Item------------")]
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] List<ItemBaseSO> _GeneralItemDatas = new List<ItemBaseSO>();
    public List<ItemBaseSO> GeneralItemDatas => _GeneralItemDatas;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
        }
    }

    private void OnValidate()
    {
        _GeneralItemDatas = Resources.LoadAll<ItemBaseSO>("Items").ToList();
    }

}
