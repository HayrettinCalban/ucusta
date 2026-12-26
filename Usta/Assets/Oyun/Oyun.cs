using UnityEngine;
using System;

public partial class Oyun : MonoBehaviour {
    Oda oda=new Oda();
    Ses ses;Sahne sahne;
    KilavuzVeri kilavuz=KilavuzUretici.Uret(0);
    const string PrefAd="usta_ad";
    string odaKod="",adres,oyuncuAd="Usta",gonderilenAd;
    float kopyaT=-10f;
    float x,y,e,sonPoz,sonAdGonder,hassas=2.3f;
    bool ustBak;
    float ustX,ustY=67f,kayitX,kayitY=23f;
    int once=-1,onceTur=-1,gonderilenAdTur=-1,kilavuzTur=-1,sayfa,secim;
    bool kitap,menu,cark,parmak,sesPanel;
    float carkAcT;
    string[] obd;
    bool tablet;
    Vector2 imlec;
    Durum d=>oda.d;
    int rol=>oda.Rol;
    public static string Zaman(float s){int n=Mathf.Max(0,Mathf.CeilToInt(s));return (n/60).ToString("00")+":"+(n%60).ToString("00");}
    void Start(){
        Application.runInBackground=true;QualitySettings.vSyncCount=0;Application.targetFrameRate=90;
        adres=Oda.Adres();sahne=new Sahne();ses=new Ses(gameObject,oda);
        oyuncuAd=Tur.TemizAd(PlayerPrefs.GetString(PrefAd,""));
        if(string.IsNullOrEmpty(oyuncuAd))oyuncuAd=Tur.TemizAd(Environment.UserName);
        if(string.IsNullOrEmpty(oyuncuAd))oyuncuAd="Usta";
        oda.ozel=a=>{
            if(a.tip=="obd"&&rol==1&&tablet)obd=a.metin.Split('|');
            if(a.tip=="seed"&&rol==2){kilavuz=KilavuzUretici.Uret(a.deger);kilavuzTur=a.tur;}
            ses.Al(a);TestSes(a);
        };
        TestBaslat();
    }
    void OnDestroy(){ses?.Mikrofon(false);oda.Kapat();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    void Girdi(string tip,int deger=0)=>oda.Yolla(tip,deger,x,y,e,parmak,kitap:kitap,sayfa:sayfa,ust:ustBak,ux:ustX,uy:ustY,agiz:ses.iletiyor?Mathf.Clamp01(ses.seviye*4.5f):0f);
    void Update(){
        oda.Guncelle();
        int durum=d==null?-1:d.mod;
        if(d!=null)sesPanel=emirSec=false;
        if(once!=durum||onceTur!=(d?.tur??-1)){
            bool lobiyeGirdi=once<0&&durum==0&&test<0&&!oda.TekKisi;
            x=e=0;y=rol==0?31:23;once=durum;onceTur=d?.tur??-1;
            ustBak=false;ustX=0;ustY=67f;
            kitap=menu=cark=parmak=false;kilavuzTur=-1;sayfa=0;
            tablet=false;obd=null;imaSec=1;
            GUIOdak=true;
            if(lobiyeGirdi&&!ses.acik){ses.Yenile();if(ses.cihazlar.Length>0)ses.Mikrofon(true);}
        }
        if(d==null){gonderilenAd=null;gonderilenAdTur=-1;}
        else if(!oda.TekKisi&&oda.ben>=0&&d.mod!=2){
            string hedefAd=Tur.TemizAd(oyuncuAd);
            if(string.IsNullOrEmpty(hedefAd))hedefAd="Oyuncu "+(oda.ben+1);
            if((gonderilenAd!=hedefAd||gonderilenAdTur!=d.tur)&&Time.unscaledTime>=sonAdGonder){
                gonderilenAd=hedefAd;gonderilenAdTur=d.tur;sonAdGonder=Time.unscaledTime+.25f;
                oda.Yolla("ad",metin:hedefAd);
            }
        }
        if(durum==2&&rol==2&&kilavuzTur!=d.tur){
            if(kilavuzTur==-1){kilavuzTur=-2;Girdi("kitapVeri");}
        }
        if(test<0&&durum==2)Kontrol();
        bool kilit=test<0&&durum==2&&!menu;
        Cursor.lockState=kilit?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!kilit;
        bool yaziOdak=(d==null||durum==0)&&GUIUtility.keyboardControl!=0;
        bool ptt=test<0&&!yaziOdak&&Input.GetKey(KeyCode.V);
        if(test<0&&!yaziOdak&&d!=null&&!oda.TekKisi&&Input.GetKeyDown(KeyCode.M))ses.Mikrofon(!ses.acik);
        ses.Guncelle(ptt);
        sahne.ustBak=ustBak&&!kitap&&!tablet&&!cark&&!menu;
        sahne.ustX=ustX;sahne.ustY=ustY;
        sahne.Ciz(d,rol,x,y,e,parmak,kitap,sayfa);
    }
    void OnApplicationFocus(bool focus){
        if(!focus&&test<0&&d!=null&&d.mod==2){menu=true;Birak();}
    }
    void Birak(){
        if(rol==0)Girdi("kes");
        tablet=false;obd=null;
        parmak=cark=false;Girdi("poz");
    }
    void RolDegistir(int hedef){
        if(!oda.TekKisi||rol==hedef||d.mod!=Durum.Oyna)return;
        Birak();
        kitap=false;ustBak=false;ustX=0;ustY=67f;
        oda.TekRol(hedef);
        var kisi=d.kim[oda.ben];
        x=kisi.yatay;y=kisi.dikey;e=0;
        if(hedef==2&&kilavuzTur!=d.tur){kilavuzTur=-2;Girdi("kitapVeri");}
    }
    void UstNisanSenkron(){
        var ray=new Ray(Sahne.UstGoz(rol),Quaternion.Euler(ustY,ustX,0)*Vector3.forward);
        Vector3 pt;
        string h="";
        if(rol==0&&!Input.GetMouseButton(1)){
            h=ServisHedef.BulRay(ray,d.servis.alet!="");
            if(d.servis.Emir&&d.servis.alet==""&&h=="")h=ServisHedef.BulRay(ray,true);
        }else{
            h=ServisHedef.Incele(ray,d.servis);
        }
        if(h!=""&&ServisHedef.MerkezVar(h)){
            pt=ServisHedef.Merkez(h);
        }else{
            pt=ServisHedef.BosHedef(ray,1.08f);
        }
        var delta=pt-Panel.Goz(rol,0);
        x=Mathf.DeltaAngle(Panel.Yon(rol),Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
        y=Mathf.Atan2(-delta.y,new Vector2(delta.x,delta.z).magnitude)*Mathf.Rad2Deg;
        e=0;
    }
    void Kontrol(){
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(cark){cark=false;return;}
            if(tablet||kitap){tablet=kitap=false;return;}
            menu=!menu;Birak();return;
        }
        if(menu)return;
        if(oda.TekKisi&&!cark&&!kitap&&!Input.GetKey(KeyCode.Q)){
            for(int i=0;i<3;i++){
                if(Input.GetKeyDown(KeyCode.Alpha1+i)||Input.GetKeyDown(KeyCode.Keypad1+i)){
                    RolDegistir(i);
                    return;
                }
            }
        }
        float mx=Input.GetAxisRaw("Mouse X"),my=Input.GetAxisRaw("Mouse Y"),scroll=Input.mouseScrollDelta.y;
        if(tablet){
            if(d.servis.adim[2]==7){
                if(Input.GetKeyDown(KeyCode.RightArrow)||scroll>0)imaSec=imaSec%4+1;
                if(Input.GetKeyDown(KeyCode.LeftArrow)||scroll<0)imaSec=(imaSec+2)%4+1;
                if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))Girdi("ima",imaSec);
            }
            if(Input.GetKeyDown(KeyCode.E))tablet=false;
            return;
        }
        if(!kitap&&Input.GetKeyDown(KeyCode.Q)){
            if(cark){
                cark=false;
                return;
            }
            if(rol==0)Girdi("kes");
            parmak=false;cark=true;carkAcT=Time.unscaledTime;imlec=Vector2.zero;secim=0;
            return;
        }
        if(cark){
            imlec=Vector2.ClampMagnitude(imlec+new Vector2(mx,my)*17,140);
            secim=imlec.magnitude>15?1+Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(imlec.x,imlec.y)*Mathf.Rad2Deg+18,360)/36):0;
            for(int i=0;i<10;i++){
                if(Input.GetKeyDown(KeyCode.Alpha0+(i+1)%10)||Input.GetKeyDown(KeyCode.Keypad0+(i+1)%10)){
                    secim=i+1;cark=false;Girdi("jest",secim);return;
                }
            }
            if(Input.GetMouseButtonDown(0)&&secim>0){
                cark=false;Girdi("jest",secim);return;
            }
            if(Input.GetMouseButtonDown(1)){cark=false;return;}
            if(Input.GetKeyUp(KeyCode.Q)&&Time.unscaledTime-carkAcT>.32f){
                cark=false;if(secim>0)Girdi("jest",secim);
            }
        }else{
            if(!kitap&&Input.GetKeyDown(KeyCode.Tab)){
                ustBak=!ustBak;
                if(ustBak){kayitX=x;kayitY=y;ustX=0;ustY=67f;}
                else{x=kayitX;y=kayitY;}
            }
            if(!kitap){
                if(ustBak){
                    ustX=Mathf.DeltaAngle(0,ustX+mx*hassas*.85f);
                    ustY=Mathf.Clamp(ustY-my*hassas*.85f,18f,90f);
                    UstNisanSenkron();
                }else{
                    x=Mathf.Clamp(x+mx*hassas,-128,128);y=Mathf.Clamp(y-my*hassas,-42,84);
                    e=Mathf.MoveTowards(e,Input.GetKey(KeyCode.LeftShift)?1:0,Time.deltaTime*4.5f);
                }
            }
            bool tamir=rol==0;
            parmak=Input.GetMouseButton(1)&&(!tamir||d.servis.alet=="");
            if(tamir){
                if(Input.GetMouseButtonDown(1)&&d.servis.alet!="")Girdi("rafa");
                if(Input.GetMouseButtonUp(0))Girdi("son");
                if(scroll!=0)Girdi("uc",scroll>0?1:-1);
            }
            if(Input.GetKeyDown(KeyCode.E)){
                if(tamir)Girdi("stet");
                if(rol==1){tablet=true;Girdi("oku");return;}
                if(rol==2)kitap=!kitap;
            }
            if(d.servis.Emir&&rol==2&&kitap){
                if(scroll<0||Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))sayfa=(sayfa+1)%10;
                if(scroll>0||Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))sayfa=(sayfa+9)%10;
                for(int i=0;i<10;i++)if(Input.GetKeyDown(KeyCode.Alpha0+i)||Input.GetKeyDown(KeyCode.Keypad0+i))sayfa=i;
            }
            if(!kitap){
                if(Input.GetKeyDown(KeyCode.C))Girdi("cayIc");
                if(Input.GetKeyDown(KeyCode.R))Girdi("cayKaristir");
                if(Input.GetKeyDown(KeyCode.F))Girdi("caySeker");
            }
            if(!kitap&&Input.GetMouseButtonDown(0)){
                var lk=new Kisi{rol=rol,yatay=x,dikey=y,egil=e};
                bool cayHedef=Panel.Ustunde(lk,Panel.Seker,.07f)||Panel.Ustunde(lk,Panel.Cay,.11f);
                if(cayHedef&&(!tamir||d.servis.alet==""))Girdi("tikla");
                else if(tamir)Girdi("kullan");
                else if(rol==1&&Panel.Ustunde(lk,new Vector3(.926f,1.184f,.069f),.151f)){
                    tablet=true;Girdi("oku");
                }
                else if(rol==1)Girdi("mars");
            }
        }
        if(Time.unscaledTime>=sonPoz){sonPoz=Time.unscaledTime+.032f;Girdi("poz");}
    }
}
