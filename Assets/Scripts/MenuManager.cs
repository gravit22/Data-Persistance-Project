using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public TextMeshProUGUI bestPlayerText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Score.Instance.Load();
        UpdateBestPlayerText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateBestPlayerText()
    {
        if (Score.Instance.bestPlayerScore > 0)
        {
            bestPlayerText.gameObject.SetActive(true);
        }
        
        bestPlayerText.text = $"Best Player : {Score.Instance.bestPlayerName} : {Score.Instance.bestPlayerScore}";
    }

    public void OnInputTextChanged(string text)
    {
        Score.Instance.currentPlayerName = text;
    }

    public void OnStartClicked()
    {
        SceneManager.LoadScene(1);
    }

    public void OnQuitClicked()
    {
        #if UNITY_EDITOR 
            EditorApplication.ExitPlaymode();
        #else
            Application.Quit();
        #endif
    }
}
