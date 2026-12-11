using UnityEngine;
namespace Pastel {
// The campaign consumes the same authored palette/meshes as the approved review direction.
public class CampaignArt:MonoBehaviour {
 public ArtReview art;public Material sparks;public Transform portal;
 public void Prepare(int stage){
  art=gameObject.AddComponent<ArtReview>();art.enabled=false;art.AuthorPalette();
  if(stage==1){art.pink.color=new Color(.83f,.50f,.73f);art.lightPink.color=new Color(.94f,.70f,.85f);}
  if(stage==2){art.cream.color=new Color(.70f,.95f,.88f);}
  if(stage==3){art.pink.color=new Color(.73f,.56f,.87f);art.lightPink.color=new Color(.86f,.72f,.94f);}
  sparks=new Material(Resources.Load<Shader>("ArtReview/Spark"));
  QualitySettings.antiAliasing=4;QualitySettings.shadowDistance=70;
  Scenery(stage);
 }
 void Scenery(int stage){
  art.Island(new Vector3(-26,1,46),1.1f);art.Island(new Vector3(20,-2,82),.9f);art.Island(new Vector3(-25,-8,12),.7f);art.Island(new Vector3(-28,0,122),1);art.Island(new Vector3(9,1,185),1.2f);
  var cloud=new Material(Resources.Load<Shader>("ArtReview/Cloud"));cloud.mainTexture=Resources.Load<Texture2D>("ArtReview/CloudBank");
  Vector3[] clouds={new Vector3(-24,-5,12),new Vector3(24,-6,18),new Vector3(-32,5,65),new Vector3(28,7,95),new Vector3(-34,12,110),new Vector3(-4,16,140),new Vector3(0,-14,16),new Vector3(-12,-11,48),new Vector3(25,-11,58),new Vector3(0,-13,90),new Vector3(-28,-4,145),new Vector3(27,-6,167),new Vector3(0,-15,160),new Vector3(22,11,210)};
  for(int i=0;i<clouds.Length;i++){var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.name="Painted cloud bank";q.transform.position=clouds[i];q.transform.localScale=i==6||i==9||i==12?new Vector3(70,24,1):new Vector3(24,12,1);q.transform.rotation=Quaternion.Euler(0,180,0);Destroy(q.GetComponent<Collider>());q.GetComponent<Renderer>().sharedMaterial=cloud;}
  float end=CourseLayout.Length(stage);
  for(int i=0;i<4;i++){float z=220+i*33;if(z>end+30)break;art.Island(new Vector3((i%2==0?-26:23)+(stage%2==0?-2:2),i%2==0?-3:1,z),.85f+i*.08f);}
  for(float z=200;z<end+30;z+=27)for(int side=-1;side<=1;side+=2){var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.name="Extended cloud bank";q.transform.position=new Vector3(side*27,side<0?-8:8,z+(side<0?0:11));q.transform.localScale=new Vector3(25,12,1);q.transform.rotation=Quaternion.Euler(0,180,0);Destroy(q.GetComponent<Collider>());q.GetComponent<Renderer>().sharedMaterial=cloud;}
 }
 public void Road(RushGame game){
  float edge=game.Width/2-.12f;
  for(float z=0;z<game.Length;z+=2){if(game.Gap(z))continue;float x=game.Center(z+1);
   var tile=art.Box("Path tile",new Vector3(x,-.36f,z+1),new Vector3(game.Width,.7f,2.2f),((int)z/2)%2==0?art.pink:art.lightPink,.035f,true);tile.transform.rotation=Quaternion.Euler(0,Mathf.Atan2(game.Center(z+2)-game.Center(z),2)*Mathf.Rad2Deg,0);
   for(int side=-1;side<=1;side+=2){var a=new Vector3(game.Center(z)+side*edge,0,z);var b=new Vector3(game.Center(z+2)+side*edge,0,z+2);art.Beam(a+Vector3.up*.08f,b+Vector3.up*.08f,.12f,art.cream,true);art.Beam(a+Vector3.up*.82f,b+Vector3.up*.82f,.12f,art.pink,true);art.Beam(a+Vector3.up*.42f,b+Vector3.up*.42f,.10f,art.pink,true);if((int)z%4==0){art.Beam(a,a+Vector3.up*.85f,.17f,art.pink,true);art.Sphere("Rail cap",a+Vector3.up*.89f,Vector3.one*.38f,art.pink);}}
  }
 }
 public GameObject Coin(Vector3 p){return art.AuthorCoin(p);}
 public void MakePortal(Vector3 p,float width){
  art.Ring("Portal gold",p,2.1f,.15f,art.gold);art.Ring("Portal porcelain",p,1.85f,.08f,art.cream);
  var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.name="Animated campaign portal";q.transform.position=p;q.transform.localScale=new Vector3(3.8f,3.8f,1);Destroy(q.GetComponent<Collider>());q.GetComponent<Renderer>().sharedMaterial=new Material(Resources.Load<Shader>("ArtReview/Portal"));portal=q.transform;
  art.Box("Portal landing backstop",new Vector3(p.x,.8f,p.z+1.8f),new Vector3(width,1.6f,.35f),art.wall,.1f,true);
 }
 void Update(){if(portal)portal.Rotate(0,0,18*Time.deltaTime);}
}
}
