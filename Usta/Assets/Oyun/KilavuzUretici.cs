using System;

// Single Source of Truth for Chapter 1 (Bolum 01) manual tables and validation rules.
public sealed class KilavuzVeri {
    public int seed;
    public readonly int[] pul={1,3,2,1}, ima={1,2,3,4}, sigorta={1,2,3,4,1,2};
    public bool yonTers;
    public int Pul(int silindir,bool yuksek)=>(pul[silindir-1]-1+(yuksek?1:0))%3+1;
    public int Ima(int silindir,bool yuksek)=>(ima[silindir-1]-1+(yuksek?2:0))%4+1;
    public bool Arka(bool yagli)=>yagli!=yonTers;
    public static readonly int[] amper={0,10,15,20,30};
    public static readonly string[] baslik={"İş emri","EGR valfi","Enjektör","Kızdırma bujisi","Motor yağı","Yağ filtresi","Hava / MAF","Akü / sigorta","Turbo hortumu","Marş kontrolü"};
    public static readonly string[] kod={"HIZLI İNDEKS","P0401  /  P0402","P0201 – P0204","P0380","OIL-SRV  /  HI  /  COLD","P0524","P0101","P0562","P0299  /  P0234","FİNAL"};
    public static readonly string[] adim={
        "Önce OBD kodunu dinle. İlgili sekmeyi açıp aleti, parçayı ve tık sayısını ekibe bildir.",
        "Turuncu soketi ayır. İki cıvatayı 10 mm ile sök. Bakımdan sonra ikisini de sık ve soketi bağla.",
        "Üst kapağı aç. Dördünü dinle. Klipsi elle, rekoru 17 mm ile sök. Pulu ve enjektörü tak. Rekoru bağla.",
        "Dört bujiyi avometreyle ölç. Sessiz bujide 8 mm lokmayı çizgi dolana kadar basılı tut.",
        "Çubuğu çek, 3 sn vakum yap. Kapağı aç, huniyi yerleştir. Dolumdan sonra kapağı kapat.",
        "Kapağı 27 mm lokmayla sök. Eski kartuşu elle çıkar. Yeni kartuşu contasıyla birlikte tak.",
        "Dört klipsi aç, filtreyi çıkar. Yeni filtreyi tekerlekle çevir. MAF fişine sprey sık, kuruyunca tak.",
        "17 mm anahtarla kutupları sök. Tel fırçayla temizle. Yuvaya uygun sigortayı tak ve kutupları bağla.",
        "E ile stetoskopu al. İki kelepçeyi ve hortumun ortasını dinle. Tıslamanın geldiği noktayı bul.",
        "İş emrindeki bütün işlemleri kontrol et. Marş için tablet kapalı olmalı."
    };
    public static readonly string[] uyari={
        "Önce filtre, sonra yağ. EGR’de önce soket. Aküde önce eksi. Üç hata turu bitirir.",
        "Tork her cıvata için ayrıdır. Son tıkta sol tuşu bırak.",
        "Sağır tablette IMA numarasını seçip Enter’a bassın. Ardından üst kapağı kapat.",
        "Erken bırakırsan buji kırılır. Yeni bujiyi 2 tıkta sık ve şapkayı elle tak.",
        "Filtre görevi varsa önce onu bitir. Çizgi dolar dolmaz bırak. Fazla yağ ceza getirir.",
        "Kartuş ve O-ring tek parçadır. 27 mm lokmayı ikinci tıkta bırak.",
        "Ön yön bir ses, arka yön iki ses verir. Püskürtmeden sonra 3 sn bekle.",
        "Sökerken önce eksi, sonra artı. Takarken önce artı, sonra eksi.",
        "Yeni dirseği orta hortuma tak. Son sıkmayı kaçağı bulduğun noktada yap.",
        "Bütün işler bitince Sağır tableti kapatıp kırmızı MARŞ düğmesine bassın."
    };
    public string[] Tablo(int n){
        switch(n){
            case 1:return new[]{"Kod|Kurum|İşlem|Tork","P0401|Gri|3 sn sprey|2 tık","P0401|Siyah|5 sn sprey + conta|3 tık","P0402|Paslı|Conta + yeni valf|3 tık"};
            case 2:{
                var satir=new string[5];satir[0]="Silindir|Normal dönüş|Yüksek dönüş";
                for(int i=1;i<=4;i++)satir[i]="P020"+i+"|"+Pul(i,false)+" çentik / IMA "+Ima(i,false)+"|"+Pul(i,true)+" çentik / IMA "+Ima(i,true);
                return satir;
            }
            case 3:return new[]{"Ölçüm|Halka|Lokma|Tork","4,4 V|Kırmızı|8 mm|2 tık","11 V|Mavi|8 mm|2 tık"};
            case 4:return new[]{"Kod|Bidon|Yağ|Dolum","OIL-SRV|Sarı|5W-30|3 sn","OIL-HI|Mavi|5W-40|3 sn","OIL-COLD|Yeşil|0W-30|3 sn"};
            case 5:return new[]{"Gövde|O-ring|Lokma|Tork","KRS|Turuncu|27 mm|2 tık","Veltor|Yeşil|27 mm|2 tık"};
            case 6:return new[]{"Kir|Yön|Sprey|Kuruma","Tozlu|"+(Arka(false)?"Arka":"Ön")+"|2 sn|3 sn","Yağlı|"+(Arka(true)?"Arka":"Ön")+"|4 sn|3 sn"};
            case 7:{
                var satir=new string[7];satir[0]="Yuva|Sigorta|Kabartma";
                for(int i=0;i<6;i++)satir[i+1]=(i+1)+"|"+amper[sigorta[i]]+" A|"+sigorta[i]+" nokta";
                return satir;
            }
            case 8:return new[]{"Kod|Kaçak|Tornavida","P0234|Gevşek kelepçe|Doğrudan sık","P0299|Yırtık hortum|Gevşet, değiştir, sık"};
            case 9:return new[]{"Kontrol|Koşul","Enjektör|IMA onayı ve üst kapak","Yağ|Dolum ve kapak","Marş|Tüm işler yeşil"};
            default:return new[]{"Sıra|Önce|Sonra","Yağ|Filtre|Dolum","EGR|Soket|Cıvatalar","Akü|Eksi|Artı"};
        }
    }
    public void Karistir(int deger){
        var r=new Random(deger);
        foreach(var dizi in new[]{pul,ima,sigorta})
            for(int i=dizi.Length-1;i>0;i--){int j=r.Next(i+1),v=dizi[i];dizi[i]=dizi[j];dizi[j]=v;}
        yonTers=r.Next(2)==1;
    }

}

public static class KilavuzUretici {
    public static KilavuzVeri Uret(int seed){
        var k=new KilavuzVeri();
        if(seed>0){k.seed=seed;k.Karistir(seed);}
        return k;
    }
}
