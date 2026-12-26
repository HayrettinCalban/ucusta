using System;
using UnityEngine;

public static partial class Kontrol {
    static Servis S=>d.servis;
    static void EmirAc(int v,bool sabit=true){
        m=new Tur();
        for(int i=0;i<3;i++){m.Baglan(i,true);Is(i,"rol",i);}
        Is(1,"senaryo",3);Dogru(d.senaryo==0,"İş emrini yalnızca kurucu seçer");
        Is(0,"senaryo",v);
        if(sabit)Is(0,"ornek");
        for(int i=0;i<3;i++)Is(i,"hazir");
        m.Ilerle(3.2f);
        Dogru(d.sure==Servis.Dakika[v]*60&&d.Toplam==(v==3?4:3),"İş emri "+v+" • süre ve kapsam");
    }
    static void Dokun(string ad,float sn=0){
        var p=ServisHedef.Merkez(ad);
        Is(0,"kullan",0,p);
        if(sn>0)m.Ilerle(sn);
        Is(0,"son",0,p);
    }
    static void Alet(string ad){
        if(S.alet!="")Is(0,"rafa");
        if(ad=="Stetoskop")Is(0,"stet");else Dokun(ad);
    }
    static void IsBitir(int i){
        string b="KizdirmaSapka"+S.arizali,en="Enjektor"+S.silindir;
        if(S.alet!="")Is(0,"rafa");
        switch(i){
            case 1:
                Dokun("EgrSoket");Alet("Lokma10");Dokun("EgrCivata1");Dokun("EgrCivata2");
                if(S.pasli){Alet("YedekConta");Dokun("EgrValf");Alet("YedekEgr");Dokun("EgrValf");}
                else{Alet("SpreyKutu");Dokun("EgrValf",S.yogun?5.1f:3.1f);if(S.yogun){Alet("YedekConta");Dokun("EgrValf");}}
                Alet("Lokma10");Dokun("EgrCivata1",S.pasli||S.yogun?1.8f:1.2f);Dokun("EgrCivata2",S.pasli||S.yogun?1.8f:1.2f);
                Dokun("EgrSoket");break;
            case 2:
                Dokun("MotorUstKapak");Alet("Stetoskop");for(int j=1;j<=4;j++)Dokun("Enjektor"+j);
                Is(0,"rafa");Dokun(en);Alet("Anahtar17");Dokun(en);
                Alet("YedekPul"+S.pul);Dokun(en);Alet("RevizyonluEnjektor");Dokun(en);Alet("Anahtar17");Dokun(en);
                Is(2,"ima",S.ima);Is(1,"ima",S.ima%4+1);
                Dogru(S.adim[2]==7,"IMA • yanlış rol ve numara engellendi");
                Is(1,"ima",S.ima);Dokun("MotorUstKapak");break;
            case 3:
                Alet("Avometre");for(int j=1;j<=4;j++)Dokun("KizdirmaSapka"+j);
                Alet("Lokma8");Dokun(b,1.61f);Alet("YedekBuji"+S.volt);Dokun(b);
                Alet("Lokma8");Dokun(b,1.24f);Dokun(b);break;
            case 4:
                Dokun("YagCubuk");Alet("VakumPompa");Dokun("YagCubuk",3.1f);
                Dokun("YagKapak");Alet("Huni");Dokun("YagKapak");
                Alet("Bidon"+S.bidon);Dokun("YagKapak",3.22f);Dokun("YagKapak");break;
            case 5:
                Alet("Lokma27");Dokun("FiltreKapak");Dokun("FiltreKapak");
                Alet("YedekKartus"+S.kartus);Dokun("FiltreKapak");Alet("Lokma27");Dokun("FiltreKapak",1.25f);break;
            case 6:
                for(int j=1;j<=4;j++)Dokun("HavaKlips"+j);
                Dokun("HavaKutuKapak");Alet("YedekHava");if(S.arka)Is(0,"uc",1);Dokun("HavaKutuKapak");
                Alet("SpreyKutu");Dokun("MafFis",4.12f);Dokun("MafFis");
                Dogru(!S.Bitti(6),"MAF • kurumadan montaj engeli");
                m.Ilerle(3.1f);Dokun("MafFis");break;
            case 7:
                Alet("Anahtar17");Dokun("KutupEksi");Dokun("KutupArti");
                Alet("TelFirca");Dokun("KutupEksi");Alet("YedekSigorta"+S.Amper);Dokun("Sigorta"+S.yuva);
                Alet("Anahtar17");Dokun("KutupArti");Dokun("KutupEksi");break;
            case 8:
                Alet("Stetoskop");Dokun(S.KacakNoktasi);Alet("Tornavida");Dokun(S.KacakNoktasi);
                if(S.yirtik){Alet("SilikonDirsek");Dokun("TurboHortum");Alet("Tornavida");Dokun(S.KacakNoktasi);}
                break;
        }
        Dogru(S.Bitti(i)&&d.hata==0,"İş "+i+" • aşama "+S.adim[i]+" • "+S.hataNedeni);
    }
    static void EmirTest(){
        Dogru(Resources.Load<AudioClip>("ortam")==null,"Atölye sesi kaldırıldı");
        Dogru(System.IO.Directory.GetFiles(Application.dataPath+"/Resources","musteri*.wav").Length==0,"Müşteri ses kayıtları kaldırıldı");
        EmirAc(0);
        foreach(var item in MultiJet.Yerlesim()){
            if(!ServisHedef.Rafta(item.name))continue;
            var hedef=ServisHedef.Merkez(item.name);
            foreach(var kisi in d.kim){
                int r=kisi.rol;
                var dir=hedef-Sahne.UstGoz(r);
                var aci=Quaternion.LookRotation(dir).eulerAngles;
                m.Al(Array.IndexOf(d.kim,kisi),new Ileti{tip="poz",tur=d.tur,no=++n,ust=true,parmak=true,
                    ux=Mathf.DeltaAngle(0,aci.y),uy=aci.x});
                Dogru(kisi.goster&&kisi.ust&&Vector3.Distance(ServisHedef.IsaretNoktasi(kisi,S),hedef)<.001f,
                    "Tab işaret "+r+" / "+item.name);
            }
        }
        for(int sayi=1;sayi<=10;sayi++){
            Is(2,"jest",sayi);
            Dogru(d.kim[2].isaret==sayi,"Sayı "+sayi);
        }
        Is(2,"jest",11);Dogru(d.kim[2].isaret==10,"Eski ifade reddedildi");
        var ton=Resources.Load<Shader>("Ton");
        Dogru(ton!=null&&!UnityEditor.ShaderUtil.ShaderHasError(ton),"Kamera efektleri");
        for(int i=0;i<10;i++){
            var veri=KilavuzUretici.Uret(0).Tablo(i);
            Dogru(Array.TrueForAll(veri,x=>x.Split('|').Length==veri[0].Split('|').Length),"Sabit tablo "+i);
        }
        EmirAc(1);
        Dogru(m.seed==0&&Is(2,"kitapVeri").deger==0&&S.pul==2&&S.ima==3,"Sabit PDF eşlemesi");
        S.yogun=true;IsBitir(1);
        EmirAc(2);Alet("Avometre");for(int i=1;i<=4;i++)Dokun("KizdirmaSapka"+i);
        Alet("Lokma8");Dokun("KizdirmaSapka2",1.7f);Alet("YedekBuji1");Dokun("KizdirmaSapka3");
        Dogru(d.hata==1&&d.laf==7&&S.adim[3]==2,"Doğru voltaj, yanlış silindir ve müşteri sesi");
        EmirAc(1,false);
        Dogru(m.seed>0&&Is(0,"kitapVeri")==null&&Is(1,"kitapVeri")==null&&Is(2,"kitapVeri").deger==m.seed,"Özel servis kitabı kanalı");
        string json=JsonUtility.ToJson(d);
        Dogru(!json.Contains("\"ima\"")&&!json.Contains("\"pul\"")&&!json.Contains("\"seed\""),"Ortak pakette IMA, pul ve seed yok");
        for(int no=0;no<50;no++){
            var k=KilavuzUretici.Uret(no);
            var ayni=KilavuzUretici.Uret(no);
            for(int i=1;i<=4;i++){
                var s=new Servis{silindir=i,yuva=no%6+1,yuksek=no%2==1,yagli=no%3==1};
                s.Esle(k);
                Dogru(s.pul==ayni.Pul(i,s.yuksek)&&s.ima==ayni.Ima(i,s.yuksek)&&s.arka==ayni.Arka(s.yagli)&&s.Amper==ayni.sigorta[s.yuva-1],"Kitap ve sunucu eşlemesi "+no+" / "+i);
            }
        }
        for(int j=0;j<10;j++){
            EmirAc(j%4,j<4);
            Mars();Dogru(d.mod==2&&!d.Tamamlandi,"Erken marş");
            if(S.Var(5))IsBitir(5);
            foreach(int i in S.isler)if(i!=5)IsBitir(i);
            Dogru(d.Tamamlandi&&d.asama==d.Toplam,"Emir tamam");
            Mars();Dogru(d.mod==Durum.Kazan,"Emir sonrası marş");
        }
        EmirAc(1);Alet("Lokma10");Dokun("EgrCivata1");
        Dogru(d.hata==1&&d.sure==405&&d.lafSay==1&&d.laf==5,"EGR soketi • −15 sn ve müşteri");
        Alet("Lokma10");Dokun("EgrCivata1");Alet("Lokma10");Dokun("EgrCivata1");
        Dogru(d.mod==Durum.Kaybet&&d.hata==3,"Üç güvenlik hatası");
        EmirAc(2);Alet("Anahtar17");Dokun("KutupArti");Dogru(d.hata==1,"Akü • artı önce sökülmez");
        Alet("Avometre");for(int j=1;j<=4;j++)Dokun("KizdirmaSapka"+j);
        Alet("Lokma8");Dokun("KizdirmaSapka2",.22f);Dogru(d.hata==2,"Buji • erken bırakma");
        EmirAc(0);Alet("Bidon1");Dokun("YagKapak");Dogru(d.hata==1,"Yağ • tahliyesiz dolum");
        Dokun("YagCubuk");Alet("VakumPompa");Dokun("YagCubuk",3.2f);
        Alet("Bidon1");Dokun("YagKapak");Dogru(d.hata==2&&S.hataNedeni=="Önce yağ filtresi","Filtre önceliği");
        EmirAc(3);m.Ilerle(120);Dogru(d.hata==0,"Rastgele usta • bekleme cezasız");
        EmirAc(0);
        Alet("Lokma27");Dokun("FiltreKapak");Dokun("FiltreKapak");
        Alet("YedekKartus2");Dokun("FiltreKapak");
        Dogru(d.hata==1&&!S.filtreTakildi,"Yanlış O-ring");
        Alet("YedekKartus1");Dokun("FiltreKapak");
        Alet("Lokma27");Dokun("FiltreKapak",1.82f);
        Dogru(d.hata==2&&!S.filtre,"Tork sınırı");
        EmirAc(2);
        Dokun("YagCubuk");Alet("VakumPompa");Dokun("YagCubuk",3.1f);
        Dokun("YagKapak");Alet("Huni");Dokun("YagKapak");
        Alet("Bidon2");Dokun("YagKapak");
        Dogru(d.hata==1&&!S.dolu,"Viskozite");
        Alet("Bidon1");Dokun("YagKapak",4);
        Dogru(d.hata==2&&!S.dolu,"Yağ taşması");
        EmirAc(1);S.pasli=true;S.yirtik=false;S.kacak=3;
        IsBitir(1);IsBitir(8);
        Dogru(!d.Tamamlandi,"Paslı EGR ve gevşek kelepçe");
        EmirAc(1);S.adim[2]=7;Mars();Dogru(d.hata==1&&d.mod==2,"IMA öncesi marş");
        EmirAc(3);
        Dogru(Array.TrueForAll(S.isler,i=>Array.IndexOf(S.isler,i)==Array.LastIndexOf(S.isler,i)),"Rastgele işler benzersiz");
    }
}
