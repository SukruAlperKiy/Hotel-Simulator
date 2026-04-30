using UnityEngine;

public class KapiOtomatik : mobilyaTemel {
    [Header("Kapı")]
    public GameObject sol;
    public GameObject sag;
    private int colSayisi = 0;

    void OnTriggerEnter(Collider collision) {
        if (colSayisi == 0 && sol != null && sag != null) {
            sol.transform.localPosition = new(-0.5f, 1.5f, 0);
            sag.transform.localPosition = new(-0.5f, 1.5f, 0);
        }
        colSayisi++;
        Debug.Log(colSayisi);
    }

    void  OnTriggerExit(Collider collision) {
        colSayisi--;
        if (colSayisi == 0 && sol != null && sag != null) {
            sol.transform.localPosition = new(1.05f, 1.5f, 0);
            sag.transform.localPosition = new(1.05f, 1.5f, 0);
        }
    }

}
