using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadMainScene()
    {
        SceneManager.LoadScene("Scene2-Jeu");
    }
}
