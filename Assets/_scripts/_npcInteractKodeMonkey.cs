using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _npcInteractKodeMonkey : MonoBehaviour
{
    [SerializeField] private int _destroyOldOne = 0;
    [SerializeField] private Transform _player;
    public _saticiNpcChatBubbleScript _saticiNpcChatBubbleScriptMaster;

    public void _interactNpcEtkilesim()
    {
        if (_destroyOldOne == 0)
        {
            _deneme1();
            _saticiNpcChatBubbleScriptMaster._interactNpcEtkilesimMesh();
        }
        else
        {
            Debug.Log("Devami gelciek");
        }
    }
    private void _deneme1()
    {
// playerin transformuna bakmasini sagliyor.
        transform.LookAt(_player.transform);
        //transform.rotation = Quaternion.identity.y;
    }
}
