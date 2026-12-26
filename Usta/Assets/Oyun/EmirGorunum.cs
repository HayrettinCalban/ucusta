using UnityEngine;

public sealed partial class MultiJet {
    readonly MaterialPropertyBlock boya=new MaterialPropertyBlock();
    readonly Servis normal=new Servis();
    bool emirVardi;
    void Renklendir(string key,string renk){
        if(parlak==key)return;
        var r=parts[key].GetComponent<Renderer>();
        if(renk==null){r.SetPropertyBlock(null);return;}
        boya.SetFloat("_Type",1);
        boya.SetColor("_Tint",Sahne.Renk(renk));
        r.SetPropertyBlock(boya);
    }
    void EmirGoster(Servis s){
        bool aktif=s!=null&&s.Emir;
        if(!aktif&&!emirVardi)return;
        emirVardi=aktif;
        if(!aktif)s=normal;
        int[] a=s.adim;
        void Kaydir(string k,float yuk,float yan=0){
            parts[k].position=raflar[k]+new Vector3(yan,yuk,0);
        }
        Kaydir("EgrSoket",a[1]>0&&!s.Bitti(1)?.036f:0,a[1]>0&&!s.Bitti(1)?.049f:0);
        Kaydir("EgrCivata1",(s.egrSok&1)>(s.egrTak&1)?.034f:0);
        Kaydir("EgrCivata2",(s.egrSok&2)>(s.egrTak&2)?.034f:0);
        Kaydir("EgrValf",a[1]==2||a[1]==3?.047f:0);
        Renklendir("EgrKurum",s.pasli?"A54A27":null);
        bool acik=a[2]>0&&!s.Bitti(2);
        parts["MotorUstKapak"].localRotation=Quaternion.Euler(acik?-22:0,0,0);
        Kaydir("MotorUstKapak",acik?.022f:0);
        for(int i=1;i<=4;i++){
            bool bozuk=i==s.silindir&&s.Var(2);
            parts["YakitSeviye"+i].localScale=new Vector3(1,bozuk&&a[2]<6?1.44f:1,1);
            Kaydir("DonusKlips"+i,bozuk&&a[2]>=3&&a[2]<7?.032f:0);
            Kaydir("Enjektor"+i,bozuk&&a[2]>=4&&a[2]<6?.064f:0);
            Kaydir("KizdirmaSapka"+i,a[3]>0&&!s.Bitti(3)&&i==s.arizali?.037f:0);
            Kaydir("KizdirmaBuji"+i,a[3]==2&&i==s.arizali?.041f:0);
            Kaydir("HavaKlips"+i,(s.klips&(1<<(i-1)))!=0&&!s.Bitti(6)?.036f:0);
        }
        Kaydir("KutupArti",a[7]>=2&&a[7]<=4?.038f:0);
        Kaydir("KutupEksi",a[7]>=1&&a[7]<=5?.038f:0);
        parts["Oksit"].gameObject.SetActive(a[7]<3);
        for(int i=1;i<=6;i++)Kaydir("Sigorta"+i,s.Var(7)&&i==s.yuva&&a[7]<4?.032f:0);
        parts["FiltreKartus"].gameObject.SetActive(a[5]!=2);
        parts["FiltreOring"].gameObject.SetActive(a[5]!=2);
        Renklendir("FiltreOring",s.kartus==2?"49C894":null);
        Renklendir("FiltreKartus",a[5]>=3?"F7B836":null);
        parts["FiltreGovdeYazi"].gameObject.SetActive(!blind&&s.kartus==1);
        parts["HavaKutuKapak"].localRotation=Quaternion.Euler(a[6]>=1&&!s.Bitti(6)?72:0,0,0);
        parts["HavaFiltre"].gameObject.SetActive(a[6]!=2||parlak=="HavaFiltre");
        Renklendir("HavaFiltre",a[6]>=3?"F5BD49":null);
        Kaydir("MafFis",a[6]==4?.054f:0);
        parts["Yirtik"].gameObject.SetActive(s.Var(8)&&s.yirtik&&a[8]<3);
        Renklendir("TurboHortum",s.yirtik&&a[8]>=3?"2974CB":null);
    }
}
