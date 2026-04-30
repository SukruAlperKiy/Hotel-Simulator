using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//  acikcasi bu tam olarak ne bilmiyorum.
interface IInteractable
{
    public void _etkiles();
}

public class _playerInteractDeneme3 : MonoBehaviour
{
    public Transform _playerInteract;
    public float _interactUzakligi = 5f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray _lazer = new Ray(_playerInteract.position, _playerInteract.forward);
            if (Physics.Raycast(_lazer, out RaycastHit _vurduMu, _interactUzakligi))
            {
                if (_vurduMu.collider.gameObject.TryGetComponent(out IInteractable interactObj))
                {
                    interactObj._etkiles();
                }
            }
        
        }
    }
}
