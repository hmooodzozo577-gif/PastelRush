using System;using System.IO;using UnityEngine;using UnityEditor.SceneManagement;
public static class CampaignRollingChecks {
 // Driving on a flat curve must not inject vertical energy at tile seams.
 public static void Run(){
  EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var root=new GameObject("Continuous road test");var game=root.AddComponent<Pastel.RushGame>();game.enabled=false;game.sceneKind=2;
  var art=root.AddComponent<Pastel.CampaignArt>();art.Prepare(2);art.Road(game);
  var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);sphere.transform.localScale=Vector3.one*1.2f;sphere.transform.position=new Vector3(game.Center(31),.61f,31);var body=sphere.AddComponent<Rigidbody>();var motor=Pastel.RollingBallMotor.Configure(body);
  var previous=Physics.simulationMode;var gravity=Physics.gravity;Physics.simulationMode=SimulationMode.Script;Physics.gravity=new Vector3(0,-22,0);Physics.SyncTransforms();float maxHeight=0;
  try{for(int i=0;i<150&&body.position.z<39;i++){motor.Step(motor.SteerToward(new Vector3(game.Center(body.position.z+4),body.position.y,body.position.z+4)),false,12);Physics.Simulate(.02f);maxHeight=Mathf.Max(maxHeight,body.position.y);}if(body.position.z<38||maxHeight>.75f)throw new Exception("FAIL flat campaign road adds an unrequested hop: peak="+maxHeight+" position="+body.position);File.WriteAllText("Verification/Integration/rolling.txt","PASS boosted rolling over flat curved road: peak center height="+maxHeight);}
  finally{Physics.simulationMode=previous;Physics.gravity=gravity;}
 }
}
