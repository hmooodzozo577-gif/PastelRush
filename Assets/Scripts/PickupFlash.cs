using UnityEngine;
namespace Pastel {
public class PickupFlash:MonoBehaviour {
 public Material material;float age;bool showCount;
 public static void Spawn(Vector3 p,Material mat,bool showCount=true){var g=new GameObject("Coin pickup sparkle");g.transform.position=p;var f=g.AddComponent<PickupFlash>();f.material=mat;f.showCount=showCount;var ps=g.AddComponent<ParticleSystem>();var main=ps.main;main.loop=false;main.startLifetime=.65f;main.startSpeed=2.2f;main.startSize=.15f;main.startColor=new Color(1,.85f,.35f);main.gravityModifier=-.12f;var em=ps.emission;em.rateOverTime=0;var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));var col=ps.colorOverLifetime;col.enabled=true;var grad=new Gradient();grad.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(new Color(1,.55f,.2f),1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});col.color=grad;ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=mat;ps.Emit(22);Destroy(g,1.1f);}
 void Update(){age+=Time.deltaTime;}
 void OnGUI(){if(!showCount)return;var cam=Camera.main;if(!cam)return;Vector3 s=cam.WorldToScreenPoint(transform.position+Vector3.up*(.35f+age));if(s.z<=0)return;var previous=GUI.matrix;GUI.matrix=Matrix4x4.identity;var st=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(Screen.height*.03f),fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};st.normal.textColor=new Color(1,.84f,.23f,Mathf.Clamp01(1-age));GUI.Label(new Rect(s.x-45,Screen.height-s.y-30,90,60),"+1",st);GUI.matrix=previous;}
}
}
