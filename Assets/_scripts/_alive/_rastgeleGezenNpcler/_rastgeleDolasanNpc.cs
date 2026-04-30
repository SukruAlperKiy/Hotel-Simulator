using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//  buraya dikkat.
using UnityEngine.AI;

public class _rastgeleDolasanNpc : MonoBehaviour
{
    public _rastgeleDolasanNpcEtkilesim _rastgeleDolasanNpcEtkilesimMaster;

    //  player'in GameObjesini aliyoruz.
    //[SerializeField] private GameObject _playerGameObj;
    [SerializeField] private NavMeshAgent _npcNavMeshAgent;
    [SerializeField] private LayerMask _navMeshLayer;

    //  Rastgele dolasma.
    private Vector3 _varisNoktasi;
//  bu npcnin zaten baska bir varis noktasi var mi ona bakicak.
    private bool _walkPointSet = false;
    //[SerializeField] float _range;

    private void Start()
    {
        _npcNavMeshAgent = GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
            _rastgeleDolas();
    }

    void _rastgeleDolas()
    {
        if (_walkPointSet == false)
        {

            //_npcNavMeshAgent.isStopped = true;
            _rastgeleBirNoktaAra();
        }
        if (_walkPointSet == true && _rastgeleDolasanNpcEtkilesimMaster._playerIleEtkilesim == false)
        {
            _npcNavMeshAgent.SetDestination(_varisNoktasi);
        }
        if (Vector3.Distance(transform.position, _varisNoktasi) < 2f)
        {
            _walkPointSet = false;
//WaitForSeconds(Random.Range(500, 700));
        }
    }

    void _rastgeleBirNoktaAra()
    {
        float _z = Random.Range(-5f, -45f);
        float _x = Random.Range(-28f, 5f);

        _varisNoktasi = new Vector3(_x, transform.position.y,_z);

        if(Physics.Raycast(_varisNoktasi, Vector3.down, _navMeshLayer)){
            _walkPointSet = true;
        }
    }

}
