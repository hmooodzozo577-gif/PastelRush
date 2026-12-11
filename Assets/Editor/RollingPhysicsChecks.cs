using System;using System.IO;using UnityEngine;using UnityEditor.SceneManagement;
public static class RollingPhysicsChecks {
 // User reverted elasticity: landing must settle without an added rebound.
 public static void Run(){
  EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var art=new GameObject("Drop test authored ball").AddComponent<Pastel.ArtReview>();art.Author();
  var body=art.player;body.position=new Vector3(0,3,2);body.linearVelocity=Vector3.zero;
  var previous=Physics.simulationMode;var gravity=Physics.gravity;Physics.simulationMode=SimulationMode.Script;Physics.gravity=new Vector3(0,-22,0);Physics.SyncTransforms();
  bool landed=false;float rebound=0;
  try{for(int i=0;i<250;i++){Physics.Simulate(.01f);if(body.position.y<.68f)landed=true;if(landed)rebound=Mathf.Max(rebound,body.position.y);}if(!landed||rebound>.70f)throw new Exception("FAIL restored physics: drop must settle without elastic bounce, measured="+rebound);File.WriteAllText("Verification/Integration/physics.txt","PASS authored ball drop rebound center height="+rebound);}
  finally{Physics.simulationMode=previous;Physics.gravity=gravity;}
 }
}
