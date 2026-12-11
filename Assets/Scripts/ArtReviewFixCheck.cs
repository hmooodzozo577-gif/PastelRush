using UnityEngine;using System.IO;using System.Collections;
namespace Pastel {
// Opt-in fixture: normal drive/jump input for contacts and route. No player teleports.
public class ArtReviewFixCheck:MonoBehaviour {
 ArtReview game;float age;int mode;bool portalShot,pickupShot;static bool initialized;int startCoins;string folder="C:/UnityProjects/PastelRush/Verification/ArtReview/Fixes";
 void Log(string s){File.AppendAllText(folder+"/runtime-checks.txt",s+"\n");}
 void Start(){game=GetComponent<ArtReview>();Directory.CreateDirectory(folder);if(!initialized){File.WriteAllText(folder+"/runtime-checks.txt","");initialized=true;}startCoins=game.CollectedCount;Log("SCENE stage="+game.stage+" coins="+game.CollectedCount);mode=game.stage==0?0:3;}
 void Update(){age+=Time.deltaTime;if(game.CollectedCount>startCoins&&!pickupShot){pickupShot=true;ScreenCapture.CaptureScreenshot(folder+"/pickup-stage"+game.stage+".png");Log("PICKUP FX="+(FindObjectsByType<PickupFlash>(FindObjectsSortMode.None).Length>0));}if(game.Transitioning&&!portalShot){portalShot=true;StartCoroutine(PortalShot());}if(age>100){Log("FAIL timeout "+game.player.position);Application.Quit(1);}}
 IEnumerator PortalShot(){yield return new WaitForSeconds(.55f);ScreenCapture.CaptureScreenshot(folder+"/portal-stage"+game.stage+".png");Log("PORTAL animation active="+game.Transitioning);if(game.stage==1){yield return new WaitForSeconds(1);Log("PASS second gate completed");Application.Quit();}}
 void FixedUpdate(){if(game.Transitioning)return;Vector3 p=game.player.position;
  if(mode==0){game.Drive(Vector2.left,false);if(age>2.5f){Log(p.x> -3.1f&&p.y>.3f?"PASS left rail resists sustained input":"FAIL left rail "+p);mode=1;age=0;}return;}
  if(mode==1){game.Drive(Vector2.right,false);if(age>3){Log(p.x<3.1f&&p.y>.3f?"PASS right rail resists sustained input":"FAIL right rail "+p);mode=2;}return;}
  if(mode==2){game.Drive(new Vector2(Mathf.Clamp(-p.x*2,-1,1),0),false);if(Mathf.Abs(p.x)<.12f)mode=3;return;}
  float desiredX=0;float hammerZ=16+game.stage*14;
  // Steer along the open side of the mallet, then return to real coins and portal.
  if(p.z>hammerZ-5&&p.z<hammerZ+3)desiredX=game.stage==0?-2.2f:2.2f;
  bool jump=p.z>18&&p.z<21.8f;
  game.Drive(new Vector2(Mathf.Clamp((desiredX-p.x)*2,-1,1),1),jump);
 }
}
}
