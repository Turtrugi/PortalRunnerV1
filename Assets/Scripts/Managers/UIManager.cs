using System.Collections;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    #region Fields
    [SerializeField] private float minStatBarWidth; //These two should be hardcoded according to the UI
    [SerializeField] private float maxStatBarWidth;
    [SerializeField] private float fadeDuration;
    [SerializeField] private float fadeReverseWaitTime;
    #endregion

    //Fill the displayed references in inspector
    #region References
    [SerializeField] private AudioClip portalEnterClip;
    [SerializeField] private UIDocument uiDoc;
    private VisualElement healthBarMask;
    private VisualElement staminaBarMask;
    private Label stageText;
    private Label distanceText;
    private VisualElement blackBackground;
    private VisualElement bonusStatsElement;
    private Label[] bonusStatsText = new Label[4];
    private VisualElement playerStats;
    private Label[] playerStatsText = new Label[4];
    #endregion

    private void Awake()
    {
        #region Get References
        instance = this;
        healthBarMask = uiDoc.rootVisualElement.Q<VisualElement>("HealthBarMask");
        staminaBarMask = uiDoc.rootVisualElement.Q<VisualElement>("StaminaBarMask");
        stageText = uiDoc.rootVisualElement.Q<Label>("StageText");
        distanceText = uiDoc.rootVisualElement.Q<Label>("DistanceText");
        blackBackground = uiDoc.rootVisualElement.Q<VisualElement>("FadeEffect");
        bonusStatsElement = uiDoc.rootVisualElement.Q<VisualElement>("BonusStatText");
        bonusStatsText[0] = bonusStatsElement.Q<Label>("BonusAttack");
        bonusStatsText[1] = bonusStatsElement.Q<Label>("BonusHealth");
        bonusStatsText[2] = bonusStatsElement.Q<Label>("BonusMovespeed");
        bonusStatsText[3] = bonusStatsElement.Q<Label>("BonusStamina");
        playerStats = uiDoc.rootVisualElement.Q<VisualElement>("PlayerStats");
        playerStatsText[0] = playerStats.Q<Label>("AttackText");
        playerStatsText[1] = playerStats.Q<Label>("HealthText");
        playerStatsText[2] = playerStats.Q<Label>("MovespeedText");
        playerStatsText[3] = playerStats.Q<Label>("StaminaText");
        #endregion

        #region Initialize UI
        for (int i = 0; i < bonusStatsText.Length; i++)
        {
            bonusStatsText[i].style.opacity = 0;
        }
        #endregion

    }

    private void Update()
    {
        distanceText.text = ((int)Player.instance.transform.position.x).ToString() + " pixels";
    }

    #region Fade Effects
    private static IEnumerator Fade(VisualElement visualElement, float startOpacity, float endOpacity, float fadeDuration, bool reverse, float reverseWaitTime = 2f)
    {
        float elaspedTime = 0f;

        while (elaspedTime < fadeDuration)
        {
            visualElement.style.opacity = Mathf.Lerp(startOpacity, endOpacity, elaspedTime / fadeDuration);
            elaspedTime += Time.deltaTime;
            yield return null;
        }

        visualElement.style.opacity = endOpacity;

        if (reverse)
        {
            yield return new WaitForSeconds(reverseWaitTime);

            elaspedTime = 0f;

            while (elaspedTime < fadeDuration)
            {
                visualElement.style.opacity = Mathf.Lerp(endOpacity, startOpacity, elaspedTime / fadeDuration);
                elaspedTime += Time.deltaTime;
                yield return null;
            }
        }
    }

    private void FadeOut(VisualElement visualElement, float fadeDuration) => StartCoroutine(Fade(visualElement, 1, 0, fadeDuration, false));
    private void FadeIn(VisualElement visualElement, float fadeDuration) => StartCoroutine(Fade(visualElement, 0, 1, fadeDuration, false));

    private void FadeInThenOut(VisualElement visualElement, float fadeDuration, float reverseWaitTime)
    {
        StartCoroutine(Fade(visualElement, 0, 1, fadeDuration, true, reverseWaitTime));
    }

    private void FadeOutThenIn(VisualElement visualElement, float fadeDuration, float reverseWaitTime)
    {
        StartCoroutine(Fade(visualElement, 1, 0, fadeDuration, true, reverseWaitTime));
    }

    private void FadeCustom(VisualElement visualElement, float startOpacity, float endOpacity, float fadeDuration, bool reverse)
    {
        StartCoroutine(Fade(visualElement, startOpacity, endOpacity, fadeDuration, reverse));
    }

    #endregion

    //Update Health Bar
    public void PlayerHealthChanged(int health, int maxHealth)
    {
        float healthRatio = (float)health / maxHealth;
        float healthBarPercent = Mathf.Lerp(minStatBarWidth, maxStatBarWidth, healthRatio);
        healthBarMask.style.width = Length.Percent(healthBarPercent);
    }

    //Update Stamina Bar
    public void PlayerStaminaChanged(float stamina, float maxStamina)
    {
        float staminaRatio = stamina / maxStamina;
        float staminaBarPercent = Mathf.Lerp(minStatBarWidth, maxStatBarWidth, staminaRatio);
        staminaBarMask.style.width = Length.Percent(staminaBarPercent);
    }

    public void UpdateStageText(int stageNum)
    {
        stageText.text = "Stage " + stageNum;
    }

    //Called when the game starts
    public void StartGame()
    {
        FadeOut(blackBackground, fadeDuration);
        UpdatePlayerCurrentStats();
        AudioManager.instance.PlayOneShotGlobal(portalEnterClip, 1);
    }

    public void UpdatePlayerCurrentStats()
    {
        float[] playerStats = Player.instance.GetPlayerCurrentStats();
        playerStatsText[0].text = ((int)playerStats[0]).ToString();
        playerStatsText[1].text = ((int)playerStats[1]).ToString();
        playerStatsText[2].text = (playerStats[2]).ToString();
        playerStatsText[3].text = (playerStats[3]).ToString();
    }

    //Do the UI effect when a portal is entered
    public void PortalEffect(float[] bonusStats, bool playSound)
    {
        if (playSound) AudioManager.instance.PlayOneShotGlobal(portalEnterClip, 1);

        #region Black background fade and bonus stats
        FadeOut(blackBackground, fadeDuration);

        bonusStatsText[0].text = "Attack + " + (int)bonusStats[0];
        bonusStatsText[1].text = "Max Health + " + (int)bonusStats[1];
        bonusStatsText[2].text = "Move Speed + " + bonusStats[2].ToString("F2");
        bonusStatsText[3].text = "Stamina + " + bonusStats[3].ToString("F2");

        for (int i = 0; i < bonusStats.Length; i++)
        {
            if (bonusStats[i] > 0) FadeInThenOut(bonusStatsText[i], fadeDuration, fadeReverseWaitTime);
        }
        #endregion

        UpdatePlayerCurrentStats();
    }

    public void EndGame()
    {
        FadeIn(blackBackground, 0.5f);
    }
}
