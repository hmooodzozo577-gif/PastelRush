using System;
using System.IO;
using System.Reflection;
using UnityEngine;

// Steering contract: left/right turn the ball's heading, the heading persists after the key is released
// (the ball keeps travelling the new way), and the visible surface faces the heading. Physics body is not yawed.
public static class VisualTurnChecks {
 public static void Run(){
  var player=GameObject.CreatePrimitive(PrimitiveType.Sphere);
  var body=player.AddComponent<Rigidbody>();
  var motor=Pastel.RollingBallMotor.Configure(body);
  var surface=new GameObject("Test ball surface").transform;
  surface.SetParent(player.transform,false);
  motor.visual=surface;
  var apply=typeof(Pastel.RollingBallMotor).GetMethod("ApplyVisualTurn",BindingFlags.Instance|BindingFlags.NonPublic);
  if(apply==null)throw new Exception("FAIL visual heading does not turn with steering");
  try{
   Drive(motor,apply,new Vector2(0,1),20);
   float cruise=Flat(body);
   if(Mathf.Abs(cruise-7)>.01f)throw new Exception("FAIL straight cruise speed, measured="+cruise);
   Drive(motor,apply,new Vector2(1,1),1);
   float first=motor.Heading;
   if(first<=0||first>=10)throw new Exception("FAIL right turn must begin smoothly, measured="+first);
   // Speed must not drop while turning.
   float slowest=cruise;
   for(int i=0;i<60;i++){Drive(motor,apply,new Vector2(i<20?1:i<40?-1:1,1),1);slowest=Mathf.Min(slowest,Flat(body));}
   if(slowest<cruise-.01f)throw new Exception("FAIL ball slows down while turning, cruise="+cruise+" slowest="+slowest);
   motor.ResetHeading();
   Drive(motor,apply,new Vector2(1,1),20);
   float right=motor.Heading;
   if(right<20)throw new Exception("FAIL right turn heading, measured="+right);

   // Release the turn key: heading and travel direction must stay turned (no snap back).
   Drive(motor,apply,new Vector2(0,1),40);
   float held=motor.Heading;
   if(held<right-6)throw new Exception("FAIL heading must persist after releasing turn, before="+right+" after="+held);
   Vector3 v=body.linearVelocity;float travel=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
   if(Mathf.Abs(Mathf.DeltaAngle(travel,held))>4)throw new Exception("FAIL ball must keep moving along the new heading, travel="+travel+" heading="+held);
   if(Mathf.Abs(Mathf.DeltaAngle(Yaw(surface),held))>4)throw new Exception("FAIL visible ball must face the heading, yaw="+Yaw(surface)+" heading="+held);

   Drive(motor,apply,new Vector2(-1,1),40);
   float left=motor.Heading;
   if(left>-20)throw new Exception("FAIL left turn heading, measured="+left);
   if(Mathf.Abs(left)>Pastel.RollingBallMotor.MaxHeading+.01f)throw new Exception("FAIL heading clamp, measured="+left);
   if(body.rotation!=Quaternion.identity)throw new Exception("FAIL visual turn must not rotate the physics body");
   Directory.CreateDirectory("Verification/Integration");
   File.WriteAllText("Verification/Integration/visual-turn.txt",
    "PASS steering: speed kept in turns cruise="+cruise+" slowest="+slowest+"; right="+right+" held after release="+held+" travel="+travel+" left="+left+"; surface faces heading; physics body not yawed");
  } finally {UnityEngine.Object.DestroyImmediate(player);}
 }
 static void Drive(Pastel.RollingBallMotor motor,MethodInfo apply,Vector2 input,int steps){
  for(int i=0;i<steps;i++){motor.Step(input,false);apply.Invoke(motor,new object[]{Time.fixedDeltaTime});}
 }
 static float Flat(Rigidbody body){var v=body.linearVelocity;v.y=0;return v.magnitude;}
 static float Yaw(Transform surface){return Mathf.DeltaAngle(0,surface.eulerAngles.y);}
}
