using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    public void ResumeGame()
    {
        SceneManager.UnloadSceneAsync("Pause Menu");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    public void ReturnToMainMenu()
    {
        SceneManager.UnloadSceneAsync("Pause Menu");
        
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name != "Bootstrap" && scene.name != "Pause Menu" && scene.name != "Main Menu")
            {
                SceneManager.UnloadSceneAsync(scene.name);
                break;
            }
        }

        SceneManager.LoadSceneAsync("Main Menu", LoadSceneMode.Additive);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
