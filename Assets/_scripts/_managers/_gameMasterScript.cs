using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _gameMasterScript : MonoBehaviour
{
    void Start()
    {
        _playerScript.reff._playeriYenidenBaslat();
        _npcMasterScript.reff._randomZamanlardaNpcOlusturucu();
        _roomManager.reff._Start();
    }

}
