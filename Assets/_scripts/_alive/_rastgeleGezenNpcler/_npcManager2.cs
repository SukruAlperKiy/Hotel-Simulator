using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _npcManager2 : MonoBehaviour
{
    [SerializeField] private GameObject[] _npcler;
    public _rastgeleDolasanNpc _rastgeleGezenNpcPrefab;

    [SerializeField] private float _spawnBekle;
    [SerializeField] private float _enKisaSpawnSuresi;
    [SerializeField] private float _enUzunSpawnSuresi;
    [SerializeField] private int _baslamakIcinBekle;

    private float _npcRandomPositionX;
    private float _npcRandomPositionZ;
    //[SerializeField] private Vector3 _spawnPosition;

    private int _npcCount = 0;
    private bool _durdur;
    [SerializeField] private int _maxNpcSayisi;

    private void Start()
    {
        StartCoroutine(_spawner());
    }

    private void Update()
    {
        _spawnBekle = Random.Range(_enKisaSpawnSuresi,_enUzunSpawnSuresi);
    }

    IEnumerator _spawner()
    {
// "WaitForSeconds()" kodu Unity'nin kendi kodu. 
// Adi gibi kac saniye bekleyecegini aliyor.
// float degeri alamiyor.
        yield return new WaitForSeconds(_baslamakIcinBekle);
//  "_durdur = false" olmaya devam ettigi surece calisicak.
        while (!_durdur)
        {
            if (_npcCount < _maxNpcSayisi)
            {
                //  burada npcyi rastgele biryerde olusturuyoruz.
                _npcRandomPositionX = Random.Range(-8f, 5f);
                _npcRandomPositionZ = Random.Range(-15f, -45f);
                var _yeniMorNpc = Instantiate(_rastgeleGezenNpcPrefab);
                _yeniMorNpc.transform.position = new Vector3(_npcRandomPositionX, 0.8f, _npcRandomPositionZ);
                _npcCount++;
            }
            else
            {
                _durdur = true;
            }
                yield return new WaitForSeconds(_spawnBekle);
        }
    }
}
