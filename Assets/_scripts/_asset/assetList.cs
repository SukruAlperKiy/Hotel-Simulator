using System.Collections.Generic;
using UnityEngine;

public class AssetList 
{
    public string name;
    public List<GameObject> assetListesi = new();
    
    public AssetList(string name){
        this.name = name;
    }

    public void Ekle(GameObject referans){
        assetListesi.Add(referans);
    }
}
