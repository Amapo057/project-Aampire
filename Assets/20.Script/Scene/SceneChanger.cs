using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void ToMianScene()
    {
        SceneManager.LoadScene("20.MainScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
