using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;

public class normalItems : ItemInventoryBase
{
    
    [SerializeField] Image _image;
    [SerializeField] Text _itemname;
    [SerializeField] Text _itemquantity;

    public void RefreshUI()
    {
        if (_info == null) return;
        _image.sprite = _info._img;
        _itemname.text = _info._name;
        _itemquantity.text = _quantity.ToString();
    }

}
