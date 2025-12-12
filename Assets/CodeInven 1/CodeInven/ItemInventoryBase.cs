using UnityEngine;

public abstract class ItemInventoryBase : MonoBehaviour
{
    [SerializeField]
    protected ItemBaseSO _info; // thông tin cơ bản của Item
    [SerializeField]
    protected int _quantity; // số lượng
    public int Quantity => _quantity;
    [SerializeField]
    protected int _MaxCapacity; // số lượng tối đa
    public int MaxCapacity => _MaxCapacity;

    public void UpdateQuantity(int g)
    {
        _quantity = g;
        var normal = this as normalItems;
        if (normal != null)
        {
            normal.RefreshUI();
        }
    }
}
