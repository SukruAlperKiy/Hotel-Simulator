using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SansMasasi : mobilyaTemel , IEtkilesimUst
{
    public GameObject siyah;
    public GameObject kirmizi;
    private bool aktif = false;

    public void Etkilesim(GameObject gameObject)
    {
        if(aktif){
            if(gameObject == siyah || gameObject == kirmizi){
                if(UnityEngine.Random.Range(0,2) == 0){
                    Debug.Log("Kazandın");
                    _playerScript.reff._goldCount += 200;
                }else{
                    Debug.Log("Kaybettin");
                }

                aktif=false;
                siyah.SetActive(false);
                kirmizi.SetActive(false);
            }
        }else{
            if(_playerScript.reff._goldCount >= 100){
                _playerScript.reff._goldCount -= 100;
                aktif = true;
                siyah.SetActive(true);
                kirmizi.SetActive(true);
            }else{
                Debug.Log("Yereli para yok.");
            }
        }
    }

    
}
