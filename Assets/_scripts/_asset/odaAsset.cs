using System.Collections.Generic;
using UnityEngine;

public class OdaAsset : ScriptableObject
{
   public List<OdaBolum> rooms = new();
   public int id = 1;
   public bool baslangictaAktif = false;
   public int kat = 0;
   //Asset sınıfında kurucu metod kullanılamaz
   //Unity asset olusturuken kurucu metodu çağırmadan obje oluşturur
   public void _OdaAsset(int id, int kat){
    this.id = id;
    this.kat = kat;
   }

    

   public bool idKontrol(int i){
        foreach(OdaBolum item in rooms){
            if(item.id == i) return false;
        }
        return true;
   }

    public int bosIdAl(){
        int tId = 0;
        for(int i=0; i<rooms.Count ;i++){
            if(tId==rooms[i].id){
                i=0;
                tId++;
            }
        }
    return tId;}

}

[System.Serializable] //ile oluşturulan objeler assete kaydedilir 
public class OdaBolum
{
    public int id;
    public odaBolumType bolumType = odaBolumType.ana;
    public List<OdaHucre> cells = new();
    
    public OdaBolum(int id, odaBolumType bolumType){
        this.id = id;
        this.bolumType = bolumType; 
    }

    public int HucreIdAl(Vector2 girdi){
        return cells.FindIndex(s => s.x==girdi.x && s.z==girdi.y);
    }

    /*public OdaHucre HucreAl(Vector2 girdi){
        int index = cells.FindIndex(s => s.x==girdi.x && s.z==girdi.y);
        if(index == -1){
            return null;
        }else{
            return cells[index];
        }
    }

    public List<Vector2Int> kenarAl(){
        if(cells == null || cells.Count == 0) return null;
        List<Vector2Int> fnl = new();    


    return fnl;}*/


}

[System.Serializable]
public class OdaHucre{
    public int x;
    public int z; 
    public OdaHucre (int x, int z){
        this.x=x;
        this.z=z;
    }
}



public enum odaBolumType
{
    ana, banyo, otel_bolum
}

public class odaBolumTypeClass{
    public static string[] toString(){
        return  System.Enum.GetNames( typeof( odaBolumType ) );
    }

    public static odaBolumType toType(int i){
        if (System.Enum.IsDefined(typeof(odaBolumType), i))
            return (odaBolumType)i;
    else
            return odaBolumType.ana; 
    }
}
