using System;using System.IO;using UnityEngine;using UnityEditor.SceneManagement;
public static class CampaignGeometryChecks {
 public static void Run(){
  EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var root=new GameObject("Campaign geometry contract");var game=root.AddComponent<Pastel.RushGame>();game.enabled=false;game.sceneKind=3;
  var art=root.AddComponent<Pastel.CampaignArt>();art.Prepare(3);art.Road(game);
  int checks=0,poses=0;
  foreach(float z in Pastel.CourseLayout.Mallets(3)){
   var pivot=Pastel.MountedMallet.Author(art.art,new Vector3(game.Center(z),0,z),game.Width);
   var head=pivot.GetComponentInChildren<BoxCollider>();var rails=UnityEngine.Object.FindObjectsByType<CapsuleCollider>(FindObjectsSortMode.None);
   for(int i=0;i<=120;i++){poses++;pivot.rotation=Quaternion.Euler(0,0,-30+i*.5f);Physics.SyncTransforms();foreach(var rail in rails){if(Mathf.Abs(rail.bounds.center.z-z)>3)continue;checks++;if(Physics.ComputePenetration(head,head.transform.position,head.transform.rotation,rail,rail.transform.position,rail.transform.rotation,out Vector3 direction,out float distance)&&distance>.005f)throw new Exception("FAIL curved campaign rail overlaps mallet at z="+z+" angle="+(-30+i*.5f)+" depth="+distance);}}
  }
  File.WriteAllText("Verification/Integration/geometry.txt","PASS curved level-four rails and physical mount clear throughout "+poses+" mallet poses; overlap comparisons="+checks);
 }
}
