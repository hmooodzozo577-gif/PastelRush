Shader "Pastel/Sky" { Properties { _Top("Zenith",Color)=(.47,.58,.92,1) _Bottom("Horizon",Color)=(.86,.79,.94,1) } SubShader { Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" } Cull Off ZWrite Off Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f { float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};float4 _Top,_Bottom;
 v2f vert(float4 v:POSITION){v2f o;o.pos=UnityObjectToClipPos(v);o.dir=v.xyz;return o;}
 fixed4 frag(v2f i):SV_Target{float y=normalize(i.dir).y;return lerp(_Bottom,_Top,smoothstep(-.65,.45,y));}
 ENDCG } } }
