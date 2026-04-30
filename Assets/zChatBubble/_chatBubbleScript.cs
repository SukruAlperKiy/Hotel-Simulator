using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//TextMeshPro kullanirken eklemeyi unutma
using TMPro;

public class _chatBubbleScript : MonoBehaviour
{
//  burda ChatBubble'nin player yada npclere baglanmasini ve onlarla hareket etmesini yaptik.
    public static void _olustur(Transform _ustObje,Vector3 _yerelPozisyon, _iconCesitleri _iconType, string _text)
    {
//  ChatBubble prefabini Npc yada Player'e bagli olarak olusturduk.
        Transform _chatBubblePozisyonu = Instantiate(GameAssetsScript._i._chatBubblePrefab, _ustObje);
        _chatBubblePozisyonu.localPosition = _yerelPozisyon;
        _chatBubblePozisyonu.GetComponent<_chatBubbleScript>()._kur(_iconType, _text);

        Destroy(_chatBubblePozisyonu.gameObject, 5f);
    }

    public enum _iconCesitleri
    {
        Smiley,
        Flushed,
        Yawning,
    }
    [SerializeField] private Sprite _SmileyIcon;
    [SerializeField] private Sprite _FlushedIcon;
    [SerializeField] private Sprite _YawningIcon;

    //  tanimladik.
    private SpriteRenderer _backgroundSpriteRenderer;
    private SpriteRenderer _iconSpriteRenderer;
    private TextMeshPro _textMeshPro;

    [SerializeField] private Vector2 _dolgu = new Vector2(0f,0f);
//[SerializeField] private Vector3 _duzeltme = new Vector3(2.5f, 0f);
    private void Awake()
    {
// oyun baslamadan tanimladiklarimizi aldik.
        _backgroundSpriteRenderer = transform.Find("Background").GetComponent<SpriteRenderer>();
        _iconSpriteRenderer = transform.Find("Icon").GetComponent<SpriteRenderer>();
        _textMeshPro = transform.Find("TextMeshPro(Text)").GetComponent<TextMeshPro>();
    
    }
    private void Start()
    {
        //_kur(_iconCesitleri.Yawning ,"merhaba dunya");
    }
//  burada iconCesidi ve text aliyoruz.
    private void _kur(_iconCesitleri _iconType,string _text)
    {
        _textMeshPro.SetText(_text);
//  Background'u textMeshPro'nun uzunluguna estilicez.
        _textMeshPro.ForceMeshUpdate();//textin bazen gorunmemesini onlemek icin surekli kontrol ediyor.
        Vector2 _textBuyuklugu = _textMeshPro.GetRenderedValues(false);
//  burda _background'un sizesini textin uzunlugu + dolgu yapiyoruz.("dolgu" guzel dursun diye)
        _backgroundSpriteRenderer.size = _textBuyuklugu + _dolgu;
//  burda background kaydigi icin duzenliyoruz guzel gozuksun diye.
        _backgroundSpriteRenderer.transform.localPosition = new Vector3(_backgroundSpriteRenderer.size.x / 2 - 2.5f, 0f) /*-_duzeltme*/;

        _iconSpriteRenderer.sprite = _IconCesidiniAl(_iconType);
    }

    private Sprite _IconCesidiniAl(_iconCesitleri _iconType)
    {
        switch (_iconType)
        {
            default:
            case _iconCesitleri.Smiley:return _SmileyIcon;
            case _iconCesitleri.Flushed:return _FlushedIcon;
            case _iconCesitleri.Yawning:return _YawningIcon; 

        }
    }

}

