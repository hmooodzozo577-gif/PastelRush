Shader "Pastel/PortalFlow" {Properties {_Color("Color",Color)=(.85,.40,1,1)} SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};float4 _Color;
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;return o;}
 fixed4 frag(v2f i):SV_Target{float2 p=i.uv*2-1;float r=length(p);float a=atan2(p.y,p.x);float swirl=pow(saturate(sin(a*3+r*19-_Time.y*3)),9);float ring=exp(-abs(r-.87)*50);float core=exp(-r*r*5);float alpha=saturate((1-r)*5);float3 c=lerp(float3(.39,.17,.68),_Color.rgb,.4+swirl*.6)+ring*.8+core*.45;return float4(c,alpha*.88);}
 ENDCG}}}
