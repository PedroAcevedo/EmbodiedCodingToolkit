using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows a local, text-only invitation to use the professor before the first
/// question of each programming task. Attach to AI/ChatGPTManager.
/// </summary>
public class ProfessorInactivityReminder : MonoBehaviour
{
    [Header("Reminder")]
    [SerializeField, Min(1f)] private float reminderDelay = 30f;
    [SerializeField, TextArea(2, 4)] private string reminderMessage =
        "Feel free to ask me anything!";

    [Header("Bubble placement")]
    [Tooltip("Defaults to ProfessorCharacter in MainScene.")]
    [SerializeField] private Transform professor;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 2.05f, 0f);
    [SerializeField] private Vector2 bubbleSize = new Vector2(0.65f, 0.16f);

    [Header("Optional scene references")]
    [SerializeField] private TaskManager taskManager;
    [SerializeField] private ResponseUI responsePanel;
    [SerializeField] private Camera playerCamera;

    private GameObject bubble;
    private TMP_Text bubbleText;
    private string currentTaskId;
    private float idleSeconds;
    private bool hasAskedQuestion;
    private bool voiceInputActive;

    private void Start()
    {
        if (professor == null)
        {
            GameObject character = GameObject.Find("ProfessorCharacter");
            if (character != null)
                professor = character.transform;
        }

        if (taskManager == null)
            taskManager = FindObjectOfType<TaskManager>();

        if (responsePanel == null)
            responsePanel = FindObjectOfType<ResponseUI>();

        if (professor == null || taskManager == null)
        {
            Debug.LogWarning("Professor reminder needs a ProfessorCharacter and TaskManager.", this);
            enabled = false;
            return;
        }

        CreateBubble();
    }

    private bool RefreshTask()
    {
        if (taskManager == null || taskManager.CurrentState != TaskManager.State.Ready)
            return false;

        TaskStatusResponse status = taskManager.CurrentTaskStatus;
        if (status == null || status.task == null || string.IsNullOrEmpty(status.task.id))
            return false;

        if (currentTaskId != status.task.id)
        {
            currentTaskId = status.task.id;
            idleSeconds = 0f;
            hasAskedQuestion = false;
            HideBubble();
        }

        return !status.isCompleted;
    }

    private void Update()
    {
        if (bubble == null)
            return;

        if (!RefreshTask() || hasAskedQuestion || voiceInputActive)
        {
            HideBubble();
            return;
        }

        idleSeconds += Time.unscaledDeltaTime;
        if (idleSeconds >= Mathf.Max(1f, reminderDelay))
        {
            bubbleText.text = reminderMessage;
            bubble.SetActive(true);
        }
        else
        {
            HideBubble();
        }
    }

    // Called from WhisperSTT when recording begins and transcription ends.
    public void SetVoiceInputActive(bool active)
    {
        voiceInputActive = active;
        if (active)
        {
            idleSeconds = 0f;
            HideBubble();
        }
    }

    // Called once a non-empty student question has been transcribed.
    public void NotifyQuestionAsked()
    {
        RefreshTask();
        hasAskedQuestion = true;
        HideBubble();
    }

    private void CreateBubble()
    {
        bubble = new GameObject("ProfessorReminderBubble", typeof(RectTransform), typeof(Canvas));
        bubble.layer = responsePanel != null ? responsePanel.gameObject.layer : gameObject.layer;
        bubble.SetActive(false);

        RectTransform root = bubble.GetComponent<RectTransform>();
        root.SetParent(professor, false);
        root.localPosition = localOffset;
        root.localScale = Vector3.one * 0.001f;
        root.sizeDelta = new Vector2(Mathf.Max(0.1f, bubbleSize.x), Mathf.Max(0.08f, bubbleSize.y)) * 1000f;

        Canvas canvas = bubble.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        GameObject panelObject = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panelObject.layer = bubble.layer;
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        FillRect(panelRect, root, 0f);

        Image background = panelObject.GetComponent<Image>();
        background.color = Color.white;
        background.raycastTarget = false;

        GameObject textObject = new GameObject("Text (TMP)", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.layer = bubble.layer;
        FillRect(textObject.GetComponent<RectTransform>(), panelRect, 18f);

        bubbleText = textObject.GetComponent<TextMeshProUGUI>();
        bubbleText.color = Color.black;
        bubbleText.fontStyle = FontStyles.Bold;

        // Copy visual assets from the existing ResponsePanel without modifying it.
        if (responsePanel != null)
        {
            Transform panel = responsePanel.transform.Find("Panel");
            Image originalImage = panel != null ? panel.GetComponent<Image>() : null;
            if (originalImage != null)
            {
                background.sprite = originalImage.sprite;
                background.type = originalImage.type;
                background.color = originalImage.color;
                background.pixelsPerUnitMultiplier = originalImage.pixelsPerUnitMultiplier;
            }

            Transform content = responsePanel.transform.Find("Panel/Scroll View/Viewport/Content/Text (TMP)");
            TMP_Text originalText = content != null ? content.GetComponent<TMP_Text>() : null;
            if (originalText != null)
            {
                bubbleText.font = originalText.font;
                bubbleText.fontSharedMaterial = originalText.fontSharedMaterial;
                bubbleText.color = originalText.color;
                bubbleText.fontStyle = originalText.fontStyle;
            }
        }

        bubbleText.alignment = TextAlignmentOptions.Center;
        bubbleText.enableWordWrapping = true;
        bubbleText.enableAutoSizing = true;
        bubbleText.fontSizeMin = 22f;
        bubbleText.fontSizeMax = 46f;
        bubbleText.raycastTarget = false;
        bubbleText.richText = false;
        bubbleText.text = reminderMessage;
    }

    private static void FillRect(RectTransform rect, RectTransform parent, float padding)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * padding;
        rect.offsetMax = -Vector2.one * padding;
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;
    }

    private void LateUpdate()
    {
        if (bubble == null || !bubble.activeSelf)
            return;

        bubble.transform.localPosition = localOffset;
        bubble.GetComponent<RectTransform>().sizeDelta =
            new Vector2(Mathf.Max(0.1f, bubbleSize.x), Mathf.Max(0.08f, bubbleSize.y)) * 1000f;

        if (playerCamera == null)
            playerCamera = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();

        if (playerCamera == null)
            return;

        // Unity UI faces its local negative Z axis.
        Vector3 direction = bubble.transform.position - playerCamera.transform.position;
        if (direction.sqrMagnitude > 0.0001f)
            bubble.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    private void HideBubble()
    {
        if (bubble != null && bubble.activeSelf)
            bubble.SetActive(false);
    }

    private void OnDisable()
    {
        HideBubble();
    }

    private void OnDestroy()
    {
        if (bubble != null)
            Destroy(bubble);
    }
}

