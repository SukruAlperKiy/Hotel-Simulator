using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class _inventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    
    [SerializeField] public int _count = 1;// item sayisi.
    [Header("Item Prefablarini, Scriptable Objeye Bagliyoruz.")]
    [HideInInspector] public _item _itemManager;

    [Header("UI")]
    public Image _image;
    public Text _itemCountText;
    //private bool _textActive = false;

    [HideInInspector] public Transform _parentAfterTheDrag;//Suruklenme bittiginde itemimizin yeni karesi olucak.

    public void _ogeyiBaslat(_item _yeniItem)
    {//Item envanterimize geldiginde direk scriptable objeden cekmesi isini yapiyoruz.
        _itemManager = _yeniItem;
        //Burada itemin spritesini, scriptable obje'nin spritesi yaptik.
        _image.sprite = _yeniItem._spriteImage;
        _refreshCount();
    }
    //  Bu fonksiyon "_itemCountText" variablesini stringe donusturuyor.
    public void _refreshCount()
    {
        _itemCountText.text = _count.ToString();
        bool _textActive = _count > 1;
        _itemCountText.gameObject.SetActive(_textActive);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Surukleme Basladi.");
        _image.raycastTarget = false;//Burada Image'nin raycastTarget'ini kapatiyoruz. yoksa isin image'den gecmiyor.
        _parentAfterTheDrag = transform.parent;
        transform.SetParent(transform.root);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Surukleme Devam Ediyor");
//Suruklenme Basladiginda Itemin Mousenin Pozisyonunu Takip Ettigi Kod.
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("Surukleme Bitti");
        _image.raycastTarget = true;//BUrada da suruklenme basinda kapattigimiz raycastTarget'i aciyoruz yoksa birdaha ayni itemi suruklemeye calistigimizda editor gormeyecek.
        transform.SetParent(_parentAfterTheDrag);
    }
}
