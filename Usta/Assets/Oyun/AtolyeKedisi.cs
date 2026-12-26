using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

// The route clock comes from the host. All poses are sampled from it, including the jumps.
public sealed class AtolyeKedisi {
    readonly Transform kok=new GameObject("Tekir").transform;
    readonly Transform govde,bas;
    readonly Transform[] kulak=new Transform[2],goz=new Transform[2],kapak=new Transform[2],
        but=new Transform[4],ust=new Transform[4],alt=new Transform[4],pati=new Transform[4],kuyruk=new Transform[11];
    const float Minder=1.12f, Donem=88f;
    float yerel;
    int tur=-1;
    public V Konum=>kok.position;

    public AtolyeKedisi(System.Func<string,float,Transform> model){
        Transform Parca(string ad,Transform bag){
            var ob=model("Tekir"+ad,.67f);
            ob.SetParent(bag,false);
            return ob;
        }
        govde=Parca("Govde",kok);bas=Parca("Bas",kok);
        kok.localScale=V.one*.91f;
        for(int i=0;i<2;i++){
            int s=i*2-1;
            kulak[i]=Parca("Kulak",bas);
            kulak[i].localPosition=new V(s*.108f,.083f,-.015f);
            goz[i]=Parca("Goz",bas);kapak[i]=Parca("Uyku",bas);
            goz[i].localPosition=new V(s*.076f,.015f,.13f);
            kapak[i].localPosition=goz[i].localPosition+V.forward*.013f;
            goz[i].localRotation=kapak[i].localRotation=Q.Euler(0,22*s,0);
        }
        for(int i=0;i<4;i++){
            but[i]=Parca("But",kok);ust[i]=Parca("Bacak",kok);
            alt[i]=Parca("Bacak",kok);pati[i]=Parca("Pati",kok);
        }
        for(int i=0;i<kuyruk.Length;i++)kuyruk[i]=Parca("Kuyruk"+(i>=9?2:i%3==2?1:0),kok);
        Poz(0);
    }
    public void Ciz(Durum d,float dt){
        if(d==null||d.mod!=Durum.Oyna){yerel+=dt;tur=-1;}
        else if(tur!=d.tur||Abs(yerel-d.kediZamani)>.45f){yerel=d.kediZamani;tur=d.tur;}
        else yerel=MoveTowards(yerel+dt,d.kediZamani,dt*.15f);
        Poz(yerel);
    }
    struct Durak {
        public float zaman,yon;
        public V p;
        public Durak(float t,float x,float z,float y,float h=0){zaman=t;p=new V(x,h,z);yon=y;}
    }
    // Heading in degrees. Duplicate positions are rests, turns or a crouch before takeoff.
    static readonly Durak[] yol={
        new Durak(0,-1.68f,.96f,145),new Durak(5,-1.68f,.96f,145),
        new Durak(6.2f,-1.68f,.96f,270),new Durak(7.8f,-2.53f,.96f,270),
        new Durak(8.6f,-2.53f,.96f,270),new Durak(9.25f,-3.635f,.96f,270,Minder),
        new Durak(9.75f,-3.635f,.96f,270,Minder),new Durak(11,-3.635f,.96f,360,Minder),
        new Durak(29,-3.635f,.96f,360,Minder),new Durak(30.35f,-3.635f,.96f,450,Minder),
        new Durak(31,-3.635f,.96f,450,Minder),new Durak(31.65f,-2.49f,.96f,450),
        new Durak(32,-2.49f,.96f,450),new Durak(33,-2.49f,.96f,540),
        new Durak(36,-2.52f,-1.55f,540),new Durak(37.55f,-1.74f,-2.58f,460),
        new Durak(40,0,-2.62f,450),new Durak(41,0,-2.62f,360),
        new Durak(46,0,-2.62f,360),new Durak(47,0,-2.62f,450),
        new Durak(49.2f,1.72f,-2.55f,450),new Durak(50.8f,2.51f,-1.5f,360),
        new Durak(54,2.5f,1.1f,360),new Durak(55,2.5f,1.1f,285),
        new Durak(59,2.5f,1.1f,285),new Durak(60,2.5f,1.1f,345),
        new Durak(63,1.85f,3.7f,360),new Durak(64.15f,1.78f,4.70f,338),new Durak(65.2f,1.09f,5.29f,280),
        new Durak(67.8f,-1.12f,5.29f,260),new Durak(68.85f,-1.78f,4.70f,202),new Durak(70,-1.84f,3.83f,180),
        new Durak(73,-1.84f,1.64f,180),new Durak(74.3f,-1.68f,.96f,145),
        new Durak(88,-1.68f,.96f,145)
    };
    static V Hiz(int i){
        if(i==0||i==yol.Length-1||yol[i-1].p==yol[i].p||yol[i+1].p==yol[i].p)return V.zero;
        return (yol[i+1].p-yol[i-1].p)/(yol[i+1].zaman-yol[i-1].zaman);
    }
    static float Gec(float t,float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,t));
    static void Bagla(Transform bone,V a,V b){
        var d=b-a;
        bone.localPosition=a;bone.localRotation=Q.FromToRotation(V.up,d);
        bone.localScale=new V(1,d.magnitude,1);
    }
    public void Poz(float clock){
        float t=Repeat(clock,Donem);
        int k=0;while(k<yol.Length-2&&t>=yol[k+1].zaman)k++;
        var a=yol[k];var b=yol[k+1];
        float dt=b.zaman-a.zaman,u=Clamp01((t-a.zaman)/dt);
        bool atla=a.p.y!=b.p.y;
        var m=Hiz(k)*dt;var n=Hiz(k+1)*dt;
        var p=V.Lerp(a.p,b.p,SmoothStep(0,1,u))+u*(1-u)*((1-u)*m-u*n);
        float hiz=((b.p-a.p)*(6*u*(1-u))+m*(1-4*u+3*u*u)+n*(3*u*u-2*u)).magnitude/dt;
        float kos=atla?0:Clamp01(hiz/.72f);
        float donus=Clamp01(Abs(b.yon-a.yon)/90)*Sin(PI*u);
        float hava=atla?Sin(PI*u):0;
        float egim=0;
        if(atla){
            p=V.Lerp(a.p,b.p,u)+V.up*(4.905f*dt*dt*u*(1-u));
            egim=-hava*Clamp(24*(b.p.y-a.p.y)+35*(1-2*u),-36,36);
        }
        kok.SetPositionAndRotation(p,Q.Euler(0,SmoothStep(a.yon,b.yon,u),0));
        float uyku=Gec(t,13,15.3f)-Gec(t,26,28);
        float yat=Gec(t,12,14)-Gec(t,26.6f,28.7f);
        float gerin=Gec(t,26.5f,27.7f)-Gec(t,27.7f,29);
        float cok=0;
        foreach(float an in sicrama){
            cok+=Gec(t,an-.38f,an-.1f)-Gec(t,an-.1f,an+.08f);
            cok+=Gec(t,an+.55f,an+.68f)-Gec(t,an+.68f,an+1.01f);
        }
        float adim=clock*PI*3.54f;
        float nefes=Sin(clock*2.74f);
        V bel=new V(.014f*Sin(adim)*kos,.253f+.005f*nefes+.014f*kos*Cos(2*adim)-.109f*yat-.085f*cok+.04f*gerin,0);
        govde.localPosition=bel;
        govde.localRotation=Q.Euler(egim+gerin*19,0,kos*4*Sin(adim));
        govde.localScale=new V(1+.06f*yat,1+.026f*nefes-.09f*yat,1+.08f*hava);
        float bak=Sin(clock*1.27f)*17+Sin(clock*.51f)*17;
        float kokla=(Gec(t,41,42)-Gec(t,44.5f,45.5f))*(.87f+.13f*Sin(11*clock));
        float merak=Gec(t,7.5f,8)-Gec(t,8.6f,9.2f);
        bas.localPosition=bel+govde.localRotation*new V(.052f*yat,.11f-.155f*kokla-.09f*yat-.036f*gerin,.211f+.044f*gerin);
        bas.localRotation=Q.Euler(egim*.7f+40*kokla+5+5*Sin(clock*2)-merak*33+uyku*12,
            bak*(1-kos*.8f)*(1-uyku)+54*yat,uyku*13+4*Cos(clock));
        float blink=Max(uyku,Clamp01(1-Abs(Repeat(clock+.24f*Sin(clock),3.31f)-.22f)*10));
        for(int i=0;i<2;i++){
            float twitch=Pow(Max(0,Sin(clock*1.78f+i*2)),38)*Sin(clock*27);
            kulak[i].localRotation=Q.Euler(7+19*twitch,0,(1-2*i)*(15+15*uyku));
            goz[i].gameObject.SetActive(blink<.91f);
            goz[i].localScale=new V(1,Max(.02f,1-blink),1);
            kapak[i].gameObject.SetActive(blink>=.91f);
        }
        for(int i=0;i<4;i++){
            float side=i%2==0?-1:1,front=i<2?1:-1;
            float phase=adim+(side*front<0?PI:0)+(front<0?.42f:0);
            var hip=bel+govde.localRotation*new V(.085f*side,0,.141f*front);
            var foot=new V(.09f*side,.036f+.048f*Max(0,Cos(phase))*Max(kos,.75f*donus)+.073f*hava,
                front*.158f+Sin(phase)*.113f*kos+front*.103f*hava+(front>0?.121f*gerin+.062f*yat:.061f*yat));
            var knee=V.Lerp(hip,foot,.48f)+new V(side*.012f,0,-front*(.046f+.052f*yat));
            but[i].localPosition=hip;
            Bagla(ust[i],hip,knee);Bagla(alt[i],knee,foot);
            pati[i].localPosition=foot;
        }
        V tail=bel+govde.localRotation*new V(0,.016f,-.197f);
        for(int i=0;i<kuyruk.Length;i++){
            float f=i/10f;
            float aci=24+99*f+Sin(clock*3-3*f)*13;
            if(t>8.6f&&t<31.65f)aci*=1-.38f*(Gec(t,8.6f,9)-Gec(t,31,31.65f));
            V up=Q.Euler(aci,Sin(clock*2.2f-f*2)*32,0)*V.back;
            V wrap=Q.Euler(0,-f*199,0)*V.back;
            V dir=V.Lerp(up,wrap,yat).normalized;
            kuyruk[i].localPosition=tail;kuyruk[i].localRotation=Q.FromToRotation(V.forward,dir);
            tail+=dir*.043f;
        }
    }
    static readonly float[] sicrama={8.6f,31};
}

