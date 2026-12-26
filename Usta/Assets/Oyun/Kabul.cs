using System;
using System.IO;
using UnityEngine;

public partial class Oyun {
    int test=-1;
    bool GUIOdak;
    string klasor;
    void TestBaslat(){
        string[] args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-cayfoto")>=0){
            test=3;
            servisTest=true;
            Application.targetFrameRate=30;
            StartCoroutine(CayFotoTesti());
            return;
        }
        if(Array.IndexOf(args,"-jestfoto")>=0){
            test=3;
            servisTest=true;
            Application.targetFrameRate=30;
            StartCoroutine(JestFotoTesti());
            return;
        }
        if(Array.IndexOf(args,"-hoverfoto")>=0){
            test=3;
            servisTest=true;
            Application.targetFrameRate=30;
            StartCoroutine(HoverFotoTesti());
            return;
        }
        if(Array.IndexOf(args,"-videob1")>=0){
            test=3;
            servisTest=true;
            Application.targetFrameRate=24;
            StartCoroutine(VideoPeriyodikBakim());
            return;
        }
        int i=Array.IndexOf(args,"-kabul");
        if(i<0||i+1>=args.Length||!int.TryParse(args[i+1],out int r)||r<0||r>3)return;
        if(Array.IndexOf(args,"-servistest")>=0){
            test=r;servisTest=true;
            Application.targetFrameRate=45;
            StartCoroutine(ServisTesti());
        }else if(r==3&&Array.IndexOf(args,"-egeafoto")>=0){
            test=3;oda.TekBaslat(true);
            klasor=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Gorseller/Egea"));
            Directory.CreateDirectory(klasor);
            Foto("Oyunda");
        }
    }
    void TestSes(Ileti a){
        if(test<0)return;
        if(a.tip=="ses"){
            Debug.Log("QA SES "+d.mod+" "+d.kim[a.id].rol+">"+test);
        }else Debug.Log("QA "+a.tip+" "+a.deger);
    }
    string bekleyen;
    void Foto(string ad){bekleyen=ad;}
    void Kaydet(){
        if(string.IsNullOrEmpty(bekleyen))return;
        string ad=bekleyen;bekleyen=null;
        int w=Screen.width,h=Screen.height;
        var eski=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32);
        var kamera=sahne.cam;
        kamera.targetTexture=rt;
        kamera.Render();
        kamera.targetTexture=null;
        RenderTexture.active=rt;

        Texture2D resim=new Texture2D(w,h,TextureFormat.RGB24,false);
        resim.ReadPixels(new Rect(0,0,w,h),0,0);resim.Apply();
        File.WriteAllBytes(Path.Combine(klasor,ad+".png"),resim.EncodeToPNG());
        RenderTexture.active=eski;RenderTexture.ReleaseTemporary(rt);Destroy(resim);

        Debug.Log("QA FOTO "+ad);
    }
    void Hedef(Vector3 p){
        var delta=p-Panel.Goz(rol,0);
        x=Mathf.DeltaAngle(Panel.Yon(rol),Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
        y=Mathf.Atan2(-delta.y,new Vector2(delta.x,delta.z).magnitude)*Mathf.Rad2Deg;
        Girdi("poz");
    }
    void LateUpdate(){
        if(test>=0&&bekleyen!=null){Kaydet();Application.Quit();}
    }
}
