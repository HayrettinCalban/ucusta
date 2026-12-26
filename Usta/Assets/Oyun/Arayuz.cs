using UnityEngine;
public partial class Oyun {
    const string koyu="122C30",sari="FFBF32",beyaz="FFF3DA",soluk="BDD5CB",yesil="66E1B6",zeytin="284649",kirmizi="FF7951";
    readonly string[] ad={"KÖR","SAĞIR","DİLSİZ"},
    renk={"6CCBFF",sari,kirmizi};
    Font font;
    GUIStyle stil;
    void Blok(float x,float y,float w,float h,string c,float a=1,float rad=0){
        var col=Sahne.Renk(c);col.a=a;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,col,0,rad);
    }
    void Yazi(float x,float y,float w,float h,string t,int size,string c=beyaz,bool kalin=true,TextAnchor hiz=TextAnchor.MiddleLeft){
        stil.fontSize=size;stil.normal.textColor=Sahne.Renk(c);stil.alignment=hiz;
        stil.fontStyle=kalin?FontStyle.Bold:FontStyle.Normal;
        if(servisTest&&d!=null&&d.mod==Durum.Oyna&&(kitap||tablet)&&Event.current.type==EventType.Repaint
           &&stil.CalcHeight(new GUIContent(t),w)>h+1&&tasan.Add(t))
            Debug.LogWarning("QA TAŞMA "+t);
        GUI.Label(new Rect(x,y,w,h),t,stil);
    }
    void Orta(float x,float y,float w,float h,string t,int size,string c=beyaz)=>Yazi(x,y,w,h,t,size,c,true,TextAnchor.MiddleCenter);
    bool Tus(float x,float y,float w,float h,string t,string fon=sari,string metin=koyu,int size=21,bool aktif=true){
        Rect rect=new Rect(x,y,w,h);bool vur=aktif&&rect.Contains(Event.current.mousePosition);
        Blok(x,y+4,w,h,"07191D",.59f,11);
        Blok(x,y,w,h,fon,aktif?1:.35f,11);
        if(vur)Blok(x,y,w,h,"FFFFFF",.19f,11);
        Orta(x,y,w,h,t,size,metin);
        return aktif&&GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }
    static string Kisalt(string s,int max){
        if(string.IsNullOrEmpty(s))return "—";
        return s.Length<=max?s:s.Substring(0,max-1)+"…";
    }
    void Baslik(int x,int y){
        var m=GUI.matrix;
        GUIUtility.RotateAroundPivot(-3,new Vector2(x+160,y+65));
        Blok(x+7,y+8,328,114,"0C1D25",1,14);
        Blok(x,y,328,114,sari,1,14);
        Orta(x,y-5,328,114,"USTA!",97,koyu);
        GUI.matrix=m;
    }
    void MikroPanel(float x,float y,float w,bool turIci){
        bool dilsizTur=turIci&&rol==2;
        bool cihazVar=ses.cihazlar.Length>0;
        if(Tus(x,y,36,38,"<",zeytin,beyaz,18,cihazVar))ses.Sonraki(-1);
        float ortaW=w-166;
        Blok(x+42,y,ortaW,38,"0B1E21",1,8);
        string cihazEtiket=cihazVar?((ses.cihazIndex+1)+"/"+ses.cihazlar.Length+"  "+Kisalt(ses.SeciliCihaz,26)):"Mikrofon bulunamadı";
        Yazi(x+52,y,ortaW-20,38,cihazEtiket,15,cihazVar?beyaz:kirmizi,true,TextAnchor.MiddleLeft);
        if(Tus(x+48+ortaW,y,36,38,">",zeytin,beyaz,18,cihazVar))ses.Sonraki(1);
        if(Tus(x+w-78,y,78,38,"Yenile",zeytin,yesil,15))ses.Yenile();

        float bw=(w-16)/3f;
        string mikYazi=dilsizTur?"Dilsiz: Kapalı":(ses.acik?"Mikrofon açık":"Mikrofonu aç");
        if(Tus(x,y+46,bw,40,mikYazi,(!dilsizTur&&ses.acik)?yesil:zeytin,(!dilsizTur&&ses.acik)?koyu:beyaz,15,!dilsizTur&&cihazVar))ses.Mikrofon(!ses.acik);
        bool testAktif=!turIci&&ses.acik;
        if(Tus(x+bw+8,y+46,bw,40,ses.dene?"Testi bitir":"Sesimi dinle",ses.dene?sari:zeytin,ses.dene?koyu:beyaz,15,testAktif)){ses.dene=!ses.dene;}
        if(Tus(x+2*(bw+8),y+46,bw,40,ses.basKonus?"Bas-Konuş [V]":"Otomatik (VAD)",ses.basKonus?sari:zeytin,ses.basKonus?koyu:beyaz,14)){
            ses.basKonus=!ses.basKonus;ses.AyarKaydet();
        }

        float barY=y+96;
        int n=24;
        float adim=w/n;
        for(int i=0;i<n;i++){
            float t=(i+1f)/n;
            bool yanik=ses.seviye>=t*.98f;
            string rc=yanik?(ses.iletiyor?yesil:sari):zeytin;
            Blok(x+i*adim,barY,adim-3,10,rc,1,2);
        }
        if(!ses.basKonus){
            float tx=x+Mathf.Clamp01(ses.esik*3.8f)*(w-3);
            Blok(tx,barY-3,3,16,beyaz,.95f,1);
        }

        float sw=(w-18)/2f;
        Yazi(x,y+112,sw,20,"Mik. kazancı  ×"+ses.kazanc.ToString("0.0"),13,soluk,false);
        float yeniKazanc=GUI.HorizontalSlider(new Rect(x,y+133,sw,18),ses.kazanc,.5f,3f);
        float yeniEsik=ses.esik;
        if(!ses.basKonus){
            Yazi(x+sw+18,y+112,sw,20,"Ses eşiği  "+ses.esik.ToString("0.000"),13,soluk,false);
            yeniEsik=GUI.HorizontalSlider(new Rect(x+sw+18,y+133,sw,18),ses.esik,.005f,.15f);
        }else{
            Yazi(x+sw+18,y+118,sw,30,"V: Bas-Konuş  •  M: Sustur",13,sari,true,TextAnchor.MiddleCenter);
        }
        if(Mathf.Abs(yeniKazanc-ses.kazanc)>.001f||Mathf.Abs(yeniEsik-ses.esik)>.0005f){
            ses.kazanc=yeniKazanc;ses.esik=yeniEsik;
            ses.AyarKaydet();
        }

        string durumYazi=ses.mesaj!=""?ses.mesaj:(dilsizTur?"Turda Dilsiz mikrofonu kapalıdır.":"Kulaklık tak. M tuşuyla hızlıca susturabilirsin.");
        Yazi(x,y+156,w,20,durumYazi,13,ses.mesaj!=""?kirmizi:soluk,false);
    }
    void SesSeviyePaneli(float x,float y,float w){
        Blok(x,y,w,118,"0B1E21",1,12);
        Yazi(x+14,y+7,w-110,22,"SES SEVİYELERİ",14,sari);
        if(Tus(x+w-88,y+6,76,24,"Sıfırla",zeytin,beyaz,12))ses.SesleriSifirla();
        float pad=14,gap=20,sw=(w-pad*2-gap)/2f;
        float x1=x+pad,x2=x+pad+sw+gap;
        Yazi(x1,y+33,sw,18,"Genel ses  %"+Mathf.RoundToInt(ses.genelSes*100),13,soluk,false);
        float g=GUI.HorizontalSlider(new Rect(x1,y+52,sw,18),ses.genelSes,0f,1f);
        Yazi(x2,y+33,sw,18,"Sohbet sesi  %"+Mathf.RoundToInt(ses.sohbetSes*100),13,soluk,false);
        float s=GUI.HorizontalSlider(new Rect(x2,y+52,sw,18),ses.sohbetSes,0f,1.5f);
        Yazi(x1,y+74,sw,18,"Efekt / Anons  %"+Mathf.RoundToInt(ses.efektSes*100),13,soluk,false);
        float ef=GUI.HorizontalSlider(new Rect(x1,y+93,w-pad*2,18),ses.efektSes,0f,1f);
        if(Mathf.Abs(g-ses.genelSes)>.002f||Mathf.Abs(s-ses.sohbetSes)>.002f||Mathf.Abs(ef-ses.efektSes)>.002f){
            ses.genelSes=g;ses.sohbetSes=s;ses.efektSes=ef;
            ses.AyarKaydet();
        }
    }
    string KisiAdi(int slot){
        if(d==null||slot<0||slot>=3)return "";
        string a=Tur.TemizAd(d.kim[slot].ad);
        return string.IsNullOrEmpty(a)?("Oyuncu "+(slot+1)):a;
    }
    void AdAlani(float x,float y,float w,float h,int size=22){
        Blok(x,y,w,h,beyaz,1,10);
        var st=new GUIStyle(GUI.skin.textField){font=font,fontSize=size,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(14,8,0,0)};
        st.normal.background=st.focused.background=st.hover.background=st.active.background=null;
        st.normal.textColor=st.focused.textColor=st.hover.textColor=st.active.textColor=Sahne.Renk(koyu);
        string yeni=GUI.TextField(new Rect(x,y,w,h),oyuncuAd,14,st);
        if(yeni!=oyuncuAd){
            oyuncuAd=yeni;
            PlayerPrefs.SetString(PrefAd,Tur.TemizAd(oyuncuAd));
            PlayerPrefs.Save();
        }
    }
    void Ana(){
        Blok(52,57,506,786,koyu,.965f,23);
        Yazi(94,82,420,30,"ÜÇLER OTO     /     1.3 D-JET     •     FAZ 3",17,yesil);
        Baslik(95,132);
        Yazi(94,264,430,58,"Bi’ marş bas!",48);
        Yazi(96,326,412,56,"İş emrini seç, arızaları gider ve marşa bas. Sekiz onarım, dört servis senaryosu.",18,soluk,false);
        if(oda.Baglaniyor){
            Yazi(95,486,420,86,string.IsNullOrEmpty(oda.bilgi)?"Odaya bağlanılıyor…":oda.bilgi,22,yesil);
            if(Tus(95,590,420,66,"Vazgeç"))oda.Kapat();
        }else{
            Yazi(96,392,420,24,"ADIN (USTA İSMİ)",14,sari);
            AdAlani(95,418,420,46,21);
            if(Tus(95,478,420,52,"Oda kur (Oda kodu al)",sari,koyu,22)){
                string temiz=Tur.TemizAd(oyuncuAd);
                if(string.IsNullOrEmpty(temiz))oyuncuAd="Usta";
                oda.Kur();return;
            }
            if(Tus(95,540,420,48,"Tek kişilik servis",yesil,koyu,20)){emirSec=!emirSec;sesPanel=false;return;}
            Yazi(96,600,435,24,"ODA KODU İLE KATIL",14,sari);
            Blok(95,627,194,50,beyaz,1,10);
            var a=new GUIStyle(GUI.skin.textField){font=font,fontSize=22,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(14,4,0,0)};
            a.normal.background=a.focused.background=a.hover.background=a.active.background=null;
            a.normal.textColor=a.focused.textColor=a.hover.textColor=a.active.textColor=Sahne.Renk(koyu);
            string yeniKod=GUI.TextField(new Rect(95,627,194,50),odaKod,15,a);
            if(yeniKod!=odaKod)odaKod=yeniKod.ToUpperInvariant();
            if(string.IsNullOrEmpty(odaKod))Yazi(109,627,172,50,"Örn: A7K9XP",18,"8EA1A4",false);
            if(Tus(295,627,92,50,"Yapıştır",zeytin,beyaz,15)){
                string pan=(GUIUtility.systemCopyBuffer??"").Trim().ToUpperInvariant();
                if(pan.Length>15)pan=pan.Substring(0,15);
                odaKod=pan;
            }
            if(Tus(395,627,120,50,"Katıl",yesil)){
                string temiz=Tur.TemizAd(oyuncuAd);
                if(string.IsNullOrEmpty(temiz))oyuncuAd="Usta";
                oda.Gir(odaKod);
            }
        }
        Yazi(95,688,419,60,oda.bilgi,16,kirmizi);
        if(Tus(95,762,110,42,"Çıkış",zeytin,beyaz,17))Application.Quit();
        if(Tus(217,762,192,42,"Ses / Mikrofon",sesPanel?yesil:zeytin,sesPanel?koyu:beyaz,16))sesPanel=!sesPanel;
        Yazi(418,761,98,44,"3P RELAY",13,soluk,true,TextAnchor.MiddleRight);

        if(emirSec&&!sesPanel)EmirSecimi();
        if(sesPanel){
            Blok(586,170,520,398,koyu,.97f,19);
            Yazi(609,186,420,36,"Ses ve Mikrofon Ayarları",22,sari);
            if(Tus(1047,185,36,36,"✕",zeytin,beyaz,16))sesPanel=false;
            MikroPanel(609,232,474,false);
            SesSeviyePaneli(609,424,474);
        }
    }
    void Lobi(){
        Blok(0,0,1440,900,"05171B",.48f);
        Blok(92,75,1256,750,koyu,.98f,21);
        Yazi(144,102,420,64,"Ustalar toplansın!",44);
        if(oda.RelayMi&&!string.IsNullOrEmpty(oda.OdaKodu)){
            Blok(145,174,344,50,"0B1E21",1,12);
            Yazi(162,174,116,50,"ODA KODU",14,soluk);
            Yazi(274,174,205,50,oda.OdaKodu,28,sari);
            bool kopyalandi=Time.unscaledTime-kopyaT<2f;
            if(Tus(500,178,136,42,kopyalandi?"Kopyalandı ✓":"Kopyala",kopyalandi?yesil:sari,koyu,16)){
                GUIUtility.systemCopyBuffer=oda.OdaKodu;
                kopyaT=Time.unscaledTime;
            }
            Yazi(650,174,640,50,"UNITY RELAY   •   Arkadaşlarına bu kodu ver, internetten katılsınlar",16,yesil);
        }else{
            Yazi(146,172,960,36,(oda.Kurucu?"ODA SAHİBİ   /   "+adres:"YEREL AĞ   /   "+odaKod)+"     •     Lobide herkes birbirini duyar",18,yesil);
        }
        Yazi(808,104,294,20,"ADIN (OYUN İÇİ İSİM)",12,soluk);
        AdAlani(808,127,294,44,19);
        if(Tus(1128,123,169,52,"Odadan çık",zeytin,beyaz,18)){oda.Kapat();return;}
        int hazir=0;
        for(int i=0;i<3;i++){
            int kisi=d.Bul(i);bool ben=rol==i;
            float xx=145+i*390;var c=renk[i];
            Blok(xx,242,369,156,ben?c:zeytin,1,13);
            Yazi(xx+23,250,210,48,ad[i],31,ben?koyu:c);
            if(kisi>=0&&ses.Konusuyor(kisi)){
                Blok(xx+240,254,112,26,yesil,1,8);
                Orta(xx+240,254,112,26,"KONUŞUYOR",12,koyu);
            }
            Yazi(xx+23,298,319,30,kisi>=0?(KisiAdi(kisi)+(ben?"  (Sen)":"")):"Boş rol",20,ben?koyu:beyaz);
            string durum=kisi<0?"Seçmek için tıkla":(d.kim[kisi].hazir?"HAZIR":"Bekliyor");
            if(kisi>=0&&d.kim[kisi].hazir)hazir++;
            Yazi(xx+23,330,325,26,durum,16,ben?koyu:soluk,false);
            if(kisi>=0&&!ben){
                bool sus=ses.kisiSustur[kisi];
                if(Tus(xx+20,362,64,24,sus?"SESSİZ":"SES",sus?kirmizi:"153035",sus?koyu:yesil,11))ses.KisiSustur(kisi,!sus);
                float kv=GUI.HorizontalSlider(new Rect(xx+92,366,204,18),ses.kisiSes[kisi],0f,1.5f);
                if(Mathf.Abs(kv-ses.kisiSes[kisi])>.005f)ses.KisiSesAyarla(kisi,kv);
                Yazi(xx+300,362,54,24,"%"+Mathf.RoundToInt(ses.kisiSes[kisi]*100),13,soluk,true,TextAnchor.MiddleRight);
            }
            if(kisi<0&&GUI.Button(new Rect(xx,242,369,156),"",GUIStyle.none))oda.Yolla("rol",i);
        }
        Yazi(145,408,640,38,rol<0?"Boş bir rol seç":"GÖREVİN    /    "+ad[rol],21,sari);
        Yazi(145,446,640,98,ServisRol(),18,beyaz,false,TextAnchor.UpperLeft);
        SesSeviyePaneli(145,550,640);
        Yazi(145,674,640,26,"Lobide herkes birbirini duyar  •  Turda: Sağır → Kör & Dilsiz  •  Kör → Dilsiz  •  M: Sustur",14,soluk);
        MikroPanel(818,410,474,false);

        SenaryoSec(818,747,474);
        if(oda.Kurucu){
            float ow=(474-8)/2f;
            if(Tus(818,598,ow,44,!d.ornek&&d.dinamik?"[x] Dinamik":"[ ] Sabit PDF",d.dinamik?yesil:zeytin,d.dinamik?koyu:beyaz,13,!d.ornek))oda.Yolla("dinamik");
            if(Tus(818+ow+8,598,ow,44,d.ornek?"[x] Örnek Tur":"[ ] Rastgele",d.ornek?kirmizi:zeytin,d.ornek?koyu:beyaz,13))oda.Yolla("ornek");
        }else{
            string modOzet=(d.ornek?"Örnek Tur (Sabit PDF)":(d.dinamik?"Dinamik Kılavuz":"Sabit PDF Modu"));
            Blok(818,598,474,44,"0B1E21",1,10);
            Orta(818,598,474,44,modOzet,15,sari);
        }

        string bekleyen="";
        for(int i=0;i<3;i++)if(d.kim[i].var&&d.kim[i].rol<0)bekleyen+=(bekleyen==""?"":", ")+KisiAdi(i);
        string lobiAlt=hazir+" / 3 hazır   •   "+System.Array.FindAll(d.kim,k=>k.var).Length+" kişi odada"+(bekleyen!=""?"   •   Rol seçiyor: "+bekleyen:"");
        Yazi(145,708,640,34,lobiAlt,20);
        Yazi(145,746,640,36,oda.bilgi,16,kirmizi);
        bool h=d.kim[oda.ben].hazir;
        if(Tus(818,658,474,74,h?"Hazır değilim":"Hazırım",h?yesil:sari,koyu,25,rol>=0))oda.Yolla("hazir");
    }

    // 5-Tab Spiral Workshop Manual Overlay (strictly for Mute role == 2)
    void OyuncuIsimleri(){
        if(sahne==null||sahne.cam==null||d==null)return;
        float scale=Mathf.Min(Screen.width/1440f,Screen.height/900f);
        if(scale<=0f)return;
        float ox=(Screen.width-scale*1440f)*.5f,oy=(Screen.height-scale*900f)*.5f;
        bool kor=rol==0;
        for(int r=0;r<3;r++){
            if(r==rol)continue;
            int slot=d.Bul(r);
            if(slot<0)continue;
            Vector3 sp=sahne.cam.WorldToScreenPoint(sahne.BasUstu(r));
            if(sp.z<=.1f)continue;
            float gx=(sp.x-ox)/scale;
            float gy=((Screen.height-sp.y)-oy)/scale;
            if(gx<-80f||gx>1520f||gy<14f||gy>860f)continue;

            string isim=KisiAdi(slot);
            string etiket=isim+"  •  "+ad[r];
            bool konusuyor=rol!=1&&ses.Konusuyor(slot);
            stil.fontSize=15;stil.fontStyle=FontStyle.Bold;
            float metinW=stil.CalcSize(new GUIContent(etiket)).x;
            float w=Mathf.Clamp(metinW+38f,112f,260f),h=32f;
            float px=gx-w*.5f,py=gy-h*.5f;

            string zemin=kor?"16232B":koyu;
            string nokta=kor?"D8E8ED":(konusuyor?yesil:renk[r]);
            string yaziRenk=kor?"D8E8ED":beyaz;
            if(konusuyor)Blok(px-2,py-2,w+4,h+4,kor?"D8E8ED":yesil,.85f,12);
            Blok(px+2,py+3,w,h,"07181B",.45f,10);
            Blok(px,py,w,h,zemin,.90f,10);
            Blok(px+10,py+10,12,12,nokta,1,6);
            Yazi(px+28,py,w-34,h,etiket,15,yaziRenk,true,TextAnchor.MiddleLeft);
        }
    }

    void MusteriBalonu(){
        if(d.laf<0||d.laf>=Tur.MusteriLaflari.Length||d.lafSure<=0f)return;
        float fade=Mathf.Clamp01(Mathf.Min(((d.laf==3?7f:6.5f)-d.lafSure)*4.5f,d.lafSure*2.2f));
        if(fade<=.02f)return;
        bool kor=rol==0;
        float w=820,h=70,x=(1440-w)/2f,y=22f+(1f-fade)*-14f;
        var eskiRenk=GUI.color;
        GUI.color=new Color(1,1,1,fade);
        Blok(x+4,y+5,w,h,"07181B",.55f,16);
        Blok(x,y,w,h,kor?"16232B":beyaz,.96f,16);
        Blok(x+12,y+13,118,44,kor?"D8E8ED":kirmizi,1,10);
        Orta(x+12,y+13,118,44,"MÜŞTERİ",16,kor?"16232B":koyu);
        Yazi(x+144,y+8,w-160,54,"“"+Tur.MusteriLaflari[d.laf]+"”",17,kor?"D8E8ED":koyu,true,TextAnchor.MiddleLeft);
        GUI.color=eskiRenk;
    }

    // Kaput sacına parça eklemeden süreyi ve üç hata ışığını göster.
    void TurGosterge(){
        if(rol==0)return;
        Blok(1190,22,226,58,koyu,.94f,14);
        if(d.sure>60||Time.unscaledTime%1<.63f)
            Orta(1201,25,104,50,Zaman(d.sure),29,d.sure>60?beyaz:kirmizi);
        for(int i=0;i<3;i++)
            Blok(1316+30*i,42,18,18,i<d.hata?kirmizi:zeytin,1,9);
    }
    void CaySeridi(){
        bool kor=rol==0;
        string zemin=kor?"16232B":koyu,acik=kor?"D8E8ED":beyaz,vurgu=kor?"D8E8ED":sari;
        Blok(1096,824,320,56,zemin,.90f,12);
        string ust=d.caySeviye>0?("ÇAY  "+d.caySeviye+"/5 (∞)   •   "+d.caySeker+" Şeker"):"BARDAK BOŞ   •   C: Tazele (∞)";
        Yazi(1110,829,292,24,ust,14,d.caySeviye>0?vurgu:acik);
        // 5 visual tea level bars
        for(int i=0;i<5;i++){
            Blok(1110+i*18,858,14,8,i<d.caySeviye?(kor?"D8E8ED":kirmizi):(kor?"2B3A42":zeytin),1,2);
        }
        Yazi(1206,854,200,18,"C: İç  •  R: Karıştır  •  F: Şeker",11,kor?acik:soluk,false,TextAnchor.MiddleRight);
    }

    void IletisimSeridi(){
        bool kor=rol==0;
        string zemin=kor?"16232B":koyu,acik=kor?"D8E8ED":beyaz,vurgu=kor?"D8E8ED":yesil;
        Blok(24,824,364,56,zemin,.90f,12);
        string ust;
        if(rol==2)ust="DİLSİZ  •  MİKROFON KAPALI";
        else if(rol==1)ust="SAĞIR  •  SES KAPALI  •  "+(ses.acik?(ses.iletiyor?"İLETİYOR":"HAZIR"):"SUSTURULDU");
        else ust=(ses.acik?(ses.iletiyor?"MİK İLETİYOR":(ses.basKonus?"BAS-KONUŞ [V]":"MİK AÇIK")):"MİK KAPALI [M]");
        Yazi(38,830,220,24,ust,13,ses.iletiyor&&rol!=2?vurgu:acik);
        if(rol!=2){
            for(int i=0;i<10;i++){
                bool y=ses.seviye>(i+1)*.09f;
                Blok(38+i*16,858,12,8,y?(ses.iletiyor?vurgu:acik):(kor?"2B3A42":zeytin),1,2);
            }
        }else{
            Yazi(38,855,280,18,"Q: Sayı Çarkı (Aç/Kapat) • E: Kitap",12,sari,true);
        }
        if(rol!=1){
            string konusan="";
            for(int i=0;i<3;i++){
                if(i==oda.ben||!ses.Konusuyor(i))continue;
                int rr=d.kim[i].rol;
                if(rr>=0&&rr<3)konusan=Kisalt(KisiAdi(i),10)+" KONUŞUYOR";
            }
            if(konusan!=""){
                Blok(234,837,140,29,vurgu,1,7);
                Orta(234,837,140,29,konusan,11,zemin);
            }
        }
    }

    void Cark(){
        Blok(0,0,1440,900,"07181D",.48f);
        Orta(475,108,490,46,"Q    SAYI GÖSTER",22,sari);
        for(int j=1;j<=10;j++){
            float a=(j-1)*Mathf.PI*.2f;
            float u=720+230*Mathf.Sin(a),v=430-230*Mathf.Cos(a);
            bool sec=secim==j;
            Blok(u-51,v-47,102,102,"051317",.55f,51);
            Blok(u-51,v-51,102,102,sec?sari:koyu,.98f,51);
            Orta(u-51,v-51,102,102,j.ToString(),38,sec?koyu:beyaz);
        }
        Blok(645,355,150,150,koyu,.95f,75);
        Orta(645,372,150,68,secim>0?secim.ToString():"Q",42,sari);
        Orta(645,444,150,30,"Sayı seç",15,soluk);
        Blok(713+imlec.x,423-imlec.y,14,14,yesil,1,7);
        Blok(330,742,780,42,koyu,.92f,12);
        Orta(330,742,780,42,"Sol tık veya 1–9 ile göster   •   0 ile 10 göster   •   Q / Esc ile kapat",16,yesil);
    }
    void Sonuc(){
        bool ok=d.mod==3;
        Blok(0,0,1440,900,koyu,.53f);
        Blok(293,162,854,570,koyu,.97f,24);
        Orta(335,210,770,56,ok?"MOTOR ÇALIŞTI!":d.sure<=0?"SÜRE DOLDU":"ÜÇ HATA",25,ok?yesil:kirmizi);
        Orta(331,273,778,116,ok?"Çaylar benden!":"Müşteri sadece yağ istemişti.",ok?55:41);
        Orta(331,414,778,52,"Tamamlanan  "+d.asama+" / "+d.Toplam+"     /     Kalan  "+Zaman(d.sure)+"     /     Hata  "+d.hata+" / 3",22);
        if(oda.TekKisi){
            Orta(331,485,778,44,EmirAdi(),20,yesil);
            if(Tus(355,555,350,61,"Örnek turu oyna")){oda.TekBaslat(true,oyuncuAd,d.senaryo);return;}
            if(Tus(730,555,350,61,"Rastgele tur",yesil)){oda.TekBaslat(false,oyuncuAd,d.senaryo);return;}
            if(Tus(565,645,300,47,"Ana menü",zeytin,beyaz,19))oda.Kapat();
            return;
        }
        SenaryoSec(365,469,709);
        Orta(331,518,778,38,System.Array.FindAll(d.kim,k=>k.hazir).Length+" / 3 hazır",20,soluk);
        if(Tus(362,570,199,61,"Odadan çık",zeytin,beyaz,19)){oda.Kapat();return;}
        if(Tus(582,570,492,61,d.kim[oda.ben].hazir?"Hazır değilim":"Yeniden hazırım"))oda.Yolla("hazir");
        if(oda.Kurucu){
            float ow=(712-8)/2f;
            if(Tus(362,656,ow,43,!d.ornek&&d.dinamik?"[x] Dinamik":"[ ] Sabit PDF",d.dinamik?yesil:zeytin,d.dinamik?koyu:beyaz,14,!d.ornek))oda.Yolla("dinamik");
            if(Tus(362+ow+8,656,ow,43,d.ornek?"[x] Örnek Tur":"[ ] Rastgele",d.ornek?kirmizi:zeytin,d.ornek?koyu:beyaz,14))oda.Yolla("ornek");
        }
    }
    void TekKisiMenu(){
        Blok(420,144,600,612,koyu,.98f,21);
        Orta(440,164,560,46,"Tek kişilik servis",30);
        Orta(440,212,560,28,"1   Kör      /      2   Sağır      /      3   Dilsiz",18,yesil);
        Yazi(460,250,520,28,"Fare hassasiyeti",17,soluk);
        hassas=GUI.HorizontalSlider(new Rect(460,282,520,24),hassas,.35f,6f);
        SesSeviyePaneli(460,316,520);
        if(Tus(460,454,520,54,"Devam et"))menu=false;
        if(Tus(460,522,520,52,"Örnek turu başlat",zeytin,beyaz,19)){oda.TekBaslat(true,oyuncuAd,d.senaryo);return;}
        if(Tus(460,588,520,52,"Rastgele tur başlat",zeytin,beyaz,19)){oda.TekBaslat(false,oyuncuAd,d.senaryo);return;}
        if(Tus(460,654,520,52,"Ana menü",zeytin,beyaz,19))oda.Kapat();
    }
    void OnGUI(){
        Ekran();
    }
    void Ekran(){
        if(sahne==null)return;
        if(!font)font=Font.CreateDynamicFontFromOSFont(new[]{"Trebuchet MS","Arial"},22);
        if(stil==null)stil=new GUIStyle(GUI.skin.label){font=font,wordWrap=true,padding=new RectOffset()};
        if(GUIOdak){GUI.FocusControl(null);GUIOdak=false;}
        float scale=Mathf.Min(Screen.width/1440f,Screen.height/900f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-scale*1440)/2,(Screen.height-scale*900)/2,0),Quaternion.identity,Vector3.one*scale);
        if(d==null){Ana();return;}
        if(d.mod==0){Lobi();return;}
        if(d.mod==1){
            Blok(0,0,1440,900,koyu,.6f);
            Orta(492,240,456,62,oda.TekKisi?"TEK KİŞİLİK SERVİS":ad[rol],28,renk[rol]);
            Orta(551,284,338,265,Mathf.Max(1,Mathf.CeilToInt(d.say)).ToString(),182);
            if(oda.TekKisi){
                Orta(341,547,758,52,"1   Kör      /      2   Sağır      /      3   Dilsiz",28,yesil);
                Orta(260,606,920,53,"E   OBD’yi aç     /     3 ile kılavuza geç     /     1 ile aletleri kullan",20);
            }else Yazi(381,558,678,160,ServisRol(),21,beyaz,true,TextAnchor.UpperCenter);
            return;
        }
        if(d.mod>=3){
            if(d.mod==Durum.Kazan&&Time.unscaledTime-sahne.MarsAni<3f){
                Blok(470,770,500,66,koyu,.96f,15);
                Orta(470,770,500,66,"1.3 D-JET    /    MOTOR ÇALIŞTI",23,yesil);return;
            }
            Sonuc();return;
        }
        if(menu){
            if(oda.TekKisi){TekKisiMenu();return;}
            Blok(420,140,600,620,koyu,.98f,21);
            Orta(440,158,560,44,"Tur devam ediyor",28);
            Yazi(460,208,520,26,"Fare hassasiyeti",17,soluk);
            hassas=GUI.HorizontalSlider(new Rect(460,236,520,22),hassas,.35f,6f);
            MikroPanel(460,270,520,true);
            SesSeviyePaneli(460,458,520);
            if(Tus(460,596,520,54,"Devam et"))menu=false;
            if(Tus(460,664,520,52,"Odadan çık",zeytin,beyaz,19))oda.Kapat();
            return;
        }
        ServisEkran();
    }
}
