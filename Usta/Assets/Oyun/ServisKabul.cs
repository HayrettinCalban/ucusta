using System.Collections;
using System.IO;
using UnityEngine;

public partial class Oyun {
    bool servisTest;
    readonly System.Collections.Generic.HashSet<string> tasan=new System.Collections.Generic.HashSet<string>();
    IEnumerator ServisTesti(){
        bool tek=test==3;
        bool dinamik=!tek&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dinamikkitap")>=0;
        var durak=new WaitForSecondsRealtime(.22f);
        if(tek)oda.TekBaslat(true,"",1);
        else{
            if(test==0){
                oda.Kur(true);oda.Yolla("senaryo",1);if(!dinamik)oda.Yolla("ornek");
            }else{
                yield return new WaitForSecondsRealtime(1);
                oda.Gir("127.0.0.1");
            }
            float son=Time.realtimeSinceStartup+16;
            while(d==null&&Time.realtimeSinceStartup<son)yield return null;
            if(d==null){Debug.LogError("Servis bağlantı hatası");Application.Quit(1);yield break;}
            oda.Yolla("rol",test==0?1:test==1?0:2);oda.Yolla("hazir");
        }
        float limit=Time.realtimeSinceStartup+50;
        while(d!=null&&d.mod!=Durum.Oyna&&Time.realtimeSinceStartup<limit)yield return null;
        if(d==null||d.mod!=Durum.Oyna){Debug.LogError("Servis başlamadı");Application.Quit(1);yield break;}
        yield return durak;
        if(rol==1){
            tablet=true;Girdi("oku");yield return durak;
            if(obd==null||obd.Length!=d.Toplam){Debug.LogError("OBD eksik");Application.Quit(1);yield break;}
            yield return durak;tablet=false;
            if(tek)RolDegistir(2);
        }
        if(rol==2){
            kitap=true;yield return durak;
            if(kilavuzTur!=d.tur||(kilavuz.seed!=0)!=dinamik){Debug.LogError("Kitap yanıtı eksik");Application.Quit(1);yield break;}
            for(int i=0;i<10;i++){
                sayfa=i;Girdi("poz");yield return durak;
                if(d.kim[oda.ben].sayfa!=i){Debug.LogError("Sekme eşleşmedi "+i);Application.Quit(1);yield break;}
            }
            Debug.Log("KİTAP OK 10/10 • "+(dinamik?"dinamik":"sabit"));
            yield return durak;kitap=false;Girdi("poz");
            if(tek)RolDegistir(0);
        }
        if(rol==0){
            IEnumerator Tik(string key,float bekle=0){
                Hedef(ServisHedef.Merkez(key));Girdi("kullan");
                if(bekle>0)yield return new WaitForSecondsRealtime(bekle);
                Girdi("son");yield return durak;
            }
            yield return Tik("EgrSoket");yield return Tik("Lokma10");
            yield return Tik("EgrCivata1");yield return Tik("EgrCivata2");
            var s=d.servis;
            if(!s.pasli){yield return Tik("SpreyKutu");yield return Tik("EgrValf",s.yogun?5.28f:3.28f);}
            if(s.pasli||s.yogun){yield return Tik("YedekConta");yield return Tik("EgrValf");}
            if(s.pasli){yield return Tik("YedekEgr");yield return Tik("EgrValf");}
            float tork=s.pasli||s.yogun?1.89f:1.33f;
            yield return Tik("Lokma10");yield return Tik("EgrCivata1",tork);yield return Tik("EgrCivata2",tork);
            yield return Tik("EgrSoket");yield return Tik("MotorUstKapak");Girdi("stet");
            for(int j=1;j<=4;j++)yield return Tik("Enjektor"+j);
            string enjektor="Enjektor"+s.silindir;
            Girdi("rafa");yield return Tik(enjektor);yield return Tik("Anahtar17");yield return Tik(enjektor);
            int pul=2;
            if(dinamik){
                while(d!=null&&d.kim[d.Bul(2)].isaret==0&&Time.realtimeSinceStartup<limit)yield return durak;
                if(d==null)yield break;
                pul=d.kim[d.Bul(2)].isaret;
                Debug.Log("PUL İŞARETİ "+pul);
            }
            yield return Tik("YedekPul"+pul);yield return Tik(enjektor);
            yield return Tik("RevizyonluEnjektor");yield return Tik(enjektor);
            yield return Tik("Anahtar17");yield return Tik(enjektor);
            if(tek){RolDegistir(1);Girdi("ima",3);RolDegistir(0);}
            while(d!=null&&d.servis.adim[2]==7&&Time.realtimeSinceStartup<limit)yield return null;
            yield return Tik("MotorUstKapak");
            Girdi("stet");yield return Tik(s.KacakNoktasi);Girdi("rafa");
            yield return Tik("Tornavida");yield return Tik(s.KacakNoktasi);
            if(s.yirtik){
                yield return Tik("SilikonDirsek");yield return Tik("TurboHortum");
                yield return Tik("Tornavida");yield return Tik(s.KacakNoktasi);
            }
            if(tek)RolDegistir(1);
        }
        while(d!=null&&d.mod==Durum.Oyna&&!d.Tamamlandi&&Time.realtimeSinceStartup<limit){
            if(dinamik&&rol==2){
                var s=d.servis;
                if(s.adim[2]==4)Girdi("jest",kilavuz.Pul(s.silindir,s.yuksek));
                if(s.adim[2]==5||s.adim[2]==6)Girdi("jest",6);
                if(s.adim[2]==7){
                    int ima=kilavuz.Ima(s.silindir,s.yuksek);
                    Girdi("jest",ima);
                }
                yield return durak;
            }
            if(rol==1&&d.servis.adim[2]==7){
                int isaret=dinamik?d.kim[d.Bul(2)].isaret:3;
                if(isaret>=1&&isaret<=4){
                    Debug.Log("IMA İŞARETİ "+isaret);
                    Girdi("ima",isaret);
                }
            }
            yield return null;
        }
        if(d!=null&&rol==1&&d.Tamamlandi){
            if(tek){tablet=true;Girdi("oku");yield return durak;tablet=false;}
            Hedef(Panel.Mars);Girdi("mars");
        }
        while(d!=null&&d.mod==Durum.Oyna&&Time.realtimeSinceStartup<limit)yield return null;
        if(d==null||d.mod!=Durum.Kazan||d.hata!=0){
            Debug.LogError("EMİR KALDI "+JsonUtility.ToJson(d));Application.Quit(1);yield break;
        }
        yield return durak;
        Debug.Log("EMİR OK 3/3"+" • "+(tek?"tek":"LAN "+test)+" • tork "+d.servis.tork);
        yield return new WaitForSecondsRealtime(test==0?3:1);
        Application.Quit();
    }

    // Multi-angle automated gameplay recorder for Chapter 1 ("Periyodik bakım") -> JPG sequence for MP4.
    IEnumerator VideoPeriyodikBakim(){
        string[] args=System.Environment.GetCommandLineArgs();
        int fi=System.Array.IndexOf(args,"-videodir");
        string outDir=(fi>=0&&fi+1<args.Length)?args[fi+1]:Path.GetFullPath(Path.Combine(Application.dataPath,"../../tmp/video_b1"));
        if(Directory.Exists(outDir))Directory.Delete(outDir,true);
        Directory.CreateDirectory(outDir);

        var kuyruk=new System.Collections.Concurrent.ConcurrentQueue<byte[]>();
        bool kayitAktif=true,yaziciBitti=false;
        int yazilan=0;
        var yazici=new System.Threading.Thread(()=>{
            while(kayitAktif||!kuyruk.IsEmpty){
                if(kuyruk.TryDequeue(out byte[] b)){
                    File.WriteAllBytes(Path.Combine(outDir,"f_"+(++yazilan).ToString("D5")+".jpg"),b);
                }else System.Threading.Thread.Sleep(4);
            }
            yaziciBitti=true;
        }){IsBackground=true};
        yazici.Start();

        Texture2D kare=null;
        bool yakala=true;
        IEnumerator KareAl(){
            var eof=new WaitForEndOfFrame();
            while(yakala){
                yield return eof;
                int w=Screen.width,h=Screen.height;
                if(w<100||h<100)continue;
                if(kare==null||kare.width!=w||kare.height!=h){
                    if(kare!=null)Destroy(kare);
                    kare=new Texture2D(w,h,TextureFormat.RGB24,false);
                }
                kare.ReadPixels(new Rect(0,0,w,h),0,0,false);
                kare.Apply(false,false);
                kuyruk.Enqueue(kare.EncodeToJPG(86));
            }
        }
        StartCoroutine(KareAl());

        IEnumerator YumusakBak(Vector3 hedefP,float sure=.45f){
            var delta=hedefP-Panel.Goz(rol,e);
            float tx=Mathf.DeltaAngle(Panel.Yon(rol),Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
            float ty=Mathf.Atan2(-delta.y,new Vector2(delta.x,delta.z).magnitude)*Mathf.Rad2Deg;
            float sx=x,sy=y,t0=Time.realtimeSinceStartup;
            while(Time.realtimeSinceStartup-t0<sure){
                float u=Mathf.SmoothStep(0,1,(Time.realtimeSinceStartup-t0)/sure);
                x=Mathf.Lerp(sx,tx,u);y=Mathf.Lerp(sy,ty,u);Girdi("poz");
                yield return null;
            }
            x=tx;y=ty;Girdi("poz");
        }
        IEnumerator Orbit(float sure,float a0,float a1,float rad,float h0,float h1,Vector3 odak){
            sahne.serbestKam=true;sahne.serbestRenkli=true;
            float t0=Time.realtimeSinceStartup;
            while(Time.realtimeSinceStartup-t0<sure){
                float u=Mathf.SmoothStep(0,1,(Time.realtimeSinceStartup-t0)/sure);
                float a=Mathf.Lerp(a0,a1,u)*Mathf.Deg2Rad;
                sahne.serbestPoz=odak+new Vector3(Mathf.Sin(a)*rad,Mathf.Lerp(h0,h1,u),Mathf.Cos(a)*rad);
                sahne.serbestBak=odak;
                yield return null;
            }
            sahne.serbestKam=false;sahne.serbestRenkli=false;
        }
        IEnumerator Tik(string key,float basili=0f,float bakSure=.34f){
            yield return YumusakBak(ServisHedef.Merkez(key),bakSure);
            Girdi("kullan");
            if(basili>0f)yield return new WaitForSecondsRealtime(basili);
            Girdi("son");
            yield return new WaitForSecondsRealtime(.24f);
        }

        // Start Chapter 1: Periyodik bakım (senaryo = 0: Jobs 5, 4, 6), Sabit PDF
        oda.TekBaslat(true,"",0,false);
        while(d!=null&&d.mod!=Durum.Oyna)yield return null;
        yield return new WaitForSecondsRealtime(.35f);

        // 1) HERO ORBIT: Fiat Egea 1.3 MultiJet + Open Hood + 3 Ustas (3.6s)
        yield return Orbit(3.6f,145f,215f,2.95f,1.55f,1.15f,new Vector3(0f,1.02f,.05f));

        // 2) SAĞIR POV: Pan over engine bay & inspect OBD-II Tablet
        RolDegistir(1);
        yield return YumusakBak(ServisHedef.Merkez("FiltreKapak"),.65f);
        yield return YumusakBak(ServisHedef.Merkez("YagCubuk"),.55f);
        yield return YumusakBak(ServisHedef.Merkez("HavaKutuKapak"),.55f);
        tablet=true;Girdi("oku");
        yield return new WaitForSecondsRealtime(2.3f);
        tablet=false;
        yield return new WaitForSecondsRealtime(.35f);

        // 3) DİLSİZ POV: 10-Tab Servis El Kitabı + Pointing + Turkish Tea sip!
        RolDegistir(2);
        yield return YumusakBak(ServisHedef.Merkez("YedekKartus1"),.55f);
        kitap=true;sayfa=0;Girdi("poz");yield return new WaitForSecondsRealtime(1.35f);
        sayfa=5;Girdi("poz");yield return new WaitForSecondsRealtime(1.15f);
        sayfa=4;Girdi("poz");yield return new WaitForSecondsRealtime(1.15f);
        sayfa=6;Girdi("poz");yield return new WaitForSecondsRealtime(1.05f);
        kitap=false;Girdi("poz");
        parmak=true;
        yield return YumusakBak(ServisHedef.Merkez("YedekKartus1"),.55f);
        yield return new WaitForSecondsRealtime(.35f);
        yield return YumusakBak(ServisHedef.Merkez("Bidon1"),.55f);
        parmak=false;Girdi("poz");
        // Quick Turkish tea sip from Dilsiz!
        yield return YumusakBak(Panel.Cay,.35f);
        Girdi("cayIc");
        yield return new WaitForSecondsRealtime(1.45f);

        // 4) İŞ 05: Kartuş Yağ Filtresi (Kör Monokrom POV!)
        RolDegistir(0);
        yield return Tik("Lokma27",0f,.42f);
        yield return Tik("FiltreKapak",0f,.42f); // open 27mm cap
        yield return Tik("FiltreKapak",0f,.30f); // remove old black cartridge
        yield return Tik("YedekKartus1",0f,.42f);
        yield return Tik("FiltreKapak",0f,.42f); // insert orange O-ring yellow cartridge
        yield return Tik("Lokma27",0f,.38f);
        yield return Tik("FiltreKapak",1.35f,.38f); // 2 torque clicks -> İŞ 05 DONE!

        // 5) İŞ 04: Motor Yağı Bakımı (Kör + Colorful Overhead Cutaway during 5W-30 Pour!)
        yield return Tik("YagCubuk",0f,.38f); // pull dipstick
        yield return Tik("VakumPompa",0f,.38f);
        yield return Tik("YagCubuk",3.25f,.38f); // vacuum extract old oil
        yield return Tik("YagKapak",0f,.36f); // open 710 cap
        yield return Tik("Huni",0f,.38f);
        yield return Tik("YagKapak",0f,.36f); // place orange funnel
        yield return Tik("Bidon1",0f,.38f); // pick golden 5W-30
        yield return YumusakBak(ServisHedef.Merkez("YagKapak"),.38f);
        Girdi("kullan");
        // Show 5W-30 pouring in full vibrant color from above-right!
        sahne.serbestKam=true;sahne.serbestRenkli=true;
        sahne.serbestPoz=new Vector3(1.18f,1.82f,-.52f);
        sahne.serbestBak=ServisHedef.Merkez("YagKapak");
        yield return new WaitForSecondsRealtime(3.28f);
        Girdi("son");
        sahne.serbestKam=false;sahne.serbestRenkli=false;
        yield return new WaitForSecondsRealtime(.28f);
        yield return Tik("YagKapak",0f,.34f); // close 710 cap -> İŞ 04 DONE!

        // 6) İŞ 06: Hava Filtresi & MAF Sensörü (Kör + Dilsiz Colorful Cutaway!)
        for(int k=1;k<=4;k++)yield return Tik("HavaKlips"+k,0f,.24f);
        yield return Tik("HavaKutuKapak",0f,.34f); // open lid & remove dirty filter
        yield return Tik("YedekHava",0f,.40f);
        if(d.servis.ters!=d.servis.arka){Girdi("uc",1);yield return new WaitForSecondsRealtime(.20f);}
        yield return Tik("HavaKutuKapak",0f,.38f); // insert bright yellow air filter
        yield return Tik("SpreyKutu",0f,.38f);
        yield return YumusakBak(ServisHedef.Merkez("MafFis"),.38f);
        Girdi("kullan");
        // Switch to a vibrant left-front cutaway to watch MAF spraying in color!
        sahne.serbestKam=true;sahne.serbestRenkli=true;
        sahne.serbestPoz=new Vector3(-1.12f,1.76f,-.66f);
        sahne.serbestBak=ServisHedef.Merkez("MafFis");
        yield return new WaitForSecondsRealtime(d.servis.yagli?4.25f:2.28f);
        Girdi("son");
        sahne.serbestKam=false;sahne.serbestRenkli=false;
        // Let MAF dry while glancing from Dilsiz's colorful POV over the refreshed bay!
        RolDegistir(2);
        yield return YumusakBak(ServisHedef.Merkez("MafFis"),.45f);
        yield return YumusakBak(ServisHedef.Merkez("YagKapak"),.95f);
        while(d.servis.kuruma>0f)yield return null;
        RolDegistir(0);
        yield return Tik("MafFis",0f,.35f); // close air box & reconnect MAF -> İŞ 06 DONE (3/3)!

        // 7) FINAL MARŞ & VICTORY (Sağır POV -> Built-in 1.3 MultiJet Engine Flyby -> Victory Modal!)
        RolDegistir(1);
        tablet=true;Girdi("oku");
        yield return new WaitForSecondsRealtime(1.35f);
        tablet=false;
        yield return YumusakBak(Panel.Mars,.50f);
        Girdi("mars");
        // Capture the built-in 3s MarsAni flyby + 1.8s Victory screen!
        yield return new WaitForSecondsRealtime(4.8f);

        yakala=false;
        yield return new WaitForEndOfFrame();
        kayitAktif=false;
        while(!yaziciBitti)System.Threading.Thread.Sleep(10);
        if(kare!=null)Destroy(kare);
        Debug.Log("VIDEO_OK frames="+yazilan+" mod="+d.mod+" hata="+d.hata+" asama="+d.asama);
        Application.Quit(d.mod==Durum.Kazan&&d.hata==0?0:1);
    }

    IEnumerator HoverFotoTesti(){
        string[] args=System.Environment.GetCommandLineArgs();
        int idx=System.Array.IndexOf(args,"-videodir");
        string outDir=(idx>=0&&idx+1<args.Length)?args[idx+1]:Path.GetFullPath(Path.Combine(Application.dataPath,"../../Gorseller/HoverTest"));
        Directory.CreateDirectory(outDir);

        oda.TekBaslat(true,"",0,false);
        while(d!=null&&d.mod!=Durum.Oyna)yield return null;
        yield return new WaitForSecondsRealtime(.3f);

        IEnumerator Cek(string dosya){
            yield return new WaitForEndOfFrame();
            var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(outDir,dosya),tex.EncodeToPNG());
            Destroy(tex);
        }
        void UstHedef(Vector3 p){
            var v=p-Sahne.UstGoz(rol);
            ustX=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
            ustY=Mathf.Atan2(-v.y,new Vector2(v.x,v.z).magnitude)*Mathf.Rad2Deg;
            UstNisanSenkron();
            Girdi("poz");
        }

        // 1) Sağır normal POV hovering tool (Bidon1: Sarı Yağ Bidonu 5W-30)
        RolDegistir(1);
        Hedef(ServisHedef.Merkez("Bidon1"));
        yield return new WaitForSecondsRealtime(.35f);
        string h1=sahne.InceleAnahtar;
        yield return Cek("01_sagir_hover_alet.png");

        // 2) Dilsiz Tab Üstten Bakış hovering engine part (FiltreKapak)
        RolDegistir(2);
        ustBak=true;
        UstHedef(ServisHedef.Merkez("FiltreKapak"));
        yield return new WaitForSecondsRealtime(.55f);
        string h2=sahne.InceleAnahtar;
        yield return Cek("02_dilsiz_ustten_motor.png");

        // 3) Kör Tab Üstten Bakış aiming at FiltreKapak (monochrome, NO hover text!)
        RolDegistir(0);
        ustBak=true;
        UstHedef(ServisHedef.Merkez("FiltreKapak"));
        yield return new WaitForSecondsRealtime(.55f);
        string h3=sahne.InceleAnahtar;
        yield return Cek("03_kor_ustten_etiketsiz.png");

        Debug.Log("HOVER_TEST h1="+h1+" h2="+h2+" h3="+h3);
        Application.Quit((h1=="Bidon1"&&h2=="FiltreKapak"&&h3=="")?0:1);
    }

    IEnumerator JestFotoTesti(){
        string[] args=System.Environment.GetCommandLineArgs();
        int idx=System.Array.IndexOf(args,"-videodir");
        string outDir=(idx>=0&&idx+1<args.Length)?args[idx+1]:Path.GetFullPath(Path.Combine(Application.dataPath,"../../Gorseller/JestTest"));
        Directory.CreateDirectory(outDir);

        oda.TekBaslat(true,"",0,false);
        while(d!=null&&d.mod!=Durum.Oyna)yield return null;
        yield return new WaitForSecondsRealtime(.3f);

        IEnumerator Cek(string dosya){
            yield return new WaitForEndOfFrame();
            var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(outDir,dosya),tex.EncodeToPNG());
            Destroy(tex);
        }

        // 1) Dilsiz POV HUD showing prominent Q Aç/Kapat badge + live gesture banner + number wheel
        RolDegistir(2);
        Hedef(ServisHedef.Merkez("FiltreKapak"));
        Girdi("jest",10);
        yield return new WaitForSecondsRealtime(.35f);
        yield return Cek("ui_dilsiz_hud.png");

        cark=true;secim=10;yield return new WaitForSecondsRealtime(.12f);yield return Cek("ui_sayilar.png");
        cark=false;

        // 2) Studio portrait camera facing Dilsiz (at x=-1.64, z=-0.21, facing +X)
        RolDegistir(1);
        sahne.serbestKam=true;sahne.serbestRenkli=true;
        sahne.serbestPoz=new Vector3(.22f,1.72f,-.26f);
        sahne.serbestBak=new Vector3(-1.64f,1.52f,-.21f);
        int dSlot=d.Bul(2);
        d.kim[dSlot].yatay=0;d.kim[dSlot].dikey=8;d.kim[dSlot].egil=0;d.kim[dSlot].okuyor=false;d.kim[dSlot].goster=false;

        for(int j=1;j<=10;j++){
            d.kim[dSlot].isaret=j;
            d.kim[dSlot].jestSure=2.6f;
            yield return new WaitForSecondsRealtime(.48f);
            yield return Cek("jest_"+j.ToString("00")+".png");
        }

        sahne.serbestKam=false;sahne.serbestRenkli=false;
        Debug.Log("JEST_FOTO_OK count=10");
        Application.Quit(0);
    }

    IEnumerator CayFotoTesti(){
        string[] args=System.Environment.GetCommandLineArgs();
        int idx=System.Array.IndexOf(args,"-videodir");
        string outDir=(idx>=0&&idx+1<args.Length)?args[idx+1]:Path.GetFullPath(Path.Combine(Application.dataPath,"../../Gorseller/CayTest"));
        Directory.CreateDirectory(outDir);

        oda.TekBaslat(true,"",0,false);
        while(d!=null&&d.mod!=Durum.Oyna)yield return null;
        RolDegistir(2);
        sahne.serbestKam=true;sahne.serbestRenkli=true;
        sahne.serbestPoz=Panel.CayTabani+new Vector3(-.30f,.28f,-.28f);
        sahne.serbestBak=Panel.CayTabani+new Vector3(-.02f,.06f,-.02f);
        yield return new WaitForSecondsRealtime(.25f);

        IEnumerator Cek(string dosya){
            yield return new WaitForEndOfFrame();
            var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(outDir,dosya),tex.EncodeToPNG());
            Destroy(tex);
        }

        // 0 sugar: 3 cubes on saucer
        yield return Cek("cay_0.png");
        // Drop 1st sugar: 2 cubes remain on saucer + flying cube mid-air!
        Girdi("caySeker");
        yield return new WaitForSecondsRealtime(.25f);
        yield return Cek("cay_1_midair.png");
        yield return new WaitForSecondsRealtime(.55f);
        // Drop 2nd sugar: 1 cube remains on saucer
        Girdi("caySeker");
        yield return new WaitForSecondsRealtime(.75f);
        yield return Cek("cay_2.png");
        // Drop 3rd sugar: 0 cubes remain on saucer (empty!)
        Girdi("caySeker");
        yield return new WaitForSecondsRealtime(.75f);
        yield return Cek("cay_3_empty.png");
        // Drop 4th & 5th sugar (unlimited!): 4th refills & drops 1 (2 left), 5th drops another (1 left)
        Girdi("caySeker");
        yield return new WaitForSecondsRealtime(.75f);
        yield return Cek("cay_4_unlimited.png");
        Girdi("caySeker");
        yield return new WaitForSecondsRealtime(.25f);
        int sCount=d.caySeker;

        // Also verify unlimited tea refill (5 sips -> empty -> 6th refills to 5 -> 7th sips to 4!)
        for(int i=0;i<5;i++){Girdi("cayIc");yield return new WaitForSecondsRealtime(1.6f);}
        int bos=d.caySeviye;
        Girdi("cayIc");yield return new WaitForSecondsRealtime(1.6f);
        int dolu=d.caySeviye;
        Girdi("cayIc");yield return new WaitForSecondsRealtime(1.6f);
        int tekrar=d.caySeviye;

        Debug.Log("CAY_TEST seker="+sCount+" bos="+bos+" dolu="+dolu+" tekrar="+tekrar);
        Application.Quit((sCount==5&&bos==0&&dolu==5&&tekrar==4)?0:1);
    }
}
