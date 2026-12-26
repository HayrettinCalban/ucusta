using System;
using System.Collections.Generic;
using UnityEngine;

// The same sight ray and mounting coordinates are used by the local reticle and the host.
public static class ServisHedef {
    static readonly Dictionary<string,Bounds> raf=new Dictionary<string,Bounds>();
    static readonly Dictionary<string,Bounds> motor=new Dictionary<string,Bounds>();
    static readonly Dictionary<string,Bounds> ozel=new Dictionary<string,Bounds>();
    static ServisHedef(){
        var yer=new Dictionary<string,Vector3>();
        foreach(var p in MultiJet.Yerlesim())yer[p.name]=p.pos;
        void Ekle(string ad,float w,float h,float l,float y=0,float z=0,bool parca=false){
            (parca?motor:raf).Add(ad,new Bounds(yer[ad]+new Vector3(0,y,z),new Vector3(w,h,l)));
        }
        Ekle("Lokma",.086f,.062f,.31f,0,.052f);
        Ekle("Lokma8",.062f,.092f,.06f,.05f);
        Ekle("Lokma10",.063f,.063f,.064f,.033f);
        Ekle("Lokma27",.076f,.046f,.076f,.022f);
        Ekle("Anahtar17",.091f,.047f,.293f);
        Ekle("Tornavida",.076f,.052f,.27f,0,.066f);
        Ekle("TelFirca",.072f,.059f,.27f,.014f,.034f);
        Ekle("Avometre",.19f,.069f,.252f,.008f,.005f);
        Ekle("VakumPompa",.151f,.182f,.145f,-.075f);
        Ekle("Huni",.13f,.124f,.131f);
        Ekle("SpreyKutu",.108f,.218f,.1f,.015f);
        for(int i=1;i<=3;i++){
            Ekle("Bidon"+i,.22f,.221f,.138f,-.074f);
            Ekle("YedekPul"+i,.067f,.022f,.074f);
        }
        Ekle("YedekConta",.218f,.018f,.098f);
        Ekle("YedekEgr",.202f,.153f,.119f,.077f);
        Ekle("YedekHava",.289f,.062f,.276f);
        Ekle("RevizyonluEnjektor",.048f,.168f,.058f,.075f);
        Ekle("SilikonDirsek",.226f,.085f,.135f);
        for(int i=1;i<=2;i++){
            Ekle("YedekBuji"+i,.046f,.128f,.054f,.035f);
            Ekle("YedekKartus"+i,.121f,.112f,.115f);
            Ekle("EgrCivata"+i,.082f,.075f,.106f,.01f,0,true);
            Ekle("Kelepce"+i,.099f,.104f,.094f,0,0,true);
        }
        for(int i=1;i<=4;i++){
            Ekle("YedekSigorta"+i,.062f,.046f,.061f);
            Ekle("KizdirmaSapka"+i,.094f,.088f,.091f,0,0,true);
            Ekle("Enjektor"+i,.091f,.102f,.1f,.101f,0,true);
        }
        for(int i=1;i<=6;i++)Ekle("Sigorta"+i,.049f,.065f,.078f,0,0,true);
        Ekle("EgrValf",.138f,.11f,.143f,.109f,0,true);
        Ekle("FiltreKapak",.164f,.095f,.166f,.046f,0,true);
        Ekle("YagCubuk",.09f,.099f,.065f,.046f,0,true);
        Ekle("YagKapak",.143f,.065f,.139f,.034f,0,true);
        Ekle("KutupArti",.106f,.074f,.091f,.014f,0,true);
        Ekle("KutupEksi",.106f,.074f,.091f,.014f,0,true);
        Ekle("HavaKutuKapak",.33f,.071f,.313f,.03f,-.176f,true);
        Ekle("TurboHortum",.169f,.078f,.078f,.117f,-.056f,true);
        Ekle("MotorUstKapak",.58f,.063f,.097f,.096f,.195f,true);
        Ekle("EgrSoket",.068f,.052f,.061f,.01f,0,true);
        Ekle("MafFis",.122f,.083f,.096f,.031f,0,true);
        for(int i=1;i<=4;i++)Ekle("HavaKlips"+i,.074f,.076f,.073f,.055f,0,true);
        ozel.Add("OBD",new Bounds(new Vector3(.926f,1.184f,.069f),new Vector3(.24f,.14f,.22f)));
        ozel.Add("Mars",new Bounds(Panel.Mars,new Vector3(.17f,.14f,.17f)));
        ozel.Add("Cay",new Bounds(Panel.Cay,new Vector3(.14f,.20f,.14f)));
        ozel.Add("Seker",new Bounds(Panel.Seker,new Vector3(.09f,.08f,.09f)));
    }
    public static bool MerkezVar(string key)=>raf.ContainsKey(key)||motor.ContainsKey(key)||ozel.ContainsKey(key);
    public static Vector3 Merkez(string key)=>raf.TryGetValue(key,out var b)?b.center:motor.TryGetValue(key,out b)?b.center:ozel[key].center;
    public static bool Rafta(string key)=>raf.ContainsKey(key);
    public static string BulRay(Ray ray,bool dolu){
        float en=-1;
        string sec="";
        foreach(var entry in dolu?motor:raf){
            if(!entry.Value.IntersectRay(ray))continue;
            // A tall can may overlap the one behind it. Prefer the centre nearest the reticle.
            float cos=Vector3.Dot(ray.direction,(entry.Value.center-ray.origin).normalized);
            if(cos>en){en=cos;sec=entry.Key;}
        }
        return sec;
    }
    public static Ray Bakis(Kisi k)=>k.ust
        ?new Ray(Sahne.UstGoz(k.rol),Quaternion.Euler(k.uy,k.ux,0)*Vector3.forward)
        :new Ray(Panel.Goz(k.rol,k.egil),Panel.Bak(k.rol,k.yatay,k.dikey)*Vector3.forward);
    public static string Bul(Kisi k,bool dolu)=>BulRay(Bakis(k),dolu);
    public static Vector3 IsaretNoktasi(Kisi k,Servis s){
        Ray ray=Bakis(k);
        string hedef=Incele(ray,s);
        return hedef!=""?Merkez(hedef):BosHedef(ray);
    }
    // Motor, ön takım tezgâhı ve iki çamurluktaki tepsilerin dış sınırları.
    public static Vector3 Sinirla(Vector3 p,float pay=0f){
        p.x=Mathf.Clamp(p.x,-1.13f+pay,1.06f-pay);
        p.z=Mathf.Clamp(p.z,-.99f+pay,.56f-pay);
        return p;
    }
    public static Vector3 BosHedef(Ray ray,float yukseklik=1.08f){
        float mesafe=(ray.origin.y-yukseklik)/Mathf.Max(.01f,-ray.direction.y);
        var p=ray.GetPoint(mesafe);
        p.y=yukseklik;
        return Sinirla(p,.10f);
    }
    public static string Incele(Ray ray,Servis s=null){
        float en=-1;
        string sec="";
        void Tara(Dictionary<string,Bounds> sozluk,bool rafMi){
            foreach(var entry in sozluk){
                if(rafMi&&s!=null&&(entry.Key==s.alet||(entry.Key=="Huni"&&s.huni)))continue;
                if(!entry.Value.IntersectRay(ray))continue;
                float cos=Vector3.Dot(ray.direction,(entry.Value.center-ray.origin).normalized);
                if(cos>en){en=cos;sec=entry.Key;}
            }
        }
        Tara(raf,true);
        Tara(motor,false);
        Tara(ozel,false);
        return sec;
    }
    public static void Etiket(string key,Servis s,out string baslik,out string alt,out int tur){
        // tur: 0 = motor içi parça, 1 = alet / yedek parça, 2 = özel kontrol / atölye
        baslik="";alt="";tur=Rafta(key)?1:0;
        if(string.IsNullOrEmpty(key))return;
        switch(key){
            case "Lokma": baslik="Cırcır Lokma Kolu"; alt="Tekerlekle 8 / 10 / 27 mm uç seçilir"; return;
            case "Lokma8": baslik="8 mm Lokma Ucu"; alt="Kızdırma bujisi sökme ve tork"; return;
            case "Lokma10": baslik="10 mm Lokma Ucu"; alt="EGR yan cıvataları için"; return;
            case "Lokma27": baslik="27 mm Lokma Ucu"; alt="Kartuş yağ filtresi kapağı"; return;
            case "Anahtar17": baslik="17 mm Açık Ağız Anahtar"; alt="Akü kutupları ve enjektör rekoru"; return;
            case "Tornavida": baslik="Düz Tornavida"; alt="Turbo hortum kelepçeleri için"; return;
            case "TelFirca": baslik="Tel Fırça"; alt="Akü kutup oksidi temizliği"; return;
            case "Avometre": baslik="Dijital Avometre"; alt="4 kızdırma bujisinin direncini ölçer"; return;
            case "VakumPompa": baslik="Yağ Vakum Pompası"; alt="Yağ çubuğu deliğinden eski yağı çeker"; return;
            case "Huni": baslik="Motor Yağı Hunisi"; alt="Yağ dolum kapağına takılır"; return;
            case "SpreyKutu": baslik="Balata / MAF Temizleme Spreyi"; alt="EGR kurum ve MAF sensörü temizliği"; return;
            case "Bidon1": baslik="Sarı Yağ Bidonu  •  5W-30"; alt="OIL-SRV  •  Standart motor yağı"; return;
            case "Bidon2": baslik="Mavi Yağ Bidonu  •  5W-40"; alt="OIL-HI  •  Yüksek kilometre yağı"; return;
            case "Bidon3": baslik="Yeşil Yağ Bidonu  •  0W-30"; alt="OIL-COLD  •  Soğuk iklim yağı"; return;
            case "YedekPul1": baslik="Bakır Enjektör Pulu  •  1 Çentik"; alt="Yedek enjektör sızdırmazlık pulu"; return;
            case "YedekPul2": baslik="Bakır Enjektör Pulu  •  2 Çentik"; alt="Yedek enjektör sızdırmazlık pulu"; return;
            case "YedekPul3": baslik="Bakır Enjektör Pulu  •  3 Çentik"; alt="Yedek enjektör sızdırmazlık pulu"; return;
            case "YedekConta": baslik="Metal EGR Contası"; alt="EGR valfi yenileme contası"; return;
            case "YedekEgr": baslik="Yeni EGR Valfi"; alt="Paslı / kilitli valf değişimi için"; return;
            case "YedekHava": baslik="Yeni Hava Filtresi"; alt="Tekerlek ile ön / arka yön çevrilir"; return;
            case "RevizyonluEnjektor": baslik="Revizyonlu Enjektör"; alt="1.3 D-Jet yedek enjektör"; return;
            case "SilikonDirsek": baslik="Mavi Silikon Turbo Dirseği"; alt="Yırtık turbo hortumu yedeği"; return;
            case "YedekBuji1": baslik="Kırmızı Halkalı Buji  •  4,4 V"; alt="Yedek kızdırma bujisi"; return;
            case "YedekBuji2": baslik="Mavi Halkalı Buji  •  11 V"; alt="Yedek kızdırma bujisi"; return;
            case "YedekKartus1": baslik="Turuncu O-Ringli Kartuş (KRS)"; alt="Yedek kartuş yağ filtresi"; return;
            case "YedekKartus2": baslik="Yeşil O-Ringli Kartuş (Veltor)"; alt="Yedek kartuş yağ filtresi"; return;
            case "YedekSigorta1": baslik="Sigorta  •  10 A (1 Nokta)"; alt="Kırmızı yedek sigorta"; return;
            case "YedekSigorta2": baslik="Sigorta  •  15 A (2 Nokta)"; alt="Mavi yedek sigorta"; return;
            case "YedekSigorta3": baslik="Sigorta  •  20 A (3 Nokta)"; alt="Sarı yedek sigorta"; return;
            case "YedekSigorta4": baslik="Sigorta  •  30 A (4 Nokta)"; alt="Yeşil yedek sigorta"; return;
            case "EgrValf": baslik="EGR Valfi"; alt="Egzoz devirdaim valfi  •  Sprey / değişim"; return;
            case "EgrSoket": baslik="Turuncu EGR Soketi"; alt="Valf elektrik fişi  •  Önce elle ayır"; return;
            case "EgrCivata1": baslik="EGR Sol Yan Cıvata"; alt="10 mm lokma ile sökülür / sıkılır"; return;
            case "EgrCivata2": baslik="EGR Sağ Yan Cıvata"; alt="10 mm lokma ile sökülür / sıkılır"; return;
            case "FiltreKapak": baslik="Kartuş Yağ Filtresi Kapağı"; alt="27 mm lokma  •  Sağ ön motor bloğu"; return;
            case "YagCubuk": baslik="Sarı Motor Yağ Çubuğu"; alt="Elle çekilir  •  Vakum pompası noktası"; return;
            case "YagKapak":
                baslik=(s!=null&&s.huni)?"Motor Yağı Hunisi (Yağ Kapağı)":"Motor Yağı Dolum Kapağı";
                alt=(s!=null&&s.huni)?"Doğru yağ bidonunu 3 sn dök":"Elle açılır  •  Huni ve yağ dolum ağzı";
                return;
            case "HavaKutuKapak": baslik="Hava Filtresi Kutusu"; alt="4 klips açılınca kapak kalkar"; return;
            case "MafFis": baslik="MAF Hava Akış Sensörü"; alt="Hava kutusu önü  •  Sprey ile temizlenir"; return;
            case "MotorUstKapak": baslik="1.3 D-Jet Motor Üst Kapağı"; alt="Enjektörlere ulaşmak için elle açılır"; return;
            case "KutupArti": baslik="Akü Artı (+) Kutbu"; alt="Kırmızı kutup  •  17 mm anahtar"; return;
            case "KutupEksi": baslik="Akü Eksi (−) Kutbu"; alt="Siyah kutup  •  Sökerken ilk, takarken son"; return;
            case "TurboHortum": baslik="Turbo Basınç Hortumu"; alt="Stetoskopla dinlenir  •  Dirsek değişimi"; return;
            case "Kelepce1": baslik="Turbo Hortum Sol Kelepçesi"; alt="Düz tornavida ile sıkılır / gevşetilir"; return;
            case "Kelepce2": baslik="Turbo Hortum Sağ Kelepçesi"; alt="Düz tornavida ile sıkılır / gevşetilir"; return;
            case "OBD": baslik="OBD-II Arıza Tarama Tableti"; alt="Sağır E veya sol tıkla açar"; tur=2; return;
            case "Mars": baslik="Kırmızı MARŞ Düğmesi"; alt="Tüm işler bitince Sağır sol tıklar"; tur=2; return;
            case "Cay": baslik="İnce Belli Çay Bardağı"; alt="C: İç   •   R: Karıştır   •   F: Şeker"; tur=2; return;
            case "Seker": baslik="Küp Şekerler"; alt="F veya sol tıkla çaya şeker at"; tur=2; return;
        }
        if(key.StartsWith("Enjektor")){baslik="Enjektör  •  Silindir "+key.Substring(8);alt="Stetoskop, elle klips ve 17 mm anahtar";return;}
        if(key.StartsWith("KizdirmaSapka")){baslik="Kızdırma Bujisi  •  Silindir "+key.Substring(13);alt="Avometre ve 8 mm lokma noktası";return;}
        if(key.StartsWith("Sigorta")){baslik="Sigorta Yuvası  #"+key.Substring(7);alt="Akü üstü sigorta kutusu";return;}
        if(key.StartsWith("HavaKlips")){baslik="Hava Kutusu Metal Klipsi  ("+key.Substring(9)+"/4)";alt="Kapağı açmak için elle tıklanır";return;}
        baslik=key;
    }
}

[Serializable]
public partial class Servis {
    public const float TikArasi=.55f;
    public static readonly int[] Uclar={8,10,27};
    public string alet="",hedef="",islem="",ses="";
    public int uc,olay,tork,olculen,arizali=2;
    public bool temiz,bujiTakildi,buji,filtreTakildi,filtre,bos,huni,dolu;
    public float sure;
    public int Adim=>Tamamlanan();
    public int Tik=>Mathf.FloorToInt(sure/TikArasi);
    public int Gereken=>hedef.StartsWith("EgrCivata")?(!pasli&&!yogun?2:3):2;
    public string UcAdi=>"Lokma"+Uclar[uc];

    void Bildir(string s){ses=s;olay++;}
    public void Dur(){islem=hedef="";sure=0;}
    public void Birak(){Dur();alet="";}
    void Uymadi(){Dur();Bildir("uymaz");}
    void Basla(string tip,string yer){islem=tip;hedef=yer;sure=0;}
    public void Ilerle(float dt,Kisi k){
        kuruma=Mathf.Max(0,kuruma-dt);
        if(islem=="")return;
        if(ServisHedef.Bul(k,true)!=hedef){Dur();return;}
        int once=Tik;
        sure+=dt;
        if(islem=="tork"){
            tork+=Mathf.Min(Tik,Gereken)-once;
            if(Tik>Gereken)Hasar("Aşırı tork");
            return;
        }
        if(islem=="yag"){
            if(sure>3.75f)Hasar("Yağ MAX çizgisini aştı");
        }else if(sure>=SureHedef)Tamamla();
    }
    void Bitir(){
        if(islem=="sok"&&sure<.85f)Hasar("Kızdırma bujisi kırıldı");
        else if((islem=="tork"&&Tik==Gereken)||(islem=="yag"&&sure>=3f))Tamamla();
        else Dur();
    }
    public void Komut(Kisi k,string tip,int v){
        if(k.rol!=0||!Emir)return;
        if(tip=="son"){
            if(islem!=""&&ServisHedef.Bul(k,true)==hedef)Bitir();else Dur();
            return;
        }
        if(tip=="rafa"){Birak();Bildir("birak");return;}
        if(tip=="kes"){Dur();return;}
        if(tip=="uc"&&alet=="Lokma"&&islem==""&&(v==1||v==-1)){
            uc=(uc+v+3)%3;Bildir("uc"+uc);return;
        }
        if(tip=="uc"&&alet=="YedekHava"&&(v==1||v==-1)){
            ters=!ters;Bildir(ters?"uc1":"uc0");return;
        }
        if(tip=="stet"){
            Birak();alet="Stetoskop";Bildir("al");return;
        }
        if(tip!="kullan"||islem!="")return;
        string h=ServisHedef.Bul(k,alet!="");
        if(alet==""&&h=="")h=ServisHedef.Bul(k,true);
        if(h==""){Uymadi();return;}
        if(!ServisHedef.Rafta(h)){Uygula(h);return;}
        if(alet==""){
            if(h.StartsWith("Lokma")){
                alet="Lokma";
                if(h!="Lokma")uc=Array.IndexOf(Uclar,int.Parse(h.Substring(5)));
                Bildir("uc"+uc);
            }else{alet=h;Bildir(h=="YedekHava"?(ters?"uc1":"uc0"):"al");}
            return;
        }
        Uymadi();
    }
}
