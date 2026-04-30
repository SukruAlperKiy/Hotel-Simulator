using UnityEngine;

public class KapiCift : mobilyaTemel, IEtkilesimUst
{
    [Header("Kapı")]
    public GameObject sol;
    public GameObject sag;
    private bool durum = false;
    public void Etkilesim(GameObject gameObject)
    {
        if(sol != null && sag!=null){
            if(durum){
                sol.transform.localEulerAngles = new (0,-180,0);
                sag.transform.localEulerAngles = new (0,0,0);
                durum = false;
            }
            else{
                sol.transform.localEulerAngles = new (0,90,0);
                sag.transform.localEulerAngles = new (0,90,0);
                durum = true;
            }
        }
    }
}
