using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Object/Item")]
public class _item : ScriptableObject
{
    [Header("Gameplay")]
    public _itemCesidi _itemType;
    public _actionCesidi _actionType;
    public Vector2Int _toolRange = new Vector2Int(5, 4);

    [Header("Only UI")]
    public Sprite _spriteImage;
    public bool _isStackable = true;

    public enum _itemCesidi
    {
        BuyingPower,
        Tool
    }

    public enum _actionCesidi
    {
        Repair,
        Clean,
        Buy
    }
}
