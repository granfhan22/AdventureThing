using UnityEngine;

[CreateAssetMenu(fileName ="ItemData",menuName ="Item")]
public class ItemBaseSO : ScriptableObject
{
    public int _id;
    public string _name;
    public Sprite _img;
}
