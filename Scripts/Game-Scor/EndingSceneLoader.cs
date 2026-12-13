using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingSceneLoader : MonoBehaviour
{
    public void LoadMap(SceneData sceneData)
    {
        GameSceneManager.Instance.SaveSceneInformations(sceneData);
        SceneManager.LoadScene(sceneData.SceneName);
    }

    public void RestartMap()
    {
        SceneManager.LoadScene(GameSceneManager.Instance.LastSceneData.SceneName);
        InputManager.Instance.SwitchToPlayerMap();
    }
}
