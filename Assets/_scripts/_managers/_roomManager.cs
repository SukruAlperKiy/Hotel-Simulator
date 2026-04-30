using System.Collections.Generic;
using UnityEngine;

public class _roomManager : MonoBehaviour
{
    public List<_roomData> _rooms = new();
    public OtelAsset otel_asset;
    [HideInInspector]
    public List<int> yapilanYukseltmeler = new();
    [HideInInspector]
    public List<int> aktifYukseltmeler = new();
    [HideInInspector]
    public int kat=0;
    [HideInInspector]
    public List<Yukseltme> yukseltmeler = new();
    [HideInInspector]
    public List<odaObjeList> odaObjeLists = new();
    public GameObject insatUstObje;
    public GameObject duvarObje;
    
    public static string prefabPath = "Assets/_prefabs/mobilya";

    public static _roomManager reff;

    //public Material d;

    void Awake() {
        reff = this; 
    }

    public void _Start()
    { 
        if(otel_asset!=null){
            foreach(OdaAsset odaAsset in otel_asset.odaList){
                if(odaAsset!=null){
                    if(odaAsset.rooms.Count!=0 && odaAsset.rooms[0]!=null && odaAsset.rooms[0].cells.Count != 0){
                        _roomData rm = new _roomData(odaAsset);
                        _rooms.Add(rm);

                        int index = odaObjeLists.FindIndex(s => s.odaId == rm.id);
                        if(index!=-1){
                            foreach(GameObject go in  odaObjeLists[index].objeList){
                                rm.odaObjelerRt.Add(go);
                            }
                        }
                    }else{
                        Debug.Log(odaAsset.id + " boş.");
                    }
                }
            }
            foreach(_roomData rm in _rooms){
                if(rm.odaAsset.baslangictaAktif == true){
                    rm.aktifEt();
                }
            }/*
            foreach(int id in otel_asset.baslangictaAktifYukseltmeler){
                aktifYukseltmeler.Add(id);
            }*/
            aktifYukseltmeler.Add(1);
            yukseltmeBaslat();
        }else{
            Debug.LogError("Otel asseti roommanager'da belirtilmemiş.");
        }
    }

    //Yükseltme
    

   public static void planeMesh(List<Vector2Int> listt, int kat, OtelAsset otelAsset, GameObject ustObje){
        if (otelAsset.katYukseklikleri.Count <= kat)
        {
            Debug.LogError("Hata, olmayan kat girildi.");
            return;
        }
        List<Vector3> noktalar = new List<Vector3>();
        List<int> baglantilar = new List<int>();
        foreach(Vector2Int n in listt){
                int index = noktalar.Count;
                
                /*  3-2
                    0-1*/ //Noktaların listeye eklenme sırası bir sebepten böyle olmalı
                Vector3 tmp = new Vector3(n.x, otelAsset.katYukseklikleri[kat], n.y); // ucgenlerin konumları
                noktalar.Add(tmp);
                noktalar.Add(tmp + Vector3.right);
                noktalar.Add(tmp + new Vector3(1,0,1));
                noktalar.Add(tmp + Vector3.forward);

                //Saat yönününde yukarı, tersinde assağı plane 
                baglantilar.Add(index + 2);
                baglantilar.Add(index + 1);
                baglantilar.Add(index); //ucgenlerin nasıl birleseceği, noktalardaki indexler

                baglantilar.Add(index);
                baglantilar.Add(index + 3);
                baglantilar.Add(index + 2);
            }
        Mesh mesh = new Mesh();
        mesh.name = "GridMesh";
        // Plane mesh üçgenlerin birleşmesinden olusur. Noktalarda konumlar, baglantılarda üçerli birlesme bilgileri 
        mesh.vertices = noktalar.ToArray();
        mesh.triangles = baglantilar.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject a = new GameObject("Zemin_");
        MeshFilter filter = a.AddComponent<MeshFilter>();
        MeshCollider mcol = a.AddComponent<MeshCollider>();
        mcol.sharedMesh = mesh;
        filter.sharedMesh = mesh;

        MeshRenderer renderer = a.AddComponent<MeshRenderer>();

        renderer.material  = new Material(Shader.Find("Standard"));
        if(ustObje!=null)    
        a.transform.SetParent(ustObje.transform);
   }

    public bool yukseltmeYapOyuncu(int id){
        if(aktifYukseltmeler.Count==0 || aktifYukseltmeler.FindIndex(s => id==s) == -1){
            return false;
        }
        Yukseltme y = yukseltmeAl(id);
        if(y!=null && _playerScript.reff._goldCount>=y.ucret){
            _playerScript.reff._goldCount -= y.ucret;
            yukseltmeUygula(id);
            return true;
        }
    return false;}

    public int[][] YapilabilecekYukseltmelerListesi(){
        int[][] fnl = new int[aktifYukseltmeler.Count][];
        for(int i=0;i<fnl.Length;i++){
            Yukseltme ya = yukseltmeAl(aktifYukseltmeler[i]);
            if(ya==null){
                fnl[i] = new int[] {-1,0,0,0};    
            }
            fnl[i] = new int[] {ya.id,ya.kat,ya.ucret,ya.aktifEdilecekOdalar.Count};
        }
    return fnl;}

    private Yukseltme yukseltmeAl(int id){
        foreach(Yukseltme yukseltmeAsset in yukseltmeler){
            if(yukseltmeAsset.id == id) return yukseltmeAsset;
        }
    return null;}

    /*public YukseltmeAsset yukseltmeEkle(int kat){
        return new  YukseltmeAsset(YukseltmeIdAl(),kat);
    }*/

    private void yukseltmeUygula(int id){
        Yukseltme y = yukseltmeAl(id);
        if(y!=null){
            foreach(GameObject g1 in y.eklenecekObjeler){
                if(g1!=null) g1.SetActive(true);
            }
            foreach(GameObject g2 in y.gizlenecekObjeler){
                if(g2!=null) g2.SetActive(false);
            }
            foreach(int i in y.aktifEdilecekYukseltmelerId){
                aktifYukseltmeler.Add(i);
            }
            foreach(int i in y.aktifEdilecekOdalar){
                odaObjeGoster(i);
                _roomData rm = _getRoomData(i);
                if(rm!=null) rm.aktifEt();
            }
            yapilanYukseltmeler.Add(id);
            aktifYukseltmeler.Remove(id);
            _npcMasterScript.reff.reffNavMesh.BuildNavMesh();
        }
    } 
    
    private void yukseltmeBaslat(){
        foreach(Yukseltme ya in yukseltmeler){
            foreach(GameObject go in ya.eklenecekObjeler){
                if(go!=null){
                    go.SetActive(false);
                }
            }
            foreach(int i in ya.aktifEdilecekOdalar){
                odaObjeGizle(i);
                _roomData rm = _getRoomData(i);
                if(rm!=null) rm.gizle();
            }
        }
    }

    //----------------Oda
    public _roomData _bosOdaAl(){
        foreach (_roomData roomData in _rooms){
            if(roomData.durum == _roomDurumEnum.bos && roomData.aktif){
                roomData.durumDegistir(_roomDurumEnum.dolu);
                return roomData;
            }
        }
    return null;}

    private void odaObjeGoster(int id){
        int index = odaObjeLists.FindIndex(s => s.odaId == id);
        if(index !=-1){
            foreach(GameObject go in odaObjeLists[index].objeList){
                go.SetActive(true);
            }
        }
    }

    private void odaObjeGizle(int id){
        int index = odaObjeLists.FindIndex(s => s.odaId == id);
        if(index !=-1){
            foreach(GameObject go in odaObjeLists[index].objeList){
                go.SetActive(false);
            }
        }
    }

    public bool OdaBosalt(_roomData _RoomData){
        if(_RoomData != null){
            _RoomData.durumDegistir(_roomDurumEnum.bos);
            return true;
        }else{
            return false;
        }
    }

    public bool OdaBosalt(int id){
        return OdaBosalt(_getRoomData(id));
    }

    public Vector3 resepsiyonKonumAl(int i){
        if(i<0 || i>=otel_asset.resepsyonKonumlari.Count){
            return new Vector3(0,0,0);
        }else{
            return new Vector3(otel_asset.resepsyonKonumlari[i].x + 0.5f, 0 ,  otel_asset.resepsyonKonumlari[i].y + 0.5f );
        }
    }
    public int resepsiyonSiraUzunluğu(){
        return otel_asset.resepsyonKonumlari.Count;
    }

    public _roomData _getRoomData(int id){
        foreach (_roomData roomData in _rooms){
            if(roomData.id == id){
                return roomData;
            }
        }
    return null;}

    //---------
    public Vector3 RastgeleKonum(_roomData roomData){
        return RastgeleKonum(roomData, _rastgeleKonumAmaci.yurume);
    }
    public Vector3 RastgeleKonum(int id){
        return RastgeleKonum(_getRoomData(id), _rastgeleKonumAmaci.yurume);
    }

    private Vector3 RastgeleKonum(int id, _rastgeleKonumAmaci amaci){
        return RastgeleKonum(_getRoomData(id), amaci);
    }
    private Vector3 RastgeleKonum(_roomData roomData, _rastgeleKonumAmaci amaci){
        int randomBolme = UnityEngine.Random.Range(0, roomData.odaAsset.rooms.Count);
        OdaBolum bolum = roomData.odaAsset.rooms[randomBolme];

        if(bolum == null || bolum.cells.Count==0) return new (-1,-1,-1);

        int random = UnityEngine.Random.Range(0, bolum.cells.Count);
        return new Vector3(bolum.cells[random].x+0.5f, otel_asset.katYukseklikleri[roomData.odaAsset.kat] + 0.5f , bolum.cells[random].z+0.5f);
 
    }


}


public class _roomData
{
    public int id, deger;
    public bool aktif = false;
    public _roomDurumEnum durum;
    public OdaAsset odaAsset;
    public List<GameObject> odaObjelerRt = new();

    public _roomData(OdaAsset odaAssetF){
        odaAsset = odaAssetF;
        id = odaAsset.id;
        aktif = odaAsset.baslangictaAktif;
    }

    public void durumDegistir(_roomDurumEnum _RoomDurumEnum){
        durum = _RoomDurumEnum;
    }

    public int _degerDegistir(int degisim){
        deger += degisim;
        return deger;
    }

    //------Mobilya


    public void aktifEt(){
        if(aktif) return;
        aktif=true;
    }

    public void gizle(){
        aktif = false;
    }

    public string toString(){
        return ("id: "+id+". Durum: "+durum);
    }

    public void hasarTest(){
        if(odaObjelerRt[0]!=null){
            IMobilyaHasar a = odaObjelerRt[0].GetComponent<IMobilyaHasar>();
            if(a!=null){
                a.HasarliYap();
            }else{
                Debug.Log("test2");
            }
        }else{
            Debug.Log("hasartest1");
        }
    }
}


//TODO oda hasar kir sistemi
public class _odaHasar{
    Vector3 konum;
    
}

public enum _roomDurumEnum{
    bos, dolu, hazirdegil, hasarli
}

public enum _rastgeleKonumAmaci{
    yurume, duvar, duvarUst, tavan, yer 
}


