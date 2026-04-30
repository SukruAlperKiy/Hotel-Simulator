using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class yatakTek1 : mobilyaTemel, IEtkilesimUst, IKullanmaUst, IMobilyaHasar, IUiMetin
{
    //Tamir
    public GameObject saglamTahta;
    public GameObject hasarliTahta;
    public GameObject yatakB;
    private bool hasarli = false;
    

    public void Etkilesim(GameObject gameObject)
    {
    }

    public float Kullanma(GameObject obje, _item item, float kullanmaSuresi)
    {
        //if(item == null) return 0;
        if(!hasarli)return 0;
        if(/*item._actionType == _item._actionCesidi.Repair*/ true){
            kullanmaSuresi +=Time.deltaTime;
            anaUi.reff.yuvarlakIlerleme(kullanmaSuresi/5);
            anaUi.reff.altMetniGuncelle("Tamir ediliyor");
        }/*else if(item._itemType == _item._itemCesidi.YatakB){
            
        }*/else{
            //return 0;
        }
        if(kullanmaSuresi>5){
            Tamir();
            kullanmaSuresi = 0;
        }
    return kullanmaSuresi;}

    public bool HasarliMi()
    {
        return hasarli;
    }

    public void HasarliYap()
    {
        hasarli=true;
        saglamTahta.SetActive(false);
        hasarliTahta.SetActive(true);
    }


    public bool OyuncuTamir()
    {
        Tamir();
        return true;
    }

    public void Tamir()
    {
        anaUi.reff.SifirlaYuvarlakIlerleme();
        anaUi.reff.altMetniGuncelle("");
        hasarli=false;
        saglamTahta.SetActive(true);
        hasarliTahta.SetActive(false);
    }

    public string metinGoster(){
        if(hasarli){
            return "<b>Yatak (Hasarlı)</b>\nYatağın tamir edilebilmesi için çekiç gerekiyor.";
        }else{
            return "<b>Yatak</b>\nTek kişili (Değer: "+deger+"$)\n[L ile hasar ver]";
        }
    }
}
