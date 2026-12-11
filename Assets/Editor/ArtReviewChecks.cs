using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using System;using System.IO;
public static class ArtReviewChecks {
 public static void Run(){EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var g=new GameObject("Contract test").AddComponent<Pastel.ArtReview>();g.Author();Physics.SyncTransforms();
  bool left=Physics.SphereCast(new Vector3(0,.6f,2),.48f,Vector3.left,out RaycastHit lh,4)&&lh.collider.name.Contains("rail");
  bool right=Physics.SphereCast(new Vector3(0,.6f,2),.48f,Vector3.right,out RaycastHit rh,4)&&rh.collider.name.Contains("rail");
  if(!left||!right)throw new Exception("FAIL: rendered side rails must block the player at ball-center height on BOTH sides");
  var head=GameObject.Find("Candy mallet").GetComponent<Collider>();for(int i=0;i<=120;i++){g.hammer.rotation=Quaternion.Euler(0,0,-30+i*.5f);Physics.SyncTransforms();if(head.bounds.min.x<-3.0f||head.bounds.max.x>3.0f)throw new Exception("FAIL: mallet swept envelope overlaps side railing");}g.hammer.rotation=Quaternion.identity;
  File.WriteAllText("Verification/ArtReview/contracts.txt","PASS rail collision sphere casts both sides; 121 mallet poses clear of rail envelope");Debug.Log("PASS ArtReview physical contracts");
 }
}
