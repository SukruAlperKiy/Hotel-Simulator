using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pc1Ui : MonoBehaviour, IEtkilesimUst
{
    bool bakiliyor = false;
    public void Update(){
        if (!bakiliyor) return;
        if (Input.GetKey(KeyCode.Escape))
        {
            bakiliyor = false;
            _playerScript.reff.kontrolEtkin(true);
        }
    }
    public void Etkilesim(GameObject gameObject)
    {
        _playerScript.reff.kontrolEtkin(false);
        bakiliyor = true;
    }
}
