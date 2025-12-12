using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerment : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void RetryButton()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void PlayButton()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void MenuButton()
    {
        SceneManager.LoadScene("Menu");
    }
}
