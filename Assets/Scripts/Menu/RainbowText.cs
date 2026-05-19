using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RainbowText : MonoBehaviour
{
    #region references
    [SerializeField] private UIDocument uiDoc;
    [SerializeField] private string labelName;
    private Label label;
    #endregion

    #region Settings
    public float colorSpeed;
    #endregion

    private float hue;

    private void Start()
    {
        label = uiDoc.rootVisualElement.Q<Label>(labelName);
    }

    private void Update()
    {
        hue = (hue + colorSpeed * Time.deltaTime) % 1f;

        Color newColor = Color.HSVToRGB(hue, 1f, 1f);

        label.style.color = new Color(newColor.r, newColor.g, newColor.b, 1);
    }

}
