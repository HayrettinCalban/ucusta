using UnityEngine;

public partial class Oyun {
    bool emirSec,dinamikSec;
    int imaSec=1;
    string EmirAdi()=>Servis.Senaryolar[d.senaryo];
    void SenaryoSec(float x,float y,float w){
        int no=d.senaryo,adet=Servis.Senaryolar.Length;
        if(oda.Kurucu){
            if(Tus(x,y,48,40,"‹",zeytin,yesil,28))oda.Yolla("senaryo",(no+adet-1)%adet);
            if(Tus(x+w-48,y,48,40,"›",zeytin,yesil,28))oda.Yolla("senaryo",(no+1)%adet);
        }
        Orta(x+50,y,w-100,40,EmirAdi()+"   /   "+Servis.Dakika[no]+" dk",17,yesil);
    }
    void EmirSecimi(){
        Blok(586,105,696,620,koyu,.98f,23);
        Yazi(627,141,490,35,"TEK KİŞİLİK SERVİS   /   1.3 D-JET",16,yesil);
        Yazi(625,179,360,51,"İş emrini seç",37);
        if(Tus(991,186,249,45,dinamikSec?"Dinamik kitap":"Sabit PDF",zeytin,yesil,18))dinamikSec=!dinamikSec;
        if(Tus(1199,141,42,42,"×",zeytin,beyaz,23)){emirSec=false;return;}
        string[] ozet={"Yağ filtresi, motor yağı ve hava filtresi / MAF","EGR valfi, enjektör ve turbo hortumu","Kızdırma bujisi, akü / sigorta ve motor yağı","Sekiz işten dört farklı onarım"};
        for(int i=0;i<4;i++){
            float y=256+i*97;
            if(Tus(625,y,615,82,"",zeytin)){oda.TekBaslat(!dinamikSec&&i<3,oyuncuAd,i,dinamikSec);return;}
            Yazi(646,y+8,446,32,Servis.Senaryolar[i],22);
            Yazi(646,y+41,495,30,ozet[i],16,soluk,false);
            Orta(1123,y+11,96,57,Servis.Dakika[i]+" dk",20,sari);
        }
        Orta(625,652,615,38,"1   Kör      2   Sağır      3   Dilsiz      •      E   Aç / kapat",16,soluk);
    }
    bool SatirBitti(int i){
        var s=d.servis;
        return s.Bitti(s.isler[i]);
    }
    string Teshis(int id){
        var s=d.servis;
        if(s.Bitti(id))return "Hazır";
        switch(id){
            case 1:return s.pasli?"Kilitli  /  Paslı":s.yogun?"Siyah / Yoğun":"Gri / Hafif";
            case 2:return s.adim[2]==7?"IMA kodu gerekiyor":"Silindir "+s.silindir+(s.yuksek?" / Yüksek dönüş":" / Normal dönüş");
            case 3:return (s.volt==1?"4,4 V":"11 V")+"    /    Ölçüm  "+Say(s.olculen)+" / 4";
            case 4:return s.dolu?"MAX  /  Kapağı kapat":s.bos?"Boş":"Eski yağ";
            case 5:return s.kartus==1?"KRS":"Veltor";
            case 6:return s.kuruma>0?"Kuruyor    "+Mathf.CeilToInt(s.kuruma)+" sn":s.yagli?"Yağlı":"Tozlu";
            case 7:return "Yuva  "+s.yuva+"    /    11,2 V";
            default:return s.yirtik?"Yırtık":"Gevşek kelepçe";
        }
    }
    static int Say(int bits){int n=0;while(bits>0){n+=bits&1;bits>>=1;}return n;}
    string Yonlendir(int id){
        var s=d.servis;
        if(s.Bitti(id))return "Tamamlandı";
        int i=s.adim[id];
        switch(id){
            case 1:return new[]{"Siyah valfin turuncu soketini elle ayır.","10 mm lokma • İki yan cıvatayı tek tek sök.",
                s.pasli?"Valfe metal conta tak.":s.yogun?"Valfe 5 sn sprey sık.":"Valfe 3 sn sprey sık.",s.yogun?"Yeni metal conta tak.":"Yeni EGR valfini oturt.",
                "10 mm • İki cıvatayı ayrı ayrı "+(s.pasli||s.yogun?3:2)+" tıkta bırak.","Turuncu soketi elle bağla."}[i];
            case 2:return new[]{"Motorun yazılı üst kapağını elle aç.","E ile stetoskopu al. Dördünü dinle.   "+Say(s.dinlenen)+" / 4",
                "Boş elle "+s.silindir+". enjektörün klipsini çıkar.","17 mm anahtarla "+s.silindir+". enjektörü sök.",
                kilavuz.Pul(s.silindir,s.yuksek)+" çentikli bakır pul tak.","Revizyonlu enjektörü tak.","17 mm ile rekoru bağla.",
                "OBD’de "+kilavuz.Ima(s.silindir,s.yuksek)+" numaralı IMA kodunu onaylat.","Motorun üst kapağını elle kapat."}[i];
            case 3:return new[]{"Avometreyle dört bujiyi ölç.   "+Say(s.olculen)+" / 4","Sessiz bujide 8 mm lokmayı çizgi dolana kadar tut.",
                (s.volt==1?"Kırmızı 4,4 V":"Mavi 11 V")+" halkalı bujiyi tak.","8 mm ile 2 tıkta bırak.","Şapkayı elle kapat."}[i];
            case 4:return new[]{"Sarı halkalı yağ çubuğunu elle çek.","Çubukta 3 sn vakum yap.","Yağ kapağını elle aç.","Huni tak.",
                s.Var(5)&&!s.filtre?"Önce yağ filtresini tamamla.":new[]{"Sarı 5W-30","Mavi 5W-40","Yeşil 0W-30"}[s.bidon-1]+" • 3 sn dök. Çizgi dolunca hemen bırak.","Yağ kapağını elle kapat."}[i];
            case 5:return new[]{"27 mm lokma ile filtre kapağını aç.","Eski kartuşu elle çıkar.",
                (s.kartus==1?"Turuncu":"Yeşil")+" O-ringli kartuşu tak.","27 mm ile 2 tıkta bırak."}[i];
            case 6:return new[]{"Dört metal klipsi elle aç.   "+Say(s.klips)+" / 4","Eski filtreyi elle çıkar.",
                "Yeni filtreyi "+(kilavuz.Arka(s.yagli)?"arkaya çevir (tekerlek, 2 ses).":"öne yerleştir (1 ses)."),
                "Kutunun önündeki MAF fişine "+(s.yagli?4:2)+" sn sprey sık.",s.kuruma>0?"Kurumasını bekle.":"MAF fişini elle oturt."}[i];
            case 7:return new[]{"17 mm ile önce eksi kutbu sök.","17 mm ile artı kutbu sök.","Kutupları tel fırçayla temizle.",
                s.yuva+". yuvaya "+kilavuz.sigorta[s.yuva-1]+" noktalı sigorta tak.","17 mm ile önce artı kutbu bağla.","17 mm ile eksi kutbu bağla."}[i];
            default:return new[]{"E ile iki kelepçeyi ve ortadaki hortumu dinle.",
                "Tıslayan noktada tornavidayla "+(s.yirtik?"gevşet.":"sık."),"Mavi silikon dirseği tak.","Aynı noktada tornavidayla sık."}[i];
        }
    }
}
