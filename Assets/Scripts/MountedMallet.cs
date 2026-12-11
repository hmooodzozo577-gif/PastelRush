using UnityEngine;
namespace Pastel {
public class MountedMallet:MonoBehaviour {
 Rigidbody body;
 public static Transform Author(ArtReview art,Vector3 center,float width){
  float edge=width/2-.12f;
  for(int side=-1;side<=1;side+=2){var foot=center+new Vector3(side*edge,.12f,0);art.Box("Mallet rail mounting shoe",foot,new Vector3(.4f,.24f,.8f),art.gold,.06f,true);art.Beam(foot,center+new Vector3(side*edge,4.3f,0),.14f,art.cream,true);art.Sphere("Mount finial",center+new Vector3(side*edge,4.3f,0),Vector3.one*.42f,art.gold);for(int bolt=-1;bolt<=1;bolt+=2)art.Sphere("Mount bolt",foot+new Vector3(0,.14f,bolt*.24f),Vector3.one*.11f,art.cream);}
  art.Beam(center+new Vector3(-edge,4.3f,0),center+new Vector3(edge,4.3f,0),.16f,art.pink,true);
  art.Beam(center+new Vector3(0,4.3f,0),center+new Vector3(0,3.7f,0),.15f,art.cream,false);
  art.Beam(center+new Vector3(0,3.7f,-.28f),center+new Vector3(0,3.7f,.28f),.25f,art.gold,false);
  var pivot=new GameObject("Mounted pendulum pivot").transform;pivot.position=center+Vector3.up*3.7f;
  var stem=art.Box("Mallet handle",pivot.position+new Vector3(0,-1.3f,0),new Vector3(.28f,2.7f,.28f),art.cream,.1f,false);stem.transform.SetParent(pivot,true);
  float headWidth=Mathf.Min(2.3f,width*.32f);var head=art.Box("Candy mallet",pivot.position+new Vector3(0,-2.7f,0),new Vector3(headWidth,1.05f,1.05f),art.pink,.22f,true);head.transform.SetParent(pivot,true);
  for(int side=-1;side<=1;side+=2){var cap=art.Box("Mallet cream end cap",head.transform.position+Vector3.right*side*(headWidth/2-.05f),new Vector3(.12f,.88f,.88f),art.lightPink,.05f,false);cap.transform.SetParent(pivot,true);}
  var rb=pivot.gameObject.AddComponent<Rigidbody>();rb.isKinematic=true;rb.interpolation=RigidbodyInterpolation.Interpolate;pivot.gameObject.AddComponent<MountedMallet>().body=rb;return pivot;
 }
 void Awake(){body=GetComponent<Rigidbody>();}
 void FixedUpdate(){body.MoveRotation(Quaternion.Euler(0,0,Mathf.Sin(Time.time*1.4f)*30));}
}
}
