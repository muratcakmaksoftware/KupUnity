using UnityEditor.Analytics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ChapterSelect : MonoBehaviour
{
    [SerializeField] private Object sceneAsset;
    [SerializeField, HideInInspector] private string sceneName;
    public string TargetScene => sceneName;

    public Color defaultColor = Color.white;
    [SerializeField] private Color selectedColor = Color.green;

    private Button button;

    public static Transform prevSelected;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(SelectChapter);
        defaultColor = GetComponent<Image>().color;
    }

    void SelectChapter()
    {
        ChapterManager.Instance.SelectChapter(sceneName);
        GetComponent<Image>().color = selectedColor;
        
        if (prevSelected != null)
        {
            prevSelected.GetComponent<Image>().color = prevSelected.GetComponent<ChapterSelect>().defaultColor;
        }

        prevSelected = this.gameObject.transform;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (sceneAsset != null)
        {
            string path = AssetDatabase.GetAssetPath(sceneAsset);
            if (path.EndsWith(".unity"))
            {
                sceneName = System.IO.Path.GetFileNameWithoutExtension(path);
            }
            else
            {
                sceneName = null;
                sceneAsset = null;
            }
        }
        else
        {
            sceneName = null;
        }
    }
#endif
}
