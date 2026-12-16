Shader "L11/Fantasy Sprite View" {
 Properties { [PerRendererData] _MainTex("Sprite",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _Flip("Face with world heading",Float)=0 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Tags { "LightMode"="SRPDefaultUnlit" }
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex; fixed4 _Color; float _Flip;
 struct In { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
 struct Out { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
 Out vert(In v) {
 Out o; float3 right=UNITY_MATRIX_V[0].xyz; float3 up=UNITY_MATRIX_V[1].xyz;
 float3 origin=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;
 float3 xAxis=mul((float3x3)unity_ObjectToWorld,float3(1,0,0));
 float3 yAxis=mul((float3x3)unity_ObjectToWorld,float3(0,1,0));
 float3 facing=mul((float3x3)unity_ObjectToWorld,float3(0,0,1));
 float3 w=origin+right*v.vertex.x*length(xAxis)+up*v.vertex.y*length(yAxis);
 o.pos=mul(UNITY_MATRIX_VP,float4(w,1));
 o.uv=v.uv; if(_Flip>.5 && dot(facing,right)<0) o.uv.x=1-o.uv.x;
 o.color=v.color*_Color;return o;
 }
 fixed4 frag(Out i):SV_Target {return tex2D(_MainTex,i.uv)*i.color;}
 ENDCG
 }
 }
}