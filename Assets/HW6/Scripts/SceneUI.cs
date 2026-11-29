using UnityEngine;
using UnityEngine.UI;
namespace HW6 {
// Connects the saved UI to gameplay. All UI objects already exist in SampleScene.
public class SceneUI : MonoBehaviour {
    public GameDirector director;
    public Button restartButton;
    void Awake() {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        foreach (Text label in GetComponentsInChildren<Text>(true)) label.font = font;
        restartButton.onClick.AddListener(director.RestartGame);
    }
    void OnDestroy() {
        if (restartButton) restartButton.onClick.RemoveListener(director.RestartGame);
    }
}}
