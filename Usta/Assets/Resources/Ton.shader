Shader "Usta/Ton" {
 Properties {_MainTex("Source",2D)="white"{}}
 SubShader { Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex, _Bloom;
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 float4 _MainTex_TexelSize;
 float _Blind;
 float depth(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
 fixed4 frag(v2f_img i):SV_Target{
   float2 uv=i.uv;
   float3 col=tex2D(_MainTex,uv).rgb;
   #if UNITY_UV_STARTS_AT_TOP
   if (_MainTex_TexelSize.y<0)uv.y=1-uv.y;
   #endif
   float z=depth(uv);
   float2 px=1/_ScreenParams.xy;
   float occ=0,edge=0;
   float2 dir=float2(.8,.6);
   [unroll] for(int j=0;j<9;j++){
     float rad=(j+1)*.0018*_ScreenParams.y/max(1,z*.6);
     float2 delta=dir*px*rad;
     float a=z-depth(uv+delta),b=z-depth(uv-delta);
     float d=rad*z*px.y;
     occ+=saturate((a+b-.28*d)/(2*d))*saturate(1-(abs(a)+abs(b))/(15*d));
     if(j<3)edge=max(edge,saturate(max(a,b)/z*38-.32));
     dir=mul(float2x2(-.737,-.676,.676,-.737),dir);
   }
   if(_Blind>.5)return float4(lerp(col,float3(.71,.87,.93),edge*.56),1);
   col*=1-min(.40,occ*.068);
   float luma=dot(col,float3(.2126,.7152,.0722));
   float light=smoothstep(.18,.88,luma);
   col=lerp(luma.xxx,col,1.045);
   col+=col*(1-col)*(col-.47)*.32;
   col+=lerp(float3(.003,.010,.022),float3(.023,.010,-.007),light);
   col+=tex2D(_Bloom,uv).rgb*.24*saturate(1-col);
   float2 corner=uv-.5;
   col*=1-.115*smoothstep(.045,.50,dot(corner,corner));
   return float4(saturate(col),1);
 }
 ENDCG
 }
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment highlights
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 half4 highlights(v2f_img i):SV_Target {
   float2 d=abs(_MainTex_TexelSize.xy);
   half3 c=(tex2D(_MainTex,i.uv+d).rgb+tex2D(_MainTex,i.uv-d).rgb+
            tex2D(_MainTex,i.uv+float2(d.x,-d.y)).rgb+
            tex2D(_MainTex,i.uv+float2(-d.x,d.y)).rgb)*.25;
   return half4(c*smoothstep(.74,.99,dot(c,half3(.2126,.7152,.0722))),1);
 }
 ENDCG
 }
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment blur
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float2 _StepUV;
 half4 blur(v2f_img i):SV_Target {
   float2 a=_StepUV*1.384615, b=_StepUV*3.230769;
   return tex2D(_MainTex,i.uv)*.227027+
          (tex2D(_MainTex,i.uv+a)+tex2D(_MainTex,i.uv-a))*.316216+
          (tex2D(_MainTex,i.uv+b)+tex2D(_MainTex,i.uv-b))*.070270;
 }
 ENDCG
 }
 }
}
