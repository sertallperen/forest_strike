using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    public Text inventoryText;
    public PlayerInventory playerInventory;

    private bool isOpen;

    private void Start()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(isOpen);
        }

        if (isOpen)
        {
            UpdateInventoryText();
        }
    }

    public void UpdateInventoryText()
    {
        if (inventoryText == null || playerInventory == null)
        {
            return;
        }

        inventoryText.text = playerInventory.GetInventoryText();
    }

    public void CreateDefaultUI(PlayerInventory inventory)
    {
        playerInventory = inventory;

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920f, 1080f);

        gameObject.AddComponent<GraphicRaycaster>();

        inventoryPanel = new GameObject("InventoryPanel");
        inventoryPanel.transform.SetParent(transform, false);

        Image panelImage = inventoryPanel.AddComponent<Image>();
        panelImage.color = new Color(0.015f, 0.025f, 0.022f, 0.88f);

        Outline panelOutline = inventoryPanel.AddComponent<Outline>();
        panelOutline.effectColor = new Color(0.35f, 0.75f, 0.45f, 0.45f);
        panelOutline.effectDistance = new Vector2(1f, -1f);

        RectTransform panelRect = inventoryPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(520f, 360f);

        Text titleText = CreateInventoryText("InventoryTitle", inventoryPanel.transform, "INVENTORY", new Vector2(0f, 135f), new Vector2(460f, 44f), 30, TextAnchor.MiddleCenter);
        titleText.color = new Color(0.78f, 1f, 0.82f);

        GameObject textObject = new GameObject("InventoryText");
        textObject.transform.SetParent(inventoryPanel.transform, false);

        inventoryText = textObject.AddComponent<Text>();
        inventoryText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        inventoryText.fontSize = 26;
        inventoryText.color = Color.white;
        inventoryText.alignment = TextAnchor.MiddleCenter;
        inventoryText.text = "Inventory is empty.";
        inventoryText.lineSpacing = 1.35f;

        Shadow textShadow = textObject.AddComponent<Shadow>();
        textShadow.effectColor = Color.black;
        textShadow.effectDistance = new Vector2(2f, -2f);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = new Vector2(0f, -20f);
        textRect.sizeDelta = new Vector2(440f, 210f);

        CreateSlotBackground("Slot_01", inventoryPanel.transform, new Vector2(0f, 50f));
        CreateSlotBackground("Slot_02", inventoryPanel.transform, new Vector2(0f, -25f));
        CreateSlotBackground("Slot_03", inventoryPanel.transform, new Vector2(0f, -100f));

        Text hintText = CreateInventoryText("InventoryHint", inventoryPanel.transform, "Press I to close", new Vector2(0f, -155f), new Vector2(420f, 28f), 18, TextAnchor.MiddleCenter);
        hintText.color = new Color(0.75f, 0.82f, 0.75f, 0.75f);

        inventoryPanel.SetActive(false);
    }

    private void CreateSlotBackground(string objectName, Transform parent, Vector2 anchoredPosition)
    {
        GameObject slot = new GameObject(objectName);
        slot.transform.SetParent(parent, false);

        Image image = slot.AddComponent<Image>();
        image.color = new Color(0.07f, 0.12f, 0.09f, 0.62f);

        RectTransform rect = slot.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(430f, 54f);
    }

    private Text CreateInventoryText(string objectName, Transform parent, string text, Vector2 anchoredPosition, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);

        Text uiText = textObject.AddComponent<Text>();
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.text = text;
        uiText.fontSize = fontSize;
        uiText.color = Color.white;
        uiText.alignment = alignment;
        uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        return uiText;
    }
}
