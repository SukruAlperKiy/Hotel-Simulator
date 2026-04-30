using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _SaticiOnundekiKapi : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject _2inciElKrallariObj;
    [SerializeField] private Transform _2inciElKrallariKapisi;
    private bool _kapiKapali = false;
    public void _etkiles()
    {
        if (_kapiKapali == true)
        {
            transform.position = new Vector3(-12, 1, 2.25f);
            transform.rotation = Quaternion.Euler(0, 0, 0);
            _kapiKapali = false;
        }
        else 
        {
            transform.position = new Vector3(-14, 1, 0);
            transform.rotation = Quaternion.Euler(0,90,0);
            _kapiKapali = true;
        }

    }
    private void Awake()
    {
//  bu kod GetComponent<GameObject>(); olmayacak.
        _2inciElKrallariObj = gameObject;
        _2inciElKrallariKapisi = GetComponent<Transform>();
    }
}
