using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Yukseltme{
    public int id = 0;
    public int kat=0;
    public int ucret = 1;
    public List<GameObject> gizlenecekObjeler = new();
    public List<GameObject> eklenecekObjeler = new();
    public List<int> aktifEdilecekYukseltmelerId = new();
    public List<int> aktifEdilecekOdalar = new();
    public Yukseltme(int id, int kat){
        this.id = id;
        this.kat = kat;
    }

}