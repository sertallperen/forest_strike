using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public Text missionText;
    public Text healthText;
    public Text soldierHealthText;
    public Text ammoText;
    public Text crosshairText;
    public Text hitMarkerText;
    public Text combatText;
    public Text controlsText;
    public Text resultText;
    public Text missionPopupText;
    public Image[] screenEffectImages;
    public Image healthFillImage;
    public Image soldierHealthFillImage;

    private static GameHUD instance;
    private Coroutine hitMarkerRoutine;
    private Coroutine combatTextRoutine;
    private Coroutine missionPopupRoutine;
    private Coroutine screenEffectRoutine;
    private int lastHealth = 100;
    private int lastMaxHealth = 100;
    private int lastSoldierHealth = 0;
    private int lastSoldierMaxHealth = 0;

    public static GameHUD Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameHUD>();
            }

            if (instance == null)
            {
                GameObject hudObject = new GameObject("GameHUDCanvas");
                instance = hudObject.AddComponent<GameHUD>();
                instance.CreateDefaultUI();
            }

            return instance;
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void SetMissionText(string message)
    {
        if (missionText != null)
        {
            missionText.text = message;
        }

        ShowMissionPopup(message);
    }

    public void SetHealthText(int currentHealth, int maxHealth)
    {
        if (healthText != null)
        {
            healthText.text = currentHealth.ToString();
        }

        lastHealth = currentHealth;
        lastMaxHealth = maxHealth;

        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        }
    }

    public void SetSoldierHealthText(int currentHealth, int maxHealth)
    {
        if (soldierHealthText != null)
        {
            soldierHealthText.text = maxHealth > 0 ? "ALLY " + currentHealth + "/" + maxHealth : "ALLY --";
        }

        lastSoldierHealth = currentHealth;
        lastSoldierMaxHealth = maxHealth;

        if (soldierHealthFillImage != null)
        {
            soldierHealthFillImage.fillAmount = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        }
    }

    public void SetAmmoText(int currentAmmo, int reserveAmmo, bool isReloading)
    {
        if (ammoText != null)
        {
            string reloadText = isReloading ? "  RELOADING" : "";
            ammoText.text = currentAmmo + " | " + reserveAmmo + reloadText;
        }
    }

    public void ShowMissionComplete()
    {
        SetMissionText("MISSION COMPLETE\nThe soldier is safe. Reach secured.");
        ShowResult("MISSION COMPLETE");
        GameMenu.Instance.ShowMissionComplete();
    }

    public void ShowMissionFailed()
    {
        SetMissionText("MISSION FAILED\nThe player died.");
        ShowResult("MISSION FAILED");
        GameMenu.Instance.ShowMissionFailed();
    }

    public void ShowHitMarker()
    {
        if (hitMarkerRoutine != null)
        {
            StopCoroutine(hitMarkerRoutine);
        }

        hitMarkerRoutine = StartCoroutine(ShowHitMarkerRoutine());
    }

    public void ShowCombatMessage(string message)
    {
        if (combatText == null)
        {
            return;
        }

        if (combatTextRoutine != null)
        {
            StopCoroutine(combatTextRoutine);
        }

        combatTextRoutine = StartCoroutine(ShowCombatMessageRoutine(message));
    }

    public void ShowDamageEffect()
    {
        ShowScreenEffect(new Color(1f, 0f, 0f, 0.16f), 0.45f);
    }

    public void ShowHealEffect()
    {
        ShowScreenEffect(new Color(0f, 1f, 0.2f, 0.10f), 0.5f);
    }

    private void CreateDefaultUI()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920f, 1080f);

        gameObject.AddComponent<GraphicRaycaster>();

        GameObject missionPanel = CreateHudPanel("MissionPanel", new Vector2(26f, -24f), new Vector2(760f, 126f), TextAnchor.UpperLeft);
        missionText = CreateText(missionPanel, "MissionText", Vector2.zero, new Vector2(710f, 96f), TextAnchor.UpperLeft, 24);
        missionText.color = new Color(0.88f, 0.95f, 0.88f);

        GameObject healthPanel = CreateHudPanel("HealthPanel", new Vector2(30f, 36f), new Vector2(330f, 104f), TextAnchor.LowerLeft);
        CreateText(healthPanel, "HealthLabel", new Vector2(22f, -18f), new Vector2(140f, 28f), TextAnchor.UpperLeft, 18).text = "HEALTH";
        healthFillImage = CreateFillBar(healthPanel, "HealthFill", new Vector2(22f, -66f), new Vector2(190f, 16f), new Color(0.2f, 0.9f, 0.35f, 0.92f));
        healthText = CreateText(healthPanel, "HealthText", new Vector2(235f, -34f), new Vector2(78f, 54f), TextAnchor.MiddleCenter, 42);

        GameObject soldierPanel = CreateHudPanel("SoldierPanel", new Vector2(30f, 150f), new Vector2(330f, 70f), TextAnchor.LowerLeft);
        soldierHealthFillImage = CreateFillBar(soldierPanel, "SoldierFill", new Vector2(22f, -48f), new Vector2(190f, 12f), new Color(0.25f, 0.65f, 1f, 0.9f));
        soldierHealthText = CreateText(soldierPanel, "SoldierHealthText", new Vector2(22f, -16f), new Vector2(285f, 30f), TextAnchor.UpperLeft, 20);

        GameObject ammoPanel = CreateHudPanel("AmmoPanel", new Vector2(-30f, 36f), new Vector2(330f, 104f), TextAnchor.LowerRight);
        CreateText(ammoPanel, "AmmoLabel", new Vector2(-22f, -18f), new Vector2(140f, 28f), TextAnchor.UpperRight, 18).text = "AKM";
        ammoText = CreateText(ammoPanel, "AmmoText", new Vector2(-22f, -50f), new Vector2(285f, 54f), TextAnchor.MiddleRight, 42);

        crosshairText = CreateText("CrosshairText", Vector2.zero, new Vector2(80f, 80f), TextAnchor.MiddleCenter, 42);
        crosshairText.text = "·";
        hitMarkerText = CreateText("HitMarkerText", Vector2.zero, new Vector2(80f, 80f), TextAnchor.MiddleCenter, 30);
        hitMarkerText.text = "•";
        hitMarkerText.enabled = false;
        combatText = CreateText("CombatText", new Vector2(0f, -110f), new Vector2(500f, 60f), TextAnchor.MiddleCenter, 28);
        combatText.text = "";
        controlsText = CreateText("ControlsText", new Vector2(390f, 32f), new Vector2(760f, 58f), TextAnchor.LowerLeft, 18);
        controlsText.color = new Color(0.82f, 0.88f, 0.82f, 0.72f);
        controlsText.text = "WASD Move | Shift Sprint | Space Jump | Mouse Aim | Hold Left Click Shoot | Right Click Zoom | R Reload | E Follow/Wait | F Soldier Ammo | V Camera | I Inventory";
        resultText = CreateText("ResultText", Vector2.zero, new Vector2(900f, 220f), TextAnchor.MiddleCenter, 54);
        resultText.text = "";
        resultText.enabled = false;
        missionPopupText = CreateText("MissionPopupText", Vector2.zero, new Vector2(1250f, 240f), TextAnchor.MiddleCenter, 46);
        missionPopupText.text = "";
        missionPopupText.enabled = false;
        screenEffectImages = CreateScreenEffectImages();

        SetMissionText("Mission: Waiting for objective...");
        SetHealthText(lastHealth, lastMaxHealth);
        SetSoldierHealthText(lastSoldierHealth, lastSoldierMaxHealth);
        ammoText.text = "30 | 270";
    }

    private GameObject CreateHudPanel(string objectName, Vector2 anchoredPosition, Vector2 size, TextAnchor anchor)
    {
        GameObject panel = new GameObject(objectName);
        panel.transform.SetParent(transform, false);

        Image image = panel.AddComponent<Image>();
        image.color = new Color(0.02f, 0.04f, 0.035f, 0.68f);

        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(0.35f, 0.7f, 0.45f, 0.35f);
        outline.effectDistance = new Vector2(1f, -1f);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.sizeDelta = size;

        if (anchor == TextAnchor.LowerRight)
        {
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
        }
        else if (anchor == TextAnchor.LowerLeft)
        {
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0f, 0f);
        }
        else
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
        }

        rect.anchoredPosition = anchoredPosition;
        return panel;
    }

    private Image CreateFillBar(GameObject parent, string objectName, Vector2 anchoredPosition, Vector2 size, Color color)
    {
        GameObject backgroundObject = new GameObject(objectName + "Background");
        backgroundObject.transform.SetParent(parent.transform, false);

        Image background = backgroundObject.AddComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.55f);

        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0f, 1f);
        backgroundRect.anchorMax = new Vector2(0f, 1f);
        backgroundRect.pivot = new Vector2(0f, 1f);
        backgroundRect.anchoredPosition = anchoredPosition;
        backgroundRect.sizeDelta = size;

        GameObject fillObject = new GameObject(objectName);
        fillObject.transform.SetParent(backgroundObject.transform, false);

        Image fill = fillObject.AddComponent<Image>();
        fill.color = color;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        fill.fillAmount = 1f;

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        return fill;
    }

    private Text CreateText(string objectName, Vector2 anchoredPosition, Vector2 size, TextAnchor alignment, int fontSize)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(transform, false);

        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = Color.black;
        shadow.effectDistance = new Vector2(2f, -2f);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.sizeDelta = size;

        if (alignment == TextAnchor.MiddleCenter)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
        }
        else if (alignment == TextAnchor.UpperRight)
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
        }
        else if (alignment == TextAnchor.LowerLeft)
        {
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0f, 0f);
        }
        else
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
        }

        rect.anchoredPosition = anchoredPosition;
        return text;
    }

    private Text CreateText(GameObject parent, string objectName, Vector2 anchoredPosition, Vector2 size, TextAnchor alignment, int fontSize)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent.transform, false);

        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = Color.black;
        shadow.effectDistance = new Vector2(2f, -2f);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);

        if (alignment == TextAnchor.UpperRight || alignment == TextAnchor.MiddleRight)
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
        }

        if (alignment == TextAnchor.MiddleCenter)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
        }

        rect.anchoredPosition = anchoredPosition;
        return text;
    }

    private Image[] CreateScreenEffectImages()
    {
        Image[] images = new Image[4];
        images[0] = CreateScreenEdge("ScreenEffect_Top", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -115f));
        images[1] = CreateScreenEdge("ScreenEffect_Bottom", Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 115f));
        images[2] = CreateScreenEdge("ScreenEffect_Left", Vector2.zero, new Vector2(0f, 1f), new Vector2(135f, 0f));
        images[3] = CreateScreenEdge("ScreenEffect_Right", new Vector2(1f, 0f), Vector2.one, new Vector2(-135f, 0f));
        return images;
    }

    private Image CreateScreenEdge(string objectName, Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta)
    {
        GameObject imageObject = new GameObject(objectName);
        imageObject.transform.SetParent(transform, false);

        Image image = imageObject.AddComponent<Image>();
        image.color = Color.clear;
        image.raycastTarget = false;

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = sizeDelta;

        imageObject.transform.SetAsFirstSibling();
        return image;
    }

    private void ShowResult(string message)
    {
        if (resultText == null)
        {
            return;
        }

        resultText.text = message;
        resultText.enabled = true;
    }

    private IEnumerator ShowHitMarkerRoutine()
    {
        if (hitMarkerText == null)
        {
            yield break;
        }

        hitMarkerText.enabled = true;
        yield return new WaitForSeconds(0.12f);
        hitMarkerText.enabled = false;
    }

    private IEnumerator ShowCombatMessageRoutine(string message)
    {
        combatText.text = message;
        yield return new WaitForSeconds(1.2f);
        combatText.text = "";
    }

    private void ShowMissionPopup(string message)
    {
        if (missionPopupText == null)
        {
            return;
        }

        if (missionPopupRoutine != null)
        {
            StopCoroutine(missionPopupRoutine);
        }

        missionPopupRoutine = StartCoroutine(ShowMissionPopupRoutine(message));
    }

    private IEnumerator ShowMissionPopupRoutine(string message)
    {
        RectTransform popupRect = missionPopupText.GetComponent<RectTransform>();
        missionPopupText.text = message;
        missionPopupText.enabled = true;
        missionPopupText.color = Color.white;
        missionPopupText.fontSize = 46;
        popupRect.anchorMin = new Vector2(0.5f, 0.5f);
        popupRect.anchorMax = new Vector2(0.5f, 0.5f);
        popupRect.pivot = new Vector2(0.5f, 0.5f);
        popupRect.anchoredPosition = Vector2.zero;

        yield return new WaitForSeconds(1.9f);

        Vector2 startPosition = popupRect.anchoredPosition;
        Vector2 endPosition = new Vector2(-610f, 450f);
        float duration = 0.55f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            popupRect.anchoredPosition = Vector2.Lerp(startPosition, endPosition, t);
            missionPopupText.fontSize = Mathf.RoundToInt(Mathf.Lerp(46f, 28f, t));
            missionPopupText.color = Color.Lerp(Color.white, new Color(1f, 1f, 1f, 0f), t);
            yield return null;
        }

        missionPopupText.enabled = false;
    }

    private void ShowScreenEffect(Color color, float duration)
    {
        if (screenEffectImages == null || screenEffectImages.Length == 0)
        {
            return;
        }

        if (screenEffectRoutine != null)
        {
            StopCoroutine(screenEffectRoutine);
        }

        screenEffectRoutine = StartCoroutine(ShowScreenEffectRoutine(color, duration));
    }

    private IEnumerator ShowScreenEffectRoutine(Color color, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(color.a, 0f, elapsed / duration);

            foreach (Image image in screenEffectImages)
            {
                if (image != null)
                {
                    image.color = new Color(color.r, color.g, color.b, alpha);
                }
            }

            yield return null;
        }

        foreach (Image image in screenEffectImages)
        {
            if (image != null)
            {
                image.color = Color.clear;
            }
        }
    }
}
