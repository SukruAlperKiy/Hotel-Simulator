using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _saticiNpcChatBubbleScript : MonoBehaviour
{
    [SerializeField] private int _destroyOldOne = 0;
    //[SerializeField] private GameObject _player;
    public void _interactNpcEtkilesimMesh()
    {
        if (_destroyOldOne == 0)
        {
            _chatBubbleScript._olustur(transform.transform, new Vector3(-1f, 0.5f, 0f), _chatBubbleScript._iconCesitleri.Smiley, "Welcome!");
        }
        else
        {
            Debug.Log("Devami gelciek");
        }
    }
}
