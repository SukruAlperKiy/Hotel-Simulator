using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class anaUi : MonoBehaviour
{
    [SerializeField]private Image noktaUi;
    [SerializeField]private Image yuvarlakIlerlemeUi;
    [SerializeField]private TextMeshProUGUI paraTextUi;
    [SerializeField]private TextMeshProUGUI altTextUi;
    public static anaUi reff;

    void Awake()
    {
        reff = this;
    }

    public void nokta(bool durum){
        noktaUi.enabled = durum;
    }

    public void SifirlaYuvarlakIlerleme(){
            yuvarlakIlerlemeUi.fillAmount = 0;
    }
    public void yuvarlakIlerleme(float oran){
        if(Math.Abs(yuvarlakIlerlemeUi.fillAmount-oran)>0.05){
            yuvarlakIlerlemeUi.fillAmount = oran;
        }
    }

    public void parayiGuncelle(int para){
        paraTextUi.text = ""+para.ToString("#,0")+"$" ;
    }

    public void altMetniGuncelle(string metin){
        if(altTextUi.text != metin){
            altTextUi.text = metin;
        }
    }
}
