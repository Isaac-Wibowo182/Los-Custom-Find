using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton : MonoBehaviour
{
    public void BackToScanner()
    {
        SceneManager.LoadScene("Augmented Reality");
    }
}