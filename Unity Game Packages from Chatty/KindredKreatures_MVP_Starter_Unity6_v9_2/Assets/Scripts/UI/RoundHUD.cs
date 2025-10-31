using UnityEngine; using TMPro;
public class RoundHUD:MonoBehaviour{
 public TextMeshProUGUI label;
 public void Set(string text){ if(label) label.text = text; }
}