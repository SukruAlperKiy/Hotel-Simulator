using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "otelAsset", menuName = "otel/otelAsset")]
public class OtelAsset : ScriptableObject
{
    public string otelKayitKlasoru = "otel1";
    //public float katYuksekligi = 3.0f;
    [HideInInspector]
    public int toplamOdaId = 1;
    [HideInInspector]
    public List<OdaAsset> odaList = new();
    [HideInInspector]
    public List<Vector2Int> resepsyonKonumlari = new();
    //public List<int> baslangictaAktifYukseltmeler = new();
    public GameObject catiPrefab;
    public List<float> katYukseklikleri = new();
    public List<OdaBolum> koridorlar = null;


    public bool odaIdKontrol(int id) {
        foreach (OdaAsset item in odaList) {
            if (item.id == id) return false;
        }
        return true;
    }

    public int bosIdAl()
    {
        int tId = 1;
        for (int i = 0; i < odaList.Count; i++)
        {
            if (tId == odaList[i].id)
            {
                i = 0;
                tId++;
            }
        }
        return tId;
    }

    public int bosIdAl(int kat)
    {
        int tId = 100 * kat + 1;
        for (int i = 0; i < odaList.Count; i++)
        {
            if (tId == odaList[i].id)
            {
                i = 0;
                tId++;
            }
        }
        return tId;
    }
}

[System.Serializable]
public class OtelBolum{
    int kat, id;
    List<OdaHucre> hucreler = new();
    OtelBolum(int id, int kat){
        this.id = id;
        this.kat = kat;
    }
}
