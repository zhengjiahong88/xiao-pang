using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShootingGap : MonoBehaviour
{
    private TMP_InputField _inputField;
    
    private void Start() => _inputField = GetComponent<TMP_InputField>();
    
    public void Back()
    {
        if (float.TryParse(_inputField.text, out var value))
        {
            PlayerPrefs.SetFloat("Shooting Gap", value);
            Application.targetFrameRate = 60;
            SceneManager.LoadScene(0);
        }
    }
}
