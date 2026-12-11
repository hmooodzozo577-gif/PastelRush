using UnityEngine;
namespace Pastel {
public class CandyBackdrop:MonoBehaviour {
 public bool Blur;Material material;
 void Awake(){material=new Material(Resources.Load<Shader>("CandyUI/Blur"));}
 void OnRenderImage(RenderTexture source,RenderTexture destination){if(!Blur){Graphics.Blit(source,destination);return;}var a=RenderTexture.GetTemporary(Mathf.Max(1,source.width/4),Mathf.Max(1,source.height/4),0,source.format);var b=RenderTexture.GetTemporary(a.width,a.height,0,source.format);Graphics.Blit(source,a,material);Graphics.Blit(a,b,material);Graphics.Blit(b,destination,material);RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);}
 void OnDestroy(){if(material)Destroy(material);}
}
}
