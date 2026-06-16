using UnityEngine;

public class FloatingLabel : MonoBehaviour
{
    public string labelText = "Label";
    public Vector3 offset = new Vector3(0f, 1.8f, 0f);
    public int fontSize = 48;
    public Color textColor = Color.white;

    private TextMesh textMesh;
    private Transform targetCamera;

    private void Start()
    {
        GameObject textObject = new GameObject("LabelText");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = offset;

        textMesh = textObject.AddComponent<TextMesh>();
        textMesh.text = labelText;
        textMesh.fontSize = fontSize;
        textMesh.color = textColor;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.characterSize = 0.04f;

        MeshRenderer renderer = textObject.GetComponent<MeshRenderer>();

        if (renderer != null)
        {
            renderer.sortingOrder = 10;
        }

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            targetCamera = mainCamera.transform;
        }
    }

    private void LateUpdate()
    {
        if (targetCamera == null && Camera.main != null)
        {
            targetCamera = Camera.main.transform;
        }

        if (targetCamera != null && textMesh != null)
        {
            textMesh.transform.rotation = Quaternion.LookRotation(textMesh.transform.position - targetCamera.position);
        }
    }

    public void SetLabelText(string newText)
    {
        labelText = newText;

        if (textMesh != null)
        {
            textMesh.text = labelText;
        }
    }
}
