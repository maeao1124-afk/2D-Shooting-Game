using UnityEngine;
using UnityEngine.InputSystem;

public class StartManager : MonoBehaviour
{
    public void _GameStart(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
    }
}
