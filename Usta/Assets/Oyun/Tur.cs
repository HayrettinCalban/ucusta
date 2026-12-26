using UnityEngine;
using System;

// Player indices are connection slots. Roles are independent: 0 mechanic, 1 guide by voice, 2 reader.
[Serializable] public class Kisi {
    public int rol=-1, isaret;
    public string ad="";
    public bool ust;
    public float ux,uy;
    public bool var, hazir, goster, okuyor;
    public int sayfa;
    public float konusma;
    public float yatay, dikey=27, egil, jestSure;
    public void Reset(){ ust=hazir=goster=okuyor=false; konusma=yatay=egil=jestSure=0; dikey=rol==0?30:23; isaret=sayfa=0; }
}
[Serializable] public class Durum {
    public Kisi[] kim={new Kisi(),new Kisi(),new Kisi()};
    public const int Lobi=0, Say=1, Oyna=2, Kazan=3, Kaybet=4;
    public int mod,tur,hata,hataYer,asama,korna;
    public float sure,say,kediZamani;
    public bool ornek, dinamik=true;

    // Customer banter (synced across LAN)
    public int laf=-1, lafSay;
    public float lafSure;

    // Interactive Turkish Tea ritual (synced across LAN)
    public int caySeviye=5, caySeker, cayIcen=-1, cayIcTik, cayKaristirTik, caySekerTik, cayDoldurTik;
    public float cayKaristirSure, caySekerSure, cayIcSure;

    public int senaryo;
    public static bool GecerliServis(int no)=>no>=0&&no<Servis.Senaryolar.Length;
    public int Toplam=>servis.isler.Length;
    public Servis servis=new Servis();
    public bool Tamamlandi=>servis.Emir&&servis.Adim==Toplam;
    public int Bul(int rol){for(int i=0;i<3;i++)if(kim[i].var && kim[i].rol==rol)return i;return -1;}
    public bool Ses(int i,int j){
        if(i==j||!kim[i].var||!kim[j].var)return false;
        return mod!=Oyna || (kim[i].rol!=2 && kim[j].rol!=1);
    }
}
[Serializable] public class Ileti {
    public int tur,id,no,deger;
    public string tip,ses,metin;
    public Durum durum;
    public float x,y,e;
    public bool parmak,ust;
    public float ux,uy;
    public bool kitap;
    public int sayfa;
    public float agiz;
}
public static class Panel {
    public static readonly Vector3[] yer={new Vector3(0,0,-1.49f),new Vector3(1.64f,0,-.21f),new Vector3(-1.64f,0,-.21f)};
    public static float Yon(int r)=>r==1?-90:r==2?90:0;
    public static Vector3 Goz(int r,float e)=>yer[r]+Quaternion.Euler(0,Yon(r),0)*new Vector3(0,1.89f-.21f*e,.10f+.256f*e);
    public static Quaternion Bak(int r,float x,float y)=>Quaternion.Euler(y,Yon(r)+x,0);

    public static readonly Vector3 Mars=new Vector3(.927f,1.239f,.306f);

    // Turkish Tea Glass & Sugar Cubes on Fiat Egea Left Fender Lip
    public static readonly Vector3 CayTabani=new Vector3(-.967f,1.070f,-.340f);
    public static readonly Vector3 Cay=CayTabani+Vector3.up*.093f;
    public static readonly Vector3 Seker=CayTabani+new Vector3(-.065f,.032f,-.05f);

    public static Vector3 Kes(int r,float x,float y,float e,float h=1.185f){
        var p=Goz(r,e);var v=Bak(r,x,y)*Vector3.forward;
        return p+v*(v.y<-.01f?Mathf.Min(5,(h-p.y)/v.y):5);
    }
    public static Vector3 Kes(Kisi k,float h=1.185f)=>Kes(k.rol,k.yatay,k.dikey,k.egil,h);
    public static bool Ustunde(Kisi k,Vector3 p,float r=.145f)=>Vector3.Distance(Kes(k,p.y),p)<r;
}
public class Tur {
    public Durum d=new Durum();
    public int seed;
    public KilavuzVeri kilavuz=KilavuzUretici.Uret(0);
    public static readonly string[] MusteriLaflari={
        "Usta senin gözün kör, kulağın sağır herhalde! Alt tarafı bi’ yağ değişecektiniz!",
        "Dumanlar çıkıyor usta, arabayı tamir mi ediyorsunuz mangal mı yakıyorsunuz?!",
        "Bi’ marşa basamadınız be ustalar, yürüyerek gitsem çoktan varmıştım!",
        "Biri duymuyor, biri görmüyor, biri de el kol yapıyor… Ben bu arabayı kime emanet ettim ya?!",
        "Çayınız soğumadan kaputu kapatsanız diyorum, motor elimizde kalacak valla!",
        "Usta, soketi çıkarmadan valfi nasıl sökeceksin?",
        "O enjektörün kodunu girdiniz mi bari?",
        "Kızdırma bujisini bloğun içinde kırmadınız değil mi?",
        "Usta, motora ayçiçek yağı mı koyuyorsunuz?",
        "Usta, yağ filtresini değiştirdiniz mi bari?",
        "Hava filtresinin üstünde ok vardı, gördünüz mü?",
        "Akünün kutuplarını karıştırmayın aman ustam!",
        "Şu hortumdan hâlâ hava kaçıyor, duymuyor musunuz?",
    };
    readonly System.Random rng=new System.Random();
    int[] son=new int[3];
    int sonLaf=-1;
    float korna,cayBekle,lafBekle;
    public static string TemizAd(string s){
        if(string.IsNullOrEmpty(s))return "";
        var sb=new System.Text.StringBuilder(14);
        foreach(char c in s.Trim()){
            if(char.IsControl(c))continue;
            sb.Append(c);
            if(sb.Length>=14)break;
        }
        return sb.ToString().Trim();
    }
    public void Baglan(int i,bool bagli){
        son[i]=0;d.kim[i]=new Kisi{var=bagli,ad=bagli?("Oyuncu "+(i+1)):""};
        if(!bagli){
            d.mod=0;d.tur++;
            foreach(var k in d.kim)k.Reset();
        }
    }
    void Basla(){
        bool ornek=d.ornek,dinamik=d.dinamik;
        d=new Durum{tur=d.tur+1,mod=1,say=3,kim=d.kim,ornek=ornek,dinamik=dinamik,senaryo=d.senaryo};
        d.servis.Ac(d.senaryo,ornek,rng);
        d.sure=Servis.Dakika[d.senaryo]*60;
        seed=(!ornek&&dinamik)?(1000+rng.Next(89000)):0;
        kilavuz=KilavuzUretici.Uret(seed);
        d.servis.Esle(kilavuz);

        korna=cayBekle=0;sonLaf=-1;
        lafBekle=ornek?26f:(20f+(float)rng.NextDouble()*14f);

        foreach(var k in d.kim)k.Reset();
    }
    void LafAt(int sec=-1){
        if(sec<0)d.servis.hataNedeni="";
        int n=sec<0?5:MusteriLaflari.Length;
        if(sec<0&&d.servis.Emir){
            var s=d.servis;
            foreach(int id in s.isler){
                if(s.Bitti(id)||id+4==sonLaf||id==1||id==4||id==3)continue;
                sec=id+4;break;
            }
        }
        if(sec<0||sec>=n){
            if(d.ornek)sec=(sonLaf+1)%n;
            else{do{sec=rng.Next(n);}while(sec==sonLaf);}
        }
        sonLaf=sec;d.laf=sec;d.lafSay++;d.lafSure=sec==3?7f:6.5f;
        lafBekle=d.ornek?36f:(30f+(float)rng.NextDouble()*18f);
    }
    void Son(int mod){
        d.servis.Birak();
        d.mod=mod;d.sure=Mathf.Max(0,d.sure);d.lafSure=0;
        foreach(var k in d.kim){k.hazir=k.goster=false;k.isaret=0;}
    }
    public void Ilerle(float dt){
        if(d.mod==1){d.say-=dt;if(d.say<=0){d.mod=2;d.say=0;}return;}
        if(d.mod!=2)return;
        d.kediZamani+=dt;
        d.sure-=dt;korna-=dt;cayBekle-=dt;lafBekle-=dt;
        d.servis.Ilerle(dt,d.kim[d.Bul(0)]);
        d.asama=d.servis.Adim;
        CezaUygula();
        if(d.mod!=2)return;
        d.lafSure=Mathf.Max(0f,d.lafSure-dt);
        d.cayKaristirSure=Mathf.Max(0f,d.cayKaristirSure-dt);
        d.caySekerSure=Mathf.Max(0f,d.caySekerSure-dt);
        d.cayIcSure=Mathf.Max(0f,d.cayIcSure-dt);
        foreach(var k in d.kim){
            if((k.jestSure-=dt)<=0)k.isaret=0;
            k.konusma=Mathf.Max(0,k.konusma-3*dt);
        }
        if(d.sure<=0){Son(4);return;}
        if(lafBekle<=0f&&d.lafSure<=0f&&d.sure>14f){
            d.servis.hataNedeni="";
            LafAt();
        }
    }
    void CayIc(Kisi k){
        if(cayBekle>0f)return;
        cayBekle=1.5f;
        if(d.caySeviye>0){
            d.caySeviye--;d.cayIcTik++;d.cayIcen=k.rol;d.cayIcSure=1.35f;
            if(d.caySeviye==0&&d.lafSure<=0f)LafAt(4);
        }else{
            d.caySeviye=5;d.caySeker=0;d.cayDoldurTik++;d.cayIcen=-1;d.cayIcSure=0f;
        }
    }
    void CayKaristir(){
        if(d.caySeviye>0){d.cayKaristirTik++;d.cayKaristirSure=1.5f;}
    }
    void CaySeker(){
        if(d.caySeviye<=0){if(cayBekle>0f)return;cayBekle=1.5f;d.caySeviye=5;d.caySeker=0;d.cayDoldurTik++;}
        d.caySeker++;d.caySekerTik++;d.caySekerSure=.65f;
    }
    void CezaUygula(){
        if(!d.servis.ceza)return;
        d.servis.ceza=false;
        d.hata++;d.hataYer=5;d.sure-=15;
        if(d.hata>=3||d.sure<=0){Son(4);return;}
        int sec;
        string neden=d.servis.hataNedeni;
        if(neden.Contains("EGR")||neden.Contains("Metal"))sec=5;
        else if(neden.Contains("IMA")||neden.Contains("pul")||neden.Contains("enjektör"))sec=6;
        else if(neden.Contains("uji"))sec=7;
        else if(neden.Contains("Hava"))sec=10;
        else if(neden.Contains("filtre")||neden.Contains("Kartuş")||neden.Contains("kartuş"))sec=9;
        else if(neden.Contains("Akü")||neden.Contains("Sigorta"))sec=11;
        else if(neden.Contains("yağ")||neden.Contains("Yağ")||neden.Contains("viskozite"))sec=8;
        else sec=4;
        LafAt(sec);
    }
    // A private reply never forms part of the replicated state.
    public Ileti Al(int i,Ileti a){
        Kisi k=d.kim[i];
        if(!k.var||a.tur!=d.tur||a.no<=son[i])return null;
        son[i]=a.no;
        int v=a.deger;
        if(a.tip=="ad"&&(d.mod!=2||string.IsNullOrEmpty(k.ad)||k.ad.StartsWith("Oyuncu "))){
            string yeni=TemizAd(a.metin);
            k.ad=string.IsNullOrEmpty(yeni)?("Oyuncu "+(i+1)):yeni;
            return null;
        }
        if(d.mod==0||d.mod>=3){
            if(a.tip=="rol"&&v>=0&&v<3&&d.Bul(v)<0){k.rol=v;k.Reset();}
            if(i==0&&(a.tip=="ornek"||a.tip=="dinamik"))
                foreach(var oyuncu in d.kim)oyuncu.hazir=false;
            if(a.tip=="ornek"&&i==0)d.ornek=!d.ornek;
            if(a.tip=="dinamik"&&i==0)d.dinamik=!d.dinamik;
            if(a.tip=="senaryo"&&i==0&&Durum.GecerliServis(v)){
                d.senaryo=v;
                foreach(var oyuncu in d.kim)oyuncu.hazir=false;
            }
            if(a.tip=="hazir"&&k.rol>=0){
                k.hazir=!k.hazir;
                if(Array.TrueForAll(d.kim,p=>p.var&&p.rol>=0&&p.hazir)) Basla();
            }
            return null;
        }
        if(d.mod!=2||d.sure<=0)return null;
        if(!(Mathf.Abs(a.x)<=(a.ust?180:129) && a.y>=-43 && a.y<=(a.ust?90:85) && a.e>=0 && a.e<=1))return null;
        if(a.ust&&!(Mathf.Abs(a.ux)<=180&&a.uy>=18&&a.uy<=90))return null;
        k.ust=a.ust;k.ux=a.ux;k.uy=a.uy;
        if(a.parmak){k.isaret=0;k.jestSure=0;}
        k.yatay=a.x;k.dikey=a.y;k.egil=a.e;k.goster=a.parmak;
        if(a.tip=="poz"){
            k.okuyor=k.rol==2&&a.kitap;
            k.sayfa=k.okuyor?Mathf.Clamp(a.sayfa,0,9):0;
            k.konusma=k.rol!=2&&a.agiz>0?Mathf.Min(a.agiz,1):0;
        }
        if(a.tip=="jest" && !a.parmak && v>=1 && v<=10){k.isaret=v;k.jestSure=2.6f;}

        // Interactive Turkish Tea actions (available to all 3 Ustas!)
        if(a.tip=="cayIc"){CayIc(k);return null;}
        if(a.tip=="cayKaristir"){CayKaristir();return null;}
        if(a.tip=="caySeker"){CaySeker();return null;}
        if(a.tip=="tikla"){
            if(Panel.Ustunde(k,Panel.Seker,.07f)){CaySeker();return null;}
            if(Panel.Ustunde(k,Panel.Cay,.11f)){CayIc(k);return null;}
        }

        // Private manual seed reply ONLY for Mute (role 2)
        if(k.rol==2 && a.tip=="kitapVeri"){
            return new Ileti{tip="seed",deger=seed,tur=d.tur};
        }

        if(k.rol==0){
            d.servis.Komut(k,a.tip,v);
            d.asama=d.servis.Adim;
            CezaUygula();
        }
        if(k.rol==1&&a.tip=="ima")d.servis.Kodla(v);
        if(k.rol==1&&a.tip=="mars"&&d.servis.adim[2]==7&&Panel.Ustunde(k,Panel.Mars)){
            d.servis.Hasar("IMA kodu girilmedi");CezaUygula();return null;
        }
        if(k.rol==1&&a.tip=="oku")
            return new Ileti{tip="obd",tur=d.tur,metin=string.Join("|",Array.ConvertAll(d.servis.isler,d.servis.Kod))};
        // Deaf Guide (role 1) interactions
        if(k.rol==1){
            if(a.tip=="mars"&&Panel.Ustunde(k,Panel.Mars)){
                if(d.Tamamlandi)Son(3);
                else if(korna<=0){d.korna++;korna=.6f;if(d.lafSure<=0f)LafAt(2);}
            }
        }
        return null;
    }
}
