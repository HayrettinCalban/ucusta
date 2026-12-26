using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.IO;

public class Sahne {
    public Camera cam;
    public bool serbestKam,serbestRenkli;
    public Vector3 serbestPoz,serbestBak;
    public bool ustBak;
    public float ustX,ustY=67f;
    public string InceleAnahtar {get;private set;}="";
    readonly MultiJet motor;
    public float MarsAni {get;private set;}=-10;
    bool calisiyor;
    float yakin,ustT;
    Vector3 odak;
    Dictionary<string,Mesh> parca=new Dictionary<string,Mesh>();
    Dictionary<string,Material> boya=new Dictionary<string,Material>();
    Shader shader;
    UstaFigur[] ustalar=new UstaFigur[3];
    Transform[] far=new Transform[4];
    Transform[] duman=new Transform[9],kivilcim=new Transform[14];
    public readonly AtolyeKedisi tekir;

    // Preserved Interactive Turkish Tea Set on Fiat Egea Left Fender
    Transform cayBardak,cayKasik,caySeker;
    Transform[] tabakSeker=new Transform[3];
    static readonly Vector3[] sekerOfset={
        new Vector3(-.074f,.012f,-.040f),
        new Vector3(-.050f,.012f,-.064f),
        new Vector3(-.064f,.032f,-.052f)
    };
    static readonly float[] sekerAci={16f,-24f,32f};
    Transform[] caySivi=new Transform[5];
    Transform[] cayBuhar=new Transform[5];

    Light isik;
    float hataT=-10,kornaT=-10,ilkT=-10;
    int hatalar,kornalar;
    Vector3 kaynak;

    public static Color Renk(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
    Material Mat(string c,float grey){
        string key=c+Mathf.RoundToInt(grey*100);
        if(boya.TryGetValue(key,out Material m))return m;
        m=new Material(shader);m.SetFloat("_Flat",grey);
        if(c!=""){
            m.SetFloat("_Type",1);
            var col=Renk(c.TrimEnd('!'));col.a=c.EndsWith("!")?1:.21f;m.SetColor("_Tint",col);
        }
        boya[key]=m;return m;
    }
    void Yukle(){
        using(var f=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Atolye").bytes))){
            while(f.BaseStream.Position<f.BaseStream.Length){
                string k=f.ReadString();int n=f.ReadInt32(),m=f.ReadInt32();
                var v=new Vector3[n];var norm=new Vector3[n];var col=new Color32[n];
                for(int j=0;j<n;j++){
                    v[j]=new Vector3(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
                    norm[j]=new Vector3(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
                    col[j]=new Color32(f.ReadByte(),f.ReadByte(),f.ReadByte(),f.ReadByte());
                }
                int[] t=new int[m];System.Buffer.BlockCopy(f.ReadBytes(m*4),0,t,0,m*4);
                System.Array.Reverse(t); // Swap winding after Blender Z-up to Unity Y-up reflection.
                Mesh mesh=new Mesh{name=k,indexFormat=IndexFormat.UInt32,vertices=v,normals=norm,colors32=col,triangles=t};
                mesh.RecalculateBounds();mesh.UploadMeshData(true);parca[k]=mesh;
            }
        }
    }
    Transform Model(string k,float grey){
        GameObject o=new GameObject(k);o.AddComponent<MeshFilter>().sharedMesh=parca[k];
        o.AddComponent<MeshRenderer>().sharedMaterial=Mat("",grey);return o.transform;
    }
    Transform Sekil(string c,float grey,PrimitiveType tip=PrimitiveType.Sphere,Transform parent=null){
        var o=GameObject.CreatePrimitive(tip);
        if(Application.isPlaying)Object.Destroy(o.GetComponent<Collider>());
        else Object.DestroyImmediate(o.GetComponent<Collider>());
        o.GetComponent<Renderer>().sharedMaterial=Mat(c,grey);
        o.transform.SetParent(parent,false);return o.transform;
    }
    static void Cubuk(Transform t,Vector3 a,Vector3 b,float gen){
        t.position=(a+b)*.5f;t.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
        t.localScale=new Vector3(gen,(b-a).magnitude*.5f+.003f,gen);
    }
    static void Koy(Transform t,Vector3 p,float x,float y,float z){
        t.localPosition=p;t.localScale=new Vector3(x,y,z);
    }
    TextMesh Yazi(Vector3 p,float size,string col){
        var t=new GameObject("Ekran").AddComponent<TextMesh>();t.transform.position=p;
        t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.GetComponent<MeshRenderer>().sharedMaterial=t.font.material;
        t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.fontStyle=FontStyle.Bold;
        t.fontSize=92;t.characterSize=size;t.color=Renk(col);return t;
    }

    public Sahne(){
        shader=Resources.Load<Shader>("Mine");Yukle();
        cam=new GameObject("Bakış").AddComponent<Camera>();cam.tag="MainCamera";
        cam.gameObject.AddComponent<AudioListener>();cam.gameObject.AddComponent<Ton>();
        cam.nearClipPlane=.035f;cam.farClipPlane=32;cam.fieldOfView=68;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Renk("FFD595");
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=14;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;QualitySettings.shadowCascades=2;
        var sun=new GameObject("Gün").AddComponent<Light>();sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(52,-31,0);sun.shadows=LightShadows.Soft;sun.shadowBias=.017f;sun.shadowNormalBias=.24f;
        RenderSettings.sun=sun;QualitySettings.antiAliasing=4;
        isik=new GameObject("Far").AddComponent<Light>();isik.type=LightType.Point;isik.range=4;isik.color=Renk("FFDF8D");isik.transform.position=new Vector3(0,.82f,-1.35f);

        // The vehicle shell and removable service groups share the garage origin.
        Model("Garage",0).GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        Model("Sedan",.38f);
        motor=new MultiJet(Model);
        tekir=new AtolyeKedisi(Model);
        // Egea.blend, 1. kare. Kaput açısı model verisine işlendi.
        // Ön tampon üzerindeki iki projektörü iki yanda ayrı ayrı izler.
        for(int i=0;i<4;i++){
            far[i]=Sekil("FFF7B1!",.6f);
            bool ic=i%2==0;
            Koy(far[i],new Vector3((i<2?1:-1)*(ic?.715f:.912f),ic?.814f:.825f,ic?-1.009f:-.969f),ic?.112f:.134f,.093f,.061f);
        }
        for(int i=0;i<9;i++)duman[i]=Sekil("96A29E",.47f);
        for(int i=0;i<14;i++)kivilcim[i]=Sekil("FFE450!",.97f);

        // Preserved Interactive Turkish Tea Set on Fiat Egea Left Fender Lip
        Model("CayTabak",.52f);
        cayBardak=Model("CayBardak",.88f);cayBardak.position=Panel.CayTabani;
        for(int i=0;i<5;i++){
            caySivi[i]=Model("CaySivi"+(i+1),.78f);
            caySivi[i].SetParent(cayBardak,false);
            caySivi[i].localPosition=Vector3.zero;
        }
        cayKasik=Model("CayKasik",.92f);cayKasik.SetParent(cayBardak,false);cayKasik.localPosition=new Vector3(0,.187f,0);
        caySeker=Model("CaySeker",.96f);caySeker.gameObject.SetActive(false);
        for(int i=0;i<3;i++){
            tabakSeker[i]=Model("CaySeker",.96f);
            tabakSeker[i].position=Panel.CayTabani+sekerOfset[i];
            tabakSeker[i].rotation=Quaternion.Euler(0,sekerAci[i],0);
        }
        for(int i=0;i<5;i++)cayBuhar[i]=Sekil("FFF3DA",.55f);

        Model("Decor",0).GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        Model("Kettle",.3f).position=new Vector3(3.67f,1.07f,-.19f);

        var cloth=new Material(shader);cloth.SetFloat("_Type",2);cloth.SetTexture("_Kumas",Resources.Load<Texture2D>("UstaKumas"));cloth.SetFloat("_Flat",.7f);
        using(var f=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Ustalar").bytes)))
            for(int i=0;i<3;i++)ustalar[i]=new UstaFigur(i,f,cloth);
        motor.Equip(ustalar[0]);
        book=Model("Book",.5f);leaf=Model("Leaf",.5f);diagram=Model("Diagram",.5f);
        leaf.SetParent(book,false);diagram.SetParent(book,false);
        for(int i=0;i<7;i++){
            lines[i]=Yazi(new Vector3(-.163f,.146f-.046f*i,-.019f),i==0?.00365f:.00253f,i==0?"904230":"214544");
            lines[i].transform.SetParent(book,false);
        }
        for(int i=0;i<62;i++)motes[i]=Sekil(i<7?"FCE3BA":"FFE1A3!",0);
    }

    Transform book,leaf,diagram;
    Transform[] motes=new Transform[62];
    TextMesh[] lines=new TextMesh[7];
    int page;
    float flip=-1;

    void Book(Kisi k,bool local,float t,bool uiOverlay){
        if(local){
            book.position=cam.transform.TransformPoint(new Vector3(0,-.08f,.594f));book.rotation=cam.transform.rotation;
        }else{
            book.position=ustalar[2].Point(new Vector3(0,1.31f,.59f));
            book.rotation=ustalar[2].root.rotation*Quaternion.Euler(-21,0,0);
        }
        book.gameObject.SetActive(k.okuyor&&!uiOverlay);
        if(!book.gameObject.activeSelf)return;
        if(k.sayfa!=page){flip=t;page=k.sayfa;}
        float u=Mathf.Clamp01((t-flip)*3.1f);
        leaf.gameObject.SetActive(u<1);
        leaf.localPosition=Vector3.back*.022f;
        leaf.localRotation=Quaternion.Euler(0,180*(page%2==1?u:1-u),0);
        diagram.gameObject.SetActive(false);
        for(int i=0;i<7;i++)lines[i].gameObject.SetActive(false);
    }

    void Efekt(Durum d,float t){
        if(d.hata>hatalar){
            hataT=t;if(hatalar==0)ilkT=t;
            var k=d.Bul(0)>=0?d.kim[d.Bul(0)]:new Kisi{rol=0};
            kaynak=Panel.Kes(k,.75f);
        }
        if(d.korna>kornalar)kornaT=t;
        hatalar=d.hata;kornalar=d.korna;
        bool yak=t-kornaT<.53f&&Mathf.Sin((t-kornaT)*24)>0;
        foreach(var x in far)x.gameObject.SetActive(yak);
        isik.intensity=yak?5:0;
        Shader.SetGlobalFloat("_FarlariYak",yak?1:0);
        for(int j=0;j<14;j++){
            float f=t-hataT;
            kivilcim[j].gameObject.SetActive(f<.46f);
            if(f>=.46f)continue;
            var v=new Vector3(Mathf.Cos(j*4),1+j%4*.31f,Mathf.Sin(j*4));
            Cubuk(kivilcim[j],kaynak+f*(v-Vector3.up*4*f),kaynak+f*(v-Vector3.up*4*f)+v*.038f,.013f);
        }
        float h=t-ilkT;
        for(int j=0;j<9;j++){
            float f=h-.144f*j;
            duman[j].gameObject.SetActive(f>=0&&f<1.31f);
            if(f<0||f>=1.31f)continue;
            duman[j].position=new Vector3(-.40f+.059f*Mathf.Sin(j)+.163f*f,.95f+.38f*f,.35f);
            duman[j].localScale=Vector3.one*(.059f+.107f*f)*Mathf.Min(1,5*(1.31f-f));
        }
    }

    void CizCay(Durum d,bool oyun,int r,float t){
        int seviye=oyun?Mathf.Clamp(d.caySeviye,0,5):5;
        for(int i=0;i<5;i++)caySivi[i].gameObject.SetActive(seviye==i+1);

        Vector3 tabakPoz=Panel.CayTabani;
        if(oyun&&d.cayIcSure>0f&&d.cayIcen>=0&&d.cayIcen<3){
            float p=1f-Mathf.Clamp01(d.cayIcSure/1.35f);
            float kaldir=p<.30f?Mathf.SmoothStep(0,1,p/.30f):(p<.72f?1f:Mathf.SmoothStep(1,0,(p-.72f)/.28f));
            float egim=p<.24f?0f:(p<.76f?Mathf.Sin((p-.24f)/.52f*Mathf.PI):0f);
            Vector3 agiz;Quaternion agizRot;
            if(d.cayIcen==r){
                agiz=cam.transform.TransformPoint(new Vector3(.04f,-.22f,.29f));
                agizRot=cam.transform.rotation*Quaternion.Euler(-48f*egim,0,10f*egim);
            }else{
                var kafa=ustalar[d.cayIcen].head;
                agiz=kafa.position+kafa.forward*.23f-Vector3.up*.08f;
                agizRot=kafa.rotation*Quaternion.Euler(-44f*egim,0,0);
            }
            cayBardak.position=Vector3.Lerp(tabakPoz,agiz,kaldir)+Vector3.up*(kaldir*(1f-kaldir)*.12f);
            cayBardak.rotation=Quaternion.Slerp(Quaternion.identity,agizRot,kaldir);
        }else{
            cayBardak.position=tabakPoz;
            cayBardak.rotation=Quaternion.identity;
        }

        if(oyun&&d.cayKaristirSure>0f){
            float sU=d.cayKaristirSure*15f;
            cayKasik.localPosition=new Vector3(Mathf.Cos(sU)*.014f,.187f+Mathf.Sin(sU*2f)*.0035f,Mathf.Sin(sU)*.014f);
            cayKasik.localRotation=Quaternion.Euler(Mathf.Sin(sU)*12f,sU*Mathf.Rad2Deg,Mathf.Cos(sU)*12f);
        }else{
            cayKasik.localPosition=Vector3.Lerp(cayKasik.localPosition,new Vector3(0,.187f,0),Mathf.Clamp01(Time.unscaledDeltaTime*10f));
            cayKasik.localRotation=Quaternion.Slerp(cayKasik.localRotation,Quaternion.identity,Mathf.Clamp01(Time.unscaledDeltaTime*10f));
        }

        int atilan=oyun?Mathf.Max(0,d.caySeker):0;
        int sekerMod=atilan%3;
        int tabakKalan=atilan==0?3:(sekerMod==0?0:3-sekerMod);
        for(int i=0;i<3;i++)tabakSeker[i].gameObject.SetActive(i<tabakKalan);

        bool sekerAktif=oyun&&d.caySekerSure>0f;
        caySeker.gameObject.SetActive(sekerAktif);
        if(sekerAktif){
            float p=1f-Mathf.Clamp01(d.caySekerSure/.65f);
            Vector3 bas=Panel.CayTabani+sekerOfset[Mathf.Clamp(tabakKalan,0,2)];
            Vector3 son=cayBardak.position+cayBardak.up*(.045f+seviye*.024f);
            caySeker.position=Vector3.Lerp(bas,son,p)+Vector3.up*(p*(1f-p)*.82f);
            caySeker.rotation=Quaternion.Euler(p*360f,p*220f,p*140f);
        }

        bool caySicak=seviye>0;
        Vector3 agizUst=cayBardak.position+cayBardak.up*.195f;
        for(int i=0;i<5;i++){
            cayBuhar[i].gameObject.SetActive(caySicak);
            if(!caySicak)continue;
            float f=Mathf.Repeat(t*.52f+i*.20f,1f);
            cayBuhar[i].position=agizUst+new Vector3(.016f*Mathf.Sin(f*5f+i),f*.16f,.014f*Mathf.Cos(f*4f+i));
            cayBuhar[i].localScale=Vector3.one*(.016f*Mathf.Sin(f*Mathf.PI));
        }
    }

    public Vector3 BasUstu(int rolIndex){
        if(rolIndex<0||rolIndex>=3||ustalar[rolIndex]==null||ustalar[rolIndex].head==null)return Vector3.zero;
        return ustalar[rolIndex].head.position+Vector3.up*.40f;
    }

    public static Vector3 UstGoz(int r)=>new Vector3(r==1?.18f:r==2?-.22f:-.04f,2.34f,-.82f);

    public void Ciz(Durum d,int r,float x,float y,float e,bool parmak,bool kitap,int sayfa){
        bool oyun=d!=null&&d.mod==2,kor=oyun&&r==0&&!(serbestKam&&serbestRenkli);
        float t=Time.unscaledTime;
        Shader.SetGlobalFloat("_Blind",kor?1:0);
        bool calis=d!=null&&d.mod==Durum.Kazan;
        if(calis&&!calisiyor)MarsAni=t;
        calisiyor=calis;
        motor.UpdateView(kor, 0f, calis);
        ustT=Mathf.MoveTowards(ustT,oyun&&ustBak&&!serbestKam?1f:0f,Time.unscaledDeltaTime*6.5f);
        if(serbestKam){
            cam.fieldOfView=50;
            cam.transform.position=serbestPoz;
            cam.transform.LookAt(serbestBak);
        }else if(oyun){
            var gozPoz=Panel.Goz(r,e);
            var gozRot=Panel.Bak(r,x,y);
            float gozFov=68-e*7;
            bool calisma=kor&&d.servis.hedef!=""&&ustT<.05f;
            if(calisma)odak=ServisHedef.Merkez(d.servis.hedef);
            yakin=kor&&ustT<.05f?Mathf.MoveTowards(yakin,calisma?1:0,Time.unscaledDeltaTime*5.4f):0;
            if(yakin>0){
                float f=Mathf.SmoothStep(0,1,yakin);
                var yon=new Vector3(-.135f,.65f,-.55f);
                gozPoz=Vector3.Lerp(gozPoz,odak+yon,f);
                gozRot=Quaternion.Slerp(gozRot,Quaternion.LookRotation(-yon),f);
            }
            if(ustT>0){
                float u=Mathf.SmoothStep(0,1,ustT);
                gozPoz=Vector3.Lerp(gozPoz,UstGoz(r),u);
                gozRot=Quaternion.Slerp(gozRot,Quaternion.Euler(ustY,ustX,0),u);
                gozFov=Mathf.Lerp(gozFov,60f,u);
            }
            cam.transform.position=gozPoz;
            cam.transform.rotation=gozRot;
            cam.fieldOfView=gozFov;
        }else if(calis&&t-MarsAni<3f){
            cam.fieldOfView=48;
            cam.transform.position=new Vector3(.64f-(t-MarsAni)*.11f,1.88f,-.78f);
            cam.transform.LookAt(new Vector3(.25f,.836f,-.087f));
        }else{
            yakin=ustT=0;
            cam.fieldOfView=47;
            cam.transform.position=new Vector3(2.85f+Mathf.Sin(t*.19f)*.17f,3.18f,-3.66f);
            cam.transform.LookAt(new Vector3(-.82f,1.23f,.12f));
            hatalar=kornalar=0;ilkT=hataT=kornaT=-10;
        }
        tekir.Ciz(d,Time.unscaledDeltaTime);
        for(int i=0;i<motes.Length;i++){
            float f=Mathf.Repeat(t*.55f+i*.147f,1);
            motes[i].position=i<7?new Vector3(3.67f+.055f*Mathf.Sin(f*5),1.6f+f*.34f,-.19f):new Vector3(3*Mathf.Sin(i*43+t*.036f),1.25f+Mathf.Repeat(i*3.78f+t*.036f,2),Mathf.Cos(i*53)*3);
            motes[i].localScale=Vector3.one*(i<7?.043f*Mathf.Sin(Mathf.PI*f):.004f);
        }
        CizCay(oyun?d:bos,oyun,r,t);
        for(int j=0;j<3;j++){
            bool yerel=oyun&&r==j&&ustT<.35f&&!serbestKam;
            var k=oyun?d.kim[d.Bul(j)]:new Kisi{rol=j,dikey=12};
            if(oyun&&r==j){k.yatay=x;k.dikey=y;k.egil=e;k.goster=parmak;k.ust=ustBak;k.ux=ustX;k.uy=ustY;k.okuyor=kitap;k.sayfa=sayfa;}
            if(j==2)Book(k,yerel,t,oyun&&r==j);
            ustalar[j].Pose(k,oyun?d:bos,yerel,kor,t-hataT,oyun&&d.Bul(1)>=0&&d.kim[d.Bul(1)].konusma>.15f,cam,book,cayBardak);
        }
        if(oyun)for(int j=0;j<3;j++)ustalar[j].SeparateArms(ustalar);
        var camRay=new Ray(cam.transform.position,cam.transform.forward);
        InceleAnahtar=oyun&&!serbestKam&&(r!=0||parmak)&&!kitap?ServisHedef.Incele(camRay,d.servis):"";
        motor.ServisGoster(oyun?d.servis:null,ustalar[0],cam,kor&&ustT<.35f?true:kor,x,y,e,ustT>.45f?(Ray?)camRay:null,InceleAnahtar);
        Efekt(oyun?d:bos,t);
    }
    readonly Durum bos=new Durum();
}
