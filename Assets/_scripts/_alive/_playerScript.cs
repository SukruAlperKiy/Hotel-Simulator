using System;
using UnityEngine;

public class _playerScript : MonoBehaviour
{
    private Rigidbody _playerRbHitBox;
    public GameObject _kameraOyuncuBirinci;
    public float _speedHiz = 5f;
    public float _kosuCarpani = 2f;
    public float _mouseHassasiyet = 1f;
    public bool _kontrolleriKapat = false;
    public bool _mouseSabitlenmeDurumu = true; 
    public int _cekicCount = 0;
    public int _goldCount = 50000;
    public static _playerScript reff;
    public Transform _playerTransform;
    public float kullanmaSuresi = 0;
    
    /*
    [Header("Ziplama")]
    [SerializeField] private bool _yerde = false;
    [SerializeField] private float _yerdeCheckDistance;
    [SerializeField] private float _tamponCheckDistance = 0.1f;
    */
    /*
    public void Start()
    {
        Debug.Log("Player start icine girdi.");
        _chatBubbleScript._olustur(_playerTransform, new Vector3(3, 3), _chatBubbleScript._iconCesitleri.Yawning, "Hello world.");
        Debug.Log("Player start icinden cikti.");
    }*/
    public void Awake()
    {
        reff = this;
    }

    public void OnTriggerEnter(Collider _dokundugunda)
    {
        if (_dokundugunda.CompareTag("_cekic"))
        {
            _cekicCount++;
            Debug.Log(_cekicCount);
            _dokundugunda.gameObject.SetActive(false);
        }
    }
     public void OnTriggerStay(Collider _insOlur)
    {
        if (_insOlur.CompareTag("_hole") && _cekicCount >= 1)
        {
            if(Input.GetKey(KeyCode.R))
            {
                _cekicCount--;
                _insOlur.gameObject.SetActive(false);
                Debug.Log(_cekicCount);
            }
            else
            {
                Debug.Log("Press R");
            }
        }

    
        if (_insOlur.CompareTag("satisAlani") && _goldCount >= 100)
        {
            if (Input.GetKey(KeyCode.F))
            {
                _levelMasterScript.reff._buyFromtezgah();
            }
        }
    }
    public void _playeriYenidenBaslat()
    {
        _playerRbHitBox = GetComponent<Rigidbody>();

        if(_mouseSabitlenmeDurumu==true){
            Cursor.lockState = CursorLockMode.Locked;
        }
        paraDegistir(0);
        
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.L)){
            _roomManager.reff._rooms[0].hasarTest(); 
        }

        var _playerDirectionYon = Vector3.zero;

        if (!_kontrolleriKapat) {            
            if (Input.GetKey(KeyCode.W)) _playerDirectionYon += transform.forward;
            if (Input.GetKey(KeyCode.S)) _playerDirectionYon += -transform.forward;
            if (Input.GetKey(KeyCode.A)) _playerDirectionYon += -transform.right;
            if (Input.GetKey(KeyCode.D)) _playerDirectionYon += transform.right;
        }

        _playerRbHitBox.velocity = _playerDirectionYon.normalized * _speedHiz * (Input.GetKey(KeyCode.LeftShift) ? _kosuCarpani : 1 );


        if (_mouseSabitlenmeDurumu)
        {

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Debug.DrawRay(ray.origin, ray.direction * 3f, Color.green);

            //Obje Interfaces
            if (Physics.Raycast(ray, out RaycastHit hit, 3f))
            {
                GameObject hedefObje = hit.collider.gameObject;

                IUiMetin iUiMetin = hedefObje.GetComponentInParent<IUiMetin>();
                if (iUiMetin != null)
                {
                    anaUi.reff.altMetniGuncelle(iUiMetin.metinGoster());
                }
                else
                {
                    anaUi.reff.altMetniGuncelle("");
                }

                if (Input.GetKey(KeyCode.Mouse0))
                {
                    IKullanma kullanma = hedefObje.GetComponent<IKullanma>();
                    if (kullanma != null)
                    {
                        kullanmaSuresi = kullanma.Kullanma(null, kullanmaSuresi);
                    }
                    else
                    {
                        IKullanmaUst kullanmaUst = hedefObje.GetComponentInParent<IKullanmaUst>();
                        if (kullanmaUst != null)
                        {
                            kullanmaSuresi = kullanmaUst.Kullanma(hedefObje, null, kullanmaSuresi);
                        }
                        else
                        {
                            kullanmaSuresi = 0;
                            anaUi.reff.SifirlaYuvarlakIlerleme();
                        }
                    }
                }
                else
                {
                    kullanmaSuresi = 0;
                    anaUi.reff.SifirlaYuvarlakIlerleme();
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    IEtkilesim etkilesim = hedefObje.GetComponent<IEtkilesim>();
                    if (etkilesim != null)
                    {
                        etkilesim.Etkilesim();
                    }
                    else
                    {
                        IEtkilesimUst etkilesimUst = hedefObje.GetComponentInParent<IEtkilesimUst>();
                        if (etkilesimUst != null)
                        {
                            etkilesimUst.Etkilesim(hedefObje);
                        }
                    }

                }
            }
            else
            {
                kullanmaSuresi = 0;
                anaUi.reff.SifirlaYuvarlakIlerleme();
                anaUi.reff.altMetniGuncelle("");
            }

            //fare
            Quaternion _donusYonX = Quaternion.Euler(0, Input.GetAxis("Mouse X") * _mouseHassasiyet * 100 * Time.fixedDeltaTime, 0);
            _playerRbHitBox.MoveRotation(_playerRbHitBox.rotation * _donusYonX);


            Quaternion _donusYonY = Quaternion.Euler(-Input.GetAxis("Mouse Y") * _mouseHassasiyet * 100 * Time.fixedDeltaTime, 0, 0);

            if (!((_kameraOyuncuBirinci.transform.localRotation.x > 0.70 && _donusYonY.x > 0) || (_kameraOyuncuBirinci.transform.localRotation.x < -0.70 && _donusYonY.x < 0)))
            {
                _kameraOyuncuBirinci.transform.localRotation *= _donusYonY;
            }
        }
        else
        {
            kullanmaSuresi = 0;
            anaUi.reff.SifirlaYuvarlakIlerleme();
            anaUi.reff.altMetniGuncelle("");
        }

        if(_npcMasterScript.reff._npcSirasi!=null && _npcMasterScript.reff._npcSirasi.Count!=0){
            _npcScript enOndekiNpc = _npcMasterScript.reff._npcSirasi[0];
            if (Input.GetKeyDown(KeyCode.P))
            {
                if (enOndekiNpc._npcOdayaYolla0())
                {
                    _levelMasterScript.reff._sellRoom();
                    _npcMasterScript.reff.sonrakiSira();
                }
            }
            
        }
        
        if(Input.GetKeyDown(KeyCode.Tab)){
            if(_mouseSabitlenmeDurumu){
                _FareSabitDurumunuDegistir(false);
            }else{
                _FareSabitDurumunuDegistir(true);
            }
        }
        /*
        _yerdeCheckDistance = (GetComponent<BoxCollider>().size.y / 2) + _tamponCheckDistance;
        if (Input.GetKeyDown(KeyCode.K) && _yerde)
        {
            GetComponent<Rigidbody>().AddForce(transform.up * 30, ForceMode.Impulse);
        }
        RaycastHit _hit;
        if (Physics.Raycast(transform.position, -transform.up, out _hit, _yerdeCheckDistance))
        {
            _yerde = false;
        }
        else
        {
            _yerde = true;
        }*/
    }

    public void kontrolEtkin(bool yeniDurum)
    {
        _kontrolleriKapat = !yeniDurum;
        _mouseSabitlenmeDurumu = yeniDurum;
        anaUi.reff.nokta(yeniDurum);
    }

    void _FareSabitDurumunuDegistir(bool yeniDurum){
        _mouseSabitlenmeDurumu = yeniDurum;
        if(_mouseSabitlenmeDurumu){
            Cursor.lockState = CursorLockMode.Locked;
        }else{
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void paraDegistir(int degisim){
        _goldCount +=degisim;
        anaUi.reff.parayiGuncelle(_goldCount);
    }

    public void oyuncununElindeNeVar(){

    }

}
