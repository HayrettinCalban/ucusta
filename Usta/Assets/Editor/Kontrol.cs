using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;
using System.IO;

public static partial class Kontrol {
    static int n;
    static Tur m;
    static Durum d=>m.d;
    static List<string> log;
    static void Dogru(bool ok,string adi){
        if(!ok)throw new Exception("KALDI "+adi);
        log.Add("GEÇTİ  "+adi);
    }
    static Ileti Is(int i,string tip,int v=0,Vector3 p=default,string metin=null){
        Vector3 delta=p-Panel.Goz(i,0);
        float x=p==default?0:Mathf.DeltaAngle(Panel.Yon(i),Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
        float y=p==default?25:Mathf.Atan2(-delta.y,new Vector2(delta.x,delta.z).magnitude)*Mathf.Rad2Deg;
        return m.Al(i,new Ileti{tip=tip,no=++n,tur=d.tur,x=x,y=y,deger=v,metin=metin});
    }
    static void Mars()=>Is(1,"mars",0,Panel.Mars);
    [MenuItem("Üçler/Kural testleri")]
    public static void Dene(){
        log=new List<string>();m=new Tur();n=0;

        Dogru(d.senaryo==0&&Servis.Senaryolar.Length==4,"Dört iş emri ve varsayılan periyodik bakım");
        m.Baglan(0,true);
        foreach(int v in new[]{-2,-1,4}){
            Is(0,"senaryo",v);
            Dogru(d.senaryo==0,"Geçersiz senaryo reddedildi "+v);
        }
        // 01: Lobby, names, role conflict, audio routing & early start
        for(int i=0;i<2;i++){m.Baglan(i,true);Is(i,"rol",i);Is(i,"hazir");}
        Is(0,"ad",metin:"  Hayrettin\n ");
        Is(1,"ad",metin:"CokUzunBirUstaIsmi12345");
        Dogru(d.kim[0].ad=="Hayrettin" && d.kim[1].ad.Length==14,"01 Oyuncu isimleri ve uzunluk sınırı");
        m.Ilerle(9);Dogru(d.mod==0,"01 İki kişi");
        m.Baglan(2,true);Is(2,"ad",metin:"   ");Dogru(d.kim[2].ad=="Oyuncu 3","01 Boş isim yedek adı");
        Is(2,"ad",metin:"Mehmet");
        Is(2,"rol",1);Dogru(d.kim[2].rol==-1,"01 Rol çakışması");
        Is(2,"rol",2);Is(0,"ornek");Is(0,"hazir");Is(1,"hazir");
        for(int i=0;i<3;i++)for(int j=0;j<3;j++)Dogru(d.Ses(i,j)==(i!=j),"Lobi sesi "+i+">"+j);
        Is(2,"hazir");
        for(int i=0;i<3;i++)for(int j=0;j<3;j++)Dogru(d.Ses(i,j)==(i!=j),"Geri sayım sesi "+i+">"+j);
        m.Ilerle(2.99f);Dogru(d.mod==1,"01 Erken başlatma");m.Ilerle(.02f);
        Dogru(d.kim[0].ad=="Hayrettin" && d.kim[2].ad=="Mehmet","01 İsimler tura geçince korunur");

        for(int i=0;i<3;i++)for(int j=0;j<3;j++)Dogru(d.Ses(i,j)==(i==1&&j!=1||i==0&&j==2),"02 Tur sesi "+i+">"+j);

        Dogru(Is(0,"kitapVeri")==null&&Is(1,"kitapVeri")==null&&Is(2,"kitapVeri").deger==0,"Kılavuz yalnızca Dilsiz");
        Dogru(d.Toplam==3&&d.servis.Var(5)&&d.servis.Var(4)&&d.servis.Var(6),"Periyodik bakım görevleri");
        Mars();Dogru(d.korna==1&&d.mod==Durum.Oyna,"Erken marş");

        // 08b: Interactive Turkish Tea ritual (sugar, stir, sip, empty -> refill)
        Is(2,"caySeker");Is(2,"caySeker");
        Dogru(d.caySeker==2&&d.caySekerTik==2&&d.caySekerSure>0,"08b Çaya şeker atma");
        Is(1,"cayKaristir");
        Dogru(d.cayKaristirTik==1&&d.cayKaristirSure>0,"08b Çay karıştırma");
        Is(0,"cayIc");Is(1,"cayIc");Is(2,"tikla",0,Panel.Cay);
        Dogru(d.caySeviye==4&&d.cayIcTik==1,"08b Ortak bardakta tekrar engeli");
        for(int s=1;s<5;s++){m.Ilerle(1.51f);Is(0,"cayIc");}
        Is(1,"cayIc");Is(2,"caySeker");m.Ilerle(1.51f);
        Dogru(d.caySeviye==0&&d.cayIcTik==5,"08b Çay içme ve azalma");
        Is(0,"cayIc");
        Dogru(d.caySeviye==5&&d.caySeker==0&&d.cayDoldurTik==1,"08b Boş bardağı tazeleme");

        // 09: Voice resampler/jitter buffer, LAN IP, Disconnect
        Dogru(Ses.PcmKodlaCozTesti(out string sesHata),"Opus 48 kHz, paket sıralama, kayıp telafisi ve stereo çıkış"+(sesHata==""?"":" ("+sesHata+")"));
        string lanIp=Oda.Adres();Dogru(lanIp!=null,"Oda.Adres hatasız");
        m.Baglan(1,false);Dogru(d.mod==0&&!d.kim[1].var,"Kopma");

        ElSinirlari();
        ServisAletleri();
        EmirTest();
        File.WriteAllLines("../KuralTesti.txt",log);
        Debug.Log("KURAL OK "+log.Count);
    }
}

