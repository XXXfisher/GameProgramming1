using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager instance { get; private set; }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        } 
    }

    public void SwitchToScene(string newScene)
    {
        SceneManager.LoadScene(newScene);
        Cursor.lockState = CursorLockMode.Locked;

    }

    void Update()
    {
        
    }
}
