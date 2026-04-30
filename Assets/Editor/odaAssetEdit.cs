using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System;

//belirtilen sınıf objeye konduğunda kod çalısır
[CustomEditor(typeof(_roomManager))] 
public class odaAssetEdit : Editor //editorden oluştuurlan sınıf sahneye eklenemez
{
    public OtelAsset _secilenOtel; 
    private int secilenDuzenlemeModu = 0; 
    private string[] duzenlemeModlari = {"Oda düzenleme","Otel düzenleme", "-Mobilyalar","Otel bölümleri"};
    private bool hucreDuzenle = false;
    //private bool cokluSecim = false;
    //private Vector2 shiftSecim = Vector2.zero;
    private float secilenKatYukseklik = 0f;
    private List<Color> renks = new() { Color.blue, Color.cyan,
     Color.magenta, Color.green, Color.yellow };
    Color renk = new Color(0 ,0,0, 0.2f);
    private bool silme = false;

    //Oda
    private int secilenOdaIndex = 0;
    private int secilenOdaKat = 0;
    private int intFieldId = 1;
    private bool gosterimiKapat = false;

    //oda secenekleri
    private bool secimOda = false; 
    //Bolum
    private int secilenOdaBolumIndex = 0;
    private int secilenBolum = 0;

    //Otel düzenleme 
    private int secilenOtelDuzenlemeI = 0;
    private string[] otelDuzenlemeSecenek = new string[] {"Yapı","Resepsiyon","Yükseltme"};
    
    //Otel
    private bool insaEtme = false;
    private string[] otelInsaatModlari = new string[] {"Duvar","Zemin"};
    private int secilenOtelInsaat = 0;
    //duvar
    private bool duvarOlusturmaBaslangicSecildi = false;
    private Vector3 duvarOlusturmaBaslangic = new(0,-1,0);
    //zemin
    private List<Vector2Int> zeminListesi = new();

    //yukseltme
    private int secilenYukseltmeI = 0;
    private bool secim = false;
    private bool kaldirilacakAliniyor = false;
    private int aktifEdilecekField = 0;
    private Color renkKirmizi = new (1.0f,0,0,1);
    private Color renkYesil = new(0,1,0,1);
    private Vector3 boxYukseltme = new(0.4f,2,0.4f);

    //kat
    private int secilenKatIndex;
    private string[] katlarListesi = {};

    //mobilya
    private int secilenMobilyaKategori = 0 ;
    private string[] mobilyaKategoriIsim = null;
    private List<AssetList> assetList = new();

    //otel bölümleri
    private int secilenOtelBolumTurI = 0;
    private string[] secilenOtelBolumTurleri = {"koridor","özel"};
    private int koridorI = 0;

    void OnSceneGUI() // sahnede gösterim yapar
    {
        if(_secilenOtel==null) return;
        
        _roomManager holder = (_roomManager)target;

        if(secilenDuzenlemeModu==1){
            switch(secilenOtelDuzenlemeI){
            case 1:
            for(int i=0; i<_secilenOtel.resepsyonKonumlari.Count ;i++){
                Vector2Int a = _secilenOtel.resepsyonKonumlari[i];
                Vector3[] verts = new Vector3[] {
                        new(a.x, 0, a.y),
                        new(a.x + 1, 0, a.y),
                        new(a.x + 1, 0, a.y + 1),
                        new(a.x, 0, a.y + 1)
                };

                if(i==0){
                    renk = new Color(0 ,1,0, 0.2f);
                }else{
                    float tmp = 1f - i%10*0.1f;
                    renk = new Color(tmp ,tmp,tmp, 0.2f);
                }
                Handles.DrawSolidRectangleWithOutline(verts, renk, new Color(0, 0, 0, 0.2f));
            }
            if(hucreDuzenle){
                if(noktaSec(out Vector2Int a, false)){
                    int index = _secilenOtel.resepsyonKonumlari.FindIndex(s => s.x==a.x && s.y==a.y);
                    if(index==-1){
                        _secilenOtel.resepsyonKonumlari.Add(a);
                    }else{
                        _secilenOtel.resepsyonKonumlari.RemoveAt(index);
                    }
                    EditorUtility.SetDirty(_secilenOtel);
                }
            }
                break;
            case 0:
            if(insaEtme && secilenOtelInsaat==0 && noktaSecFloat(out Vector2 aa, true)){ //duvar
                Vector3 nokta = new((int)Math.Round(aa.x),secilenKatYukseklik, (int)Math.Round(aa.y));
                if(duvarOlusturmaBaslangicSecildi){
                    GameObject tmp;
                    if(holder.duvarObje==null){
                        tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    }else{
                        tmp = GameObject.Instantiate(holder.duvarObje);
                    }

                    Undo.RegisterCreatedObjectUndo(tmp, "Duvar Oluştur");
                    float tmpY = _secilenOtel.katYukseklikleri[secilenKatIndex+1];
                    
                    if (duvarOlusturmaBaslangic.x - nokta.x == 0)
                            {
                                tmp.transform.localScale = new(0.2f, tmpY - _secilenOtel.katYukseklikleri[secilenKatIndex], Math.Abs(nokta.z - duvarOlusturmaBaslangic.z));
                                tmp.transform.position = new(nokta.x, tmp.transform.localScale.y / 2 + secilenKatYukseklik, (nokta.z + duvarOlusturmaBaslangic.z) / 2f);
                                if (nokta.z - duvarOlusturmaBaslangic.z > 0)
                                {
                                    tmp.transform.localEulerAngles = new(0, 180, 0);
                                }
                            }
                            else if (duvarOlusturmaBaslangic.z - nokta.z == 0)
                            {
                                tmp.transform.localScale = new(0.2f, tmpY - _secilenOtel.katYukseklikleri[secilenKatIndex], Math.Abs(nokta.x - duvarOlusturmaBaslangic.x));
                                tmp.transform.position = new((nokta.x + duvarOlusturmaBaslangic.x) / 2f, tmp.transform.localScale.y / 2 + secilenKatYukseklik, nokta.z);
                                tmp.transform.localEulerAngles = new(0, nokta.x - duvarOlusturmaBaslangic.x < 0 ? 90 : 270, 0);
                            }
                    if(holder.insatUstObje!=null)
                    tmp.transform.SetParent(holder.insatUstObje.transform);
                    duvarOlusturmaBaslangicSecildi =false;
                }else{
                    duvarOlusturmaBaslangic = nokta;
                    duvarOlusturmaBaslangicSecildi =true;
                }
            }
            else if(secilenOtelInsaat==1){ //zemin
                for(int i=0; i<zeminListesi.Count ;i++){
                    Vector2Int a = zeminListesi[i];
                    Vector3[] verts = new Vector3[] {
                            new(a.x, secilenKatYukseklik, a.y),
                            new(a.x + 1, secilenKatYukseklik, a.y),
                            new(a.x + 1, secilenKatYukseklik, a.y + 1),
                            new(a.x, secilenKatYukseklik, a.y + 1)
                    };
                        renk = new Color(0 ,1,0, 0.2f);
                Handles.DrawSolidRectangleWithOutline(verts, renk, new Color(0, 0, 0, 0.2f));
            }
            if(insaEtme){
                if(noktaSec(out Vector2Int n2, true)){
                    int index = zeminListesi.FindIndex(s => s.x==n2.x && s.y==n2.y);
                    if(index==-1){
                        zeminListesi.Add(n2);
                    }else{
                        zeminListesi.RemoveAt(index);
                    }
                    //EditorUtility.SetDirty(secilenOtel);
                }
            }
            }
            break;

            case 2:
            Handles.color =  renkYesil;
            if(holder.yukseltmeler.Count <= secilenYukseltmeI) return;

            Yukseltme ya = holder.yukseltmeler[secilenYukseltmeI];

            for(int i=0; i<ya.eklenecekObjeler.Count ;i++){
                GameObject eklenen = ya.eklenecekObjeler[i];
                if(eklenen==null){
                    ya.eklenecekObjeler.RemoveAt(i);
                    EditorUtility.SetDirty(_secilenOtel);
                    AssetDatabase.SaveAssets();
                    i--;
                    continue;
                }
                if(!eklenen.TryGetComponent<MeshFilter>(out MeshFilter tmp)) continue;

                Vector3 worldCenter = eklenen.transform.TransformPoint(tmp.sharedMesh.bounds.center);
                //Debug.DrawLine(worldCenter, worldCenter + Vector3.up, Color.red, 5f);
                Handles.DrawWireCube(worldCenter + Vector3.up, boxYukseltme);
            }

            Handles.color = renkKirmizi;
            for(int i=0; i<ya.gizlenecekObjeler.Count ;i++){
                GameObject eklenen = ya.gizlenecekObjeler[i];
                if(eklenen==null){
                    ya.gizlenecekObjeler.RemoveAt(i);
                    EditorUtility.SetDirty(holder);
                    AssetDatabase.SaveAssets();
                    i--;
                    continue;
                }
                if(!eklenen.TryGetComponent<MeshFilter>(out MeshFilter tmp)) continue;

                Vector3 worldCenter = eklenen.transform.TransformPoint(tmp.sharedMesh.bounds.center);
                //Debug.DrawLine(worldCenter, worldCenter + Vector3.up, Color.red, 5f);
                Handles.DrawWireCube(worldCenter + Vector3.up, boxYukseltme);
            }

            if( secim){
                /*string s = "Y" + secilenYukseltmeI;
                Transform t = holder.transform.Find(s);
                if(t==null){
                    GameObject g = new GameObject(s);
                    g.transform.SetParent(holder.transform);
                }*/
                
                if(objeSec(out GameObject obje) && obje.TryGetComponent<MeshFilter>(out var emp) ){
                    List<GameObject> gm2 = kaldirilacakAliniyor ? ya.gizlenecekObjeler : ya.eklenecekObjeler ;
                    int index = gm2.FindIndex(o => o==obje);
                    if(index == -1){
                        gm2.Add(obje); 
                    }else{
                        gm2.RemoveAt(index);
                    }
                    EditorUtility.SetDirty(holder);
                }
            }
            break;

                default:
                break;
            }
        
        return;}
        
        if(secilenDuzenlemeModu==2){

        return;}

        if (secilenDuzenlemeModu==3) {
            cizimYapBolum(_secilenOtel.koridorlar[secilenKatIndex]);

            if (noktaSec(out Vector2Int a, true)) {
                if (koridorI >= _secilenOtel.koridorlar.Count) return;
                OdaBolum bolum = _secilenOtel.koridorlar[koridorI];
                /* if(cokluSecim){
                        if(shiftSecim != null){

                        }else{

                        }
                    }else{*/

                int index = bolum.HucreIdAl(a);
                if (index == -1) {
                    OdaHucre hucre = new(a.x, a.y);
                    bolum.cells.Add(hucre);
                }
                else {
                    bolum.cells.RemoveAt(index);

                }
                EditorUtility.SetDirty(_secilenOtel);
                AssetDatabase.SaveAssets();
                //}
            }
        }

        if (secilenOdaIndex >= _secilenOtel.odaList.Count) return;

        //if(secilenOtel.odaList[secilenOdaIndex].rooms[secilenOdaBolumIndex]==null) return;

        if(secilenDuzenlemeModu != 0) return;

        if(!gosterimiKapat)
        for (int i2=0; i2<_secilenOtel.odaList.Count ;i2++){
            if(_secilenOtel.odaList[i2] == null) continue;
            OdaAsset tmpoda = _secilenOtel.odaList[i2];
            if(tmpoda.kat!=secilenOdaKat) continue;
            for(int i=0; i<tmpoda.rooms.Count ;i++){
                OdaBolum bolum = tmpoda.rooms[i];
                if(bolum == null) continue;
                Color tmp =  i<renks.Count ? renks[i] : Color.green ;

                foreach(OdaHucre cor in bolum.cells ){
                                
                    Vector3[] verts = new Vector3[] {
                        new(cor.x, secilenKatYukseklik, cor.z),
                        new(cor.x + 1, secilenKatYukseklik, cor.z),
                        new(cor.x + 1, secilenKatYukseklik, cor.z + 1),
                        new(cor.x, secilenKatYukseklik, cor.z + 1)
                    };
                    if (i2==secilenOdaIndex)
                        Handles.DrawSolidRectangleWithOutline(verts, new Color(tmp.r,tmp.g,tmp.b, i == secilenOdaBolumIndex ? (secimOda ? 0.1f:0.5f) : 0.1f), new Color(0, 0, 0, 0.2f));
                    else{
                        Handles.DrawSolidRectangleWithOutline(verts, new Color(1,0,0, 0.1f), new Color(1, 0, 0, 0.2f));
                        }
                }
            }
        }

        OdaAsset oda = _secilenOtel.odaList[secilenOdaIndex];
        if(oda==null) return;
        if(oda.rooms.Count==0) return;

        Handles.color = Color.blue;

        odaObjeList objeListR;
        int index2 = holder.odaObjeLists.FindIndex(o => o.odaId==oda.id);
        if(index2 == -1){
            holder.odaObjeLists.Add(new odaObjeList(oda.id));
            objeListR = holder.odaObjeLists[holder.odaObjeLists.Count-1];
        }else{
            objeListR = holder.odaObjeLists[index2];
        }

        if(objeListR != null)
        foreach(GameObject gm in objeListR.objeList){
            if(gm==null){
                continue;
            }
            //if(!gm.TryGetComponent<MeshFilter>(out MeshFilter tmp)) continue;

            //Vector3 worldCenter = gm.transform.TransformPoint(tmp.sharedMesh.bounds.center);
            Handles.DrawWireCube(gm.transform.position + Vector3.up, boxYukseltme);
            
        }

        if(hucreDuzenle){
            /*Event e = Event.current; TODO Coklu secim
            if(e.type == EventType.KeyUp && e.keyCode == KeyCode.LeftShift){
                if(cokluSecim){
                    cokluSecim = false;
                    
                }else{
                    cokluSecim = true;
                }
            }*/
            
            if(noktaSec(out Vector2Int a, true)){
                OdaBolum bolum = oda.rooms[secilenOdaBolumIndex];
               /* if(cokluSecim){
                    if(shiftSecim != null){

                    }else{

                    }
                }else{*/
                    int index = bolum.HucreIdAl(a);
                    if(index == -1){
                        OdaHucre hucre = new(a.x, a.y);
                        bolum.cells.Add(hucre);
                    }else{
                        bolum.cells.RemoveAt(index);
                        
                    }
                    EditorUtility.SetDirty(oda);
                    AssetDatabase.SaveAssets();
                //}
            }
        }
        else if(secimOda && objeListR!=null && mobilyaSec(out GameObject go)){
            int index = objeListR.objeList.FindIndex(o => o==go);
            if(index == -1){
                objeListR.objeList.Add(go);
            }else{
                objeListR.objeList.RemoveAt(index);
            }
        }
    }


    //----------


    public bool objeSec(out GameObject obje){
        obje = null;
        Event e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 0){
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            e.Use(); 
            if (Physics.Raycast(ray, out RaycastHit hit)){
                obje = hit.collider.gameObject;
            }
        }
        if(obje!=null) return true;
    return false;}

    public bool mobilyaSec(out GameObject mo){
        mo = null;
        if(objeSec(out GameObject obje)){
            mobilyaTemel etkilesimUst = obje.GetComponentInParent<mobilyaTemel>();
            if(etkilesimUst!=null){
                mo = etkilesimUst.gameObject;
            }
        }
    return mo != null;}

    public bool noktaSec(out Vector2Int nokta, bool katAl){
        Event e = Event.current;

        if(e.type == EventType.MouseDown&& e.button==0){
            secilenKatYukseklik = _secilenOtel.katYukseklikleri[secilenKatIndex];
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition); // fare pozisyonundan ışın yönü
            Plane plane = new Plane(Vector3.up, new Vector3(0, katAl ? secilenKatYukseklik : 0,0)); // sanal düzlem
            e.Use();
            if (plane.Raycast(ray, out float enter)){ //ışın atar ve sanal düzleme çarpıyorsa uzaklığı verir
                Vector3 hitPoint = ray.GetPoint(enter); // yön ve uzaklık verisi ile farenin gösterdiği konum bulunur
                    
                int x = Mathf.FloorToInt(hitPoint.x);
                int z = Mathf.FloorToInt(hitPoint.z);
                nokta = new (x,z);
                return true;
            }
             //hücreler seçilirken farenin başka bir obje seçmesini engeller   
        }    
    nokta = new Vector2Int(0,0);
    return false;}

    public bool noktaSecFloat(out Vector2 nokta, bool katAl){
        Event e = Event.current;

        if(e.type == EventType.MouseDown&& e.button==0){
            secilenKatYukseklik = _secilenOtel.katYukseklikleri[secilenKatIndex];
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition); // fare pozisyonundan ışın yönü
            Plane plane = new Plane(Vector3.up, new Vector3(0, katAl ? secilenKatYukseklik : 0,0)); // sanal düzlem
            e.Use();
            if (plane.Raycast(ray, out float enter)){ //ışın atar ve sanal düzleme çarpıyorsa uzaklığı verir
                Vector3 hitPoint = ray.GetPoint(enter); // yön ve uzaklık verisi ile farenin gösterdiği konum bulunur
                nokta = new (hitPoint.x,hitPoint.z);
                return true;
            }
             //hücreler seçilirken farenin başka bir obje seçmesini engeller   
        }    
    nokta = new Vector2Int(0,0);
    return false;}

    public void katListesiYenile() {
        if (katlarListesi.Length != _secilenOtel.katYukseklikleri.Count-1)
        {
            katlarListesi = new string[_secilenOtel.katYukseklikleri.Count];
            for (int i = 0; i < _secilenOtel.katYukseklikleri.Count - 1; i++)
            {
                katlarListesi[i] = "Kat: " + i + ".  Taban: " + _secilenOtel.katYukseklikleri[i] +
                 " Yükseklik: " + (_secilenOtel.katYukseklikleri[i + 1] - _secilenOtel.katYukseklikleri[i]);
            }
        }
    }

    public void cizimYapBolum(OdaBolum bolum) {
        if(bolum == null) return;
        Color tmp = Color.green ;

        foreach(OdaHucre cor in bolum.cells ){
                        
            Vector3[] verts = new Vector3[] {
                new(cor.x, secilenKatYukseklik, cor.z),
                new(cor.x + 1, secilenKatYukseklik, cor.z),
                new(cor.x + 1, secilenKatYukseklik, cor.z + 1),
                new(cor.x, secilenKatYukseklik, cor.z + 1)
            };

            Handles.DrawSolidRectangleWithOutline(verts, new Color(tmp.r,tmp.g,tmp.b, 0.5f), new Color(0, 0, 0, 0.2f));
        }
    }
        

    public override void OnInspectorGUI() //sağ paneli değiştirir
    {
        DrawDefaultInspector(); //Panelin çalıştığı sınıfta vasraylıan gösterim yapar

        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        _roomManager holder = (_roomManager)target; //target odaAssetTutucu'u belirtir
        _secilenOtel = holder.otel_asset;

        katListesiYenile();

        if (_secilenOtel != null) {
            EditorGUILayout.BeginHorizontal();
            secilenDuzenlemeModu = EditorGUILayout.Popup(secilenDuzenlemeModu, duzenlemeModlari);
            hucreDuzenle = GUILayout.Toggle(hucreDuzenle, "Hücre düzenleme");
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

            if (_secilenOtel.katYukseklikleri.Count < 2) {
                EditorGUILayout.HelpBox("Seçilen otel assetinde girişte dahil en az iki kat yüksekliği girilmeli.", MessageType.Warning);
                return;
            }

            switch (secilenDuzenlemeModu) {
                case 0:
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Oda düzenleme", EditorStyles.boldLabel);
                    silme = GUILayout.Toggle(silme, "Silme ayarı");
                    EditorGUILayout.EndHorizontal();

                    EditorGUILayout.BeginHorizontal();
                    //EditorGUILayout.LabelField("Kat:");
                    secilenKatIndex = EditorGUILayout.Popup(secilenKatIndex, katlarListesi);
                    if (GUILayout.Button("Oda ekle")) {
                        _secilenOtel.odaList.Add(yeniOda(secilenKatIndex));
                        secilenOdaIndex = _secilenOtel.odaList.Count - 1;
                        EditorUtility.SetDirty(_secilenOtel);
                        AssetDatabase.SaveAssets();
                    }
                    EditorGUILayout.EndHorizontal();

                    EditorGUILayout.Space(5);

                    if (_secilenOtel.odaList.Count != 0) {
                        string[] odaAdlari = new string[_secilenOtel.odaList.Count];
                        for (int i = 0; i < odaAdlari.Length; i++) {
                            //if(secilenOtel.odaList[i].id == secilenOdaIndex)
                            odaAdlari[i] = _secilenOtel.odaList[i] != null ? "Kat: " + _secilenOtel.odaList[i].kat + "   ID:" + _secilenOtel.odaList[i].id : "hata";
                        }

                        EditorGUILayout.BeginHorizontal();
                        secilenOdaIndex = EditorGUILayout.Popup(secilenOdaIndex, odaAdlari);
                        if (_secilenOtel.odaList[secilenOdaIndex] != null) {
                            OdaAsset oda = _secilenOtel.odaList[secilenOdaIndex];

                            secilenKatYukseklik = _secilenOtel.katYukseklikleri[oda.kat];
                            secilenOdaKat = oda.kat;

                            if (silme && GUILayout.Button("Oda sil    ")) {
                                _secilenOtel.odaList.RemoveAt(secilenOdaIndex);
                                if (secilenOdaIndex != 0) secilenOdaIndex--;
                                EditorUtility.SetDirty(_secilenOtel); //Yapılan değişiklikleri otel assetine kayıt eder
                                AssetDatabase.SaveAssets();
                            }
                            EditorGUILayout.EndHorizontal();


                            // EditorGUILayout.HelpBox("ID: "+oda.id + " Kat: " + oda.kat+"\nBolum sayısı: "+ oda.rooms.Count ,MessageType.Info);

                            EditorGUILayout.BeginHorizontal();
                            intFieldId = EditorGUILayout.IntSlider("ID: ", intFieldId, 1, 99);
                            if (GUILayout.Button("Güncelle")) {
                                if (_secilenOtel.odaIdKontrol(intFieldId + (oda.kat * 100))) {
                                    oda.id = intFieldId + (oda.kat * 100);
                                }
                                EditorUtility.SetDirty(oda);
                                AssetDatabase.SaveAssets();
                            }
                            EditorGUILayout.EndHorizontal();

                            //

                            //odaDuzenlemeI = EditorGUILayout.Popup(odaDuzenlemeI,odaDuzenlemeSecenek);
                            EditorGUILayout.Space(5);

                            /*switch(odaDuzenlemeI){
                                case 0 :*/

                            if (oda.rooms.Count != 0) {
                                EditorGUILayout.BeginHorizontal();
                                secilenBolum = EditorGUILayout.Popup(secilenBolum, odaBolumTypeClass.toString());

                                if (GUILayout.Button("Bölüm ekle")) {
                                    oda.rooms.Add(new OdaBolum(oda.bosIdAl(), odaBolumTypeClass.toType(secilenBolum)));
                                    secilenOdaBolumIndex = oda.rooms.Count - 1;
                                    EditorUtility.SetDirty(oda);
                                    AssetDatabase.SaveAssets();
                                }
                                EditorGUILayout.EndHorizontal();


                                string[] odaBolumleriAdlari = new string[oda.rooms.Count];
                                for (int i = 0; i < oda.rooms.Count; i++) {
                                    odaBolumleriAdlari[i] = "Bölüm türü: " + oda.rooms[i].bolumType + " - ID: " + oda.rooms[i].id;
                                }
                                EditorGUILayout.BeginHorizontal();
                                secilenOdaBolumIndex = EditorGUILayout.Popup(secilenOdaBolumIndex, odaBolumleriAdlari);

                                if (secilenOdaBolumIndex >= oda.rooms.Count) {
                                    secilenOdaBolumIndex = oda.rooms.Count - 1;
                                }

                                if (silme && GUILayout.Button("Bölüm sil    ")) {
                                    oda.rooms.RemoveAt(secilenOdaBolumIndex);
                                    if (secilenOdaBolumIndex != 0) secilenOdaBolumIndex--;
                                    EditorUtility.SetDirty(oda); //Yapılan değişiklikleri otel assetine kayıt eder
                                    AssetDatabase.SaveAssets();
                                }
                                EditorGUILayout.EndHorizontal();

                                EditorGUILayout.BeginHorizontal();
                                oda.baslangictaAktif = GUILayout.Toggle(oda.baslangictaAktif, "Baslangıçta aktif");
                                gosterimiKapat = GUILayout.Toggle(gosterimiKapat, "Oda gösterimini kapat");
                                EditorGUILayout.EndHorizontal();

                                EditorGUILayout.Space(5);
                                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

                                EditorGUILayout.BeginHorizontal();
                                secimOda = GUILayout.Toggle(secimOda, "Obje seç");
                                if (silme && GUILayout.Button("Sıfırla")) {
                                    //objeListR.objeList.Clear();
                                }
                                EditorGUILayout.EndHorizontal();

                                /*if(oda.odaPrefab == null){
                                    EditorGUILayout.HelpBox("Prefab atanmamış", MessageType.Warning);
                                }else{

                                }*/


                            }
                            else {
                                EditorGUILayout.HelpBox("Oda bölmesi yok.", MessageType.Info);
                                if (GUILayout.Button("Yeni bölme oluştur")) {
                                    oda.rooms.Add(new OdaBolum(oda.bosIdAl(), odaBolumType.ana));
                                    EditorUtility.SetDirty(oda);
                                    AssetDatabase.SaveAssets();
                                }
                            }
                            break;
                            /*case 1:

                            break;
                                default:
                                break;
                            }*/

                        }
                        else {
                            EditorGUILayout.EndHorizontal();
                            EditorGUILayout.HelpBox("Oda kaydını içeren asset silinmiş veya yeri değiştirilmiş.", MessageType.Error);
                            if (GUILayout.Button("Oda kaydını sil")) {
                                _secilenOtel.odaList.RemoveAt(secilenOdaIndex);
                                EditorUtility.SetDirty(_secilenOtel); //Yapılan değişiklikleri otel assetine kayıt eder
                                AssetDatabase.SaveAssets();
                            }
                        }

                    }
                    else {
                        EditorGUILayout.HelpBox("Oda yok.", MessageType.Info);
                        /*if(GUILayout.Button("Yeni oda oluştur")){
                            secilenOtel.odaList.Add(yeniOda(secilenKatIndex));
                             EditorUtility.SetDirty(secilenOtel); //Yapılan değişiklikleri otel assetine kayıt eder
                             AssetDatabase.SaveAssets();
                        }*/
                    }
                    break;

                case 1:
                    secilenOtelDuzenlemeI = EditorGUILayout.Popup(secilenOtelDuzenlemeI, otelDuzenlemeSecenek);
                    switch (secilenOtelDuzenlemeI) {
                        case 1:
                            _secilenOtel.resepsyonKonumlari ??= new();
                            if (_secilenOtel.resepsyonKonumlari.Count != 0) {
                                EditorGUILayout.HelpBox("Resepsyon konumları atanmış. Sıra sayısı: " + _secilenOtel.resepsyonKonumlari.Count, MessageType.Info);
                                if (GUILayout.Button("Sıfırla") && hucreDuzenle) {
                                    while (_secilenOtel.resepsyonKonumlari.Count != 0) {
                                        _secilenOtel.resepsyonKonumlari.RemoveAt(0);
                                    }
                                }
                            }
                            else {
                                EditorGUILayout.HelpBox("Resepsyon konumları atanmamış", MessageType.Warning);
                            }
                            break;
                        case 0:
                            secilenKatIndex = EditorGUILayout.Popup(secilenKatIndex, katlarListesi);
                            EditorGUILayout.BeginHorizontal();
                            insaEtme = EditorGUILayout.Toggle("İnsaat etme", insaEtme);
                            secilenOtelInsaat = EditorGUILayout.Popup(secilenOtelInsaat, otelInsaatModlari);
                            EditorGUILayout.EndHorizontal();

                            if (secilenOtelInsaat == 0) {
                                EditorGUILayout.HelpBox("Oda duvarları saatin tersi seklinde yerleştirilmeli", MessageType.Info);
                            }

                            if (secilenOtelInsaat == 1 && GUILayout.Button("Zemin oluştur")) {
                                if (zeminListesi.Count != 0) {
                                    _roomManager.planeMesh(zeminListesi, secilenKatIndex, _secilenOtel, holder.insatUstObje);
                                    zeminListesi.Clear();
                                }
                            }
                            break;

                        case 2:
                            string[] yukseltmeIsimleri = new string[holder.yukseltmeler.Count];
                            for (int i = 0; i < yukseltmeIsimleri.Length; i++) {
                                if (holder.yukseltmeler[i] != null) {
                                    yukseltmeIsimleri[i] = " ID: " + holder.yukseltmeler[i].id;
                                }
                                else {
                                    yukseltmeIsimleri[i] = "hata";
                                }
                            }

                            EditorGUILayout.BeginHorizontal();
                            if (yukseltmeIsimleri.Length != 0) {
                                secilenYukseltmeI = EditorGUILayout.Popup(secilenYukseltmeI, yukseltmeIsimleri);
                            }
                            if (GUILayout.Button("Ekle")) {
                                int fnl = 1;
                                for (int i = 0; i < holder.yukseltmeler.Count; i++) {
                                    if (holder.yukseltmeler[i].id == fnl) {
                                        fnl++;
                                        i = 0;
                                    }
                                }
                                Undo.RecordObject(target, "YukseltmeAsset Ekle");
                                holder.yukseltmeler.Add(new Yukseltme(fnl, 0));
                                EditorUtility.SetDirty(holder);
                                EditorUtility.SetDirty(_secilenOtel); //Yapılan değişiklikleri otel assetine kayıt eder
                                AssetDatabase.SaveAssets();
                                return;
                            }
                            EditorGUILayout.EndHorizontal();

                            EditorGUILayout.Space(10);

                            if (yukseltmeIsimleri.Length != 0) {
                                EditorGUILayout.BeginHorizontal();
                                secim = GUILayout.Toggle(secim, "Obje seç");
                                if (kaldirilacakAliniyor) {
                                    if (GUILayout.Button("Gizlenecekler seçiliyor")) {
                                        kaldirilacakAliniyor = false;
                                    }
                                }
                                else {
                                    if (GUILayout.Button("Eklenecekler seçiliyor")) {
                                        kaldirilacakAliniyor = true;
                                    }
                                }
                                EditorGUILayout.EndHorizontal();

                                EditorGUILayout.Space(10);
                                Yukseltme ya = holder.yukseltmeler[secilenYukseltmeI];
                                aktifEdilecekField = EditorGUILayout.IntField(aktifEdilecekField);

                                string list = "Aktif edilecek Idler:";
                                foreach (int i3 in ya.aktifEdilecekYukseltmelerId) {
                                    list += " " + i3;
                                }

                                EditorGUILayout.BeginHorizontal();
                                EditorGUILayout.HelpBox(list, MessageType.None);
                                if (GUILayout.Button("Ekle/Çıkar")) {
                                    int tmp = ya.aktifEdilecekYukseltmelerId.FindIndex(s => s == aktifEdilecekField);
                                    if (tmp == -1) {
                                        ya.aktifEdilecekYukseltmelerId.Add(aktifEdilecekField);
                                    }
                                    else {
                                        ya.aktifEdilecekYukseltmelerId.RemoveAt(tmp);
                                    }
                                    Undo.RecordObject(holder, "Yükseltme Güncellemesi");
                                    EditorUtility.SetDirty(holder); //Yapılan değişiklikleri otel assetine kayıt eder
                                }
                                EditorGUILayout.EndHorizontal();



                                string listOda = "Aktif edilecek odalar: ";
                                foreach (int i3 in ya.aktifEdilecekOdalar) {
                                    listOda += " " + i3;
                                }
                                EditorGUILayout.BeginHorizontal();
                                EditorGUILayout.HelpBox(listOda, MessageType.None);
                                if (GUILayout.Button("Ekle/Çıkar")) {
                                    int tmp = ya.aktifEdilecekOdalar.FindIndex(s => s == aktifEdilecekField);
                                    if (tmp == -1) {
                                        ya.aktifEdilecekOdalar.Add(aktifEdilecekField);
                                    }
                                    else {
                                        ya.aktifEdilecekOdalar.RemoveAt(tmp);
                                    }
                                    EditorUtility.SetDirty(holder); //Yapılan değişiklikleri otel assetine kayıt eder
                                    AssetDatabase.SaveAssets();
                                }
                                EditorGUILayout.EndHorizontal();

                                if (holder.yukseltmeler.Count != 0) {
                                    if (secilenYukseltmeI >= holder.yukseltmeler.Count) {
                                        secilenYukseltmeI = holder.yukseltmeler.Count - 1;
                                    }

                                    EditorGUILayout.Space(10);

                                    /*EditorGUILayout.BeginHorizontal();
                                    if(GUILayout.Button("Güncelle")){
                                        ya.eklenecekObjeler.Clear();
                                        ya.gizlenecekObjeler.Clear();
                                        foreach(GameObject eklen in eklenecekObjeler){
                                            //eklen.SetActive(false);
                                            ya.eklenecekObjeler.Add(eklen);
                                        }
                                        foreach(GameObject giz in silinecekObjeler){
                                            ya.gizlenecekObjeler.Add(giz);
                                        }
                                        EditorUtility.SetDirty(secilenOtel); //Yapılan değişiklikleri otel assetine kayıt eder
                                        AssetDatabase.SaveAssets();
                                    }
                                    if(GUILayout.Button("Verileri al")){
                                        eklenecekObjeler.Clear();
                                        silinecekObjeler.Clear();
                                        foreach(GameObject eklen in  ya.eklenecekObjeler){
                                            eklenecekObjeler.Add(eklen);
                                        }
                                        foreach(GameObject giz in ya.gizlenecekObjeler){
                                            silinecekObjeler.Add(giz);
                                        }
                                    }
                                    EditorGUILayout.EndHorizontal();*/

                                    /*EditorGUILayout.HelpBox("Seçilen objeler. Eklenecek: " + 
                                    ya.eklenecekObjeler.Count + " Gizlenecek: "+ ya.gizlenecekObjeler.Count,MessageType.Info);
                                    if(GUILayout.Button("Seçimleri sıfırla")){
                                        ya.eklenecekObjeler.Clear();
                                        ya.gizlenecekObjeler.Clear();
                                        EditorUtility.SetDirty(_secilenOtel); //Yapılan değişiklikleri otel assetine kayıt eder
                                        AssetDatabase.SaveAssets();
                                    }*/
                                }
                            }

                            break;
                        default:
                            break;
                    }
                    break;

                case 2:
                    if (holder == null) return;
                    if (mobilyaKategoriIsim == null || assetList == null || assetList.Count != mobilyaKategoriIsim.Length)
                        kategoriAl();

                    EditorGUILayout.BeginHorizontal();
                    if (mobilyaKategoriIsim.Length != 0 || assetList.Count != 0) {
                        secilenMobilyaKategori = EditorGUILayout.Popup(secilenMobilyaKategori, mobilyaKategoriIsim);
                        if (GUILayout.Button("Yenile")) {
                            kategoriAl();
                            return;
                        }
                    }
                    else {
                        EditorGUILayout.HelpBox("Kategori yok", MessageType.Info);
                        if (GUILayout.Button("Yenile"))
                            kategoriAl();
                        return;
                    }
                    EditorGUILayout.EndHorizontal();

                    foreach (GameObject prefab in assetList[secilenMobilyaKategori].assetListesi) {
                        if (prefab != null) {

                            Texture2D preview = AssetPreview.GetAssetPreview(prefab);
                            if (preview == null)
                                preview = AssetPreview.GetMiniThumbnail(prefab);

                            GUILayout.BeginHorizontal();
                            Rect rect = GUILayoutUtility.GetRect(80, 80);
                            GUI.DrawTexture(rect, preview, ScaleMode.ScaleToFit);

                            GUILayout.Label(prefab.name);
                            GUILayout.EndHorizontal();
                            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition)) {
                                DragAndDrop.PrepareStartDrag();
                                DragAndDrop.objectReferences = new UnityEngine.Object[] { prefab };
                                DragAndDrop.StartDrag("Dragging Prefab");
                                Event.current.Use();
                            }
                        }
                    }
                    break;

                case 3:
                    if (_secilenOtel.koridorlar == null) {
                        _secilenOtel.koridorlar = new();
                    }
                    if (_secilenOtel.koridorlar.Count < _secilenOtel.katYukseklikleri.Count) {
                        while (_secilenOtel.koridorlar.Count < _secilenOtel.katYukseklikleri.Count - 1) {
                            _secilenOtel.koridorlar.Add(new OdaBolum(0, odaBolumType.otel_bolum));
                        }
                    }

                    katListesiYenile();
                    secilenKatIndex = EditorGUILayout.Popup(secilenKatIndex, katlarListesi);

                    break;
                default:
                    break;
            }
        }
        else {
            EditorGUILayout.HelpBox("otelAsset atanmadı.", MessageType.Warning);
        }

    }
 
    public void odaSec(){

    }

    private void kategoriAl(){
        string[] mobilyalarPath = Directory.GetDirectories(_roomManager.prefabPath);
        if(mobilyalarPath == null){
            mobilyaKategoriIsim = new string[0];
            return;
        }

        assetList.Clear();
        
        foreach(string s in mobilyalarPath){
            if(s == null) continue;
            AssetList tmp = new AssetList(Path.GetFileName(s));
            assetList.Add(tmp);

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { _roomManager.prefabPath+"/"+tmp.name });
            foreach(string guid in guids){
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

                if(prefab != null){
                    tmp.Ekle(prefab);
                }
            }
        }

        mobilyaKategoriIsim = new string[assetList.Count];
        for(int i = 0; i<mobilyaKategoriIsim.Length ;i++){
            mobilyaKategoriIsim[i] = assetList[i].name;
        }

        if(secilenMobilyaKategori > mobilyaKategoriIsim.Length) secilenMobilyaKategori = 0;
    } 

    public OdaAsset yeniOda(int kat){
        if(_secilenOtel == null) return null;
        OdaAsset yeniOda = ScriptableObject.CreateInstance<OdaAsset>(); //Yeni asset oluşturur
        yeniOda._OdaAsset(_secilenOtel.bosIdAl(kat),kat);
        yeniOda.rooms.Add(new OdaBolum(yeniOda.bosIdAl(), odaBolumType.ana));
        System.IO.Directory.CreateDirectory("Assets/otelBilgileri/" + _secilenOtel.otelKayitKlasoru);
        //Oluşturulan asseti projeye ekler
        AssetDatabase.CreateAsset(yeniOda, "Assets/otelBilgileri/" + _secilenOtel.otelKayitKlasoru + "/oda"+yeniOda.kat +"-"+ _secilenOtel.toplamOdaId++ +".asset");
        //eklenen projeyi kayıt eder.
        AssetDatabase.SaveAssets();
        
        return yeniOda;
    }

}
