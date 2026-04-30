using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _kirmizi : MonoBehaviour, IInteractable
{
    //[SerializeField] private bool _kirmiziSecildi = false;
    [SerializeField] private int _geldiMi;
    public GameObject _kirmiziGameObj;
    public bool _kirmiziActive = false;

    public _sansMasasi _sansMasasiManager;
    public _playerScript _playerManager;
    public _siyah _siyahManager;
    public void _etkiles()
    {
        _siyahManager.gameObject.SetActive(false);
        if(_sansMasasiManager._bahislerAcildi == false)
        {
            gameObject.SetActive(false);
        }
        _geldiMi = Random.Range(0,36);
        Debug.Log(_geldiMi);
        if (_geldiMi >= 18)
        {
            Debug.Log("You Win!");
            _playerManager._goldCount += 100;
            _sansMasasiManager._bahislerAcildi = false;
            gameObject.SetActive(false);

        }
        else
        {
            Debug.Log("You Lost");
            _playerManager._goldCount -= 100;
            _sansMasasiManager._bahislerAcildi = false;
            gameObject.SetActive(false);

        }

    }
    private void Awake()
    {
        _kirmiziGameObj = gameObject;
        _kirmiziGameObj.SetActive(false);
    }
}
