using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class baseTaskTest : MonoBehaviour {
    private _npcScript npc = null;
    private OdaBolum bulunanBolge = null;
    private bool duraklat = false;
    private bool yenidenHesapla = false;
    private int sonBolumDegistirme = 0;
    private int sonTask = 0;

    public baseTaskTest(_npcScript npc) {
        if (npc != null) {
            this.npc = npc;
        }
        else {
            Debug.Log("HTask");
        }
    }

    public void hareketEtRastgele() {

    } 
    
    public void BolgeDegistir(OdaBolum a) {
        
    }

}
