Shader "Pastel/CloudSilk" {Properties {_Color("Cloud",Color)=(1,.87,.94,1)} SubShader {Tags {"RenderType"="Opaque"} Pass {CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "UnityCG.cginc"
 struct v2f{float4 pos:SV_POSITION;float3 normal:TEXCOORD0;UNITY_FOG_COORDS(1)};fixed4 _Color;
 v2f vert(float4 v:POSITION,float3 n:NORMAL){v2f o;o.pos=UnityObjectToClipPos(v);o.normal=UnityObjectToWorldNormal(n);UNITY_TRANSFER_FOG(o,o.pos);return o;}
 fixed4 frag(v2f i):SV_Target{float light=saturate(dot(normalize(i.normal),normalize(float3(-.4,.9,-.5)))*.32+.72);fixed4 c=fixed4(lerp(float3(.70,.66,.86),_Color.rgb,light),1);UNITY_APPLY_FOG(i.fogCoord,c);return c;}
 ENDCG } } }
