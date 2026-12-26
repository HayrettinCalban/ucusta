using System;
using UnityEngine;

// Host-owned service progression. Job numbers follow the design report, 1 through 8.
public partial class Servis {
    public static readonly string[] Senaryolar={"Periyodik bakım","Dizel çekiş arızası","Kışlık ağır bakım","Rastgele usta"};
    public static readonly int[] Dakika={6,7,7,8};
    public static readonly string[] Adlar={"","EGR valfi","Enjektör","Kızdırma bujisi","Motor yağı","Yağ filtresi","Hava / MAF","Akü / sigorta","Turbo hortumu"};
    static readonly int[] son={0,6,9,5,6,4,5,6,4};
    public int[] isler=Array.Empty<int>(),adim=new int[9];
    public int silindir=3,volt=1,bidon=1,kartus=1,yuva=3,kacak=2;
    public int egrSok,egrTak,klips,dinlenen;
    public bool pasli,yogun,yuksek,ters,yagli,yirtik=true;
    [NonSerialized] public int pul=2,ima=3,amper;
    [NonSerialized] public bool arka;
    public void Esle(KilavuzVeri k){
        pul=k.Pul(silindir,yuksek);ima=k.Ima(silindir,yuksek);
        amper=k.sigorta[yuva-1];arka=k.Arka(yagli);
    }
    public float kuruma;
    public string hataNedeni="";
    [NonSerialized] public bool ceza;
    public bool Emir=>isler!=null&&isler.Length!=0;
    public bool Var(int isNo)=>Array.IndexOf(isler,isNo)>=0;
    public bool Bitti(int isNo)=>adim[isNo]>=son[isNo];
    public int Amper=>amper>0?amper:(yuva-1)%4+1;
    public string KacakNoktasi=>kacak==2?"TurboHortum":kacak==1?"Kelepce1":"Kelepce2";
    public float SureHedef=>islem=="sok"?1.55f:islem=="sprey"&&hedef=="MafFis"?(yagli?4:2):islem=="sprey"&&yogun?5:3;
    int Tamamlanan(){int n=0;foreach(int i in isler)if(Bitti(i))n++;return n;}
    public void Ac(int secim,bool ornek,System.Random rng){
        if(secim==0)isler=new[]{5,4,6};
        if(secim==1)isler=new[]{1,2,8};
        if(secim==2)isler=new[]{3,7,4};
        if(secim==3){
            int[] secenek={1,2,3,4,5,6,7,8};
            isler=new int[4];
            for(int i=0;i<4;i++){
                int j=rng.Next(i,8);isler[i]=secenek[j];secenek[j]=secenek[i];
            }
        }
        if(!ornek||secim==3){
            arizali=rng.Next(1,5);silindir=rng.Next(1,5);yuksek=rng.Next(2)==1;
            volt=rng.Next(1,3);bidon=rng.Next(1,4);kartus=rng.Next(1,3);yuva=rng.Next(1,7);
            kacak=rng.Next(1,4);pasli=rng.Next(3)==1;yogun=!pasli&&rng.Next(2)==1;
            yagli=rng.Next(2)==1;yirtik=rng.Next(2)==1;
        }
    }
    public string Kod(int i){
        switch(i){
            case 1:return pasli?"P0402":"P0401";
            case 2:return "P020"+silindir;
            case 3:return "P0380";
            case 4:return bidon==1?"OIL-SRV":bidon==2?"OIL-HI":"OIL-COLD";
            case 5:return "P0524";
            case 6:return "P0101";
            case 7:return "P0562";
            default:return yirtik?"P0299":"P0234";
        }
    }
    public void Hasar(string neden){
        ceza=true;hataNedeni=neden;Birak();
    }
    void Gec(int i,bool iade=false){
        adim[i]++;if(iade)Birak();else Dur();Bildir(Bitti(i)?"bitti":"tak");
    }
    void Tamamla(){
        if(islem=="sprey"){
            if(hedef=="MafFis"){kuruma=3;Gec(6,true);}
            else{temiz=true;adim[1]=yogun?3:4;Birak();Bildir("tak");}
        }else if(islem=="sok")Gec(3,true);
        else if(islem=="vakum"){bos=true;Gec(4,true);}
        else if(islem=="yag"){dolu=true;huni=false;Gec(4,true);}
        else if(hedef.StartsWith("EgrCivata")){
            egrTak|=hedef=="EgrCivata1"?1:2;
            if(egrTak==3)Gec(1,true);else{Dur();Bildir("tak");}
        }else if(hedef=="FiltreKapak"){filtre=true;Gec(5,true);}
        else{buji=true;Gec(3,true);}
    }
    public void Kodla(int v){
        if(!Var(2)||adim[2]!=7||v<1||v>4)return;
        if(v==ima){adim[2]++;Bildir("tak");}
        else Bildir("uymaz");
    }
    void Uygula(string h){
        bool el=alet=="",lokma=alet=="Lokma",anahtar=alet=="Anahtar17";
        int n=h[h.Length-1]-'0';
        if(Var(1)&&!Bitti(1)&&h.StartsWith("Egr")){
            int a=adim[1];
            if(h=="EgrSoket"&&el&&(a==0||a==5)){Gec(1);return;}
            if(h.StartsWith("EgrCivata")&&lokma&&uc==1){
                int bit=h=="EgrCivata1"?1:2;
                if(a==0){Hasar("EGR soketi hâlâ takılı");return;}
                if(a==1){
                    egrSok|=bit;
                    if(egrSok==3)Gec(1,true);else Bildir("tak");
                    return;
                }
                if(a==4&&(egrTak&bit)==0){Basla("tork",h);return;}
                if(a==2||a==3){Hasar("EGR bakımı veya conta eksik");return;}
            }
            if(h=="EgrValf"&&a==2&&!pasli&&alet=="SpreyKutu"){Basla("sprey",h);return;}
            if(h=="EgrValf"&&a==3&&yogun&&alet=="YedekConta"){Gec(1,true);return;}
            if(h=="EgrValf"&&pasli){
                if(a==2&&alet=="YedekConta"){Gec(1,true);return;}
                if(a==2&&alet=="YedekEgr"){Hasar("Metal conta eksik");return;}
                if(a==3&&alet=="YedekEgr"){temiz=true;Gec(1,true);return;}
            }
        }
        if(Var(2)&&!Bitti(2)){
            int a=adim[2];
            if(h=="MotorUstKapak"&&el&&(a==0||a==8)){Gec(2);return;}
            if(h.StartsWith("Enjektor")&&a>0){
                if(alet=="Stetoskop"){
                    dinlenen|=1<<(n-1);
                    if(a==1&&dinlenen==15)adim[2]++;
                    Bildir(n==silindir?"vuruntu":"ritim");return;
                }
                if(n!=silindir&&(el||anahtar)){Hasar("Sağlam enjektör");return;}
                if(n==silindir){
                    if(a==2&&el){Gec(2);return;}
                    if((a==3||a==6)&&anahtar){Gec(2,true);return;}
                    if(a==4&&alet.StartsWith("YedekPul")){
                        if(alet!="YedekPul"+pul)Hasar("Yanlış pul kalınlığı");else Gec(2,true);
                        return;
                    }
                    if(alet=="RevizyonluEnjektor"){
                        if(a==4){Hasar("Bakır pul eksik");return;}
                        if(a==5){Gec(2,true);return;}
                    }
                }
            }
        }
        if(Var(3)&&!Bitti(3)&&h.StartsWith("Kizdirma")){
            int a=adim[3];
            if(alet=="Avometre"){
                olculen|=1<<(n-1);
                if(a==0&&olculen==15)adim[3]++;
                Bildir(n==arizali&&a<3?"sessiz":"bip");return;
            }
            if(lokma&&uc==0){
                if(n!=arizali){Hasar("Sağlam buji");return;}
                if(a==1){Basla("sok",h);return;}
                if(a==3){Basla("tork",h);return;}
            }
            if(a==2&&alet.StartsWith("YedekBuji")){
                if(n!=arizali||alet!="YedekBuji"+volt)Hasar("Buji voltajı veya silindir yanlış");
                else{bujiTakildi=true;Gec(3,true);}
                return;
            }
            if(el&&a==4&&n==arizali){Gec(3);return;}
        }
        if(Var(4)&&h.StartsWith("Yag")){
            int a=adim[4];
            if(h=="YagCubuk"&&a==0&&el){Gec(4);return;}
            if(h=="YagCubuk"&&a==1&&alet=="VakumPompa"){Basla("vakum",h);return;}
            if(h=="YagKapak"){
                if(el&&(a==2||a==5)){Gec(4);return;}
                if(alet=="Huni"&&a==3){huni=true;Gec(4,true);return;}
                if(alet.StartsWith("Bidon")){
                    if(dolu)Hasar("Yağ MAX çizgisini aştı");
                    else if(!bos)Hasar("Eski yağ çekilmedi");
                    else if(Var(5)&&!filtre)Hasar("Önce yağ filtresi");
                    else if(alet!="Bidon"+bidon)Hasar("Yanlış viskozite");
                    else if(huni)Basla("yag",h);
                    else Uymadi();
                    return;
                }
            }
        }
        if(Var(5)&&h=="FiltreKapak"){
            int a=adim[5];
            if(lokma&&uc==2){
                if(dolu)Hasar("Dolumdan sonra filtre açılmaz");
                else if(a==0)Gec(5,true);
                else if(a==3)Basla("tork",h);
                else if(a<3)Hasar("Kartuş ve O-ring eksik");
                else Uymadi();
                return;
            }
            if(el&&a==1){Gec(5);return;}
            if(a==2&&alet.StartsWith("YedekKartus")){
                if(alet!="YedekKartus"+kartus)Hasar("Yanlış kartuş ve O-ring");
                else{filtreTakildi=true;Gec(5,true);}
                return;
            }
        }
        if(Var(6)&&!Bitti(6)){
            int a=adim[6];
            if(h.StartsWith("HavaKlips")&&el&&a==0){
                klips|=1<<(n-1);
                if(klips==15)Gec(6);else Bildir("tak");return;
            }
            if(h=="HavaKutuKapak"){
                if(el&&a==1){Gec(6);return;}
                if(a==2&&alet=="YedekHava"){
                    if(ters!=arka)Hasar("Hava filtresi ters");else Gec(6,true);
                    return;
                }
            }
            if(h=="MafFis"){
                if(a==3&&alet=="SpreyKutu"){Basla("sprey",h);return;}
                if(a==4&&el&&kuruma<=0){Gec(6);return;}
            }
        }
        if(Var(7)&&!Bitti(7)){
            int a=adim[7];
            if(h.StartsWith("Kutup")){
                if(anahtar&&(a<2||a>=4)){
                    if((h=="KutupEksi")!=(a==0||a==5))Hasar("Akü kutup sırası yanlış");
                    else Gec(7,a==1||a==5);
                    return;
                }
                if(a==2&&alet=="TelFirca"){Gec(7,true);return;}
            }
            if(h.StartsWith("Sigorta")&&a==3&&alet.StartsWith("YedekSigorta")){
                if(n!=yuva||alet!="YedekSigorta"+Amper)Hasar("Sigorta yuvası veya amper yanlış");
                else Gec(7,true);
                return;
            }
        }
        if(Var(8)&&!Bitti(8)&&(h.StartsWith("Kelepce")||h=="TurboHortum")){
            int a=adim[8];
            if(alet=="Stetoskop"){
                if(h==KacakNoktasi&&a==0)adim[8]++;
                Bildir(h==KacakNoktasi?"hava":"ritim");return;
            }
            if(alet=="Tornavida"&&h==KacakNoktasi&&(a==1||a==3)){
                if(!yirtik)adim[8]=3;
                Gec(8,true);return;
            }
            if(a==2&&alet=="SilikonDirsek"){Gec(8,true);return;}
        }
        Uymadi();
    }
}
