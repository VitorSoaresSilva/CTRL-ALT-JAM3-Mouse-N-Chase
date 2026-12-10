using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using System.Text;

public class VerifyAndroidUxSimple {
  public static string Main() {
    var sb = new StringBuilder();
    var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Game/Settings/Input/InputAction.inputactions");
    var submit = asset.FindAction("UI/Submit");
    bool left = false;
    foreach (var b in submit.bindings) { sb.AppendLine("Submit:"+b.effectivePath); if (b.effectivePath!=null && b.effectivePath.Contains("leftArrow")) left=true; }
    sb.AppendLine("SubmitHasLeftArrow="+left);
    sb.AppendLine("Point="+ (asset.FindAction("UI/Point")!=null));
    sb.AppendLine("Click="+ (asset.FindAction("UI/Click")!=null));
    sb.AppendLine("Cancel="+ (asset.FindAction("UI/Cancel")!=null));
    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Developers/Romeu/GameplayManagerCanvas.prefab");
    sb.AppendLine("OnScreen="+prefab.GetComponentsInChildren<OnScreenButton>(true).Length);
    sb.AppendLine("Pause="+ (prefab.GetComponentInChildren<GameplayPauseController>(true)!=null));
    sb.AppendLine("Safe="+ (prefab.GetComponentInChildren<SafeAreaPadding>(true)!=null));
    return sb.ToString();
  }
}
