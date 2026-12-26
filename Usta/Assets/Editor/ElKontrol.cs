using UnityEngine;
using System.IO;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

public static partial class Kontrol {
    // Check the skinned glove, including fingertips, not just the IK wrist.
    static void ElSinirlari(){
        var kamera=new GameObject("El testi").AddComponent<Camera>();
        var durum=new Durum{mod=Durum.Oyna,senaryo=0};
        var hedefler=new List<string>{"Cay","Seker","OBD","Mars"};
        foreach(var e in MultiJet.Yerlesim())
            if(ServisHedef.MerkezVar(e.name)&&!hedefler.Contains(e.name))hedefler.Add(e.name);
        try{
            using(var f=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Ustalar").bytes)))
            for(int r=0;r<3;r++){
                var u=new UstaFigur(r,f,null);
                try{
                    var k=new Kisi{rol=r,goster=true,ust=true};
                    u.Pose(k,durum,false,false,10,false,kamera,null);
                    var skin=u.root.GetComponent<SkinnedMeshRenderer>();
                    var mesh=skin.sharedMesh;
                    var bones=skin.bones;
                    var bind=mesh.bindposes;
                    var vertices=mesh.vertices;
                    var weights=mesh.boneWeights;
                    var glove=new List<(Transform bone,V point)>();
                    for(int i=0;i<vertices.Length;i++){
                        int b=weights[i].boneIndex0;
                        if(bones[b].IsChildOf(u.Hand(1)))glove.Add((bones[b],bind[b].MultiplyPoint3x4(vertices[i])));
                    }
                    float max=0;
                    string hata="";
                    void DeneEl(string ad){
                        var ray=ServisHedef.Bakis(k);
                        kamera.transform.SetPositionAndRotation(ray.origin,Quaternion.LookRotation(ray.direction));
                        u.Pose(k,durum,!k.ust,false,10,false,kamera,null);
                        foreach(var v in glove){
                            var p=v.bone.TransformPoint(v.point);
                            float fark=(p-ServisHedef.Sinirla(p)).magnitude;
                            if(fark>max){max=fark;hata=ad+" "+p+" "+v.bone.name;}
                        }
                    }
                    foreach(string h in hedefler){
                        V v=ServisHedef.Merkez(h)-Sahne.UstGoz(r);
                        k.ux=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
                        k.uy=Mathf.Asin(-v.normalized.y)*Mathf.Rad2Deg;
                        if((ServisHedef.IsaretNoktasi(k,durum.servis)-ServisHedef.Merkez(h)).magnitude>.001f)
                            throw new System.Exception("Hedef "+r+" "+h);
                        DeneEl(h);
                    }
                    foreach(bool ust in new[]{true,false}){
                        k.ust=ust;
                        for(int x=-120;x<=120;x+=30)
                        foreach(int y in new[]{-42,18,60,84}){
                            k.ux=1.5f*x;k.yatay=x;k.uy=Mathf.Max(18,y);k.dikey=y;
                            DeneEl(ust+" "+x+" "+y);
                        }
                    }
                    Dogru(glove.Count>0&&max<.001f,"El sınırı / rol "+r+" / "+hedefler.Count+" hedef / "+max+" "+hata);
                }finally{Object.DestroyImmediate(u.root.gameObject);}
            }
        }finally{Object.DestroyImmediate(kamera.gameObject);}
    }
}

