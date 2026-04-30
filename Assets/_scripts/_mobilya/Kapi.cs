using UnityEngine;

public class Kapi : mobilyaTemel, IEtkilesimUst
{
    [Header("Kapi")]
    public GameObject merkez;
    private bool durum = false;
    public void Etkilesim(GameObject gameObject)
    {
        if(merkez != null){
            if(durum){
                merkez.transform.localEulerAngles = new (0,0,0);
                durum = false;
            }
            else{
                merkez.transform.localEulerAngles = new (0,90,0);
                durum = true;
            }
        }
    }
}
