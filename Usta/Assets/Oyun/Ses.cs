using UnityEngine;
using System;
using System.Collections.Generic;

public sealed partial class Ses {
    public const int Hz=16000; // Existing sound effects
    const int VoiceHz=KonusmaKodlayici.Hz, N=KonusmaKodlayici.N;
    const string PrefMic = "usta_mic", PrefKazanc = "usta_kazanc", PrefSes = "usta_ses", PrefEsik = "usta_esik", PrefPtt = "usta_ptt";
    const string PrefGenel = "usta_genel", PrefEfekt = "usta_efekt";

    sealed class Kanal {
        public readonly AudioSource kaynak;
        public readonly KonusmaAlici alici;
        public float gelenSeviye;
        public float sonPaketZamani=-10f;
        public Kanal(GameObject parent,string ad){
            var child=new GameObject(ad);
            child.transform.SetParent(parent.transform,false);
            kaynak=child.AddComponent<AudioSource>();
            kaynak.loop=true;
            kaynak.playOnAwake=false;
            kaynak.priority=0;
            kaynak.spatialBlend=0f;
            kaynak.bypassReverbZones=true;
            alici=child.AddComponent<KonusmaCikis>().alici;
            kaynak.clip=AudioClip.Create(ad,1024,1,VoiceHz,false);
            kaynak.Play();
        }
        public void Sil(){
            alici.Sil();
            gelenSeviye=0f;sonPaketZamani=-10f;
        }
        public void Ekle(string payload,float simdi){
            float rms=alici.Al(payload,simdi);
            if(rms<0)return;
            gelenSeviye=Mathf.Max(gelenSeviye,Mathf.Clamp01(rms*5f));
            sonPaketZamani=simdi;
        }
    }

    readonly Kanal[] hat = new Kanal[3];
    readonly Kanal testHat;
    readonly AudioSource fx, uyari;
    readonly Dictionary<string, AudioClip> dosya = new Dictionary<string, AudioClip>();
    readonly AudioClip hataKlip, cozulduKlip;
    readonly AudioClip cayIcKlip, cayKasikKlip, caySekerKlip, cayDoldurKlip;
    readonly short[] cikisBuf = new short[N];
    readonly KonusmaKodlayici kodlayici=new KonusmaKodlayici();
    readonly short[][] onKayit={new short[N],new short[N]};
    int gecmis;
    bool sonPtt;
    float oncekiGiris, oncekiCikis, otomatik=1;
    float[] hamBuf = Array.Empty<float>();

    int imlec, cikisDoluluk, kayitHz = Hz, kayitKanal = 1;
    double faz;
    float oncekiOrnek;
    bool oncekiVar;
    string aktifCihaz;
    float kuyrukSure, sonrakiKontrol;

    int mod = -1, tur = -1, son = 361, hata, korna, oncekiRol = -1;
    int cayIcTik, cayKaristirTik, caySekerTik, cayDoldurTik;

    public string[] cihazlar { get; private set; } = Array.Empty<string>();
    public int cihazIndex { get; private set; } = -1;
    public string SeciliCihaz => (cihazIndex >= 0 && cihazIndex < cihazlar.Length) ? cihazlar[cihazIndex] : "";

    public float kazanc = 1.5f, sohbetSes = 1f, esik = 0.009f;
    public float genelSes = 1f, efektSes = 1f;
    public readonly float[] kisiSes = { 1f, 1f, 1f };
    public readonly bool[] kisiSustur = new bool[3];
    public bool basKonus;
    public float seviye;
    public bool acik, dene, iletiyor;
    public string mesaj = "";

    AudioClip mic;
    Oda oda;

    public Ses(GameObject g, Oda ag) {
        oda = ag;
        foreach (string k in new[] { "tik", "hata", "bip", "motor", "korna", "k60", "k30", "k10" }) {
            dosya[k] = Resources.Load<AudioClip>(k);
            if (dosya[k] == null) Debug.LogError("Ses eksik " + k);
        }
        fx = g.AddComponent<AudioSource>();
        ServisSesleri(g);
        uyari = g.AddComponent<AudioSource>();
        for (int i = 0; i < 3; i++) hat[i] = new Kanal(g, "Hat " + i);
        testHat = new Kanal(g, "Mikrofon Test");
        testHat.kaynak.mute = true;
        hataKlip = UretYumusakHata();
        cozulduKlip = UretCozuldu();
        cayIcKlip = UretCayIc();
        cayKasikKlip = UretCayKasik();
        caySekerKlip = UretCaySeker();
        cayDoldurKlip = UretCayDoldur();

        kazanc = Mathf.Clamp(PlayerPrefs.GetFloat(PrefKazanc, 1.5f), 0.5f, 3.0f);
        sohbetSes = Mathf.Clamp(PlayerPrefs.GetFloat(PrefSes, 1.0f), 0f, 1.5f);
        esik = Mathf.Clamp(PlayerPrefs.GetFloat(PrefEsik, 0.009f), 0.005f, 0.15f);
        if(Mathf.Approximately(esik,.022f)&&!PlayerPrefs.HasKey("usta_opus"))esik=.009f;
        genelSes = Mathf.Clamp(PlayerPrefs.GetFloat(PrefGenel, 1.0f), 0f, 1.0f);
        efektSes = Mathf.Clamp(PlayerPrefs.GetFloat(PrefEfekt, 1.0f), 0f, 1.0f);
        basKonus = PlayerPrefs.GetInt(PrefPtt, 0) == 1;
        SesDuzeyUygula();
        Yenile();
    }

    void SesDuzeyUygula() {
        AudioListener.volume = genelSes;
        fx.volume = efektSes;
        akisKaynak.volume = efektSes*.6f;
        uyari.volume = efektSes;
        for (int i = 0; i < 3; i++) hat[i].kaynak.volume = kisiSustur[i] ? 0f : sohbetSes * kisiSes[i];
        testHat.kaynak.volume = sohbetSes;
    }

    public void KisiSesAyarla(int id, float v) {
        if (id < 0 || id >= 3) return;
        kisiSes[id] = Mathf.Clamp(v, 0f, 1.5f);
        SesDuzeyUygula();
    }

    public void KisiSustur(int id, bool sustur) {
        if (id < 0 || id >= 3) return;
        hat[id].Sil();
        kisiSustur[id] = sustur;
        SesDuzeyUygula();
    }

    public void SesleriSifirla() {
        genelSes = 1f;
        sohbetSes = 1f;
        efektSes = 1f;
        kazanc = 1.5f;
        esik = 0.009f;
        for (int i = 0; i < 3; i++) { kisiSes[i] = 1f; kisiSustur[i] = false; }
        AyarKaydet();
    }

    public void AyarKaydet() {
        kazanc = Mathf.Clamp(kazanc, 0.5f, 3.0f);
        sohbetSes = Mathf.Clamp(sohbetSes, 0f, 1.5f);
        esik = Mathf.Clamp(esik, 0.005f, 0.15f);
        genelSes = Mathf.Clamp(genelSes, 0f, 1.0f);
        efektSes = Mathf.Clamp(efektSes, 0f, 1.0f);
        PlayerPrefs.SetFloat(PrefKazanc, kazanc);
        PlayerPrefs.SetFloat(PrefSes, sohbetSes);
        PlayerPrefs.SetFloat(PrefEsik, esik);
        PlayerPrefs.SetInt("usta_opus",1);
        PlayerPrefs.SetFloat(PrefGenel, genelSes);
        PlayerPrefs.SetFloat(PrefEfekt, efektSes);
        PlayerPrefs.SetInt(PrefPtt, basKonus ? 1 : 0);
        if (!string.IsNullOrEmpty(SeciliCihaz)) PlayerPrefs.SetString(PrefMic, SeciliCihaz);
        PlayerPrefs.Save();
        SesDuzeyUygula();
    }

    public void Yenile() {
        string oncekiSecim = SeciliCihaz;
        if (string.IsNullOrEmpty(oncekiSecim)) oncekiSecim = PlayerPrefs.GetString(PrefMic, "");
        string[] liste;
        try { liste = Microphone.devices ?? Array.Empty<string>(); }
        catch { liste = Array.Empty<string>(); }
        cihazlar = liste;

        if (cihazlar.Length == 0) {
            cihazIndex = -1;
            if (aktifCihaz != null || acik) {
                Durdur();
                acik = false;
                dene = false;
                mesaj = "Mikrofon bulunamadı";
            }
            return;
        }

        int bulundu = -1;
        if (!string.IsNullOrEmpty(oncekiSecim)) {
            for (int i = 0; i < cihazlar.Length; i++) {
                if (string.Equals(cihazlar[i], oncekiSecim, StringComparison.Ordinal)) {
                    bulundu = i;
                    break;
                }
            }
        }
        cihazIndex = bulundu >= 0 ? bulundu : 0;

        if (aktifCihaz != null) {
            bool halaVar = false;
            for (int i = 0; i < cihazlar.Length; i++) {
                if (string.Equals(cihazlar[i], aktifCihaz, StringComparison.Ordinal)) {
                    halaVar = true;
                    break;
                }
            }
            if (!halaVar) {
                Durdur();
                dene = false;
                mesaj = "Mikrofon bağlantısı koptu";
            }
        }
    }

    public void Sec(int index) {
        if (cihazlar.Length == 0) { cihazIndex = -1; return; }
        int yeni = ((index % cihazlar.Length) + cihazlar.Length) % cihazlar.Length;
        if (yeni == cihazIndex && aktifCihaz == cihazlar[yeni]) return;
        cihazIndex = yeni;
        mesaj = "";
        PlayerPrefs.SetString(PrefMic, SeciliCihaz);
        PlayerPrefs.Save();
        if (acik) {
            Durdur();
            Baslat();
        }
    }

    public void Sonraki(int yon) {
        if (cihazlar.Length == 0) return;
        Sec(cihazIndex + (yon < 0 ? -1 : 1));
    }

    public void Mikrofon(bool ac) {
        mesaj = "";
        if (!ac) {
            acik = false;
            dene = false;
            Durdur();
            return;
        }
        Yenile();
        if (cihazlar.Length == 0) {
            mesaj = "Mikrofon bulunamadı";
            acik = false;
            dene = false;
            return;
        }
        acik = true;
        Baslat();
    }

    void Baslat() {
        Durdur();
        string hedef = SeciliCihaz;
        if (string.IsNullOrEmpty(hedef)) {
            mesaj = "Mikrofon bulunamadı";
            acik = false;
            return;
        }
        int minF = 0, maxF = 0;
        try { Microphone.GetDeviceCaps(hedef, out minF, out maxF); } catch { }
        int istenenHz=maxF>0?Mathf.Clamp(VoiceHz,minF,maxF):Mathf.Max(minF,VoiceHz);
        mic=DeneAc(hedef,istenenHz);
        if(mic==null&&istenenHz!=44100)mic=DeneAc(hedef,44100);
        if(mic==null&&istenenHz!=16000)mic=DeneAc(hedef,16000);
        if (mic == null) {
            mesaj = "Mikrofon açılamadı";
            acik = false;
            dene = false;
            return;
        }
        aktifCihaz = hedef;
        kayitHz = Mathf.Max(8000, mic.frequency);
        kayitKanal = Mathf.Max(1, mic.channels);
        imlec = 0;
        cikisDoluluk = 0;
        faz = 0;
        oncekiOrnek = 0f;
        oncekiVar = false;
        kuyrukSure = 0f;
        sonrakiKontrol = Time.unscaledTime + 1f;
    }

    AudioClip DeneAc(string hedef, int hz) {
        try { return Microphone.Start(hedef, true, 2, hz); }
        catch { return null; }
    }

    void Durdur() {
        if (aktifCihaz != null) {
            try { Microphone.End(aktifCihaz); } catch { }
            aktifCihaz = null;
        }
        if (mic != null) {
            UnityEngine.Object.Destroy(mic);
            mic = null;
        }
        seviye = 0f;
        iletiyor = false;
        kuyrukSure = 0f;
        cikisDoluluk = 0;
        faz = 0;
        oncekiOrnek = 0f;
        oncekiVar = false;
        KonusmayiSifirla();
        testHat.Sil();
    }

    public static float YumusakKirp(float x) {
        float ax = Math.Abs(x);
        if (ax <= 0.85f) return x;
        float k = 0.85f + 0.15f * (float)Math.Tanh((ax - 0.85f) / 0.15f);
        return x < 0f ? -k : k;
    }

    // Linearly resamples mono audio at kaynakHz to target 48 kHz PCM16 frame buffer.
    // Returns the number of samples written to cikis (<= cikis.Length - cikisPos)
    // and advances kaynakPos / faz. Shared between live mic capture and unit tests.
    public static void ResampleMono(float[] kaynak, int kaynakAdet, int kaynakHz, int hedefHz,
                                    ref double faz, ref float onceki, ref bool oncekiVar,
                                    float kazanc, short[] cikis, ref int cikisPos, Action frameHazir) {
        if (kaynakAdet <= 0) return;
        if (!oncekiVar) {
            onceki = kaynak[0];
            oncekiVar = true;
        }
        double adim = (double)kaynakHz / hedefHz;
        // Phase index 0 maps to `onceki`, 1..kaynakAdet maps to kaynak[0..kaynakAdet-1].
        double toplam = kaynakAdet;
        while (faz < toplam) {
            int i0 = (int)Math.Floor(faz);
            float frac = (float)(faz - i0);
            float s0 = i0 == 0 ? onceki : kaynak[i0 - 1];
            int i1 = Math.Min(i0 + 1, kaynakAdet);
            float s1 = i1 == 0 ? onceki : kaynak[i1 - 1];
            float ham = s0 + (s1 - s0) * frac;
            float clipped = ham * kazanc;
            cikis[cikisPos++] = (short)Mathf.Clamp(Mathf.RoundToInt(clipped * 32767f), -32768, 32767);
            faz += adim;
            if (cikisPos >= cikis.Length) {
                frameHazir?.Invoke();
                cikisPos = 0;
            }
        }
        faz -= kaynakAdet;
        onceki = kaynak[kaynakAdet - 1];
    }

    void Kaydet(bool izin, bool pttBasili, bool agGonder) {
        if (!acik || !izin) {
            if (mic != null || aktifCihaz != null) Durdur();
            return;
        }
        float simdi = Time.unscaledTime;
        if (simdi >= sonrakiKontrol) {
            sonrakiKontrol = simdi + 1f;
            if (aktifCihaz != null) {
                bool kayitta = false;
                try { kayitta = Microphone.IsRecording(aktifCihaz); } catch { }
                if (!kayitta) {
                    Yenile();
                    if (cihazlar.Length > 0 && acik && mic == null) Baslat();
                }
            }
        }
        if (mic == null) {
            if (cihazlar.Length > 0 && string.IsNullOrEmpty(mesaj)) Baslat();
            if (mic == null) return;
        }

        if(sonPtt!=basKonus){
            KonusmayiSifirla();
            sonPtt=basKonus;
        }
        int p;
        try { p = Microphone.GetPosition(aktifCihaz); }
        catch { p = -1; }
        if (p < 0) return;

        int fark = (p + mic.samples - imlec) % mic.samples;
        if (fark > kayitHz / 2) {
            imlec = p;
            KonusmayiSifirla();
            return;
        }
        seviye = Mathf.MoveTowards(seviye, 0f, Time.unscaledDeltaTime * 2.4f);
        if (fark < 1) return;

        int okunacak = Math.Min(fark, kayitHz / 4);
        int hamBoyut = okunacak * kayitKanal;
        if (hamBuf.Length < hamBoyut) hamBuf = new float[hamBoyut];
        if(!mic.GetData(hamBuf, imlec))return;
        imlec = (imlec + okunacak) % mic.samples;

        // Avoid cancelling a differential mic or halving a single live stereo channel.
        if(kayitKanal==2){
            double left=0,right=0,cross=0;
            for(int i=0;i<okunacak;i++){
                float l=hamBuf[2*i],r=hamBuf[2*i+1];
                left+=l*l;right+=r*r;cross+=l*r;
            }
            bool single=cross<-.5*Math.Sqrt(left*right)||Math.Min(left,right)<.03*Math.Max(left,right);
            int channel=left>=right?0:1;
            for(int i=0;i<okunacak;i++)
                hamBuf[i]=single?hamBuf[2*i+channel]:.5f*(hamBuf[2*i]+hamBuf[2*i+1]);
        }else if (kayitKanal > 2) {
            float olcek = 1f / kayitKanal;
            for (int i = 0; i < okunacak; i++) {
                float top = 0f;
                int taban = i * kayitKanal;
                for (int c = 0; c < kayitKanal; c++) top += hamBuf[taban + c];
                hamBuf[i] = top * olcek;
            }
        }

        ResampleMono(hamBuf,okunacak,kayitHz,VoiceHz,ref faz,ref oncekiOrnek,ref oncekiVar,
            1f,cikisBuf,ref cikisDoluluk,()=>KonusmaKaresi(pttBasili,agGonder,simdi));
    }

    void KonusmayiSifirla(){
        kodlayici.Ara();gecmis=0;cikisDoluluk=0;faz=0;oncekiVar=false;
        oncekiGiris=oncekiCikis=kuyrukSure=0;otomatik=1;iletiyor=false;
    }
    void KonusmaKaresi(bool pressed,bool send,float now){
        // Remove DC and low mechanical rumble before measuring the voice gate.
        double energy=0;
        for(int i=0;i<N;i++){
            float x=cikisBuf[i]/32768f;
            float y=.989f*(oncekiCikis+x-oncekiGiris);
            oncekiGiris=x;oncekiCikis=y;
            energy+=y*y;
            cikisBuf[i]=(short)Mathf.Clamp(y*32767,-32767,32767);
        }
        float rms=(float)Math.Sqrt(energy/N)*kazanc;
        seviye=Mathf.Max(seviye,Mathf.Clamp01(rms*3.8f));
        bool open=basKonus?pressed:rms>=esik*(iletiyor?.62f:1f);
        if(open)kuyrukSure=basKonus?.12f:.38f;
        else kuyrukSure=Mathf.Max(0,kuyrukSure-.02f);
        if(open&&rms>.004f){
            float target=Mathf.Clamp(.115f/rms,.22f,4f);
            float end=Mathf.Lerp(otomatik,target,target<otomatik?.55f:.065f);
            float step=(end-otomatik)/N;
            for(int i=0;i<N;i++){
                otomatik+=step;
                cikisBuf[i]=Olcekle(cikisBuf[i]);
            }
            otomatik=end;
        }else for(int i=0;i<N;i++)cikisBuf[i]=Olcekle(cikisBuf[i]);
        if(kuyrukSure<=0){
            if(iletiyor)kodlayici.Ara();
            iletiyor=false;
            // Never retain pre-push microphone audio in push-to-talk mode.
            if(!basKonus){
                if(gecmis==2)Array.Copy(onKayit[1],onKayit[0],N);
                else gecmis++;
                Array.Copy(cikisBuf,onKayit[gecmis-1],N);
            }
            return;
        }
        iletiyor=true;
        for(int i=0;i<gecmis;i++)SesGonder(onKayit[i],send,now);
        gecmis=0;
        SesGonder(cikisBuf,send,now);
    }
    short Olcekle(short sample)=>(short)(32767*YumusakKirp(sample/32768f*kazanc*otomatik));
    void SesGonder(short[] frame,bool send,float now){
        bool monitor=dene&&(oda.d==null||oda.d.mod!=2);
        if(!monitor&&!send)return;
        string packet=kodlayici.Kodla(frame);
        if(monitor)testHat.Ekle(packet,now);
        if(send&&oda.d!=null)oda.Yolla("ses",mod,ses:packet);
    }

    public void Al(Ileti a) {
        if (oda.d == null || a == null) return;
        if (a.tip == "ses" && a.id >= 0 && a.id < 3 && a.ses != null && a.deger == oda.d.mod && oda.d.Ses(a.id, oda.ben)) {
            if(!kisiSustur[a.id])hat[a.id].Ekle(a.ses,Time.unscaledTime);
        }
    }

    public float GelenSeviye(int id) {
        if (id < 0 || id >= 3 || oda.d == null) return 0f;
        if (!oda.d.Ses(id, oda.ben)) return 0f;
        return Time.unscaledTime - hat[id].sonPaketZamani < 0.35f ? hat[id].gelenSeviye : 0f;
    }

    public bool Konusuyor(int id) {
        if (id < 0 || id >= 3 || oda.d == null) return false;
        if (!oda.d.Ses(id, oda.ben)) return false;
        return Time.unscaledTime - hat[id].sonPaketZamani < 0.35f && hat[id].gelenSeviye > 0.04f;
    }

    public void Guncelle(bool pttBasili = false) {
        float dt = Time.unscaledDeltaTime;
        foreach(var kanal in hat)kanal.alici.BekleyeniIsle(Time.unscaledTime);
        if(!dene&&!testHat.kaynak.mute)testHat.Sil();
        for (int i = 0; i < 3; i++) hat[i].gelenSeviye = Mathf.MoveTowards(hat[i].gelenSeviye, 0f, dt * 2.8f);
        testHat.gelenSeviye = Mathf.MoveTowards(testHat.gelenSeviye, 0f, dt * 2.8f);

        var d = oda.d;
        int r = oda.Rol;
        if (d == null) {
            if (mod >= 0) {
                KonusmayiSifirla();
                for (int i = 0; i < 3; i++) {
                    hat[i].Sil(); hat[i].kaynak.mute = true;
                    kisiSes[i] = 1f; kisiSustur[i] = false;
                }
                SesDuzeyUygula();
                fx.Stop(); uyari.Stop();akisKaynak.Stop();
                mod = -1; tur = -1;
            }
            testHat.kaynak.mute = !dene;
            Kaydet(acik, pttBasili, agGonder: false);
            return;
        }

        bool oyun = d.mod == 2, sessiz = oyun && r == 1;
        bool gecis = oda.TekKisi && oyun && mod == d.mod && tur == d.tur && r != oncekiRol;
        oncekiRol = r;
        if (tur != d.tur || mod != d.mod || gecis) {
            for (int i = 0; i < 3; i++) { hat[i].Sil(); hat[i].kaynak.mute = sessiz; }
            KonusmayiSifirla();
            if (oyun) dene = false;
            testHat.Sil();
            fx.Stop(); uyari.Stop();
            akisKaynak.Stop();sonOlay=d.servis.olay;sonTork=d.servis.tork;
            if (mic != null && aktifCihaz != null) {
                try { imlec = Math.Max(0, Microphone.GetPosition(aktifCihaz)); } catch { imlec = 0; }
            }
            tur = d.tur; mod = d.mod; son = Mathf.CeilToInt(d.sure)+1; hata = korna = 0;
            cayIcTik = cayKaristirTik = caySekerTik = cayDoldurTik = 0;
            // Discard sounds from the previous seat without replaying old events.
            if (gecis) {
                son = Mathf.CeilToInt(d.sure); hata = d.hata; korna = d.korna;
                cayIcTik = d.cayIcTik; cayKaristirTik = d.cayKaristirTik; caySekerTik = d.caySekerTik; cayDoldurTik = d.cayDoldurTik;
            }
            if (mod == 3) fx.PlayOneShot(dosya["motor"], .62f);
            if (mod == 4 && d.hata >= 3 && r != 1) fx.PlayOneShot(hataKlip, .75f);
        }
        testHat.kaynak.mute = oyun || !dene;
        bool izin = !oda.TekKisi && (!oyun || r != 2);
        Kaydet(izin, pttBasili, agGonder: !oda.TekKisi);

        if (!oyun || sessiz) return;
        ServisDinle(d.servis);
        int s = Mathf.CeilToInt(d.sure);
        if (d.hata > hata) fx.PlayOneShot(hataKlip, .75f);
        if (d.korna > korna) fx.PlayOneShot(dosya["korna"], .32f);
        if (d.cayIcTik > cayIcTik) fx.PlayOneShot(cayIcKlip, .52f);
        if (d.cayKaristirTik > cayKaristirTik) fx.PlayOneShot(cayKasikKlip, .48f);
        if (d.caySekerTik > caySekerTik) fx.PlayOneShot(caySekerKlip, .58f);
        if (d.cayDoldurTik > cayDoldurTik) fx.PlayOneShot(cayDoldurKlip, .48f);
        hata = d.hata; korna = d.korna;
        cayIcTik = d.cayIcTik; cayKaristirTik = d.cayKaristirTik; caySekerTik = d.caySekerTik; cayDoldurTik = d.cayDoldurTik;

        if (s < son) {
            if (s == 60 || s == 30 || s <= 10) Debug.Log("Zaman uyarısı " + s + " rol " + r);
            if (s <= 10) fx.PlayOneShot(dosya["bip"], .18f);
            if (son > 60 && s <= 60) uyari.PlayOneShot(dosya["k60"]);
            if (son > 30 && s <= 30) uyari.PlayOneShot(dosya["k30"]);
            if (son > 10 && s <= 10) uyari.PlayOneShot(dosya["k10"]);
            son = s;
        }
    }

    static AudioClip UretYumusakHata() {
        int n = (int)(Hz * .42f); // 420 ms warm cushioned two-note descending wood/marimba tone
        float[] a = new float[n];
        double faz = 0;
        for (int i = 0; i < n; i++) {
            float t = i / (float)Hz;
            float lt, f, env;
            if (t < .16f) {
                lt = t;
                f = 270f - lt * 120f;
                env = Mathf.Min(1f, lt / .014f) * Mathf.Exp(-lt * 13f);
            } else {
                lt = t - .16f;
                f = 190f - lt * 85f;
                env = Mathf.Min(1f, lt / .016f) * Mathf.Exp(-lt * 10.5f);
            }
            faz += 2.0 * Math.PI * f / Hz;
            float sig = Mathf.Sin((float)faz) * .72f + Mathf.Sin((float)(faz * 2.0)) * .16f + Mathf.Sin((float)(faz * .5)) * .20f;
            a[i] = Mathf.Clamp(sig * env * .55f, -1f, 1f);
        }
        var c = AudioClip.Create("YumusakHata", n, 1, Hz, false);
        c.SetData(a, 0);
        return c;
    }

    static AudioClip UretCozuldu() {
        int n = (int)(Hz * .44f); // 440 ms warm 3-note cozy bell chime (C5 -> E5 -> G5)
        float[] a = new float[n];
        float[] notalar = { 523.25f, 659.25f, 783.99f };
        float[] bas = { 0f, .09f, .18f };
        for (int i = 0; i < n; i++) {
            float t = i / (float)Hz;
            float top = 0f;
            for (int k = 0; k < 3; k++) {
                float lt = t - bas[k];
                if (lt < 0f) continue;
                float env = Mathf.Min(1f, lt / .010f) * Mathf.Exp(-lt * 10.5f);
                top += (Mathf.Sin(2f * Mathf.PI * notalar[k] * lt) * .78f + Mathf.Sin(2f * Mathf.PI * notalar[k] * 2f * lt) * .12f) * env;
            }
            a[i] = Mathf.Clamp(top * .28f, -1f, 1f);
        }
        var c = AudioClip.Create("Cozuldu", n, 1, Hz, false);
        c.SetData(a, 0);
        return c;
    }

    static AudioClip UretCayIc() {
        int n = (int)(Hz * .38f); // Soft cozy sip + gentle warm gulp
        float[] a = new float[n];
        var rng = new System.Random(41);
        float lp1 = 0f, lp2 = 0f;
        double faz = 0;
        for (int i = 0; i < n; i++) {
            float t = i / (float)Hz, u = i / (float)n;
            float env = Mathf.Pow(Mathf.Sin(u * Mathf.PI), 1.3f);
            float w = (float)rng.NextDouble() * 2f - 1f;
            lp1 += .18f * (w - lp1); lp2 += .18f * (lp1 - lp2);
            float f = 240f + u * 210f;
            faz += 2.0 * Math.PI * f / Hz;
            a[i] = Mathf.Clamp((lp2 * .70f + Mathf.Sin((float)faz) * .22f) * env * .55f, -1f, 1f);
        }
        var c = AudioClip.Create("CayIc", n, 1, Hz, false);
        c.SetData(a, 0);
        return c;
    }

    static AudioClip UretCayKasik() {
        int n = (int)(Hz * 1.15f); // Iconic Turkish ince-belli glass soft clink-clink-clink
        float[] a = new float[n];
        float[] vurus = { .02f, .24f, .47f, .70f, .92f };
        for (int i = 0; i < n; i++) {
            float t = i / (float)Hz;
            float top = 0f;
            for (int k = 0; k < vurus.Length; k++) {
                float lt = t - vurus[k];
                if (lt < 0f || lt > .20f) continue;
                float env = Mathf.Min(1f, lt / .0025f) * Mathf.Exp(-lt * 26f);
                float f1 = 1880f + (k % 2) * 110f;
                float f2 = 2740f - (k % 3) * 80f;
                top += (Mathf.Sin(2f * Mathf.PI * f1 * lt) * .65f + Mathf.Sin(2f * Mathf.PI * f2 * lt) * .25f) * env;
            }
            a[i] = Mathf.Clamp(top * .26f, -1f, 1f);
        }
        var c = AudioClip.Create("CayKasik", n, 1, Hz, false);
        c.SetData(a, 0);
        return c;
    }

    static AudioClip UretCaySeker() {
        int n = (int)(Hz * .16f); // Cute bubble plop into hot tea
        float[] a = new float[n];
        double faz = 0;
        for (int i = 0; i < n; i++) {
            float t = i / (float)Hz;
            float env = Mathf.Min(1f, t / .006f) * Mathf.Exp(-t * 28f);
            float f = 310f + (1f - Mathf.Exp(-t * 32f)) * 420f;
            faz += 2.0 * Math.PI * f / Hz;
            a[i] = Mathf.Clamp(Mathf.Sin((float)faz) * env * .50f, -1f, 1f);
        }
        var c = AudioClip.Create("CaySeker", n, 1, Hz, false);
        c.SetData(a, 0);
        return c;
    }

    static AudioClip UretCayDoldur() {
        int n = (int)(Hz * .62f); // Warm soft rising tea pouring trickle
        float[] a = new float[n];
        var rng = new System.Random(53);
        float lp1 = 0f, lp2 = 0f;
        double faz = 0;
        for (int i = 0; i < n; i++) {
            float u = i / (float)n;
            float env = Mathf.Sin(u * Mathf.PI);
            float w = (float)rng.NextDouble() * 2f - 1f;
            float alpha = .14f + u * .16f;
            lp1 += alpha * (w - lp1); lp2 += alpha * (lp1 - lp2);
            float f = 320f + u * 340f;
            faz += 2.0 * Math.PI * f / Hz;
            a[i] = Mathf.Clamp((lp2 * .68f + Mathf.Sin((float)faz) * .16f) * env * .55f, -1f, 1f);
        }
        var c = AudioClip.Create("CayDoldur", n, 1, Hz, false);
        c.SetData(a, 0);
        return c;
    }

    public static bool PcmKodlaCozTesti(out string hata){
        hata="";
        var src=new float[882];
        for(int i=0;i<src.Length;i++)src[i]=.24f*Mathf.Sin(2*Mathf.PI*440*i/44100);
        short[] dst=new short[N];
        int pos=0,frames=0;double phase=0;float previous=0;bool ready=false;
        ResampleMono(src,src.Length,44100,VoiceHz,ref phase,ref previous,ref ready,1,dst,ref pos,()=>frames++);
        if(frames!=1||pos>1){hata="44.1 kHz dönüşümü";return false;}
        var enc=new KonusmaKodlayici();
        var a=new KonusmaAlici();
        var b=new KonusmaAlici();
        string[] packets=new string[9];
        for(int i=0;i<packets.Length;i++){
            var json=Oda.PaketJson(new Ileti{tip="ses",id=2,tur=3,deger=2,ses=enc.Kodla(dst)});
            var msg=JsonUtility.FromJson<Ileti>(json);
            if(json.Length>900||msg.tip!="ses"||msg.id!=2||msg.tur!=3||msg.deger!=2){hata="Ses paketi";return false;}
            packets[i]=msg.ses;
            if(a.Al(packets[i],i*.02f)<0){hata="Opus çözme";return false;}
        }
        foreach(int i in new[]{0,1,3,3,6,4,5,7,8})b.Al(packets[i],i*.02f);
        if(b.Kurtarilan<1||b.tampon.Doluluk!=9*N){hata="Paket kurtarma";return false;}
        var clean=new float[2*N];var repaired=new float[2*N];
        float peak=0;
        for(int j=0;j<8;j++){
            a.tampon.Oku(clean,2,48000);b.tampon.Oku(repaired,2,48000);
            for(int i=0;i<clean.Length;i++){
                if(clean[i]!=repaired[i]){hata="Paket sırası";return false;}
                peak=Math.Max(peak,Math.Abs(clean[i]));
            }
        }
        if(peak<.05f||a.Al("invalid",1)>=0){hata="Çıkış seviyesi";return false;}
        return true;
    }
}
