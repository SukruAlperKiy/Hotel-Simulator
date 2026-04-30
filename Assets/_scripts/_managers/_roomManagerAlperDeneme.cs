using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _roomManagerAlperDeneme : MonoBehaviour
{
    public List<_odaVerileri> _odalar = new();


    public _odaVerileri _odaVerisiAl(int _socialSecurityNumber65049)
    {
        foreach (_odaVerileri odalaraBuIsmiVer in _odalar)
        {
            if (odalaraBuIsmiVer._socialSecurityNumber == _socialSecurityNumber65049)
            {
                return odalaraBuIsmiVer;
                //Debug.Log("Kac kere calisti");
            }
        }
        return null;
    }

    public class _odaVerileri
    {
        public int _socialSecurityNumber, _haller;
        public Vector3 _konum3, _konum4;
        public _odaVerileri(int _socialSecurityNumber65049, Vector3 _Konum3, Vector3 _Konum4)
        {

            this._socialSecurityNumber = _socialSecurityNumber65049;
            this._konum3 = _Konum3;
            this._konum4 = _Konum4;
            _haller = 0;
        }
    }




}
