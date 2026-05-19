using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using Unity.Properties;
using UnityEngine.InputSystem;

public class GameStart : MonoBehaviour
{
    #region References
    [SerializeField] private string gameSceneName;
    [SerializeField] private string[] playerPrefsStrings;
    [SerializeField] private UIDocument uiDoc;
    [SerializeField] private string newGameButtonName;
    [SerializeField] private string continueButtonName;
    private Button newGameButton;
    private Button continueButton;
    #endregion

    #region Escape button
    InputAction escape;
    #endregion

    private void OnDisable()
    {
        newGameButton.UnregisterCallback<ClickEvent>(OnNewGameClick);
        continueButton.UnregisterCallback<ClickEvent>(OnContinueClick);

        escape.performed -= OnEscape;
        escape.Disable();
        escape.Dispose();
    }

    private void Start()
    {
        VerifySaveData();

        #region Set up the escape button
        escape = new InputAction("Escape", type: InputActionType.Button);
        escape.AddBinding("<Keyboard>/escape");
        escape.Enable();
        escape.performed += OnEscape;
        #endregion

        newGameButton = uiDoc.rootVisualElement.Q<Button>(newGameButtonName);
        continueButton = uiDoc.rootVisualElement.Q<Button>(continueButtonName);

        newGameButton.RegisterCallback<ClickEvent>(OnNewGameClick);
        continueButton.RegisterCallback<ClickEvent>(OnContinueClick);

        if (!PlayerPrefs.HasKey("Stage"))
        {
            continueButton.SetEnabled(false);
            continueButton.style.opacity = 0.3f;
        }
    }

    private void VerifySaveData()
    {
        for (int i = 0; i < playerPrefsStrings.Length; i++)
        {
            if (!PlayerPrefs.HasKey(playerPrefsStrings[i]))
            {
                PlayerPrefs.DeleteAll();
                break;
            }
        }
    }

    private void OnNewGameClick(ClickEvent clickEvent)
    {
        SceneCommunicator.instance.isNewGame = true;
        SceneManager.LoadScene(gameSceneName);
    }

    private void OnContinueClick(ClickEvent clickEvent)
    {
        SceneCommunicator.instance.isNewGame = false;
        SceneManager.LoadScene(gameSceneName);
    }

    private void OnEscape(InputAction.CallbackContext context)
    {
        Application.Quit();
    }

}
