using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Q = UnityEngine.Quaternion;
using V = UnityEngine.Vector3;

// Pivots, skin, vertex deltas and bind pose are emitted from the same meshes as the FBXs.
public sealed class UstaFigur {
    public Transform root,head;
    readonly Transform chest;
    readonly V headRest;
    readonly Dictionary<string,Transform> bones=new Dictionary<string,Transform>();
    readonly Transform[,] joints=new Transform[2,3];
    readonly Transform[] cuffs=new Transform[2];
    readonly Transform[,,] digits=new Transform[2,5,2];
    readonly V[] shoulder=new V[2],smooth=new V[2];
    readonly Q[] wrist={Q.identity,Q.identity};
    readonly SkinnedMeshRenderer skin;
    readonly Mesh[] views=new Mesh[4];
    readonly int id;
    V elbowOffset,pointTarget;
    bool pointing,extended;
    float clearance;
    float phase,amplitude,lastYaw,lag,proud=-10;
    int lastStage,mode=-1;
    public int animation;
    public float age;
    public bool reading;
    public Transform Hand(int side)=>joints[side,2];
    public void StetoskopTak(Transform stetoskop){
        stetoskop.SetParent(chest,false);
        stetoskop.localPosition=new Vector3(-.045f,.366f,.511f);
        // The listening rod hangs down from the chest pocket.
        stetoskop.localRotation=Q.Euler(0,90,0)*Q.Euler(0,0,-90)*Q.Euler(-14,0,0);
    }
    public V Point(V offset)=>root.TransformPoint(offset);
    static V Read(BinaryReader f)=>new V(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
    static float Wave(float t)=>Mathf.Sin(t);
    public UstaFigur(int index,BinaryReader f,Material cloth){
        id=index;
        root=new GameObject(f.ReadString()).transform;
        root.position=Panel.yer[id];root.rotation=Q.Euler(0,Panel.Yon(id),0);
        int count=f.ReadInt32(),n=f.ReadInt32(),tri=f.ReadInt32();
        var transforms=new Transform[count+2];var inverse=new Matrix4x4[count+2];
        var group=new int[count];
        for(int j=0;j<count;j++){
            string key=f.ReadString();int parent=f.ReadInt32();V pos=Read(f);
            Transform t=new GameObject(key).transform;
            bool arm=key.StartsWith("Upper")||key.StartsWith("Fore")||key.StartsWith("Hand");
            bool finger=key.Length>2&&key[0]=='F'&&char.IsDigit(key[1]);
            // Pivot axes on arms follow the length of the link. Independent links allow limited stretch.
            t.SetParent(parent<0||arm?root:transforms[parent],false);
            t.position=Point(pos);
            if(arm)t.localRotation=Q.Euler(0,0,key.Contains("-")?126:-126);
            group[j]=finger?3:key.StartsWith("Hand")?2:key.StartsWith("Fore")?1:0;
            transforms[j]=bones[key]=t;
            inverse[j]=t.worldToLocalMatrix*root.localToWorldMatrix;
        }
        head=bones["Head"];chest=bones["Chest"];
        headRest=head.localPosition;
        for(int s=0;s<2;s++){
            string key=s==0?"-1":"1";
            joints[s,0]=bones["Upper"+key];joints[s,1]=bones["Fore"+key];joints[s,2]=bones["Hand"+key];
            // The forearm stretches between two unscaled ends. Keep the elbow
            // round and bend the last rings into the glove without twisting them.
            Transform cuff=cuffs[s]=transforms[count+s]=new GameObject("Cuff"+key).transform;
            cuff.SetParent(root,false);
            cuff.SetPositionAndRotation(joints[s,2].position,joints[s,1].rotation);
            inverse[count+s]=cuff.worldToLocalMatrix*root.localToWorldMatrix;
            shoulder[s]=chest.InverseTransformPoint(joints[s,0].position);
            for(int j=0;j<5;j++)for(int l=0;l<2;l++)digits[s,j,l]=bones["F"+j+(l==0?"a":"b")+key];
        }
        V[] v=new V[n],norm=new V[n];var uv=new Vector2[n];var weights=new BoneWeight[n];
        for(int j=0;j<n;j++){
            v[j]=Read(f);norm[j]=Read(f);uv[j]=new Vector2(f.ReadSingle(),f.ReadSingle());
            int b=f.ReadByte();
            weights[j]=new BoneWeight{boneIndex0=b,weight0=1};
            if(transforms[b]==joints[0,0]||transforms[b]==joints[1,0]){
                V p=inverse[b].MultiplyPoint3x4(v[j]);
                if(p.y>.275f){
                    p.y=.275f+(p.y-.275f)*.52f;
                    v[j]=inverse[b].inverse.MultiplyPoint3x4(p);
                }
            }else if(group[b]==1){
                V p=inverse[b].MultiplyPoint3x4(v[j]);
                if(p.y<.10f){
                    p.x*=.91f;p.z*=.91f;
                    v[j]=inverse[b].inverse.MultiplyPoint3x4(p);
                }
                float blend=Mathf.InverseLerp(.10f,.27f,p.y);
                if(blend<=0)continue;
                int side=transforms[b]==joints[0,1]?0:1;
                weights[j].boneIndex1=count+side;
                weights[j].weight0=1-blend;
                weights[j].weight1=blend;
                // Trim the rounded end cap buried inside the original straight hand.
                float taper=Mathf.InverseLerp(.20f,.35f,p.y);
                p.y-=.052f*taper;
                p.x*=1-.24f*taper;p.z*=1-.24f*taper;
                v[j]=inverse[b].inverse.MultiplyPoint3x4(p);
            }
        }
        var faces=new List<int>[4];for(int j=0;j<4;j++)faces[j]=new List<int>();
        for(int j=0;j<tri;j++){
            int a=f.ReadUInt16(),b=f.ReadUInt16(),c=f.ReadUInt16(),g=group[weights[a].boneIndex0];
            for(int m=0;m<4;m++){
                if((m&1)!=0&&g==0 || m>=2&&g==3)continue;
                faces[m].Add(a);faces[m].Add(b);faces[m].Add(c);
            }
        }
        Mesh mesh=views[0]=new Mesh{name=root.name,vertices=v,normals=norm,uv=uv,boneWeights=weights,bindposes=inverse};
        mesh.SetTriangles(faces[0],0);
        int shapes=f.ReadByte();
        for(int j=0;j<shapes;j++){
            string k=f.ReadString();int changes=f.ReadInt32();V[] delta=new V[n];
            for(int l=0;l<changes;l++){int a=f.ReadUInt16();delta[a]=Read(f);}
            mesh.AddBlendShapeFrame(k,100,delta,null,null);
        }
        for(int m=1;m<4;m++){views[m]=Object.Instantiate(mesh);views[m].SetTriangles(faces[m],0);}
        skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
        skin.bones=transforms;skin.rootBone=root;skin.sharedMaterial=cloth;skin.updateWhenOffscreen=true;
        skin.quality=SkinQuality.Bone2;
        skin.localBounds=new Bounds(V.up,8f*V.one);
    }
    void Spin(string key,Q goal,float speed){
        if(bones.TryGetValue(key,out var t))t.localRotation=Q.Slerp(t.localRotation,goal,speed);
    }
    public void Pose(Kisi k,Durum d,bool local,bool blind,float error,bool speaker,Camera cam,Transform book,Transform cayBardak=null){
        float t=Time.unscaledTime,dt=Mathf.Min(Time.unscaledDeltaTime,.1f),a=1-Mathf.Exp(-15*dt);
        // Keep pointing fingers visible in the monochrome view.
        int m=(local?1:0)+(blind&&!k.goster?2:0);
        bool reset=mode<0||(mode&1)!=(m&1);
        if(mode!=m){mode=m;skin.sharedMesh=views[m];skin.localBounds=new Bounds(V.up,8f*V.one);}
        if(d.asama>lastStage)proud=t;
        lastStage=d.asama;
        phase=t*(id==1?3.55f:id==2?2:2.6f)+id*1.91f;
        float breath=Wave(phase),surprise=Mathf.Clamp01(1-error*1.1f);
        float joy=Mathf.Clamp01(1-(t-proud)*.7f);
        amplitude=Mathf.Lerp(amplitude,k.konusma,a);
        bool rush=(d.mod==2&&d.sure<30);
        int j=k.goster?0:k.isaret;
        age=Mathf.Max(0,2.6f-k.jestSure);
        reading=k.okuyor&&id==2;
        float idle=(t+id*4)%17;
        // Ambient reactions apply ONLY to non-local teammates (never hijack local FPS hands while waiting).
        if(id!=2&&!local&&!k.ust&&j==0&&!k.goster&&!reading&&!(id==0&&d.servis.alet!="")){
            if(error<1.48f)j=id==0?21:26;
            else if(rush&&idle%4<1.33f)j=21;
            else if(id==1&&amplitude>.1f)j=27;
            if(j!=0)age=t%2;
        }
        animation=j;

        bool panicked=j==21;
        bool happy=joy>.1f;
        bool disapproving=j==26;
        float gt=age,nod=0,headYaw=0,headRoll=0,chestPitch=k.egil*10+(id==1?amplitude*6:0),chestYaw=0;
        if(j>=1&&j<=10)nod=4*Wave(gt*6);
        else if(j==26){headYaw=14*Wave(gt*8);nod=6;}
        else if(joy>.1f){nod=7*Wave(phase*4);}
        else if(id==0){nod=2.5f*Wave(phase*1.5f);}
        else{nod=breath;}

        float turn=Mathf.Clamp(k.yatay*.82f,-85,85)+headYaw;
        if(speaker&&id==0&&!k.goster&&d.servis.alet==""&&j==0)turn+=23;
        float roll=disapproving?11:headRoll!=0?headRoll:(id==1?3*breath:1.45f*breath);
        lag=Mathf.Lerp(lag,Mathf.Clamp((turn-lastYaw)*2,-15,15),a);lastYaw=turn;
        chest.localScale=new V(1+.011f*breath+.048f*joy,1+.009f*breath+.035f*joy,1+.014f*breath+.039f*joy);
        chest.localRotation=Q.Euler(chestPitch,chestYaw,1.1f*breath+(j==21?5*Wave(gt*16):0));
        // Keep the chin and face accessories clear of the collar as the neck bends.
        float pitch=Mathf.Clamp((reading?20:k.dikey*.54f)+nod-(panicked?12:surprise*14),-26,32);
        var target=Q.Euler(pitch,turn,roll);
        head.localRotation=Q.Slerp(head.localRotation,target,reset?1:a);
        V look=head.localRotation*V.forward;
        float bend=Mathf.Clamp01(-look.y/.53f);
        float lean=Mathf.Abs((head.localRotation*V.right).y);
        head.localPosition=headRest+V.up*((id==2?.095f:.059f)*bend+.11f*lean)
            +V.ProjectOnPlane(look,V.up)*(.10f*bend);
        float blink=Mathf.Clamp01(1-Mathf.Abs(Mathf.Repeat(t+id*.663f,3.8f)-.12f)/.102f);
        skin.SetBlendShapeWeight(0,id==0?0:blink*95);
        skin.SetBlendShapeWeight(1,Mathf.Clamp01((happy?.85f:0)+surprise+.49f*joy+Mathf.Max(0,breath)*.29f)*100);
        skin.SetBlendShapeWeight(2,disapproving?94:0);
        float mouth=Mathf.Clamp01(amplitude*(1+.5f*Wave(t*24))+(panicked?.95f:surprise*.85f));
        skin.SetBlendShapeWeight(3,(id==2?(panicked?.95f:.35f+.35f*breath):mouth)*100);
        Spin("Phones",Q.Euler(.8f*breath,-lag*.1f,Mathf.Clamp(lag*.14f+surprise,-2,2)),a*.53f);
        Spin("Hair",Q.Euler(breath,0,-lag*.22f),a);
        Spin("Glasses",Q.Euler(j==28?-8:0,0,.9f*breath),a);
        Spin("Moustache",Q.Euler(mouth*11,0,surprise*6),a);
        Spin("Tie1",Q.Euler(8*breath,lag,6*breath+lag),a*.48f);
        Spin("Tie-1",Q.Euler(6*breath,lag,-5*breath+lag),a*.52f);
        Spin("Brow1",Q.Euler(0,0,5*Wave(phase*1.5f)+(disapproving?18:panicked?-14:0)),a);
        Spin("Brow-1",Q.Euler(0,0,-5*Wave(phase*1.2f)+(disapproving?-18:panicked?14:0)),a);
        for(int side=0;side<2;side++)Arm(side,k,d,local,cam,book,cayBardak,reset);
    }
    static bool SolKolAktif(int j){
        return (j>=6&&j<=10)||j==21||j==26;
    }
    static bool SagKolAktif(int j){
        return j!=0;
    }
    // Measure the approach from the selected part, even on the opposite tray.
    // Leave the target itself unchanged when fitting the glove inside the hood.
    V ReachWrist(V goal,V sh,float scale,bool aim,bool grip,Transform view,ref Q rot){
        V toward=V.ProjectOnPlane(goal-sh,V.up).normalized;
        if(!aim&&!grip)rot=Q.LookRotation(toward,V.up)*Q.Euler(132,0,0);
        V approach=view!=null?view.right*.19f-toward*.09f:-toward*.21f;
        V end=goal+(aim?approach:-V.ProjectOnPlane(rot*V.up,V.up)*.13f)*scale;
        end.y=Mathf.Max(1.34f,goal.y+(aim?.335f:.36f)*scale);
        return end;
    }
    Q PointFromWrist(V end,V goal,float scale){
        // The index is offset from the wrist. Rotate the point on its extended
        // axis at the target distance onto the target, even during movement.
        V axis=digits[1,0,1].localPosition.normalized;
        V offset=V.ProjectOnPlane(digits[1,0,0].localPosition,axis)*scale;
        V delta=goal-end;
        V ray=offset+axis*Mathf.Sqrt(Mathf.Max(.0001f,delta.sqrMagnitude-offset.sqrMagnitude));
        return Q.FromToRotation(V.down,delta)*root.rotation*Q.Euler(180,0,0)*Q.FromToRotation(ray,V.up);
    }
    void Arm(int side,Kisi k,Durum d,bool local,Camera camera,Transform book,Transform cayBardak,bool reset){
        Transform cam=camera.transform;
        float s=2*side-1,t=Time.unscaledTime,gt=age;
        int j=animation;
        bool right=side==1;
        bool gesture=j!=0&&(right?SagKolAktif(j):SolKolAktif(j));
        bool aim=right&&k.goster&&j==0;
        float wave=Wave(phase+side*1.34f);
        V sh=chest.TransformPoint(shoulder[side]);
        // Leave space for the pointing hand when aiming across the near tray.
        float lateral=right?.40f:id==0?.53f:.43f;
        V palm=Point(new V(s*lateral,(id==1?1.39f:1.32f)+wave*.016f,right?.555f:.515f));
        Q rot=root.rotation*Q.Euler(76,right?-16:3,0);
        if(!local&&!gesture&&!reading&&!aim&&(!right||!k.ust)){
            bool standBack=!right&&(k.ust||k.goster);
            foreach(var other in d.kim){
                if(other.var&&other.rol!=id&&(other.ust||other.goster)){standBack=true;break;}
            }
            if(standBack){
                palm-=root.forward*.16f;
                if(!right)palm-=V.up*.08f;
                rot=root.rotation*Q.Euler(42,-s*8,0);
            }
        }
        if(local){
            palm=cam.TransformPoint(new V(.401f*s,-.322f+wave*.008f,.559f));
            rot=cam.rotation*Q.Euler(68,-s*20,0);
        }
        bool grip=false,reach=false;
        V goal=V.zero;
        // Finger state: raisedCount (0..4 for index..pinky), thumbUp, customCurl
        int raised=5;
        bool thumbUp=true,cupped=false;

        if(gesture){
            float h=head.position.y;
            V offset=new V(s*.42f,h-.06f,.48f);
            Q ang=Q.Euler(-6,0,-s*4);
            V fpOff=new V(s*.28f,-.06f,.68f);
            Q fpRot=Q.Euler(0,180,0);

            switch(j){
                case 1: case 2: case 3: case 4: case 5:
                case 6: case 7: case 8: case 9: case 10: {
                    int count=right?Mathf.Min(j,5):j-5;
                    offset=new V(s*.36f,h+.04f,.54f);
                    ang=Q.Euler(-8,0,-6*s);
                    fpOff=new V(s*.22f,-.02f,.64f);
                    fpRot=Q.Euler(-8,180,6*s);
                    raised=Mathf.Min(count,4);
                    thumbUp=count==5;
                    break;
                }
                case 21: { // PANİK! (Both arms high overhead waving frantically!)
                    float flail=Wave(gt*15f);
                    offset=new V(s*(.48f+.08f*flail),h+.26f+.05f*Mathf.Abs(flail),.32f);
                    ang=Q.Euler(-10,0,s*(24+32*flail));
                    fpOff=new V(s*(.30f+.05f*flail),.08f+.04f*Mathf.Abs(flail),.62f);
                    fpRot=Q.Euler(-10,180,-s*(24+32*flail));
                    raised=4;thumbUp=true;
                    break;
                }
                case 26: { // Eyvah (hands near temples)
                    offset=new V(s*.22f,h+.06f,.26f);
                    ang=Q.Euler(-20,s*65,s*12);
                    raised=4;thumbUp=true;cupped=true;
                    break;
                }
                case 27: { // Talking hand accent
                    offset=new V(s*.44f,h-.24f+wave*.06f,.44f);
                    ang=Q.Euler(52,0,-s*28);
                    raised=4;thumbUp=true;cupped=true;
                    break;
                }
                case 28: { // Adjusting glasses / goggles
                    offset=new V(.22f,h+.03f,.34f);
                    ang=Q.Euler(-26,-82,4);
                    raised=1;thumbUp=true;
                    break;
                }
            }
            palm=Point(offset);rot=root.rotation*ang;
            if(local){
                palm=cam.TransformPoint(fpOff);
                rot=cam.rotation*fpRot;
            }
        }else if(aim){
            reach=true;
        }else if(reading){
            palm=book.TransformPoint(new V(s*.392f,-.175f,-.016f));
            rot=book.rotation*Q.Euler(36,-s*68,0);grip=true;
        }else if(right&&cayBardak!=null&&d.cayIcSure>0f&&d.cayIcen==id){
            if(local){
                palm=cayBardak.position+cam.right*.085f+cayBardak.up*.075f-cam.forward*.015f;
                rot=cam.rotation*Q.Euler(52,-28,12);
            }else{
                palm=cayBardak.position+cayBardak.up*.085f+root.right*.055f;
                rot=root.rotation*Q.Euler(68,-24,0);
            }
            grip=true;
        }else if(id==0&&right&&d.servis.alet!=""){
            grip=true;
            bool islem=d.servis.hedef!="";
            palm=local?cam.TransformPoint(new V(.246f,-.186f,.522f)):Point(new V(.295f,1.34f,.68f));
            rot=(local?cam.rotation:root.rotation)*Q.Euler(53,-24,22);
            reach=k.ust&&!local&&!islem;
            if(islem){
                MultiJet.UygulamaPozu(d.servis,out V sap,out Q aci);
                palm=sap+new V(.028f,.015f,-.012f);
                rot=Q.Euler(87,-58,16);
            }
        }else if(right&&k.ust&&!local&&j==0){
            reach=true;
            rot=root.rotation*Q.Euler(105,-16,0);
        }
        float scale=local?.83f:1;
        float step=1-Mathf.Exp(-Time.unscaledDeltaTime*(reach?25:16));
        float a=reset||local&&!gesture?1:step;
        if(reach)goal=ServisHedef.IsaretNoktasi(k,d.servis);
        V targetEnd=palm-rot*V.up*.118f*scale;
        if(reach){
            if(reset&&!local){
                smooth[side]=Point(new V(.38f,1.37f,.57f));
                wrist[side]=root.rotation*Q.Euler(76,-16,0);
                elbowOffset=V.zero;
                a=step;
            }
            targetEnd=ReachWrist(goal,sh,scale,aim,grip,local?cam:null,ref rot);
        }
        V end=V.Lerp(smooth[side],targetEnd,a);
        if(reach){
            end=ServisHedef.Sinirla(end,(aim?.208f:.14f)*scale);
            end.y=Mathf.Max(end.y,goal.y+.325f*scale);
        }
        smooth[side]=end;
        rot=wrist[side]=reach&&aim?PointFromWrist(end,goal,scale):Q.Slerp(wrist[side],rot,a);
        // Keep the elbow outside the ribs and above the fender on cross-body reaches.
        V delta=end-sh;float span=delta.magnitude;
        V pole=V.ProjectOnPlane(root.rotation*new V(s*.78f,-1,-.26f),delta).normalized;
        float length=Mathf.Max(.321f,.517f*span);
        V elbow=sh+delta*.5f+pole*Mathf.Sqrt(Mathf.Max(.0001f,length*length-span*span*.25f));
        if(!local){
            V e=root.InverseTransformPoint(elbow);
            e.x=s*Mathf.Max(s*e.x,.38f);
            e.y=Mathf.Max(e.y,Mathf.Min(sh.y,1.31f)-.045f);
            e.z=Mathf.Min(e.z,.61f);
            if(right){
                // Follow the glove's axis back toward the shoulder. The elbow
                // moves forward before crossing the chest and lifts for low targets.
                V offset=V.zero;
                if(reach){
                    V p=root.InverseTransformPoint(end);
                    V behind=V.Lerp(root.InverseTransformPoint(end-rot*V.up*.45f),p*.46f,Mathf.InverseLerp(.74f,1.28f,span));
                    behind.z=Mathf.Clamp(behind.z,Mathf.Lerp(.49f,.34f,Mathf.InverseLerp(0,.25f,p.x)),.76f);
                    behind.x=Mathf.Clamp(behind.x,.25f,.56f);
                    behind.y=Mathf.Clamp(end.y-.06f,1.32f,1.5f);
                    offset=behind-e;
                }
                elbowOffset=V.Lerp(elbowOffset,offset,a);
                e+=elbowOffset;
            }
            elbow=Point(e);
        }
        if(local){
            elbow=cam.TransformPoint(new V(s*.446f,-.508f,.025f));
            if(reach){
                elbow+=cam.right*.15f;
                elbow.y=Mathf.Max(elbow.y,1.28f);
            }
        }
        if(local&&right&&id==0&&d.servis.hedef!="")
            elbow=cam.TransformPoint(new V(.605f,-.31f,.325f));
        if(right){
            extended=reach||span>.93f;
            pointing=aim;
            pointTarget=goal;
            if(reset)clearance=0;
        }
        PlaceArm(side,sh,elbow,end,rot);
        Hand(side).localScale=V.one*scale;

        if(aim){raised=1;thumbUp=false;}
        for(int digit=0;digit<5;digit++){
            bool thumb=digit==4;
            float fold;
            if(grip){
                fold=thumb?44:64;
            }else if(gesture||aim){
                bool up=thumb?thumbUp:digit<raised;
                fold=!up?(thumb?118:84):cupped?24:1;
            }else{
                fold=12+4*Wave(phase+digit);
            }
            float spread;
            if(thumb){
                spread=0;
            }else{
                float fan=(j>=1&&j<=10)?4f:j==21?5.5f:(gesture?3.5f:1f);
                spread=(digit-1.5f)*fan*-s;
            }
            for(int link=0;link<2;link++){
                Transform bone=digits[side,digit,link];
                Q pose=Q.Euler(thumb?fold*.72f:fold*(1+link*.19f),0,link==0?spread:0);
                if(aim&&digit==0)pose=Q.identity;
                if(thumb&&(gesture||aim)&&!thumbUp&&!grip)
                    pose=link==0?Q.Euler(34,0,-108*s):Q.Euler(6,0,-44*s);
                bone.localRotation=Q.Slerp(bone.localRotation,pose,reset||aim?1:1-Mathf.Exp(-Time.unscaledDeltaTime*24));
            }
        }
        if(reach&&!aim){
            // Fit the actual finger positions, not a fixed inset on every side.
            V adjust=V.zero;
            for(int i=0;i<5;i++){
                Transform tip=digits[1,i,1];
                V p=tip.TransformPoint(tip.localPosition*1.13f)+adjust;
                adjust+=ServisHedef.Sinirla(p,i==4?.042f:.031f)-p;
                p=tip.position+adjust;
                adjust+=ServisHedef.Sinirla(p,i==4?.043f:.032f)-p;
            }
            if(adjust.sqrMagnitude>0)PlaceArm(1,sh,elbow,end+adjust,rot);
        }
    }
    void PlaceArm(int side,V sh,V elbow,V end,Q rot){
        Link(joints[side,0],sh,elbow,.313f);
        Q fore=Q.FromToRotation(V.up,end-elbow);
        joints[side,1].SetPositionAndRotation(elbow,fore);
        Q bend=Q.FromToRotation(end-elbow,rot*V.up);
        cuffs[side].SetPositionAndRotation(end,Q.RotateTowards(Q.identity,bend,55f)*fore);
        Hand(side).SetPositionAndRotation(end,rot);
    }
    // Sample the stretched forearm and glove after all three poses are known.
    // Resolve crossings vertically, never by shortening a player's reach.
    V ArmSample(int i){
        var hand=Hand(1);
        if(i<=12)return V.Lerp(joints[1,1].position,hand.position,i/12f);
        if(i==13)return hand.TransformPoint(V.up*.115f);
        if(i==14)return hand.TransformPoint(V.up*.205f);
        return pointing?digits[1,0,1].TransformPoint(digits[1,0,1].localPosition*1.13f):
            hand.TransformPoint(V.up*.29f);
    }
    readonly V[] samples=new V[16];
    public void SeparateArms(UstaFigur[] team){
        if(!extended){clearance=0;return;}
        float lift=0;
        for(int i=0;i<samples.Length;i++)samples[i]=ArmSample(i);
        // The mechanic's tool must remain on the fastener. Give each subsequent
        // arm just enough clearance over earlier arms, in stable role order.
        for(int r=0;r<id;r++){
            var lower=team[r];
            if(!lower.extended)continue;
            for(int i=0;i<samples.Length;i++)for(int j=0;j<samples.Length;j++){
                V gap=samples[i]-lower.samples[j];
                float radius=(i==15&&pointing?.034f:i>=12?.115f:.096f)
                    +(j==15&&lower.pointing?.034f:j>=12?.115f:.096f);
                float h2=radius*radius-gap.x*gap.x-gap.z*gap.z;
                if(h2>0)lift=Mathf.Max(lift,Mathf.Sqrt(h2)-gap.y);
            }
        }
        clearance=Mathf.Max(lift,clearance*Mathf.Exp(-Time.unscaledDeltaTime*18));
        if(clearance<.001f)return;
        V end=Hand(1).position+V.up*clearance;
        Q rot=pointing?PointFromWrist(end,pointTarget,Hand(1).localScale.x):Hand(1).rotation;
        PlaceArm(1,joints[1,0].position,joints[1,1].position+V.up*clearance,end,rot);
        for(int i=0;i<samples.Length;i++)samples[i]=ArmSample(i);
    }
    static void Link(Transform bone,V a,V b,float size){
        bone.SetPositionAndRotation(a,Q.FromToRotation(V.up,b-a));
        bone.localScale=new V(1,(b-a).magnitude/size,1);
    }
}

