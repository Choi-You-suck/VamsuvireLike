using Newtonsoft.Json.Serialization;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public ItemData data;
    public int level;
    public Weapon weapon;
    public Gear gear;

    Image icon;
    Text textLevel;
    Text textName;
    Text textDesc;

    void Awake()
    {
        icon = GetComponentsInChildren<Image>()[1];
        icon.sprite = data.itemIcon;

        Text[] texts = GetComponentsInChildren<Text>();
        textLevel = texts[0];
        textName = texts[1];
        textDesc = texts[2];
        textName.text = data.itemName;
    }

    private void OnEnable()
    {
        textLevel.text = "Lv." + (level + 1);

        switch (data.itemType)
        {
            case ItemData.Itemtype.Melee:
            case ItemData.Itemtype.Range:
                textDesc.text = string.Format(data.itemDescription, data.damage[level]*100, data.counts[level]);
                break;
            case ItemData.Itemtype.Glove:
            case ItemData.Itemtype.Shoe:
                textDesc.text = string.Format(data.itemDescription, data.damage[level] * 100);
                break;
            default:
                textDesc.text = string.Format(data.itemDescription); break;

        }
        

    }

    public void onClick()
    {
        switch(data.itemType)
        {
            case ItemData.Itemtype.Melee:
            case ItemData.Itemtype.Range:
                if (level == 0)
                {
                    GameObject newWeapon = new GameObject();
                    weapon = newWeapon.AddComponent<Weapon>();
                    weapon.Init(data);
                }
                else
                {
                    float nextDamage = data.baseDamage;
                    int nextCount = 0;

                    nextDamage += data.baseDamage * data.damage[level];
                    nextCount += data.counts[level];

                    weapon.LevelUp(nextDamage, nextCount);
                }
                level++;
                break;
            case ItemData.Itemtype.Glove:
            case ItemData.Itemtype.Shoe:
                if(level == 0)
                {
                    GameObject newGear = new GameObject();
                    gear = newGear.AddComponent<Gear>();
                    gear.Init(data);
                }
                else
                {
                    float nextRate = data.damage[level];
                    gear.LevelUp(nextRate);
                }
                level++;
                break;
            case ItemData.Itemtype.Heal:
                GameManager.instance.health = GameManager.instance.maxHealth;
                break;
        }


        if(level == data.damage.Length)
        {
            GetComponent<Button>().interactable = false;
        }
    }
}

