using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zDemoScript : MonoBehaviour
{
    public _inventoryManager _inventoryManagerMaster;
    public _item[] _itemsToPickup;

    public void _pickupItem(int _id)
    {
        bool _result = _inventoryManagerMaster._itemEkle(_itemsToPickup[_id]);
        if (_result == true)
        {
            Debug.Log("Item Added");
        }
        else
        {
            Debug.Log("Item Not Added");
        }
    
    }
}
