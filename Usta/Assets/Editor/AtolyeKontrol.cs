using UnityEngine;
using UnityEditor.SceneManagement;
using System.IO;
using V=UnityEngine.Vector3;
public static class AtolyeKontrol {
 public static void Cek(){
  if(!Application.isBatchMode)throw new System.InvalidOperationException("Run in batch mode only");
  EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var s=new Sahne();
  s.serbestKam=true;s.serbestRenkli=true;
  var oda=new Oda();oda.TekBaslat(true,"Test",0,false);
  var d=oda.d;d.mod=2;
  var path="../Gorseller/Atolye";
  Directory.CreateDirectory(path);
  var rt=RenderTexture.GetTemporary(1280,800,24);
  var tex=new Texture2D(1280,800,TextureFormat.RGB24,false);
  var cam=s.cam;cam.targetTexture=rt;
  float an=0;
  void Foto(string name,V pos,V focus,float fov=64){
   s.serbestPoz=pos;s.serbestBak=focus;
   s.Ciz(d,1,0,20,0,false,false,0);
   s.tekir.Poz(an);cam.fieldOfView=fov;
   cam.Render();RenderTexture.active=rt;
   tex.ReadPixels(new Rect(0,0,1280,800),0,0);tex.Apply();
   File.WriteAllBytes(path+"/"+name+".png",tex.EncodeToPNG());
  }
  foreach(int side in new[]{-1,1}){
   string n=side<0?"Sol":"Sag";
   Foto(n+"-1",new V(side*.6f,2.3f,-.84f),new V(side*3.45f,1.3f,-3.4f));
   Foto(n+"-2",new V(side*2.18f,1.78f,-.12f),new V(side*3.88f,1.72f,0));
   Foto(n+"-3",new V(side*.64f,2.4f,1.08f),new V(side*3.6f,1.52f,4));
   Foto(n+"-4",new V(side*3.54f,2.9f,-2.96f),new V(0,1,1.22f));
   Foto(n+"-5",new V(side*3.6f,2.2f,4.4f),new V(0,1,1.9f));
  }
  Foto("Giris",new V(0,2.38f,3.33f),new V(0,1.5f,5.1f));
  Foto("Kapi",new V(0,1.8f,-2.04f),new V(0,1.35f,-4));
  Foto("Motor",new V(0,3.53f,-1.32f),new V(0,1,.09f));
  Foto("Tavan",new V(0,2.75f,0),new V(0,4,.01f),108);
  an=30;
  Foto("Kedi",new V(-2.49f,1.68f,1.09f),new V(-3.635f,1.43f,.96f),43);
  Foto("Tezgah",new V(-2.1f,1.81f,.63f),new V(-3.78f,1.54f,.76f),43);
  Foto("Cay",new V(2.45f,1.94f,.33f),new V(3.68f,1.22f,.12f),48);
  Foto("Arac",new V(0,3.88f,-3.54f),new V(0,1.05f,.39f),73);
  Foto("Arka",new V(0,1.41f,7.32f),new V(0,1.24f,3.81f),60);
  Foto("ArkaSol",new V(-2.74f,1.74f,2.23f),new V(-3.65f,1.38f,3.94f),66);
  Foto("ArkaSag",new V(2.74f,1.74f,2.23f),new V(3.65f,1.38f,3.94f),66);
  for(int i=0;i<=2640;i++){
   s.tekir.Poz(i/30f);
   var p=s.tekir.Konum;
   if(p.y<-.001f || (Mathf.Abs(p.x)<1.47f&&p.z>-1.32f&&p.z<4.8f))throw new System.Exception("Kedi rota "+i);
   foreach(var kisi in Panel.yer)if(V.Distance(kisi,p)<.72f)throw new System.Exception("Usta rota "+i);
  }
  Debug.Log("TEKIR OK 2641");
  foreach(float t in new float[]{4,6.9f,8.45f,8.92f,9.19f,10.1f,12.2f,16,24,27.7f,30,31.35f,32,36,43,51,57,66,71}){
   an=t;s.tekir.Poz(t);
   var merkez=s.tekir.Konum+V.up*.23f;
   var bakis=t<6?new V(-.89f,.4f,-.5f):t<9.5f?new V(.11f,.57f,1.3f):t<31.1f?new V(1.12f,.51f,.32f):t<33?new V(.41f,.38f,1.31f):t<39?new V(.95f,.52f,-1.2f):t<49?new V(1.16f,.37f,.39f):t<54?new V(-.44f,.53f,1.24f):t<64?new V(-.86f,.48f,1.1f):t<70?new V(-1,.43f,.82f):new V(-.93f,.46f,-1.18f);
   Foto("Tekir-"+(t*100).ToString("0000"),merkez+bakis,merkez,41);
  }
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-tekirVideo")>=0){
   Directory.CreateDirectory("../tmp/TekirFilm");
   int frame=0;
   void Plan(float start,int length,V from,V to,float follow,float lens){
    for(int i=0;i<length;i++){
     an=start+i/30f;
     s.tekir.Poz(an);
     var aim=s.tekir.Konum+V.up*.24f;
     var eye=V.Lerp(from,to,(float)i/length);
     cam.transform.position=eye+aim*follow;
     cam.transform.LookAt(aim);
     cam.fieldOfView=lens;
     cam.Render();RenderTexture.active=rt;
     tex.ReadPixels(new Rect(0,0,1280,800),0,0);tex.Apply();
     File.WriteAllBytes("../tmp/TekirFilm/"+(frame++).ToString("0000")+".jpg",tex.EncodeToJPG(96));
    }
   }
   Plan(5,90,new V(-2.47f,.75f,2.27f),new V(-2.99f,.64f,2.15f),0,44);
   Plan(8,90,new V(-2.17f,1.46f,2.51f),new V(-2.25f,1.72f,2.16f),0,50);
   Plan(11,170,new V(1.22f,.30f,.51f),new V(.91f,.23f,.49f),1,40);
   Plan(26,137,new V(1.19f,.35f,.37f),new V(1.3f,.22f,.08f),1,41);
   Plan(30.57f,67,new V(-2.17f,1.63f,2.47f),new V(-2.04f,1.01f,2.58f),0,50);
   Plan(34,85,new V(-.13f,.51f,-1.23f),new V(.56f,.3f,-1.27f),1,44);
   Plan(63.5f,112,new V(-.64f,.44f,1.12f),new V(-.19f,.37f,1.31f),1,44);
   Plan(70.5f,102,new V(-.94f,.43f,-1.18f),new V(-.99f,.24f,-.72f),1,42);
  }
  cam.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);
  Debug.Log("FOTO OK");
 }
}
