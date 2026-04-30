using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _rastgeleDolasanNpcEtkilesim : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform _lookAtPlayerTransform;
    public bool _playerIleEtkilesim;
    
    public void _etkiles()
    {
        _chatBubbleScript._olustur(transform.transform, new Vector3(-1f, 0.7f, 0f), _chatBubbleScript._iconCesitleri.Flushed, "Hi!");
        _lookAtPlayer();
    }
    public void _lookAtPlayer()
    {
            transform.LookAt(_lookAtPlayerTransform.transform);
    }
}
