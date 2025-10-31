using UnityEngine; using UnityEngine.UI;
public class KindredMeterUI:MonoBehaviour{
 [SerializeField] public Image fill; [SerializeField] int meterCycle=50;
 void OnEnable(){ KPEvents.OnKPChanged+=H; } void OnDisable(){ KPEvents.OnKPChanged-=H; }
 void H(int d,int total){ if(!fill||meterCycle<=0) return; fill.fillAmount=(total%meterCycle)/(float)meterCycle; }
}