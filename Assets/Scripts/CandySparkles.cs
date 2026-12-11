using UnityEngine;using UnityEngine.UI;
namespace Pastel {
// Small fixed pool; decorative only, using unscaled UI time and no gameplay RNG.
public class CandySparkles:MonoBehaviour {
 Image[] stars=new Image[14];Vector2[] positions=new Vector2[14];
 void Awake(){var random=new System.Random(81);for(int i=0;i<stars.Length;i++){float x=(float)random.NextDouble()*CandyTheme.W,y=(float)random.NextDouble()*CandyTheme.H;float size=14+(float)random.NextDouble()*16;stars[i]=CandyKit.Image("Sky sparkle",transform,new Rect(x,y,size,size),"icon-spark");positions[i]=stars[i].rectTransform.anchoredPosition;}}
 void Update(){for(int i=0;i<stars.Length;i++){float phase=Time.unscaledTime*.8f+i*2.4f;var color=CandyTheme.White;color.a=Mathf.Pow(Mathf.Max(0,Mathf.Sin(phase)),3)*.65f;stars[i].color=color;stars[i].rectTransform.anchoredPosition=positions[i]+Vector2.up*Mathf.Sin(phase*.4f)*8;}}
}
}
