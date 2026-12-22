using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gear : MonoBehaviour
{
    public ItemData.Itemtype type;
    public float rate;

    public void Init(ItemData data)
    {
        name = "Gear" + data.itemID;
        transform.parent = GameManager.instance.player.transform;
        transform.localPosition = Vector3.zero;

        type = data.itemType;
        rate = data.damage[0];
        ApplyGear();
    }

    void ApplyGear()
    {
        switch(type)
        {
            case ItemData.Itemtype.Glove:
                RateUp();
                break;
            case ItemData.Itemtype.Shoe:
                SpeedUp();
                break;
        }
    }
    public void LevelUp(float rate)
    {
        this.rate = rate;
        ApplyGear();
    }
    void RateUp()
    {
        Weapon[] weapons = transform.parent.GetComponentsInChildren<Weapon>();

        foreach(Weapon weapon in weapons)
        {
            switch(weapon.id)
            {
                case 0:
                    float speed = 150 * Character.WeaponSpeed;
                    weapon.speed = speed + (speed * rate);
                    break;
                default:
                    speed = 0.5f * Character.WeaponRate;
                    weapon.speed = 0.5f * (1f - rate);
                    break;
            }
        }
    }
    void SpeedUp()
    {
        float speed = 3*Character.Speed;
        GameManager.instance.player.speed = speed + speed * rate;
    }
}
