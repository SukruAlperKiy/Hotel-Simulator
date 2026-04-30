using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class _sansMasasi : MonoBehaviour, IInteractable
{
    //[SerializeField] private GameObject _sansMasaObj;
    public _kirmizi _kirmiziManager;
    public _siyah _siyahManager;
    [SerializeField] private int _hangiRenkGeldi;
    public bool _bahislerAcildi = false;
    
    public void _etkiles()
    {
        if (_bahislerAcildi == true)
        {
            _bahislerAcildi = false;
            _kirmiziManager.gameObject.SetActive(false);
            _siyahManager.gameObject.SetActive(false);

        }
        else
        {
            _bahislerAcildi = true;
        }
        if(_bahislerAcildi == true && _playerScript.reff._goldCount >= 100)
        {
            _kirmiziManager.gameObject.SetActive(true);
            _siyahManager.gameObject.SetActive(true);
            Debug.Log("Hangi renk?");
        }
        else if (_playerScript.reff._goldCount < 100)
        {
            Debug.Log("You dont have enough gold.");
        }
    }
    /*
    private void Awake()
    {
        _sansMasaObj = gameObject;
    }
    */
}
