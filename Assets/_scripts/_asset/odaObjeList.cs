using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class odaObjeList
{
    public int odaId = 0;
    public List<GameObject> objeList = new();
    public odaObjeList(int odaId){
        this.odaId = odaId;
    }
}
