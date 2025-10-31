using UnityEngine;
public class BridgePlank:MonoBehaviour{
 public bool placed{get;private set;}
 public void Place(){ if(placed) return; placed=true; }
}