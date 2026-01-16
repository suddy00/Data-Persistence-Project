using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIStartScreen : MonoBehaviour
{
    public TMP_InputField inputTextField;
    private string inputName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        
    }


    public void SaveName()
    {
        inputName = inputTextField.text;
        GameState.Instance.SaveName(inputName);

        SceneManager.LoadScene(1);
    }
}
