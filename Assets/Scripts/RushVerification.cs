using UnityEngine;using System.IO;using System.Collections;
namespace Pastel {
[DefaultExecutionOrder(-50)]
public class RushVerification:MonoBehaviour {
 RushGame game;float time,nextFrame,nextTrace;int frames;bool gateShot,mountShot,jumpShot,middleShot;int frame;bool captured;float[] barrierCues,gapCues,malletCues,gateCues;static bool started,finished;static float campaignStartedAt;static int mode;static int earned,mask,skin;static string dir="C:/UnityProjects/PastelRush/Verification/Integration";
 void Log(string s){File.AppendAllText(dir+"/route-final.log",s+"\n");}
 void Start(){game=GetComponent<RushGame>();Directory.CreateDirectory(dir);if(!started){File.WriteAllText(dir+"/route-final.log","");started=true;campaignStartedAt=Time.time;}Log("Entered "+game.sceneKind+" hearts="+RushGame.P.Hearts+" coins="+RushGame.P.Coins);if(game.sceneKind>=0){barrierCues=CourseLayout.Barriers(game.sceneKind);gapCues=CourseLayout.GapStarts(game.sceneKind);malletCues=CourseLayout.Mallets(game.sceneKind);gateCues=CourseLayout.Gates(game.sceneKind);game.ball.GetComponent<RollingBallMotor>().Jumped+=()=>Log("JUMP level="+game.sceneKind+" p="+game.ball.position);}}
 IEnumerator Finish(){finished=true;float duration=Time.time-campaignStartedAt;Log("CAMPAIGN DURATION seconds="+duration.ToString("F1"));if(duration<135||duration>165||RushGame.P.Hearts!=4){Log("FAIL campaign duration or hearts outside target");Application.Quit(1);yield break;}Log("CAMPAIGN COMPLETE hearts="+RushGame.P.Hearts+" final stage average fps="+(frames/Mathf.Max(1,time)));ScreenCapture.CaptureScreenshot(dir+"/complete.png");yield return new WaitForSecondsRealtime(1);earned=RushGame.P.Coins;mode=1;game.Load("Level4");}
 IEnumerator Menus(){mode=3;ScreenCapture.CaptureScreenshot(dir+"/main-menu.png");yield return new WaitForSecondsRealtime(1);game.Load("Shop");}
 IEnumerator Shop(){mode=4;int before=RushGame.P.Coins;bool owned=RushGame.P.Owned(2);if(!RushGame.P.Purchase(2)||RushGame.P.Coins!=before-(owned?0:50))Log("FAIL purchase");else Log("PASS purchase and debit");mask=RushGame.P.Mask;skin=RushGame.P.Skin;earned=RushGame.P.Coins;game.Save();ScreenCapture.CaptureScreenshot(dir+"/shop.png");yield return new WaitForSecondsRealtime(1);game.Load("MainMenu");}
 IEnumerator GateCapture(){yield return new WaitForSeconds(.55f);ScreenCapture.CaptureScreenshot(dir+"/portal-level"+game.sceneKind+".png");Log("PORTAL animation level="+game.sceneKind);}
 void Update(){time+=Time.unscaledDeltaTime;frames++;
  if(mode==4&&game.sceneKind==-1){var path=Path.Combine(Application.persistentDataPath,"verification-save.json");var saved=JsonUtility.FromJson<Progress>(File.ReadAllText(path));if(saved.Coins==earned&&saved.Mask==mask&&saved.Skin==skin)Log("PASS disk read preserves wallet ownership and equipped skin");else Log("FAIL reload");mode=5;Application.Quit();return;}
  if(mode==3&&game.sceneKind==-2){StartCoroutine(Shop());return;}
  if(game.sceneKind==-1){if(mode==1){Log(RushGame.P.Hearts==0&&RushGame.P.Coins==earned?"PASS four real falls return to menu and preserve coins":"FAIL fall contract");mode=2;StartCoroutine(Menus());}else if(mode==0&&RushGame.P.Hearts==0){Log("FAIL route exhausted hearts");Application.Quit(1);}else if(mode==0&&time>2)game.StartRun();return;}if(game.sceneKind<0)return;
  if(game.Transitioning&&!gateShot&&game.ball.position.y>0){gateShot=true;StartCoroutine(GateCapture());}
  if(mode!=0)return;
  Vector3 p=game.ball.position;
  if(p.z>CourseLayout.SectionLength(game.sceneKind)+15&&!middleShot){middleShot=true;ScreenCapture.CaptureScreenshot(dir+"/extended-level"+game.sceneKind+".png");}
  if(game.sceneKind==3&&p.z>25&&!mountShot){mountShot=true;ScreenCapture.CaptureScreenshot(dir+"/mounted-mallet.png");}
  if(game.sceneKind==2&&p.z>38&&p.y>1&&!jumpShot){jumpShot=true;ScreenCapture.CaptureScreenshot(dir+"/gap-jump.png");}
  if(time>2&&!captured){captured=true;ScreenCapture.CaptureScreenshot(dir+"/level"+game.sceneKind+".png");}

  if(game.panel=="complete"&&!finished)StartCoroutine(Finish());
  if(time>100){Log("FAIL TIMEOUT position="+p);Application.Quit(1);}
 }
 void FixedUpdate(){
  if(!game||game.sceneKind<0||game.panel!=""||game.Transitioning)return;
  var motor=game.ball.GetComponent<RollingBallMotor>();
  if(mode==1){game.MoveInput=new Vector2(-1,1);if(time<.5f)motor.RequestJump();return;}if(mode!=0)return;
  // Steering controls: aim the heading at the road centre a few metres ahead (same keys a player uses).
  Vector3 p=game.ball.position;float aheadZ=p.z+4;game.MoveInput=motor.SteerToward(new Vector3(game.Center(aheadZ),p.y,aheadZ));
  bool jump=NearCue(barrierCues,p.z,.6f,2.8f)||NearCue(gapCues,p.z,.5f,1.8f)||NearCue(malletCues,p.z,.6f,2.8f)||NearCue(gateCues,p.z,.6f,2.8f);
  if(jump)motor.RequestJump();
  if(game.sceneKind>=2&&p.z>35&&p.z<46&&Time.time>nextTrace){nextTrace=Time.time+.15f;Log("TRACE level="+game.sceneKind+" p="+p+" v="+game.ball.linearVelocity+" grounded="+motor.Grounded+" request="+jump);}
 }
 static bool NearCue(float[] positions,float playerZ,float minimum,float maximum){if(positions==null)return false;foreach(float z in positions){float remaining=z-playerZ;if(remaining>minimum&&remaining<maximum)return true;}return false;}

}
}
