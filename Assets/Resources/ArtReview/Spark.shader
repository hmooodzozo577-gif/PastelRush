Shader "Pastel/Spark" {Properties {_Color("Tint",Color)=(1,.8,.3,1)} SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha One ZWrite Off Cull Off Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};float4 _Color;
 v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;o.color=v.color;return o;}
 fixed4 frag(v2f i):SV_Target{float2 p=abs(i.uv*2-1);float glow=pow(saturate(1-length(p)),3);float star=pow(saturate(1-min(p.x,p.y)*7-max(p.x,p.y)),2);return float4(_Color.rgb*i.color.rgb,(glow+star)*i.color.a);}
 ENDCG}}}
