using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Pastel {
public class RushGame : MonoBehaviour {
 public int sceneKind=-1;
 public static Progress P;
 public static float Music=.55f, Effects=.8f;
 public static bool Muted;
 static string returnScene="MainMenu"; static bool displayInitialized;
 public Rigidbody ball;
 CampaignArt presentation;RollingBallMotor motor;float fade=1,coinPulse;public bool Transitioning=>transition;
 Camera cam; AudioSource music,sfx; Material pink,cream,mint,gold,lavender,cloud,obstacle;
 List<GameObject> coins=new List<GameObject>(); List<Vector3> coinStart=new List<Vector3>();
 List<GameObject> movers=new List<GameObject>(); List<Vector3> moverStart=new List<Vector3>();
 GameObject world,portal; float jumpBuffer=-1,groundTime=-1,boostUntil,elapsed,fallTimer; bool wasGrounded,transition;
 public string panel=""; string toast="";float toastUntil;
 Texture2D rounded,white; GUIStyle label,title,button,small; Font font;
 public static readonly string[] Names={"Cloud Garden","Candy Corners","Skybound Sprint","Rainbow Summit"};
 string[] skins={"Pastel swirl","Pearl","Sprinkles","Starlight","Galaxy","Monochrome","Mint mosaic","Golden honey"};
 public float Length{get{return CourseLayout.Length(sceneKind);}}
 public float Center(float z){return sceneKind==0?Mathf.Sin(z*.055f)*3:Mathf.Sin(z*.085f)*4;}
 public float Width{get{return sceneKind<=0?8:sceneKind==1?5.7f:5.4f;}}
 public bool Gap(float z){return CourseLayout.Gap(sceneKind,z);}
 string SavePath{get{return Path.Combine(Application.persistentDataPath,Array.Exists(Environment.GetCommandLineArgs(),a=>a=="--verify")?"verification-save.json":"pastel-save.json");}}
 void Awake(){
  if(P==null){P=new Progress();try{if(File.Exists(SavePath))P=JsonUtility.FromJson<Progress>(File.ReadAllText(SavePath))??new Progress();}catch{P=new Progress();}P.Coins=Mathf.Max(0,P.Coins);P.Mask|=3;if(!P.Owned(P.Skin))P.Skin=0;P.NewRun();Music=PlayerPrefs.GetFloat("music",.55f);Effects=PlayerPrefs.GetFloat("effects",.8f);Muted=PlayerPrefs.GetInt("mute",0)==1;}
  if(!displayInitialized){Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);displayInitialized=true;}Time.timeScale=1;Application.targetFrameRate=60;Physics.gravity=new Vector3(0,-22,0);
  pink=Mat(new Color(.94f,.57f,.77f));cream=Mat(new Color(1,.87f,.69f));mint=Mat(new Color(.57f,.86f,.75f));gold=Mat(new Color(1,.69f,.16f),.65f);lavender=Mat(new Color(.66f,.53f,.83f));cloud=Mat(new Color(.95f,.85f,.96f));obstacle=Mat(new Color(.86f,.34f,.59f));
  presentation=gameObject.AddComponent<CampaignArt>();presentation.Prepare(sceneKind);pink=presentation.art.pink;cream=presentation.art.cream;gold=presentation.art.gold;lavender=presentation.art.lavender;
  cam=new GameObject("Follow Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.backgroundColor=new Color(.69f,.72f,.95f);cam.clearFlags=CameraClearFlags.Skybox;cam.fieldOfView=48;cam.farClipPlane=240;cam.gameObject.AddComponent<AudioListener>();
  music=gameObject.AddComponent<AudioSource>();music.clip=Resources.Load<AudioClip>("CloudWaltz");music.loop=true;music.Play();sfx=gameObject.AddComponent<AudioSource>();
  world=new GameObject("Authored pastel world");BuildWorld();
  font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
  if(sceneKind==-2)panel="shop";
  gameObject.AddComponent<CandyUI>();
  if(Array.Exists(Environment.GetCommandLineArgs(),a=>a=="--ui-proof")){if(!CandyUIProof.Active)gameObject.AddComponent<CandyUIProof>();}
  else if(Array.Exists(Environment.GetCommandLineArgs(),a=>a=="--verify"))gameObject.AddComponent<RushVerification>();
 }
 public void Save(){File.WriteAllText(SavePath+".tmp",JsonUtility.ToJson(P));File.Copy(SavePath+".tmp",SavePath,true);PlayerPrefs.SetFloat("music",Music);PlayerPrefs.SetFloat("effects",Effects);PlayerPrefs.SetInt("mute",Muted?1:0);PlayerPrefs.Save();}
 Material Mat(Color c,float metal=0){var m=new Material(Resources.Load<Material>("Surface"));m.color=c;m.SetFloat("_Metallic",metal);m.SetFloat("_Glossiness",.45f);return m;}
 GameObject Shape(string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material m,bool solid=false){var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(world.transform);o.transform.position=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;if(!solid)Destroy(o.GetComponent<Collider>());return o;}
 void Ring(string name,Vector3 pos,float radius,float tube,Material m){
  var go=new GameObject(name);go.transform.SetParent(world.transform);go.transform.position=pos;var mesh=new Mesh();var vertices=new List<Vector3>();var normals=new List<Vector3>();var tri=new List<int>();
  for(int i=0;i<=64;i++)for(int j=0;j<=10;j++){float a=i*Mathf.PI*2/64,b=j*Mathf.PI*2/10;Vector3 n=new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(a)*Mathf.Cos(b),Mathf.Sin(b));vertices.Add(new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,0)+n*tube);normals.Add(n);if(i<64&&j<10){int k=i*11+j;tri.AddRange(new[]{k,k+11,k+1,k+1,k+11,k+12});}}
  mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetTriangles(tri,0);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=m;
 }
 void BuildWorld(){
  var art=presentation.art;
  if(sceneKind<0){art.Cylinder("Display plinth",new Vector3(-3,-.8f,3),3.5f,1.4f,art.pink);SpawnBall(new Vector3(-3,.65f,3),false);cam.transform.position=new Vector3(0,5,-12);cam.transform.LookAt(new Vector3(0,1,4));return;}
  presentation.Road(this);
  for(float z=8;z<Length-5;z+=3.5f){if(Gap(z))continue;var c=presentation.Coin(new Vector3(Center(z),1,z));coins.Add(c);coinStart.Add(c.transform.position);}
  foreach(float z in CourseLayout.Barriers(sceneKind)){art.Box("Jump barrier",new Vector3(Center(z),.45f,z),new Vector3(Width-.6f,.9f,.65f),art.lavender,.12f,true);for(int i=-2;i<=2;i++)art.Sphere("Barrier sugar medallion",new Vector3(Center(z)+i,.45f,z-.34f),new Vector3(.26f,.32f,.06f),art.lightPink);}
  foreach(float z in CourseLayout.Blockers(sceneKind)){art.Box("Side blocker",new Vector3(Center(z)+1.6f,.55f,z),new Vector3(1.8f,1.1f,1),art.pink,.17f,true);for(int i=0;i<4;i++){var stripe=art.Box("Candy inlay",new Vector3(Center(z)+.97f+i*.4f,.55f,z-.51f),new Vector3(.16f,1,.03f),art.lightPink,.01f,false);stripe.transform.rotation=Quaternion.Euler(0,0,35);}}
  foreach(float z in CourseLayout.SpeedPads(sceneKind)){art.Box("Speed pad",new Vector3(Center(z),.025f,z),new Vector3(Width-.6f,.05f,4),mint,.02f,false);for(int j=0;j<3;j++)for(int side=-1;side<=1;side+=2){var arrow=art.Box("Boost chevron",new Vector3(Center(z)+side*.35f,.06f,z+j-1),new Vector3(.18f,.05f,1),cream,.02f,false);arrow.transform.rotation=Quaternion.Euler(0,side*-40,0);}}
  if(sceneKind==3){foreach(float z in CourseLayout.Mallets(sceneKind))MountedMallet.Author(art,new Vector3(Center(z),0,z),Width);foreach(float z in CourseLayout.Gates(sceneKind)){var gate=art.Box("Vertical gate",new Vector3(Center(z),1,z),new Vector3(Width-.5f,1.05f,.8f),art.pink,.16f,true);var rb=gate.AddComponent<Rigidbody>();rb.isKinematic=true;rb.interpolation=RigidbodyInterpolation.Interpolate;movers.Add(gate);moverStart.Add(gate.transform.position);for(int side=-1;side<=1;side+=2)art.Beam(new Vector3(Center(z)+side*(Width/2-.12f),0,z),new Vector3(Center(z)+side*(Width/2-.12f),4.2f,z),.13f,cream,true);art.Beam(new Vector3(Center(z)-Width/2,4.2f,z),new Vector3(Center(z)+Width/2,4.2f,z),.15f,art.pink,true);}}
  presentation.MakePortal(new Vector3(Center(Length-4),2,Length-4),Width);portal=presentation.portal.gameObject;
  SpawnBall(new Vector3(Center(3),.65f,3),true);cam.transform.position=ball.position+new Vector3(2,3.2f,-6.7f);
 }

 void SpawnBall(Vector3 p,bool physics){var m=Mat(Color.white,.12f);m.mainTexture=SkinTexture(P.Skin);m.SetFloat("_Glossiness",.75f);var o=Shape("Player ball",PrimitiveType.Sphere,p,Vector3.one*1.2f,m,true);ball=o.AddComponent<Rigidbody>();ball.isKinematic=!physics;motor=RollingBallMotor.Configure(ball);motor.Jumped+=()=>Sound("jump");motor.Landed+=strength=>{Sound("land");if(strength>4)PickupFlash.Spawn(ball.position-Vector3.up*.5f,presentation.sparks,false);};}
 Texture2D SkinTexture(int index){return Resources.Load<Texture2D>(index==0?"ArtReview/PearlMarble":"skin"+index);}

 public void Sound(string name){if(!Muted)sfx.PlayOneShot(Resources.Load<AudioClip>(name),Effects);}
 public void StartRun(){P.NewRun();Load("Level1");}
 public void Load(string scene){Time.timeScale=1;Save();SceneManager.LoadScene(scene);}
 public void Pause(){if(transition)return;panel="pause";Time.timeScale=0;Sound("click");}
 public void Resume(){panel="";Time.timeScale=1;}
 public Vector2 MoveInput;public bool JumpInput;
 void Update(){
  music.volume=Muted?0:Music*.48f;if(!transition)fade=Mathf.MoveTowards(fade,0,Time.unscaledDeltaTime*1.5f);coinPulse=Mathf.MoveTowards(coinPulse,0,Time.deltaTime*2);
  if(sceneKind<0){ball.transform.Rotate(8*Time.deltaTime,19*Time.deltaTime,0);return;}
  if(Input.GetKeyDown(KeyCode.Escape)){if(panel=="")Pause();else if(panel=="pause")Resume();}
  if(panel!=""||transition)return;
  if(GetComponent<RushVerification>()==null){MoveInput=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));JumpInput=Input.GetKeyDown(KeyCode.Space);}
  if(JumpInput){motor.RequestJump();JumpInput=false;}
  for(int i=0;i<coins.Count;i++){var c=coins[i];if(c==null)continue;c.transform.Rotate(0,100*Time.deltaTime,0,Space.World);c.transform.position=coinStart[i]+Vector3.up*Mathf.Sin(Time.time*2+i)*.12f;if(Vector3.Distance(ball.position,c.transform.position)<1.15f){P.Coins++;coinPulse=1;Sound("coin");PickupFlash.Spawn(c.transform.position,presentation.sparks);Destroy(c);Save();}}
  if(ball.position.y<1.5f&&CourseLayout.BoostZone(sceneKind,ball.position.z)){if(boostUntil<Time.time){Sound("boost");Note("SPEED BOOST  •  Jump at the edge");}boostUntil=Time.time+1.7f;}
  if(ball.position.y < -7&&!transition){transition=true;P.Fall();Sound("fall");Save();fallTimer=1;Note(P.Hearts==0?"Out of hearts — coins and skins saved":"One heart lost — try the level again");}
  if(Mathf.Abs(ball.position.z-(Length-4))<.75f&&Mathf.Abs(ball.position.x-Center(Length-4))<1.65f&&ball.position.y<3.5f&&!transition)StartCoroutine(EnterPortal());
 }
 IEnumerator EnterPortal(){
  transition=true;ball.linearVelocity=Vector3.zero;ball.angularVelocity=Vector3.zero;ball.isKinematic=true;ball.GetComponent<Collider>().enabled=false;Sound("portal");var from=ball.position;var end=new Vector3(Center(Length-4),2,Length-4);
  for(int i=0;i<8;i++)PickupFlash.Spawn(end+new Vector3(Mathf.Sin(i)*1.6f,Mathf.Cos(i)*1.6f,0),presentation.sparks,false);
  Debug.Log("CAMPAIGN PORTAL ENTER level="+(sceneKind+1));float t=0;
  while(t<1.1f){t+=Time.deltaTime;float f=Mathf.SmoothStep(0,1,t/1.1f);ball.position=Vector3.Lerp(from,end+Vector3.forward*.5f,f);ball.transform.localScale=Vector3.one*Mathf.Lerp(1.2f,.08f,f);cam.fieldOfView=Mathf.Lerp(48,60,f);fade=Mathf.Clamp01((t-.35f)/.65f);yield return null;}
  if(sceneKind==3){fade=0;panel="complete";Sound("win");Save();}else{P.Level=sceneKind+1;Load("Level"+(P.Level+1));}
 }
 void FixedUpdate(){
  if(sceneKind<0||panel!=""||transition)return;elapsed+=Time.fixedDeltaTime;
  for(int i=0;i<movers.Count;i++){var p=moverStart[i];p.y=2.2f+Mathf.Sin(elapsed*1.15f+i)*1.2f;movers[i].GetComponent<Rigidbody>().MovePosition(p);}
  motor.Step(MoveInput,false,boostUntil>Time.time?12:7);
 }
 // Camera follows the interpolated Transform (not Rigidbody.position, which only changes on 50 Hz physics steps
 // and caused visible stutter at 60+ fps). The look point is also smoothed so landings don't jolt the view.
 // The chase offset turns smoothly with the ball's heading, so a steered ball keeps moving into the screen
 // at the same apparent speed instead of sliding sideways across a fixed view.
 Vector3 camLook;bool camLookReady;float camYaw,camYawSpeed;
 void LateUpdate(){if(sceneKind>=0&&!transition){Vector3 bp=ball.transform.position;camYaw=Mathf.SmoothDampAngle(camYaw,motor.Heading,ref camYawSpeed,.3f,240f,Time.deltaTime);var turn=Quaternion.AngleAxis(camYaw,Vector3.up);Vector3 target=bp+turn*new Vector3(2,3.2f,-6.7f);target.y=Mathf.Max(3.3f,target.y);float k=1-Mathf.Exp(-6*Time.deltaTime);cam.transform.position=Vector3.Lerp(cam.transform.position,target,k);Vector3 look=bp+turn*new Vector3(-4,-2.2f,14);if(!camLookReady){camLook=look;camLookReady=true;}camLook=Vector3.Lerp(camLook,look,1-Mathf.Exp(-12*Time.deltaTime));cam.transform.LookAt(camLook);}if(transition&&fallTimer>0){fallTimer-=Time.deltaTime;if(fallTimer<=0){if(P.Hearts==0)Load("MainMenu");else Load("Level"+(P.Level+1));}}}

 void Burst(Vector3 p,Color c){var go=new GameObject("Sparkles");go.transform.position=p;var ps=go.AddComponent<ParticleSystem>();var main=ps.main;main.startLifetime=.55f;main.startSpeed=2;main.startSize=.09f;main.startColor=c;main.loop=false;main.duration=.6f;var em=ps.emission;em.rateOverTime=0;ps.GetComponent<ParticleSystemRenderer>().material=Mat(c);ps.Emit(14);Destroy(go,1.2f);}
 void Note(string s){toast=s;toastUntil=Time.unscaledTime+3;}
 // UI adapter: existing actions and save semantics, called by the shared UGUI theme.
 public string[] SkinNames=>skins;
 public float TransitionFade=>fade;
 public string ToastText=>Time.unscaledTime<toastUntil?toast:"";
 public void OpenSettings(){panel="settings";returnScene=sceneKind<0?"MainMenu":"pause";}
 public void CloseSettings(){Save();panel=returnScene=="pause"?"pause":"";}
 public void SelectSkin(int i){if(P.Purchase(i)){Save();Sound("buy");motor.SetSkin(SkinTexture(i));}else Note("Collect more coins to unlock this skin.");}
 public void ExitGame(){Save();Application.Quit();}
 void OnApplicationQuit(){Save();}
}
}
