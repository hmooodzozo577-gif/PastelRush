using System;
using UnityEngine;

namespace Pastel {
public static class CourseLayout {
 static readonly float[] barrierLocal={24f,57f,94f};
 static readonly float[] blockerLocal={16f,64f,108f};
 static readonly float[] padLocal={35f,71f};
 static readonly float[] gapLocal={40f,76f};
 static readonly float[] malletLocal={30f,88f};
 static readonly float[] gateLocal={50f,120f};

 public static float SectionLength(int stage){return 100+stage*16;}
 public static float Length(int stage){return 2*SectionLength(stage);}

 static float[] BothSections(int stage,float[] positions){
  var result=new float[positions.Length*2];float section=SectionLength(stage);
  for(int i=0;i<positions.Length;i++){result[i]=positions[i];result[i+positions.Length]=positions[i]+section;}
  return result;
 }
 public static float[] Barriers(int stage){return stage>=1?BothSections(stage,barrierLocal):Array.Empty<float>();}
 public static float[] Blockers(int stage){return stage>=1?BothSections(stage,blockerLocal):Array.Empty<float>();}
 public static float[] SpeedPads(int stage){return stage>=2?BothSections(stage,padLocal):Array.Empty<float>();}
 public static float[] GapStarts(int stage){return stage>=2?BothSections(stage,gapLocal):Array.Empty<float>();}
 public static float[] Mallets(int stage){return stage==3?BothSections(stage,malletLocal):Array.Empty<float>();}
 public static float[] Gates(int stage){return stage==3?BothSections(stage,gateLocal):Array.Empty<float>();}

 public static bool Gap(int stage,float z){
  if(stage<2)return false;
  float local=Mathf.Repeat(z,SectionLength(stage));
  return (local>=40&&local<44)||(local>=76&&local<80);
 }
 public static bool BoostZone(int stage,float z){
  if(stage<2)return false;
  float local=Mathf.Repeat(z,SectionLength(stage));
  return (local>33&&local<37)||(local>69&&local<73);
 }
}
}
