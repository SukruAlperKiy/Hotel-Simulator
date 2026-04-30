using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class _inventorySlot : MonoBehaviour, IDropHandler
{
//Herhangi bir Item, herhangi bir slota birakilmis mi ona bakiyor.
    public void OnDrop(PointerEventData _eventData)
    {// Bu fonksiyon slotun icinde baska obje var mi bakiyor.
     // Yoksa dropladigimiz objeyi icine atiyor.
        if (transform.childCount == 0)
        {
            _inventoryItem _inventoryEsyasi = _eventData.pointerDrag.GetComponent<_inventoryItem>();
            _inventoryEsyasi._parentAfterTheDrag = transform;
        }
    }
}
