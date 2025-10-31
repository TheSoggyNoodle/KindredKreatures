using UnityEngine;
public class GameManager : MonoBehaviour{
 public static GameManager I{get;private set;}
 [SerializeField] int kindredPoints=0;
 void Awake(){ if(I!=null && I!=this){ Destroy(gameObject); return;} I=this; DontDestroyOnLoad(gameObject); }
 public int KP=>kindredPoints;
 public void AddKP(int amount,string reason=""){
   kindredPoints=Mathf.Max(0,kindredPoints+amount);
   KPEvents.OnKPChanged?.Invoke(amount,kindredPoints);
   if(!string.IsNullOrEmpty(reason)) KPEvents.OnKindredMoment?.Invoke(reason);
 }
}