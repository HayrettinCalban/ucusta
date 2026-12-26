using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Collections.Concurrent;
using System.Threading;
using UnityEngine;

// Bounded length-prefixed messages, one FIFO per direction. No Unity objects on worker threads.
sealed class Hat {
    TcpClient c;
    readonly ConcurrentQueue<string> gelen=new ConcurrentQueue<string>(),giden=new ConcurrentQueue<string>();
    readonly AutoResetEvent sinyal=new AutoResetEvent(false);
    public volatile bool bitti;
    public bool Oku(out string msg)=>gelen.TryDequeue(out msg);
    public void Yaz(string msg,bool opsiyonel=false){
        if(bitti)return;
        if(opsiyonel){if(giden.Count>24)return;}
        else if(giden.Count>180){Bitir();return;}
        giden.Enqueue(msg);sinyal.Set();
    }
    public void Bitir(){bitti=true;sinyal.Set();try{c.Close();}catch{}}
    public Hat(TcpClient tcp){
        c=tcp;c.NoDelay=true;c.SendTimeout=5000;c.ReceiveTimeout=11000;
        NetworkStream s=c.GetStream();
        new Thread(()=>{
            try{
                var br=new BinaryReader(s);
                while(!bitti){
                    int n=br.ReadInt32();if(n<1||n>12000||gelen.Count>400)break;
                    byte[] b=br.ReadBytes(n);if(b.Length!=n)break;
                    gelen.Enqueue(Encoding.UTF8.GetString(b));
                }
            }catch(Exception){}finally{Bitir();}
        }){IsBackground=true}.Start();
        new Thread(()=>{
            try{
                var bw=new BinaryWriter(s);
                while(!bitti){
                    if(!giden.TryDequeue(out string str)){sinyal.WaitOne(500);continue;}
                    var b=Encoding.UTF8.GetBytes(str);
                    bw.Write(b.Length);bw.Write(b);
                }
            }catch(Exception){}finally{Bitir();}
        }){IsBackground=true}.Start();
    }
}
public partial class Oda {
    public const int Port=47651;
    public Tur sunucu;
    TcpListener dinleyici;
    TcpClient aday;IAsyncResult bekle;
    Hat[] ag=new Hat[3];
    public Durum d;
    public int ben=-1;
    public bool Kurucu=>sunucu!=null;
    public bool TekKisi { get; private set; }
    public bool Baglaniyor=>relayHazirlaniyor||aday!=null||(!Kurucu&&(ag[0]!=null||(relayAktif&&relayConn[0].IsCreated))&&ben<0);
    public int Rol=>ben<0?-1:d.kim[ben].rol;
    public string bilgi="";
    public Action<Ileti> ozel;
    float simdi,son,kalp,bas;
    int no;
    static bool SanalAdaptormu(string metin){
        if(string.IsNullOrEmpty(metin))return false;
        string s=metin.ToLowerInvariant();
        return s.Contains("wsl")||s.Contains("vethernet")||s.Contains("virtualbox")||
               s.Contains("vmware")||s.Contains("hyper-v")||s.Contains("docker")||
               s.Contains("bluetooth")||s.Contains("npcap")||s.Contains("zerotier")||
               s.Contains("tailscale")||s.Contains("tap")||s.Contains("tun");
    }
    static bool OzelLanMi(byte[] b){
        if(b==null||b.Length!=4)return false;
        return b[0]==192&&b[1]==168 || b[0]==10 || (b[0]==172&&b[1]>=16&&b[1]<=31);
    }
    public static string Adres(){
        try{
            var oncelik=new List<string>();
            var diger=new List<string>();
            foreach(var ni in NetworkInterface.GetAllNetworkInterfaces()){
                if(ni.OperationalStatus!=OperationalStatus.Up)continue;
                if(ni.NetworkInterfaceType==NetworkInterfaceType.Loopback||ni.NetworkInterfaceType==NetworkInterfaceType.Tunnel)continue;
                bool sanal=SanalAdaptormu(ni.Name)||SanalAdaptormu(ni.Description);
                var props=ni.GetIPProperties();
                if(props==null)continue;
                foreach(var ua in props.UnicastAddresses){
                    if(ua.Address.AddressFamily!=AddressFamily.InterNetwork||IPAddress.IsLoopback(ua.Address))continue;
                    byte[] b=ua.Address.GetAddressBytes();
                    bool apipa=b[0]==169&&b[1]==254;
                    string s=ua.Address.ToString();
                    if(!sanal&&!apipa&&OzelLanMi(b)){
                        if(!oncelik.Contains(s))oncelik.Add(s);
                    }else if(!diger.Contains(s)&&!oncelik.Contains(s)){
                        diger.Add(s);
                    }
                }
            }
            oncelik.AddRange(diger);
            if(oncelik.Count>0)return string.Join("   ",oncelik);
        }catch{}
        try{
            string list="";
            foreach(var ip in Dns.GetHostAddresses(Dns.GetHostName()))
                if(ip.AddressFamily==AddressFamily.InterNetwork&&!IPAddress.IsLoopback(ip))list+=ip+"   ";
            return list.Trim();
        }catch{return "";}
    }
    public void Kapat(string mesaj=""){
        RelayKapat();
        foreach(var a in ag)a?.Bitir();
        ag=new Hat[3];aday?.Close();aday=null;dinleyici?.Stop();dinleyici=null;
        d=null;ben=-1;sunucu=null;bilgi=mesaj;TekKisi=false;
    }
    // All three seats are local. Use the same turn rules as a LAN game, without a listener.
    public void TekBaslat(bool ornek,string adim="",int senaryo=0,bool dinamik=true){
        Kapat();
        TekKisi=true;
        sunucu=new Tur();
        d=sunucu.d;
        d.ornek=ornek;d.dinamik=dinamik;
        d.senaryo=Durum.GecerliServis(senaryo)?senaryo:0;
        string temiz=Tur.TemizAd(adim);
        string[] varsayilan={"Kör",string.IsNullOrEmpty(temiz)?"Sağır":temiz,"Dilsiz"};
        for(int i=0;i<3;i++){
            sunucu.Baglan(i,true);
            ben=i;
            Yolla("ad",metin:varsayilan[i]);
            Yolla("rol",i);
            Yolla("hazir");
        }
        ben=d.Bul(1); // Start at the diagnostic device.
        simdi=Time.realtimeSinceStartup;
    }
    public void TekRol(int rol){
        if(!TekKisi || d.mod!=Durum.Oyna || rol<0 || rol>2 || rol==Rol)return;
        if(Rol==0)Yolla("kes",0,d.kim[ben].yatay,d.kim[ben].dikey,d.kim[ben].egil);
        d.kim[ben].ust=false;
        d.kim[ben].goster=false;
        d.kim[ben].okuyor=false;
        d.kim[ben].egil=0;
        ben=d.Bul(rol);
    }
    public void Kur(bool local=false){
        if(!local){KurRelay();return;}
        Kapat();
        try{
            dinleyici=new TcpListener(IPAddress.Loopback,Port);
            dinleyici.Start(3);sunucu=new Tur();sunucu.Baglan(0,true);ben=0;d=sunucu.d;
            simdi=Time.realtimeSinceStartup;
        }catch(Exception){Kapat("Oda açılamadı. Port başka bir odada kullanımda olabilir.");}
    }
    public void Gir(string girdi){
        string s=(girdi??"").Trim();
        if(IPAddress.TryParse(s,out var a)&&a.AddressFamily==AddressFamily.InterNetwork){
            Kapat();
            try{aday=new TcpClient();bekle=aday.BeginConnect(a,Port,null,null);bas=Time.realtimeSinceStartup;}
            catch(Exception){Kapat("IP adresine ulaşılamıyor.");}
            return;
        }
        GirRelay(s);
    }
    // Keep voice datagrams small, without serializing gameplay defaults.
    [Serializable] struct SesMesaji {
        public int id,tur,deger;
        public string tip,ses;
    }
    public static string PaketJson(Ileti a){
        if(a.tip!="ses")return JsonUtility.ToJson(a);
        return JsonUtility.ToJson(new SesMesaji{tip="ses",id=a.id,tur=a.tur,deger=a.deger,ses=a.ses});
    }
    void Gonder(int i,Ileti a,bool opsiyonel=false){
        if(i==ben){Yanit(a);return;}
        string json=PaketJson(a);
        if(relayAktif)RelayYaz(i,json,opsiyonel);
        else ag[i]?.Yaz(json,opsiyonel);
    }
    void Yanit(Ileti a){
        if(a.tip=="durum"){
            if(a.durum==null||!Durum.GecerliServis(a.durum.senaryo)){
                bilgi="Bu oda desteklenmeyen bir senaryo kullanıyor.";
                return;
            }
            ben=a.id;d=a.durum;
        }
        else if(d!=null && a.tur==d.tur)ozel?.Invoke(a);
    }
    void Isle(int i,Ileti a){
        if(a.tip=="kalp")return;
        if(a.tip=="ses"){
            if(a.tur!=d.tur||a.deger!=d.mod||string.IsNullOrEmpty(a.ses)||a.ses.Length>652)return;
            var parca=new Ileti{tip="ses",id=i,ses=a.ses,tur=d.tur,deger=d.mod};
            for(int j=0;j<3;j++)if(d.Ses(i,j))Gonder(j,parca,true);
            return;
        }
        Ileti yanit=sunucu.Al(i,a);d=sunucu.d;
        if(yanit!=null)Gonder(i,yanit);
        if(a.tip!="poz")son=0;
    }
    public void Yolla(string tip,int v=0,float x=0,float y=25,float e=0,bool parmak=false,string ses=null,bool kitap=false,int sayfa=0,float agiz=0,string metin=null,bool ust=false,float ux=0,float uy=0){
        if(d==null||ben<0)return;
        var a=new Ileti{tip=tip,deger=v,x=x,y=y,e=e,parmak=parmak,ust=ust,ux=ux,uy=uy,no=++no,tur=d.tur,ses=ses,kitap=kitap,sayfa=sayfa,agiz=agiz,metin=metin};
        if(Kurucu)Isle(ben,a);
        else if(relayAktif)RelayYaz(0,PaketJson(a),tip=="ses");
        else ag[0]?.Yaz(PaketJson(a),tip=="ses");
    }
    public void Guncelle(){
        float t=Time.realtimeSinceStartup;
        float zamanAsimi=RelayMi?25f:7f;
        if(Baglaniyor && t-bas>zamanAsimi){Kapat("Bağlantı zaman aşımına uğradı.");return;}
        RelayGuncelle(t);
        if(aday!=null && bekle.IsCompleted){
            try{aday.EndConnect(bekle);ag[0]=new Hat(aday);aday=null;}
            catch{Kapat("Oda bulunamadı. IP ve ağ ayarlarını kontrol et.");return;}
        }
        if(Kurucu){
            sunucu.Ilerle(Mathf.Max(0,t-simdi));simdi=t;
            if(TekKisi)return;
            if(dinleyici!=null && dinleyici.Pending()){
                var c=dinleyici.AcceptTcpClient();int i=ag[1]==null?1:ag[2]==null?2:-1;
                if(i<0)c.Close();
                else {ag[i]=new Hat(c);sunucu.Baglan(i,true);son=0;bilgi="";}
            }
        }else if(ben>=0&&kalp<t){Yolla("kalp");kalp=t+1;}
        for(int i=0;i<3;i++){
            var a=ag[i];if(a==null)continue;
            for(int j=0;j<240&&a.Oku(out var m);j++){
                try{var msg=JsonUtility.FromJson<Ileti>(m);if(Kurucu)Isle(i,msg);else Yanit(msg);}
                catch(Exception){a.Bitir();break;}
            }
            if(a.bitti){
                if(!Kurucu){Kapat(ben<0?"Oda dolu veya bağlantı kapandı.":"Oda sahibi ayrıldı. Tur iptal edildi.");return;}
                ag[i]=null;sunucu.Baglan(i,false);bilgi="Bir usta ayrıldı. Hazırlıklar sıfırlandı.";son=0;
            }
        }
        if(Kurucu&&t>=son){
            for(int i=1;i<=2;i++)if(ag[i]!=null||(relayAktif&&relayConn[i].IsCreated))Gonder(i,new Ileti{tip="durum",durum=d,id=i});
            son=t+(d.mod==2?.033f:.077f);
        }
    }
}
