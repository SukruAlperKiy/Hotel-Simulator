using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class _levelMasterScript : MonoBehaviour
{
    public static _levelMasterScript reff;

    void Awake() {
       reff = this; 
    }

    public void _sellRoom()
    {     
        _playerScript.reff._goldCount += 100;
    }
    public void _buyFromtezgah() 
    {
        _playerScript.reff._cekicCount++;
        _playerScript.reff._goldCount -= 100;
        Debug.Log("Cekic count" + _playerScript.reff._cekicCount);
    }
}
