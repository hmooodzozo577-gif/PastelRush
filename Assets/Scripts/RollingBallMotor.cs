using System;using UnityEngine;
namespace Pastel {
// Shared physical controller for the campaign and art review. The collider never squashes.
public class RollingBallMotor:MonoBehaviour {
 public Rigidbody Body {get;private set;} public bool Grounded {get;private set;}
 public Action<float> Landed;public Action Jumped; public Transform visual;
 float bufferedUntil=-10,groundedAt=-10,lastLanding=-10;
 // Steering: left/right turn the heading (degrees, 0 = straight down the course); up/down move along it.
 // The heading persists after the key is released, so the ball keeps travelling in the new direction.
 public const float TurnRate=110f,MaxHeading=75f;
 public float Heading {get;private set;}
 float turnSpeed,visualYaw,visualYawSpeed,rollAngle;Vector3 lastVisualPos;bool visualReady;
 public Vector3 Forward=>new Vector3(Mathf.Sin(Heading*Mathf.Deg2Rad),0,Mathf.Cos(Heading*Mathf.Deg2Rad));
 public static RollingBallMotor Configure(Rigidbody body){
  var motor=body.GetComponent<RollingBallMotor>()??body.gameObject.AddComponent<RollingBallMotor>();motor.Body=body;
  body.mass=1;body.linearDamping=.2f;body.angularDamping=.4f;body.maxAngularVelocity=7;body.solverIterations=Physics.defaultSolverIterations;body.solverVelocityIterations=Physics.defaultSolverVelocityIterations;
  body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=body.isKinematic?CollisionDetectionMode.ContinuousSpeculative:CollisionDetectionMode.ContinuousDynamic;
  var rubber=new PhysicsMaterial("Responsive ball"){bounciness=0,dynamicFriction=.15f,staticFriction=.15f,bounceCombine=PhysicsMaterialCombine.Average,frictionCombine=PhysicsMaterialCombine.Average};body.GetComponent<Collider>().sharedMaterial=rubber;
  return motor;
 }
 void Awake(){Body=GetComponent<Rigidbody>();}
 void Start(){if(!visual){var source=GetComponent<MeshRenderer>();var mesh=GetComponent<MeshFilter>();if(source&&mesh){var go=new GameObject("Ball surface");go.transform.SetParent(transform,false);go.AddComponent<MeshFilter>().sharedMesh=mesh.sharedMesh;go.AddComponent<MeshRenderer>().sharedMaterial=source.sharedMaterial;source.enabled=false;visual=go.transform;}}}
 void LateUpdate(){ApplyVisualTurn(Time.deltaTime);}
 // Visual only: the surface faces the heading and rolls forward along it, using the interpolated
 // transform so it renders smoothly between 50 Hz physics steps. The physics body is never yawed.
 void ApplyVisualTurn(float deltaTime){
  if(!Body||!visual||Body.isKinematic||deltaTime<=0)return;
  visualYaw=Mathf.SmoothDampAngle(visualYaw,Heading,ref visualYawSpeed,.06f,720f,deltaTime);
  Vector3 pos=transform.position;if(!visualReady){lastVisualPos=pos;visualReady=true;}
  Vector3 moved=pos-lastVisualPos;moved.y=0;lastVisualPos=pos;
  float radius=Mathf.Max(.05f,.5f*transform.lossyScale.x);
  Vector3 facing=Quaternion.AngleAxis(visualYaw,Vector3.up)*Vector3.forward;
  rollAngle=Mathf.Repeat(rollAngle+Vector3.Dot(moved,facing)/radius*Mathf.Rad2Deg,360f);
  visual.rotation=Quaternion.AngleAxis(visualYaw,Vector3.up)*Quaternion.AngleAxis(rollAngle,Vector3.right);
 }
 // Input that steers the heading toward a world point (used by the automated route and editor checks).
 public Vector2 SteerToward(Vector3 point,float forward=1){
  Vector3 to=point-Body.position;float desired=Mathf.Atan2(to.x,Mathf.Max(.01f,to.z))*Mathf.Rad2Deg;
  return new Vector2(Mathf.Clamp(Mathf.DeltaAngle(Heading,desired)/25f,-1,1),forward);
 }
 public void ResetHeading(){Heading=0;turnSpeed=0;}
 public void RequestJump(){bufferedUntil=Time.time+.13f;}
 public void Step(Vector2 input,bool jump,float speed=7){
  if(!Body||Body.isKinematic)return;if(jump)RequestJump();
  Grounded=Physics.SphereCast(Body.position,.48f,Vector3.down,out RaycastHit hit,.19f,~0,QueryTriggerInteraction.Ignore);
  if(Grounded)groundedAt=Time.time;
  // Turn and throttle are independent axes: holding forward+right must not cut forward speed to 71%
  // (ClampMagnitude did that, which made the ball slow down whenever it turned).
  input=new Vector2(Mathf.Clamp(input.x,-1,1),Mathf.Clamp(input.y,-1,1));float dt=Time.fixedDeltaTime;
  // Turn rate eases in/out so steering feels smooth rather than snapping.
  turnSpeed=Mathf.MoveTowards(turnSpeed,input.x*TurnRate,TurnRate*8*dt);
  Heading=Mathf.Clamp(Heading+turnSpeed*dt,-MaxHeading,MaxHeading);
  // Turning only rotates the velocity onto the new heading; the speed itself is kept, so the ball
  // does not slow down in a turn. Speed changes only from forward/back input (same 32 m/s² as before).
  var v=Body.linearVelocity;Vector3 forward=Forward;
  float s=Mathf.MoveTowards(Vector3.Dot(new Vector3(v.x,0,v.z),forward),input.y*speed,32*dt);
  v.x=forward.x*s;v.z=forward.z*s;
  if(bufferedUntil>=Time.time&&Time.time-groundedAt<.11f){v.y=9;bufferedUntil=-10;groundedAt=-10;Jumped?.Invoke();}
  Body.linearVelocity=v;Body.angularVelocity=new Vector3(v.z,0,-v.x)/.6f;
 }
 void OnCollisionEnter(Collision collision){
  float impact=collision.relativeVelocity.magnitude;
  for(int i=0;i<collision.contactCount;i++)if(collision.GetContact(i).normal.y>.55f&&impact>2&&Time.time-lastLanding>.12f){lastLanding=Time.time;Landed?.Invoke(impact);break;}
 }

 public void SetSkin(Texture texture){var r=visual?visual.GetComponent<Renderer>():GetComponent<Renderer>();r.material.mainTexture=texture;}
}
}
