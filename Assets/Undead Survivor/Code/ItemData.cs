using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Item",menuName = "Scriptable Object/ItemData")]
public class ItemData : ScriptableObject
{
    public enum  Itemtype
    {
        Melee,
        Range,
        Glove,
        Shoe,
        Heal
    }
    [Header("Main Info")]
    public Itemtype itemType;
    public int itemID;
    public string itemName;
    [TextArea]
    public string itemDescription;
    public Sprite itemIcon;
    [Header("Level Data")]
    public float baseDamage;
    public int baseCount;
    public float[] damage;
    public int[] counts;
    [Header("Weapon")]
    public GameObject projectile;
    public Sprite hand;
}
