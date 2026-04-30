using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _siyah : MonoBehaviour, IInteractable
{
    //[SerializeField] private bool _kirmiziSecildi = false;
    [SerializeField] private int _geldiMi;
    public int _digeriniYokEt;
    public GameObject _siyahGameObj;
    public bool _siyahActive = false;

    public _sansMasasi _sansMasasiManager;
    public _playerScript _playerManager;
    public _kirmizi _kirmiziMaster;
    public void _etkiles()
    {
        _kirmiziMaster.gameObject.SetActive(false);
        if (_sansMasasiManager._bahislerAcildi == false)
        {
            gameObject.SetActive(false);
        }
        _geldiMi = Random.Range(0, 36);
        Debug.Log(_geldiMi);
        if (_geldiMi <= 18)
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
        _siyahGameObj = gameObject;
        _siyahGameObj.SetActive(false);
    }
}
