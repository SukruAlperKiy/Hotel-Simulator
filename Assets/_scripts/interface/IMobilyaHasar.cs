using UnityEngine;

//TODO Hasar interface yerine override 
public interface IMobilyaHasar //Hasar alacak ve tamir edilebilecek objeler için. 
{
    //Objenin durumunu verir.
    public bool HasarliMi(); 

    //Objeyi hasarlı isaretler.
    public void HasarliYap(); 
    //Oyuncu tamir etkilesimine girince tetiklencek. Gerekli sartlar sağlanmıyorsa (elindeki esya vs.) tamir etmeyecek.
    public bool OyuncuTamir();
    //Tetiklenince obje tamir olacak.
    public void Tamir();
}