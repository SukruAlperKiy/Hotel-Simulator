using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _inventoryManager : MonoBehaviour
{
// Burada "_inventorySlot" Scripti icerisine array yaptik. 
    [SerializeField] private _inventorySlot[] _inventorySlotsManager;
    [SerializeField] private _inventoryItem _inventoryItemManager;
    [SerializeField] private GameObject _inventoryItemPrefab;

//"_itemEkle()" Fonksiyonu toolbar slotlarinda bastan baslayarak yeni item icin bos yer var mi bakicak. 
    public bool _itemEkle(_item _itemParametre)
    {//Herhangi bir bos slot buluyor.
        for (int _i = 0; _i <= _inventorySlotsManager.Length;_i++)//Dizi icerisindeki tum slotlari arayor.
        {//dk18.00
            _inventorySlot _slot = _inventorySlotsManager[_i];
            _inventoryItem _itemInSlot = _slot.GetComponentInChildren<_inventoryItem>();
            if (_itemInSlot == null)//Eger slotta hic item yoksa.
            {
                _yeniEsyaSpwnla(_itemParametre, _slot);
                return true;//To stop this code.
            }
        }
        return false;
    }
//"_itemEkle()" Fonksiyonu bos slot bulunca "_yeniEsyaSpwanla()" Fonksiyonu calisarak, girilen parametreler dogrultusunda yeni itemi spawnlayacak.
    void _yeniEsyaSpwnla(_item _itemParametre2, _inventorySlot _slotParametre)
    {//Bu Kod yeni item spawnliyor.
        GameObject _newItemGameObject = Instantiate(_inventoryItemPrefab, _slotParametre.transform);
        //Yeni Olusturulan Itemde duran scripti yaptik.
        _inventoryItemManager = _newItemGameObject.GetComponent<_inventoryItem>();
        _inventoryItemManager._ogeyiBaslat(_itemParametre2);
    }
}
