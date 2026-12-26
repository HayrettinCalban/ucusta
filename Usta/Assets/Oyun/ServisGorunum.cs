using UnityEngine;
using System.Collections.Generic;

public sealed partial class MultiJet {
    readonly Dictionary<string,Vector3> raflar=new Dictionary<string,Vector3>();
    readonly List<Vector3> kayisYolu=new List<Vector3>();
    readonly List<float> uzunluk=new List<float>();
    readonly Transform[] iz=new Transform[5];
    readonly Transform[] damla=new Transform[10];
    readonly MaterialPropertyBlock vurgu=new MaterialPropertyBlock();
    string tutulan="",ucAdi="",parlak="";
    float konum;
    Transform stetParent;
    Vector3 stetPos;
    Quaternion stetRot;
    Transform Detay(string ad,string renk,PrimitiveType tip){
        var go=GameObject.CreatePrimitive(tip);
        go.name=ad;
        
        if(Application.isPlaying)Object.Destroy(go.GetComponent<Collider>());
        else Object.DestroyImmediate(go.GetComponent<Collider>());
        var mat=new Material(parts["VKayis"].GetComponent<Renderer>().sharedMaterial);
        mat.SetFloat("_Type",1);
        mat.SetColor("_Tint",Sahne.Renk(renk));
        go.GetComponent<Renderer>().sharedMaterial=mat;
        return go.transform;
    }
    void Hazirla(){
        foreach(var kv in parts)raflar[kv.Key]=kv.Value.position;
        // Arc samples and tangents follow the belt built in Sanat/MultiJet.py.
        for(int i=0;i<3;i++){
            var p=pulleys[i].position;
            Vector3 u=p-pulleys[(i+2)%3].position,v=pulleys[(i+1)%3].position-p;
            float a=Mathf.Atan2(u.z,u.x)-Mathf.PI*.5f;
            float da=Mathf.Repeat(Mathf.Atan2(v.z,v.x)-Mathf.PI*.5f-a,Mathf.PI*2);
            for(int j=0;j<=8;j++){
                float t=a+da*j/8;
                kayisYolu.Add(p+new Vector3(.079f*Mathf.Cos(t),.028f,.079f*Mathf.Sin(t)));
            }
        }
        kayisYolu.Add(kayisYolu[0]);uzunluk.Add(0);
        for(int i=1;i<kayisYolu.Count;i++)
            uzunluk.Add(uzunluk[i-1]+Vector3.Distance(kayisYolu[i-1],kayisYolu[i]));
        for(int i=0;i<iz.Length;i++){
            iz[i]=Detay("Kayış izi",i==0?"F2B63F":"71868A",PrimitiveType.Cube);
            iz[i].localScale=new Vector3(.014f,.002f,.013f);
        }
        for(int i=0;i<damla.Length;i++){
            damla[i]=Detay("Akış","E0ECE4",PrimitiveType.Sphere);
            damla[i].gameObject.SetActive(false);
        }
        Kayis(0);
    }
    void Kayis(float dt){
        float boy=uzunluk[uzunluk.Count-1];
        konum=Mathf.Repeat(konum+.63f*dt,boy);
        for(int i=0;i<iz.Length;i++){
            float d=Mathf.Repeat(konum+i*boy/iz.Length,boy);
            int j=1;
            while(j<uzunluk.Count-1&&uzunluk[j]<d)j++;
            Vector3 dir=kayisYolu[j]-kayisYolu[j-1];
            iz[i].SetPositionAndRotation(kayisYolu[j-1]+dir.normalized*(d-uzunluk[j-1]),Quaternion.LookRotation(dir));
        }
    }
    void Iade(string key){
        if(key=="")return;
        var tr=parts[key];
        if(key=="Stetoskop"){
            tr.SetParent(stetParent,false);
            tr.localPosition=stetPos;tr.localRotation=stetRot;
        }else tr.SetPositionAndRotation(raflar[key],Quaternion.identity);
    }
    void Vurgula(string key){
        if(key!=""&&!parts.ContainsKey(key))key="";
        if(key==parlak)return;
        if(parlak!=""){
            var old=parts[parlak].GetComponent<Renderer>();
            old.SetPropertyBlock(null);
            if(parlak.Contains("Sigorta")||parlak.StartsWith("YedekPul")){
                vurgu.SetFloat("_Tactile",.23f);old.SetPropertyBlock(vurgu);
            }
        }
        parlak=key;
        if(key=="")return;
        vurgu.SetFloat("_Tactile",.84f);
        parts[key].GetComponent<Renderer>().SetPropertyBlock(vurgu);
    }
    readonly Kisi bakis=new Kisi{rol=0};
    public static void UygulamaPozu(Servis s,out Vector3 p,out Quaternion q){
        var merkez=ServisHedef.Merkez(s.hedef);
        if(s.islem=="tork"||s.islem=="sok"){
            float t=Mathf.Repeat(s.sure,Servis.TikArasi)/Servis.TikArasi;
            q=Quaternion.Euler(0,-66+17*Mathf.Sin(Mathf.PI*t),0);
            float yuk=s.uc==0?.142f:s.uc==1?.115f:.122f;
            p=merkez+Vector3.up*yuk-q*new Vector3(0,0,.169f);
        }else{
            bool yag=s.islem=="yag",vakum=s.islem=="vakum";
            p=merkez+(yag?new Vector3(.19f,.25f,0):vakum?new Vector3(.143f,.194f,0):new Vector3(.205f,.135f,-.185f));
            q=yag?Quaternion.Euler(0,0,92):vakum?Quaternion.identity:Quaternion.Euler(15,-41,0);
        }
    }
    public void ServisGoster(Servis s,UstaFigur u,Camera cam,bool yerel,float x,float y,float e,Ray? ustRay=null,string incele=""){
        if(stetParent==null){
            stetParent=stethoscope.parent;stetPos=stethoscope.localPosition;stetRot=stethoscope.localRotation;
        }
        string yeni=s?.alet??"",uc=yeni=="Lokma"?s.UcAdi:"";
        if(yeni!=tutulan){Iade(tutulan);tutulan=yeni;}
        if(uc!=ucAdi){Iade(ucAdi);ucAdi=uc;}
        stethoscope.gameObject.SetActive(!yerel||ustRay.HasValue||yeni=="Stetoskop");
        bakis.yatay=x;bakis.dikey=y;bakis.egil=e;
        string nişan="";
        if(s!=null){
            if(yerel&&incele==""){
                nişan=ustRay.HasValue?ServisHedef.BulRay(ustRay.Value,yeni!=""):ServisHedef.Bul(bakis,yeni!="");
                if(s.Emir&&nişan==""&&yeni=="")nişan=ustRay.HasValue?ServisHedef.BulRay(ustRay.Value,true):ServisHedef.Bul(bakis,true);
            }else if(incele!=""){
                nişan=incele;
            }
        }
        if(s!=null&&s.huni&&nişan=="YagKapak")nişan="Huni";
        if(s!=null&&s.Emir&&s.adim[6]>0&&s.adim[6]<5&&nişan=="HavaKutuKapak")nişan="HavaFiltre";
        Vurgula(nişan);
        EmirGoster(s);
        bool hunili=s!=null&&s.huni;
        parts["YagKapak"].gameObject.SetActive(!hunili);
        bool acik=s!=null&&s.adim[4]>=3&&!s.Bitti(4);
        parts["YagKapak"].position=raflar["YagKapak"]+(acik?new Vector3(.062f,.022f,0):Vector3.zero);
        parts["YagKapak"].localRotation=Quaternion.Euler(0,0,acik?-65:0);
        if(yeni!="Huni")parts["Huni"].position=hunili?raflar["YagKapak"]+Vector3.up*.061f:raflar["Huni"];
        parts["YagCubuk"].position=raflar["YagCubuk"]+Vector3.up*(s!=null&&(s.bos||s.adim[4]==1)&&!s.dolu?.045f:0);
        parts["EgrKurum"].gameObject.SetActive(s==null||!s.temiz);
        parts["FiltreKapak"].position=raflar["FiltreKapak"]+Vector3.up*(s!=null&&!s.filtre&&s.adim[5]>0?.047f:0);
        bool akis=s!=null&&(s.islem=="sprey"||s.islem=="yag"||s.islem=="vakum");
        foreach(var t in damla)t.gameObject.SetActive(akis);
        if(yeni=="")return;

        var a=parts[yeni];
        Transform el=u.Hand(1);
        var basis=(yerel&&!ustRay.HasValue)?cam.transform.rotation:u.root.rotation;
        var p=el.TransformPoint(new Vector3(0,.119f,.044f));
        Quaternion q=basis*Quaternion.Euler(-33,-32,0);
        if(yeni=="Stetoskop"){
            if(a.parent!=null)a.SetParent(null,false);
            q=basis*Quaternion.Euler(0,-114,-14);
        }
        if(yeni.StartsWith("Bidon")||yeni=="SpreyKutu"||yeni=="VakumPompa"||yeni=="Huni")
            q=basis*Quaternion.Euler(-12,18,-12);
        if(yeni=="Avometre")q=basis*Quaternion.Euler(-56,-18,-6);
        if(s.hedef!=""){
            var hedef=ServisHedef.Merkez(s.hedef);
            UygulamaPozu(s,out p,out q);
            if(akis){
                bool yag=s.islem=="yag",vakum=s.islem=="vakum";
                var start=p+q*(yag?new Vector3(-.105f,.06f,0):vakum?new Vector3(-.022f,-.15f,-.17f):new Vector3(0,.114f,.136f));
                for(int i=0;i<damla.Length;i++){
                    float f=Mathf.Repeat(s.sure*2.4f+i*.1f,1);
                    var t=damla[i];
                    t.position=Vector3.Lerp(start,hedef+Vector3.up*(yag?.084f:.025f),vakum?1-f:f);
                    t.localScale=Vector3.one*(yag||vakum?.017f:.009f+.018f*f);
                    if(!yag&&!vakum)t.position+=new Vector3(Mathf.Sin(i*9),0,Mathf.Cos(i*9))*.045f*f;
                    t.GetComponent<Renderer>().sharedMaterial.SetColor("_Tint",Sahne.Renk(yag?"E49B28":vakum?"654333":"DFF6F8"));
                }
            }
        }
        if(yeni=="YedekHava"&&s.ters)q*=Quaternion.Euler(0,180,0);
        a.SetPositionAndRotation(p,q);
        if(uc!=""){
            parts[uc].SetPositionAndRotation(a.TransformPoint(new Vector3(0,-.011f,.169f)),q*Quaternion.Euler(180,0,0));
        }
    }
}
