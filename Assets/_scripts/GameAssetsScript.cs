using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAssetsScript : MonoBehaviour
{
    private static GameAssetsScript _GameAssetsMaster;

    public static GameAssetsScript _i
    {
        get
        {
        //  bossa
            if (_GameAssetsMaster == null)
            {
                //  bu scripte referans yaptik. Olustur. Resources Unity kodu
                _GameAssetsMaster = Instantiate(Resources.Load<GameAssetsScript>("GameAssets"))/* as GameObject).GetComponent<GameAssetsScript>()*/;
            }

            return _GameAssetsMaster;
        }
    }
//  ChatBubble'yi prefab yapiyoruz isterdigimiz gibi cagirabilmek icin.
//  buraya istedigin kadar ekleyebiliyorsun.
    public Transform _chatBubblePrefab;
//           .
//           .
//           .

}
