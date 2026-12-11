using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEditor.Build.Reporting;using System.IO;using System.Collections.Generic;
public static class BuildArtReview {
 public static void Run(){ArtReviewChecks.Run();Directory.CreateDirectory("Builds/ArtReview");var paths=new string[2];for(int stage=0;stage<2;stage++){
 string folder="Assets/_ArtReview/Stage"+stage;Directory.CreateDirectory(folder+"/Models");Directory.CreateDirectory(folder+"/Materials");EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var g=new GameObject("Art direction review").AddComponent<Pastel.ArtReview>();g.stage=stage;g.Author();
 AssetDatabase.StartAssetEditing();try{var seen=new HashSet<Object>();int mi=0,ma=0;foreach(var f in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){var mesh=f.sharedMesh;if(mesh&&!AssetDatabase.Contains(mesh)&&seen.Add(mesh))AssetDatabase.CreateAsset(mesh,folder+"/Models/Mesh"+(mi++)+".asset");}
 foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)){var m=r.sharedMaterial;if(m&&!AssetDatabase.Contains(m)&&seen.Add(m))AssetDatabase.CreateAsset(m,folder+"/Materials/Material"+(ma++)+".mat");}
 var rubber=g.player.GetComponent<Collider>().sharedMaterial;if(rubber&&!AssetDatabase.Contains(rubber))AssetDatabase.CreateAsset(rubber,folder+"/Materials/BallPhysics.asset");
 if(g.sparkMaterial&&!AssetDatabase.Contains(g.sparkMaterial))AssetDatabase.CreateAsset(g.sparkMaterial,folder+"/Materials/Spark.mat");
 if(RenderSettings.skybox&&!AssetDatabase.Contains(RenderSettings.skybox))AssetDatabase.CreateAsset(RenderSettings.skybox,folder+"/Materials/Sky.mat");
 }finally{AssetDatabase.StopAssetEditing();}AssetDatabase.SaveAssets();paths[stage]="Assets/_ArtReview/"+(stage==0?"ArtReview":"ArtReviewNext")+".unity";EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),paths[stage]);}
 var result=BuildPipeline.BuildPlayer(paths,"Builds/ArtReview/PastelRushArtReview.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);File.WriteAllText("Verification/ArtReview/build-result.txt",result.summary.result.ToString());if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Art review build failed");}
}
