using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class _npcMasterScript : MonoBehaviour
{
    public _npcScript _npcEmptyPrefab;
    public List<_npcScript> _npcMasterListininIcineAtilanNpcPrefablari;
    public List<_npcScript> _npcSirasi = new();

    float _npcRandomPositionX, _npcRandomPositionZ;
    //float _npcSayisi = 0;
    public bool _durdur;
    public int _starttanSonraBeklemeyeBasla;
    public int _spawnlamaIcinBeklemeyeBasla;
    int _enKisaSuredeSpawnlama = 1;
    int _enUzunSuredeSpawnlama = 5;
    int _yeniNpcCount;
    int ozelNpcYuzdesi = 0;


    public NavMeshSurface reffNavMesh;
    public static _npcMasterScript reff;

    void Awake() {
        reff = this; 
    }
    private void Start()
    {
        StartCoroutine(_randomZamanlardaNpcOlusturucu());
    }
/*
    public void _yeniNpclerYarat()
    {
        for (int _i = 0;_i <= _npcSayisi;_i++)
        {
            _npcRandomPositionX = UnityEngine.Random.Range(-10f, -2f);
            _npcRandomPositionZ = UnityEngine.Random.Range(0,-7f);
//  bu "Instantiate()" tum npcleri olusturan kod.
            var _yeniNpc = Instantiate(_npcEmptyPrefab);
            _yeniNpc.transform.position = new Vector3(_npcRandomPositionX, 0, _npcRandomPositionZ);
            _npcMasterListininIcineAtilanNpcPrefablari.Add(_yeniNpc);
            _yeniNpc._npcBaslatLobiOnuTransformunuPrivatedenAt(_lobiOnu);
            _yeniNpc._startNpc(_lobiOnu);

        }
    }*/

    void Update()
    {
        _spawnlamaIcinBeklemeyeBasla = UnityEngine.Random.Range(_enKisaSuredeSpawnlama, _enUzunSuredeSpawnlama);
    }

    public IEnumerator _randomZamanlardaNpcOlusturucu()
    {
        yield return new WaitForSeconds(_starttanSonraBeklemeyeBasla);
        while (!_durdur)
        {
            if (_npcSirasi.Count < _roomManager.reff.resepsiyonSiraUzunluğu())
            {
                _npcRandomPositionX = UnityEngine.Random.Range(-15f, -1f);
                _npcRandomPositionZ = UnityEngine.Random.Range(7, -8f);
                //  bu "Instantiate()" tum npcleri olusturan kod.
                var _yeniNpc = Instantiate(_npcEmptyPrefab);
                _yeniNpc.transform.position = new Vector3(_npcRandomPositionX, 4, _npcRandomPositionZ);
                _npcMasterListininIcineAtilanNpcPrefablari.Add(_yeniNpc);
                _yeniNpc._startNpc(10);
                _yeniNpc._npcHareketEt(_roomManager.reff.resepsiyonKonumAl(_npcSirasi.Count));
                _npcSirasi.Add(_yeniNpc);
            }


            yield return new WaitForSeconds(_spawnlamaIcinBeklemeyeBasla);
        }
    }

    public void sonrakiSira() {
        _npcSirasi.RemoveAt(0);
        for (int i = 0; i < _npcSirasi.Count; i++) {
            _npcSirasi[i]._npcHareketEt(_roomManager.reff.resepsiyonKonumAl(i));
        }
    }
}
