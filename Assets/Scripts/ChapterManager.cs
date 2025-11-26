using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;

public class ChapterManager : MonoBehaviour
{
    public static ChapterManager Instance;

    [Header("UI Elements")]
    public Button playButton;
    public Button quitButton;

    private string selectedScene;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        playButton.onClick.AddListener(OnPlayClicked);
        quitButton.onClick.AddListener(QuitGame);
        playButton.interactable = false; // tekrar kontrol amaçlý!

    }

    private void OnPlayClicked()
    {
        if (!string.IsNullOrEmpty(selectedScene))
        {
            SceneManager.LoadSceneAsync(selectedScene, LoadSceneMode.Additive);
            SceneManager.UnloadSceneAsync("Main Menu");
        }
        else
            Debug.LogError("Bölüm seçilmedi!");
    }

    public void SelectChapter (string sceneName)
    {
        selectedScene = sceneName;
        playButton.interactable = true;

        Debug.Log($"Seçilen bölüm: {selectedScene}");
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
