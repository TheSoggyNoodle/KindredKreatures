using UnityEngine; using System.IO;
[System.Serializable] public class SaveData{ public int kp; public int cosmeticIndex; }
public static class SaveSystem{
 static string PathFile=>Application.persistentDataPath+"/kk_save.json";
 public static void SaveKP(int kp,int cos){ var d=new SaveData{kp=kp, cosmeticIndex=cos}; File.WriteAllText(PathFile, JsonUtility.ToJson(d)); }
 public static SaveData Load(){ if(!File.Exists(PathFile)) return new SaveData{kp=0, cosmeticIndex=0}; var json=File.ReadAllText(PathFile); return JsonUtility.FromJson<SaveData>(json); }
}