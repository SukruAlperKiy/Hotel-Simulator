using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class _npcScript : MonoBehaviour, IEtkilesimUst
{
    public NavMeshAgent _navMeshAgentMasterManager;
    private Rigidbody _npcRigidbodyHitBox;

    public npcDurumEnum _npcDurum = npcDurumEnum.yeniGeldi;
    _roomData _npcOdasi;

    //Task
    OdaBolum bulunduguBolum = null;
    bool odaDEgistiriyor = false;
    float sayac = 0;
    int mutluluk = 500, deger = 0;

    public void _startNpc(int deger)
    {
        _npcRigidbodyHitBox = GetComponent<Rigidbody>();
        _npcHareketEt(new Vector3(5, 0.5f, -4));
        this.deger = deger;
    }

    void Update(){
        if (odaDEgistiriyor) {
            
        }
    }
    

    public bool _npcOdayaYolla0() {
        if (_npcDurum == npcDurumEnum.yeniGeldi) {
            _roomData tmp = _roomManager.reff._bosOdaAl();
            if (tmp != null) {
                Debug.Log("Sattın.");
                _npcOdasi = tmp;
                _npcDurum = npcDurumEnum.odaDegistiriyor;
                _npcOdadaRastgeleHaraketET();
                return true;
            }
            else {
                Debug.Log("Oda yok");
                return false;
            }

        }
        return false;
    }

    public void _npcOdadaRastgeleHaraketET()
    {
        _npcHareketEt(_roomManager.reff.RastgeleKonum(_npcOdasi));
    }

    public void _npcHareketEt(Vector3 konum)
    {
        _navMeshAgentMasterManager.destination = konum;

    }

    public void Etkilesim(GameObject gameObject)
    {
        if (_npcDurum == npcDurumEnum.yeniGeldi)
        {
            
        }

    }
}

public enum npcTip{
    normal
}

public enum npcDurumEnum
{
    yeniGeldi, odaDegistiriyor, odaIcinde, otelIcinde
}