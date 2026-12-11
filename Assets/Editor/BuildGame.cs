using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEditor.Build.Reporting;using System.IO;
public static class BuildGame {
 const string EntryPrefabPath="Assets/Prefabs/RushGameEntry.prefab";
 static GameObject EntryPrefab(){
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(EntryPrefabPath);
  if(prefab!=null)return prefab;
  Directory.CreateDirectory("Assets/Prefabs");
  var root=new GameObject("Pastel Rush");root.AddComponent<Pastel.RushGame>();
  prefab=PrefabUtility.SaveAsPrefabAsset(root,EntryPrefabPath);Object.DestroyImmediate(root);
  AssetDatabase.SaveAssets();return prefab;
 }
 public static void Run(){
 RollingPhysicsChecks.Run();CampaignGeometryChecks.Run();CampaignRollingChecks.Run();VisualTurnChecks.Run();
 Directory.CreateDirectory("Assets/Scenes");Directory.CreateDirectory("Builds/Windows");
 if(AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Surface.mat")==null)AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")),"Assets/Resources/Surface.mat");
 PlayerSettings.companyName = "Mohammed Ziyad";PlayerSettings.productName="Pastel Rush";PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;PlayerSettings.runInBackground=true;
 QualitySettings.SetQualityLevel(2);QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=70;
 string[] names={"MainMenu","Shop","Level1","Level2","Level3","Level4"};var scenes=new EditorBuildSettingsScene[6];var entry=EntryPrefab();
 for(int i=0;i<6;i++){EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var go=(GameObject)PrefabUtility.InstantiatePrefab(entry);go.GetComponent<Pastel.RushGame>().sceneKind=i==0?-1:i==1?-2:i-2;string path="Assets/Scenes/"+names[i]+".unity";EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),path);scenes[i]=new EditorBuildSettingsScene(path,true);}
 EditorBuildSettings.scenes=scenes;AssetDatabase.SaveAssets();var paths=System.Array.ConvertAll(scenes,s=>s.path);var report=BuildPipeline.BuildPlayer(paths,"Builds/Windows/PastelRush.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);File.WriteAllText("Verification/build-result.txt",report.summary.result+" errors="+report.summary.totalErrors);if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
