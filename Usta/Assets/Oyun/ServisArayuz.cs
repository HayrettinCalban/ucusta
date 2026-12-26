using UnityEngine;

public partial class Oyun {
    string ServisRol(){
        if(rol==0)return "Sol tıkla alet al ve uygula. Sağ tıkla geri bırak. Tekerlekle 8 / 10 / 27 mm seç. E ile stetoskop, Tab ile üstten bakış.";
        if(rol==1)return "E ile OBD tabletini aç. Parça ve aletlerin üstüne gelince isimleri yazar. Tab ile üstten bak. İşler bitince kırmızı MARŞ düğmesine bas.";
        if(rol==2)return "E ile kılavuzu aç (0–9 / A-D). Q ile 1–10 arasında bir sayı göster. Tab ile üstten bak, sağ tıkla hedefi göster.";
        return "Servis uygulamaları için rolünü seç. 1.3 D-Jet’in kontrolünü bitir ve marşa bas.";
    }
    void ObdPanel(){
        Blok(-1440,-900,4320,2700,"041A20",.58f);
        Blok(237,112,966,684,"06191D",1,32);
        Blok(247,122,946,664,"1A4146",1,24);
        string ana=beyaz,ikincil=soluk,aksan=yesil;
        Blok(287,164,8,72,aksan,1,4);
        Yazi(318,156,575,31,"ÜÇLER OTO    /    1.3 D-JET  16V",16,aksan);
        Yazi(316,185,615,60,"OBD-II   •   Arıza taraması",34,ana);
        Blok(956,165,188,66,"0C3035",1,12);
        Orta(956,165,188,66,d.asama+" / "+d.Toplam+"   HAZIR",20,aksan);
        for(int i=0;i<d.Toplam;i++){
            float top=269+99*i;
            bool ok=SatirBitti(i); int id=d.servis.isler[i];string ad=Servis.Adlar[id];
            Blok(289,top,861,87,"102F35",1,10);
            Blok(289,top+15,5,57,ok?"40C69A":sari,1,3);
            Yazi(321,top,155,87,obd!=null&&i<obd.Length?obd[i]:"…",24,ok?yesil:sari);
            Yazi(483,top,297,87,ad,22,ana);
            Yazi(744,top,374,87,Teshis(id),19,ok?yesil:soluk,true,TextAnchor.MiddleRight);
        }
        string bilgi=d.Tamamlandi?"Marşa hazır. Tableti kapat ve kırmızı düğmeye bas.":"Kodları sesli oku. Dilsiz E ile kılavuza bakabilir.";
        if(d.servis.adim[2]==7)bilgi="IMA     ‹    "+imaSec+"    ›        Yön tuşları veya tekerlekle seç. Enter ile onayla.";
        Yazi(296,674,834,39,bilgi,17,ikincil);
        Yazi(296,722,790,32,oda.TekKisi?"1   Kör      2   Sağır      3   Dilsiz":EmirAdi(),16,ikincil);
        Orta(983,718,166,39,"E    Kapat",17,aksan);
    }
    void ElKitabi(){
        var s=d.servis;
        const string kagit="FFF9E9",muted="3C5B55",vurgu="A84021",cizgi="E8E2CC";
        Blok(-1440,-900,4320,2700,"06191D",.68f);
        Blok(100,59,1240,789,"06191D",1,25);
        Blok(109,68,1222,765,kagit,1,19);
        Blok(109,68,337,765,"153C3C",1,18);
        Yazi(147,96,273,32,"ÜÇLER OTO    /    01",15,yesil);
        Yazi(145,131,280,47,"Servis el kitabı",29);
        for(int i=0;i<10;i++){
            int top=203+56*i;
            bool sec=i==sayfa,aktif=s.Var(i);
            if(sec)Blok(132,top,284,49,sari,1,9);
            Orta(137,top,40,49,i.ToString(),18,sec?koyu:yesil);
            Yazi(184,top,197,49,KilavuzVeri.baslik[i],18,sec?koyu:beyaz);
            if(aktif)Blok(390,top+20,10,10,sec?koyu:aktif&&s.Bitti(i)?yesil:sari,1,5);
        }
        for(int i=0;i<17;i++){
            Blok(464,112+i*41,12,12,koyu,1,6);
            Blok(428,114+i*41,45,7,"B2B9AD",1,4);
        }
        Orta(135,771,280,37,d.asama+" / "+d.Toplam+" hazır     •     "+Zaman(d.sure),17,yesil);
        if(kilavuzTur!=d.tur){Orta(505,350,795,80,"Tablolar alınıyor…",22,koyu);return;}
        Yazi(512,100,505,32,"VORA SENA    /    1.3 D-JET    /    "+sayfa.ToString("00"),16,vurgu);
        Yazi(1016,100,264,32,kilavuz.seed==0?"SABİT PDF":"DİNAMİK   #"+kilavuz.seed,16,muted,true,TextAnchor.MiddleRight);
        Yazi(510,143,493,54,sayfa==0?EmirAdi():KilavuzVeri.baslik[sayfa],33,koyu);
        Yazi(982,143,298,54,KilavuzVeri.kod[sayfa],18,vurgu,true,TextAnchor.MiddleRight);
        Blok(512,209,768,2,muted);
        if(sayfa==0){
            for(int i=0;i<s.isler.Length;i++){
                int id=s.isler[i],top=228+i*92;
                Blok(512,top,768,82,i%2==0?cizgi:"F3EEDB",1,9);
                Orta(520,top,51,82,id.ToString(),25,s.Bitti(id)?"196842":vurgu);
                Yazi(583,top+3,655,33,Servis.Adlar[id]+"     /     "+KilavuzVeri.kod[id],18,koyu);
                Yazi(583,top+33,680,45,Yonlendir(id),17,muted,false);
            }
            Yazi(512,605,768,50,KilavuzVeri.adim[0],18,koyu);
        }else{
            Yazi(512,219,768,71,KilavuzVeri.adim[sayfa],19,koyu,false);
            string[] satir=kilavuz.Tablo(sayfa);
            for(int i=0;i<satir.Length;i++){
                var hucre=satir[i].Split('|');float boy=768f/hucre.Length;
                Blok(512,300+i*42,768,42,i==0?muted:i%2==1?cizgi:"F3EEDB");
                for(int j=0;j<hucre.Length;j++)Orta(513+boy*j,300+i*42,boy-2,42,hucre[j],17,i==0?kagit:koyu);
            }
            string durum=sayfa==9?(d.Tamamlandi?"Marş hazır":"İşler sürüyor"):
                s.Var(sayfa)?Yonlendir(sayfa):"Bu iş, mevcut turda yok.";
            Yazi(512,602,768,57,durum,19,muted);
        }
        Blok(512,672,768,76,"F9E2CA",1,10);
        Yazi(532,674,728,71,KilavuzVeri.uyari[sayfa],18,vurgu);
        Yazi(513,763,758,45,"0–9   Sekme       A / D   veya   tekerlek   Sayfa       E   Kapat",17,muted);
    }
    void HoverEtiketi(){
        if(rol==0||sahne==null)return;
        string anahtar=sahne.InceleAnahtar;
        if(string.IsNullOrEmpty(anahtar))return;
        ServisHedef.Etiket(anahtar,d.servis,out string baslik,out string alt,out int tur);
        if(string.IsNullOrEmpty(baslik))return;
        string aksan=tur==1?sari:tur==2?kirmizi:yesil;
        string tipAd=tur==1?"ALET / PARÇA":tur==2?"KONTROL":"MOTOR İÇİ";
        bool eskiWrap=stil.wordWrap;
        stil.wordWrap=false;
        stil.fontSize=17;stil.fontStyle=FontStyle.Bold;
        float bw=stil.CalcSize(new GUIContent(baslik)).x;
        stil.fontSize=11;stil.fontStyle=FontStyle.Bold;
        float tw=stil.CalcSize(new GUIContent(tipAd)).x;
        stil.fontSize=13;stil.fontStyle=FontStyle.Normal;
        float aw=string.IsNullOrEmpty(alt)?0f:stil.CalcSize(new GUIContent(alt)).x;
        float w=Mathf.Clamp(Mathf.Max(bw+tw+72f,aw+54f),280f,640f);
        float h=string.IsNullOrEmpty(alt)?46f:68f;
        float px=720f-w*.5f,py=478f;
        Blok(px+2,py+3,w,h,"07181B",.55f,12);
        Blok(px,py,w,h,koyu,.95f,12);
        Blok(px+10,py+10,6,h-20,aksan,1,3);
        Yazi(px+26,py+8,bw+18f,26,baslik,17,beyaz);
        Yazi(px+w-tw-20f,py+10,tw+10f,22,tipAd,11,aksan,true,TextAnchor.MiddleRight);
        if(!string.IsNullOrEmpty(alt))Yazi(px+26,py+36,w-42f,24,alt,13,soluk,false);
        stil.wordWrap=eskiWrap;
    }
    void UstBakSeridi(){
        if(!ustBak)return;
        bool kor=rol==0;
        Blok(24,22,316,42,kor?"16232B":koyu,.92f,11);
        Blok(34,34,10,18,kor?"D8E8ED":sari,1,4);
        Yazi(52,22,280,42,"ÜSTTEN BAKIŞ   •   Tab: Normal açı",15,kor?"D8E8ED":sari);
    }
    void DilsizQSeridi(){
        if(rol!=2)return;
        if(oda.TekKisi){
            Blok(24,824,334,56,koyu,.94f,12);
            Blok(36,836,34,32,sari,1,8);
            Orta(36,836,34,32,"Q",20,koyu);
            Yazi(80,829,268,24,"SAYI ÇARKI  •  Aç / Kapat",14,sari);
            Yazi(80,853,268,20,"1–10  •  Sağ tık: İşaret",12,soluk,false);
        }
        int slot=d.Bul(2);
        if(slot>=0&&d.kim[slot].isaret>=1&&d.kim[slot].isaret<=10){
            Blok(540,762,360,40,koyu,.95f,12);
            Blok(550,772,8,20,sari,1,4);
            Orta(556,762,336,40,"SAYI   "+d.kim[slot].isaret+"   •   Q: Aç / Kapat",16,sari);
        }
    }
    void ServisEkran(){
        if(tablet&&rol==1){ObdPanel();return;}
        if(kitap&&rol==2){ElKitabi();return;}
        if(cark){Cark();return;}
        var s=d.servis;
        if(rol!=0){
            OyuncuIsimleri();MusteriBalonu();TurGosterge();CaySeridi();UstBakSeridi();DilsizQSeridi();
            if(!oda.TekKisi)IletisimSeridi();
            Blok(380,813,680,67,koyu,.96f,12);
            string ustSatir=rol==2
                ?(d.asama+" / "+d.Toplam+"   •   E  Kitap   •   Q  Sayılar (Aç/Kapat)   •   Tab  "+(ustBak?"Normal":"Üstten"))
                :(d.asama+" / "+d.Toplam+"    •    "+(d.Tamamlandi?"MARŞ HAZIR":"E   OBD-II tableti")+"    •    Tab   "+(ustBak?"Normal açı":"Üstten bakış"));
            Orta(385,817,670,30,ustSatir,16,yesil);
            Orta(385,848,670,25,oda.TekKisi?"1   Kör      2   Sağır      3   Dilsiz      •      Üstüne gel: Parça / alet adı":"Sağ tık   İşaret et       Q   Sayı çarkı (Aç/Kapat)       •       Üstüne gel: Parça / alet adı",14,soluk);
            if(d.lafSure>0&&s.hataNedeni!="")Orta(285,96,870,38,s.hataNedeni+"    /    −15 sn",21,kirmizi);
            HoverEtiketi();
        }else{
            // Tactile monochrome HUD for the blind mechanic (zero colour or part-name spoilers).
            OyuncuIsimleri();MusteriBalonu();CaySeridi();UstBakSeridi();
            if(!oda.TekKisi)IletisimSeridi();
            string elDurum=string.IsNullOrEmpty(s.alet)?"ELDE: BOŞ"
                :s.alet=="Lokma"?("ELDE: LOKMA  ("+(s.uc+1)+". uç — Tekerlek)")
                :s.alet=="Stetoskop"?"ELDE: STETOSKOP"
                :s.alet=="YedekHava"?("ELDE: PARÇA  ("+(s.ters?"2. yön":"1. yön")+" — Tekerlek)")
                :"ELDE: ALET / PARÇA";
            Blok(380,813,680,67,"16232B",.94f,12);
            float noktaX=396f;
            for(int i=0;i<d.Toplam;i++){
                bool ok=SatirBitti(i);
                Blok(noktaX+22*i,825,14,14,"2B3E47",1,7);
                if(ok)Blok(noktaX+22*i+3,828,8,8,"E2F5FF",1,4);
            }
            string ustKor=d.asama+" / "+d.Toplam+"   •   "+elDurum+"   •   Tab: "+(ustBak?"Normal":"Üstten");
            Yazi(noktaX+22*d.Toplam+12,817,640-22*d.Toplam,30,ustKor,15,"E2F5FF");
            string altKor=oda.TekKisi
                ?"Sol tık: Al / Kullan   •   Sağ tık: Bırak   •   E: Stetoskop   •   1/2/3: Rol"
                :"Sol tık: Al / Kullan   •   Sağ tık: Bırak   •   Tekerlek: Uç / Yön   •   E: Stetoskop";
            Orta(385,848,670,25,altKor,14,"9BB4BF");
            if(s.islem=="tork"){
                int g=Mathf.Max(2,s.Gereken);
                float tx=720f-(g*24f-8f)*.5f;
                for(int i=0;i<g;i++){
                    Blok(tx+i*24f,476,16,16,"16232B",.95f,8);
                    if(i<s.Tik)Blok(tx+i*24f+3,479,10,10,"E2F5FF",1,5);
                }
            }else if(s.islem!=""){
                Blok(654,480,132,10,"16232B",.95f,5);
                Blok(656,482,128*Mathf.Clamp01(s.sure/s.SureHedef),6,"E2F5FF",1,3);
            }
        }
        Blok(713,443,14,14,"0A1F29",.85f,7);
        Blok(717,447,6,6,"FFFFFF",1,3);
    }
}
