using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class _silinecek : MonoBehaviour, IInteractable
{
    public GameObject _deActivateObj;
    public void _etkiles()
    {
        Debug.Log("Yasiyor!");
        _deActivateObj.SetActive(false);
    }

    public void Awake()
    {
        _deActivateObj = gameObject;
    }
}


