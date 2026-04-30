using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _sanshaneKapisi : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject _muzeKapisiObj;
    [SerializeField] private Transform _muzeKapisiTransform;
    private bool _kapiKapali = false;
    public void _etkiles()
    {
        if (_kapiKapali == true)
        {
            transform.position = new Vector3(-12, 1, -37.75f);
            transform.rotation = Quaternion.Euler(0,0,0);
            _kapiKapali = false;
        }
        else 
        {
            transform.position = new Vector3(-14, 1, -40f);
            transform.rotation = Quaternion.Euler(0,90,0);
            _kapiKapali = true;
        }

    }

    public void Awake()
    {
        _muzeKapisiObj = gameObject;
        _muzeKapisiTransform = GetComponent<Transform>();

    }
}
