using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using System.IO;
public static class BuildCandyUI {
 public static void Run(){
  EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.75f,.72f,.85f);RenderSettings.fog=false;RenderSettings.skybox=null;
  var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);var mat=new Material(Resources.Load<Material>("Surface"));mat.mainTexture=Resources.Load<Texture2D>("ArtReview/PearlMarble");mat.SetFloat("_Glossiness",.75f);mat.SetFloat("_Metallic",.12f);sphere.GetComponent<Renderer>().sharedMaterial=mat;
  var light=new GameObject("Preview key").AddComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(35,-35,0);light.intensity=.8f;
  var camera=new GameObject("Preview camera").AddComponent<Camera>();camera.transform.position=new Vector3(0,0,-3);camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.clear;camera.orthographic=true;camera.orthographicSize=.56f;var rt=new RenderTexture(256,256,24,RenderTextureFormat.ARGB32);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(256,256,TextureFormat.RGBA32,false);tex.ReadPixels(new Rect(0,0,256,256),0,0);tex.Apply();File.WriteAllBytes("Assets/Resources/CandyUI/preview0.png",tex.EncodeToPNG());RenderTexture.active=previous;camera.targetTexture=null;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);
  AssetDatabase.Refresh();foreach(string path in Directory.GetFiles("Assets/Resources/CandyUI","*.png")){var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(importer){importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();}}
  BuildGame.Run();
 }
}
