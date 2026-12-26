using UnityEngine;

[RequireComponent(typeof(Camera))]
public class Ton : MonoBehaviour {
    Material ton;

    void OnEnable(){
        GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
        var shader = Resources.Load<Shader>("Ton");
        if(shader && shader.isSupported)
            ton = new Material(shader){hideFlags = HideFlags.HideAndDontSave};
    }

    void OnDisable(){
        if(ton) Destroy(ton);
    }

    void OnRenderImage(RenderTexture source, RenderTexture target){
        if(!ton){ Graphics.Blit(source,target); return; }
        if(Shader.GetGlobalFloat("_Blind") > .5f){
            Graphics.Blit(source,target,ton,0);
            return;
        }

        int w=Mathf.Max(1,source.width/4), h=Mathf.Max(1,source.height/4);
        var bright=RenderTexture.GetTemporary(w,h,0);
        var blur=RenderTexture.GetTemporary(w,h,0);
        try {
            bright.filterMode=blur.filterMode=FilterMode.Bilinear;
            bright.wrapMode=blur.wrapMode=TextureWrapMode.Clamp;
            Graphics.Blit(source,bright,ton,1);
            ton.SetVector("_StepUV",new Vector4(1.5f/w,0,0,0));
            Graphics.Blit(bright,blur,ton,2);
            ton.SetVector("_StepUV",new Vector4(0,1.5f/h,0,0));
            Graphics.Blit(blur,bright,ton,2);
            ton.SetTexture("_Bloom",bright);
            Graphics.Blit(source,target,ton,0);
        } finally {
            ton.SetTexture("_Bloom",null);
            RenderTexture.ReleaseTemporary(blur);
            RenderTexture.ReleaseTemporary(bright);
        }
    }
}
