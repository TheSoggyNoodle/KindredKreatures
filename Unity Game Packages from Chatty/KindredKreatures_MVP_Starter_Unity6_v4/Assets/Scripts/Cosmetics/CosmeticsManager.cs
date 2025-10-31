using UnityEngine;
public class CosmeticsManager:MonoBehaviour{
 public Renderer playerRenderer;
 public Material[] palette; // assign generated materials
 public int[] unlockAtKP = new int[]{0,10,20,30}; // thresholds for indices 0..3
 int currentIndex=0;
 void Start(){
   var data = SaveSystem.Load();
   currentIndex = Mathf.Clamp(data.cosmeticIndex, 0, palette!=null?palette.Length-1:0);
   Apply();
   KPEvents.OnKPChanged += OnKPChanged;
 }
 void OnDestroy(){ KPEvents.OnKPChanged -= OnKPChanged; }
 void Update(){
   if(Input.GetKeyDown(KeyCode.C)){ CycleNext(); }
 }
 void OnKPChanged(int delta,int total){
   // auto-unlock highest available
   int best = currentIndex;
   for(int i=0;i<unlockAtKP.Length && i<(palette!=null?palette.Length:0);i++){
     if(total>=unlockAtKP[i]) best = i;
   }
   if(best!=currentIndex){ currentIndex=best; Apply(); }
   SaveSystem.SaveKP(total, currentIndex);
 }
 void CycleNext(){
   if(palette==null||palette.Length==0) return;
   currentIndex = (currentIndex+1)%palette.Length;
   Apply();
   SaveSystem.SaveKP(GameManager.I!=null?GameManager.I.KP:0, currentIndex);
 }
 void Apply(){
   if(playerRenderer!=null && palette!=null && currentIndex<palette.Length){
     playerRenderer.sharedMaterial = palette[currentIndex];
   }
 }
}