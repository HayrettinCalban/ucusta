Shader "Usta/Mine" {
 Properties { _Kumas("Atlas",2D)="white"{}  _Tint("Boya",Color)=(1,1,1,1) _Type("Type",Float)=0 _Flat("Silhouette",Float)=0 _Heat("Heat",Float)=0 _Tactile("Tactile",Float)=0 }
 SubShader {
 Tags { "RenderType"="Opaque" }
 Pass {
 Tags {"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
 #include "UnityCG.cginc"
 #include "AutoLight.cginc"
 struct v2f {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 wp:TEXCOORD1;fixed4 color:COLOR;float2 uv:TEXCOORD3;SHADOW_COORDS(2)};
 sampler2D _Kumas;float4 _Tint;float _Type,_Flat,_Heat,_Tactile,_Blind,_FarlariYak;
 v2f vert(appdata_full v){
   v2f o;o.uv=v.texcoord.xy;o.pos=UnityObjectToClipPos(v.vertex);o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;
   o.n=UnityObjectToWorldNormal(v.normal);o.color=(_Type>.5?_Tint:v.color);
   TRANSFER_SHADOW(o);
   return o;
 }
 float4 frag(v2f i):SV_Target{
   if(_Type>1.5)i.color=float4(tex2D(_Kumas,i.uv).rgb,.13);
   float3 n=normalize(i.n),l=normalize(_WorldSpaceLightPos0.xyz),v=normalize(_WorldSpaceCameraPos-i.wp);
   float ao=SHADOW_ATTENUATION(i);
   float rim=pow(1-saturate(dot(v,n)),3);
   float dif=dot(n,l);
   float flash=_FarlariYak*saturate(1.65-distance(i.wp,float3(0,1,-1.22)));
   if(_Blind>.5){
      float b=(_Flat<.05?.04:_Flat)*(.85+.15*n.y)+rim*.055+.25*flash;
      if(_Tactile>.01){
         float tb=saturate(b+_Tactile*.55);
         return float4(tb*.82,tb*.95,tb,1);
      }
      if(_Heat>.01){
         float pulse=.55+.45*sin(_Time.y*11.0);
         float h=_Heat*pulse;
         return float4(saturate(b*.71+h*.72),saturate(b*.86+h*.18),saturate(b+.045-h*.25),1);
      }
      return float4(b*.71,b*.86,b+.045,1);
   }
   float3 light=lerp(float3(.47,.38,.37),float3(.77,.8,.84),.5+.5*n.y);
   light+=float3(.43,.343,.226)*saturate(dif+.17)*ao;
   light+=float3(.20,.148,.077)*saturate(dot(n,normalize(float3(-.8,.23,.52))));
   float3 col=i.color.rgb*light;
   col+=float3(1,.84,.67)*(.105*rim+.37*pow(saturate(dot(normalize(v+l),n)),44)*ao*i.color.a);
   col=lerp(col,i.color.rgb*1.12,step(.95,i.color.a));
   col=lerp(col,float3(.99,.73,.52),.024*smoothstep(1,6,distance(i.wp,_WorldSpaceCameraPos)));
   return float4(col+float3(.44,.32,.17)*flash,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 Fallback "Diffuse"
}
