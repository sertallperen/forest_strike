using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameMenu : MonoBehaviour
{
    public enum DifficultyLevel
    {
        Beginner,
        Cs2Player,
        Veteran
    }

    public static DifficultyLevel SelectedDifficulty { get; private set; } = DifficultyLevel.Cs2Player;

    private static GameMenu instance;

    public static GameMenu Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameMenu>();
            }

            if (instance == null)
            {
                GameObject menuObject = new GameObject("GameMenu");
                instance = menuObject.AddComponent<GameMenu>();
            }

            return instance;
        }
    }

    private Canvas menuCanvas;
    private GameObject studioIntroPanel;
    private GameObject mainMenuPanel;
    private GameObject introPanel;
    private GameObject howToPlayPanel;
    private GameObject pausePanel;
    private GameObject resultPanel;
    private Text resultTitleText;
    private Text resultSubtitleText;
    private Text difficultyText;
    private Text studioMadeByText;
    private Text studioNameText;
    private Image studioFlashImage;
    private Text studioStarText;
    private bool gameStarted;
    private bool gameEnded;
    private bool environmentAdjusted;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        AdjustEnvironmentForFinalScene();
        CreateMenuUI();
        ShowStudioIntro();
    }

    private void Update()
    {
        if (!gameStarted || gameEnded || Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pausePanel.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                ShowPauseMenu();
            }
        }
    }

    public void ShowMissionComplete()
    {
        gameEnded = true;
        Time.timeScale = 0f;
        SetCursorForMenu(true);
        HideAllPanels();
        resultTitleText.text = "MISSION COMPLETE";
        resultSubtitleText.text = "The wounded soldier reached the evacuation vehicle.";
        resultPanel.SetActive(true);
        StartCoroutine(ReturnToMainMenuAfterMissionComplete());
    }

    public void ShowMissionFailed()
    {
        gameEnded = true;
        Time.timeScale = 0f;
        SetCursorForMenu(true);
        HideAllPanels();
        resultTitleText.text = "MISSION FAILED";
        resultSubtitleText.text = "Restart the mission and try again.";
        resultPanel.SetActive(true);
    }

    private void ShowMainMenu()
    {
        gameStarted = false;
        gameEnded = false;
        Time.timeScale = 0f;
        SetCursorForMenu(true);
        HideAllPanels();
        mainMenuPanel.SetActive(true);
    }

    private void ShowStudioIntro()
    {
        gameStarted = false;
        gameEnded = false;
        Time.timeScale = 0f;
        SetCursorForMenu(true);
        HideAllPanels();
        studioIntroPanel.SetActive(true);
        StartCoroutine(PlayStudioIntro());
    }

    private void StartMission()
    {
        HideAllPanels();
        introPanel.SetActive(true);
    }

    private void BeginMission()
    {
        gameStarted = true;
        Time.timeScale = 1f;
        SetCursorForMenu(false);
        HideAllPanels();
    }

    private void ShowHowToPlay()
    {
        HideAllPanels();
        howToPlayPanel.SetActive(true);
    }

    private void ShowPauseMenu()
    {
        Time.timeScale = 0f;
        SetCursorForMenu(true);
        HideAllPanels();
        pausePanel.SetActive(true);
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        SetCursorForMenu(false);
        HideAllPanels();
    }

    private void RestartMission()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void HideAllPanels()
    {
        studioIntroPanel.SetActive(false);
        mainMenuPanel.SetActive(false);
        introPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        pausePanel.SetActive(false);
        resultPanel.SetActive(false);
    }

    private void SetCursorForMenu(bool showCursor)
    {
        Cursor.visible = showCursor;
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void CreateMenuUI()
    {
        EnsureEventSystem();

        GameObject canvasObject = new GameObject("GameMenuCanvas");
        canvasObject.transform.SetParent(transform, false);

        menuCanvas = canvasObject.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasObject.AddComponent<GraphicRaycaster>();

        studioIntroPanel = CreatePanel("StudioIntroPanel", new Color(0f, 0.006f, 0.004f, 1f));
        CreateSpaceBackground(studioIntroPanel);
        studioMadeByText = CreateText(studioIntroPanel, "StudioMadeByText", "MADE BY", new Vector2(0f, 90f), new Vector2(700f, 70f), 34);
        studioMadeByText.color = new Color(0.72f, 0.86f, 1f);
        studioNameText = CreateText(studioIntroPanel, "StudioNameText", "ALPEREN SERT", Vector2.zero, new Vector2(1100f, 120f), 78);
        studioNameText.color = new Color(0.92f, 0.97f, 1f);
        studioStarText = CreateText(studioIntroPanel, "FinalStar", "*", new Vector2(0f, -12f), new Vector2(220f, 220f), 120);
        studioStarText.color = new Color(1f, 0.92f, 0.55f, 0f);
        studioFlashImage = CreateIntroImage(studioIntroPanel, "WhiteFlash", Vector2.zero, new Vector2(2200f, 1300f), Color.clear);

        mainMenuPanel = CreatePanel("MainMenuPanel", new Color(0.02f, 0.04f, 0.03f, 0.92f));
        CreateTitle(mainMenuPanel, "FOREST STRIKE", new Vector2(0f, 255f), 76);
        CreateText(mainMenuPanel, "Subtitle", "A lone soldier. A wounded ally. Five enemy waves.", new Vector2(0f, 185f), new Vector2(900f, 60f), 28);
        difficultyText = CreateText(mainMenuPanel, "DifficultyText", "", new Vector2(0f, 115f), new Vector2(900f, 50f), 26);
        CreateButton(mainMenuPanel, "Beginner", new Vector2(-390f, 45f), SelectBeginner);
        CreateButton(mainMenuPanel, "I'm a CS2 Player", new Vector2(0f, 45f), SelectCs2Player);
        CreateButton(mainMenuPanel, "Veteran", new Vector2(390f, 45f), SelectVeteran);
        CreateButton(mainMenuPanel, "Start Mission", new Vector2(0f, -45f), StartMission);
        CreateButton(mainMenuPanel, "How To Play", new Vector2(0f, -125f), ShowHowToPlay);
        CreateButton(mainMenuPanel, "Quit", new Vector2(0f, -205f), QuitGame);
        UpdateDifficultyText();

        introPanel = CreatePanel("IntroPanel", new Color(0.01f, 0.025f, 0.02f, 0.96f));
        CreateTitle(introPanel, "OPERATION: FOREST STRIKE", new Vector2(0f, 250f), 56);
        CreateText(introPanel, "IntroStory",
            "You are a lone soldier sent into an abandoned forest outpost.\n\n" +
            "Your mission is simple: find the wounded ally, stabilize him, repair the base, and escort him to the evacuation vehicle.\n\n" +
            "Enemy patrols are moving through the trees. Keep your eyes open, conserve ammo, and do not leave the soldier behind.",
            new Vector2(0f, 45f), new Vector2(1050f, 430f), 32);
        CreateButton(introPanel, "Begin Operation", new Vector2(0f, -255f), BeginMission);
        CreateButton(introPanel, "Back", new Vector2(0f, -330f), ShowMainMenu);

        howToPlayPanel = CreatePanel("HowToPlayPanel", new Color(0.02f, 0.04f, 0.03f, 0.94f));
        CreateTitle(howToPlayPanel, "HOW TO PLAY", new Vector2(0f, 260f), 56);
        CreateText(howToPlayPanel, "HelpText",
            "WASD: Move\nShift: Sprint\nSpace: Jump\nMouse: Aim\nLeft Click: Shoot\nRight Click: Zoom\nR: Reload\nI: Inventory\nE: Follow / wait soldier\nF: Take ammo from soldier\nV: Camera mode\n\nClear checkpoints, heal the soldier, repair the outpost, and escort him to the evacuation vehicle.",
            new Vector2(0f, 40f), new Vector2(900f, 420f), 30);
        CreateButton(howToPlayPanel, "Back", new Vector2(0f, -270f), ShowMainMenu);

        pausePanel = CreatePanel("PausePanel", new Color(0.02f, 0.04f, 0.03f, 0.90f));
        CreateTitle(pausePanel, "PAUSED", new Vector2(0f, 170f), 64);
        CreateButton(pausePanel, "Resume", new Vector2(0f, 50f), ResumeGame);
        CreateButton(pausePanel, "Restart Mission", new Vector2(0f, -30f), RestartMission);
        CreateButton(pausePanel, "Quit", new Vector2(0f, -110f), QuitGame);

        resultPanel = CreatePanel("ResultPanel", new Color(0.02f, 0.04f, 0.03f, 0.94f));
        resultTitleText = CreateTitle(resultPanel, "MISSION", new Vector2(0f, 160f), 64);
        resultSubtitleText = CreateText(resultPanel, "ResultSubtitle", "", new Vector2(0f, 75f), new Vector2(900f, 70f), 28);
        CreateButton(resultPanel, "Restart Mission", new Vector2(0f, -30f), RestartMission);
        CreateButton(resultPanel, "Quit", new Vector2(0f, -110f), QuitGame);
    }

    private GameObject CreatePanel(string objectName, Color color)
    {
        GameObject panel = new GameObject(objectName);
        panel.transform.SetParent(menuCanvas.transform, false);

        Image image = panel.AddComponent<Image>();
        image.color = color;

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return panel;
    }

    private Text CreateTitle(GameObject parent, string text, Vector2 position, int fontSize)
    {
        return CreateText(parent, "Title", text, position, new Vector2(1000f, 100f), fontSize);
    }

    private Text CreateText(GameObject parent, string objectName, string text, Vector2 position, Vector2 size, int fontSize)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent.transform, false);

        Text uiText = textObject.AddComponent<Text>();
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.text = text;
        uiText.fontSize = fontSize;
        uiText.color = Color.white;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = Color.black;
        shadow.effectDistance = new Vector2(2f, -2f);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        return uiText;
    }

    private void CreateButton(GameObject parent, string text, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(text + "Button");
        buttonObject.transform.SetParent(parent.transform, false);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.12f, 0.24f, 0.16f, 0.96f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.12f, 0.24f, 0.16f, 0.96f);
        colors.highlightedColor = new Color(0.18f, 0.36f, 0.22f, 1f);
        colors.pressedColor = new Color(0.08f, 0.16f, 0.10f, 1f);
        button.colors = colors;

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(360f, 56f);

        CreateText(buttonObject, "ButtonText", text, Vector2.zero, new Vector2(340f, 50f), 28);
    }

    private void SelectBeginner()
    {
        SelectedDifficulty = DifficultyLevel.Beginner;
        UpdateDifficultyText();
    }

    private void SelectCs2Player()
    {
        SelectedDifficulty = DifficultyLevel.Cs2Player;
        UpdateDifficultyText();
    }

    private void SelectVeteran()
    {
        SelectedDifficulty = DifficultyLevel.Veteran;
        UpdateDifficultyText();
    }

    private void UpdateDifficultyText()
    {
        if (difficultyText == null)
        {
            return;
        }

        if (SelectedDifficulty == DifficultyLevel.Beginner)
        {
            difficultyText.text = "Difficulty: Beginner";
        }
        else if (SelectedDifficulty == DifficultyLevel.Veteran)
        {
            difficultyText.text = "Difficulty: Veteran - you will not survive";
        }
        else
        {
            difficultyText.text = "Difficulty: I'm a CS2 Player";
        }
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<InputSystemUIInputModule>();
    }

    private System.Collections.IEnumerator ReturnToMainMenuAfterMissionComplete()
    {
        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private System.Collections.IEnumerator PlayStudioIntro()
    {
        RectTransform nameRect = studioNameText.GetComponent<RectTransform>();
        RectTransform madeByRect = studioMadeByText.GetComponent<RectTransform>();
        RectTransform starRect = studioStarText.GetComponent<RectTransform>();

        nameRect.localScale = Vector3.one * 0.25f;
        madeByRect.localScale = Vector3.one * 0.7f;
        starRect.localScale = Vector3.one * 0.2f;
        SetTextAlpha(studioMadeByText, 0f);
        SetTextAlpha(studioNameText, 0f);
        SetTextAlpha(studioStarText, 0f);
        SetImageAlpha(studioFlashImage, 0f);

        float fadeInDuration = 1.2f;
        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeInDuration);
            SetTextAlpha(studioMadeByText, t);
            SetTextAlpha(studioNameText, t);
            SetTextAlpha(studioStarText, t * 0.8f);
            nameRect.localScale = Vector3.one * Mathf.Lerp(0.25f, 0.65f, t);
            starRect.localScale = Vector3.one * Mathf.Lerp(0.2f, 1.0f, t);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(1.0f);

        float zoomDuration = 1.9f;
        elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / zoomDuration);
            float eased = t * t * (3f - 2f * t);

            nameRect.localScale = Vector3.one * Mathf.Lerp(0.65f, 5.6f, eased);
            madeByRect.localScale = Vector3.one * Mathf.Lerp(0.7f, 2.2f, eased);
            starRect.localScale = Vector3.one * Mathf.Lerp(1f, 28f, eased);
            SetTextAlpha(studioMadeByText, Mathf.Lerp(1f, 0f, eased));
            SetTextAlpha(studioNameText, Mathf.Lerp(1f, 0f, Mathf.Clamp01((eased - 0.55f) / 0.45f)));
            SetTextAlpha(studioStarText, Mathf.Lerp(0.8f, 1f, eased));
            yield return null;
        }

        float flashDuration = 0.42f;
        elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / flashDuration);
            SetImageAlpha(studioFlashImage, Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        ShowMainMenu();
    }

    private void SetTextAlpha(Text text, float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }

    private void AdjustEnvironmentForFinalScene()
    {
        if (environmentAdjusted)
        {
            return;
        }

        environmentAdjusted = true;

        GameObject ground = GameObject.Find("Ground");

        if (ground != null)
        {
            ground.transform.localScale = new Vector3(26f, 1f, 26f);
        }

        GameObject environmentWorld = GameObject.Find("EnvironmentWorld");

        if (environmentWorld == null)
        {
            return;
        }

        Transform environmentRoot = environmentWorld.transform;
        int originalChildCount = environmentRoot.childCount;

        for (int i = 0; i < originalChildCount; i++)
        {
            Transform tree = environmentRoot.GetChild(i);

            if (!tree.name.StartsWith("ForestTree_"))
            {
                continue;
            }

            GameObject extraTree = Instantiate(tree.gameObject, environmentRoot);
            extraTree.name = tree.name + "_Extra";
            Vector3 offset = new Vector3(Random.Range(-6f, 6f), 0f, Random.Range(-6f, 6f));
            extraTree.transform.position = tree.position + offset;
            extraTree.transform.Rotate(Vector3.up, Random.Range(0f, 360f));
        }
    }

    private void SetImageAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    private Image CreateIntroImage(GameObject parent, string objectName, Vector2 position, Vector2 size, Color color)
    {
        GameObject imageObject = new GameObject(objectName);
        imageObject.transform.SetParent(parent.transform, false);

        Image image = imageObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        return image;
    }

    private void CreateSpaceBackground(GameObject parent)
    {
        for (int i = 0; i < 90; i++)
        {
            float x = Random.Range(-920f, 920f);
            float y = Random.Range(-500f, 500f);
            float size = Random.Range(2f, 7f);
            float alpha = Random.Range(0.22f, 0.9f);
            CreateIntroImage(parent, "Star_" + i.ToString("00"), new Vector2(x, y), new Vector2(size, size), new Color(0.82f, 0.92f, 1f, alpha));
        }
    }
}
