using UnityEngine;
using UnityEngine.UI;

// One accelerated clock for motion. Camera and planet information keep running.
public class SimulationControls : MonoBehaviour
{
    public bool paused;
    [Range(1f, 500f)] public float speed = 25f;
    public float MotionDeltaTime => paused ? 0f : Time.deltaTime * speed;
    private Text status;
    private Text pauseLabel;
    private Slider speedSlider;
    private GameObject controlsPanel;

    void Start()
    {
        var guide = FindAnyObjectByType<PlanetInfoPanel>();
        Canvas canvas = guide != null ? guide.GetComponentInParent<Canvas>() : null;
        if (canvas == null) return;

        var panel = Rect(canvas.transform, "Simulation Controls", new Vector2(24, -24), new Vector2(370, 240));
        controlsPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.025f, 0.045f, 0.075f, 0.97f);
        var accent = Rect(panel, "Accent", Vector2.zero, new Vector2(370, 3));
        accent.gameObject.AddComponent<Image>().color = new Color(0.22f, 0.83f, 0.85f);
        Label(panel, "TIME CONTROLS", new Vector2(22, -20), new Vector2(326, 28), 18);
        status = Label(panel, "", new Vector2(22, -54), new Vector2(326, 34), 28);

        var track = Rect(panel, "Speed Slider", new Vector2(22, -104), new Vector2(326, 32));
        var trackImage = track.gameObject.AddComponent<Image>();
        trackImage.color = new Color(0.11f, 0.17f, 0.23f);
        speedSlider = track.gameObject.AddComponent<Slider>();
        speedSlider.minValue = 0f;
        speedSlider.maxValue = 1f;
        var fill = Rect(track, "Fill", Vector2.zero, new Vector2(0, 32));
        fill.anchorMin = Vector2.zero; fill.anchorMax = Vector2.one;
        fill.pivot = Vector2.zero;
        fill.sizeDelta = Vector2.zero;
        fill.gameObject.AddComponent<Image>().color = new Color(0.12f, 0.53f, 0.59f);
        var handle = Rect(track, "Handle", Vector2.zero, new Vector2(14, 8));
        handle.pivot = new Vector2(0.5f, 0.5f);
        handle.anchorMin = handle.anchorMax = new Vector2(0, 0.5f);
        var handleImage = handle.gameObject.AddComponent<Image>();
        handleImage.color = new Color(0.57f, 1f, 0.96f);
        speedSlider.fillRect = fill;
        speedSlider.handleRect = handle;
        speedSlider.targetGraphic = handleImage;
        speedSlider.SetValueWithoutNotify(Mathf.Log(Mathf.Clamp(speed, 1f, 500f), 500f));
        // Logarithmic spacing leaves room for fine adjustments at low speeds.
        speedSlider.onValueChanged.AddListener(value => speed = Mathf.Pow(500f, value));
        Label(panel, "1x  /  BASE", new Vector2(22, -144), new Vector2(160, 24), 14);
        var maximum = Label(panel, "500x  /  FAST", new Vector2(188, -144), new Vector2(160, 24), 14);
        maximum.alignment = TextAnchor.UpperRight;
        var pause = MakeButton(panel, "Pause", new Vector2(22, -180), new Vector2(326, 40));
        pauseLabel = pause.GetComponentInChildren<Text>();
        pause.onClick.AddListener(() => paused = !paused);
    }

    void Update()
    {
        if (status == null) return;
        status.text = speed.ToString("0.0") + "x  /  " + (paused ? "Paused" : "Running");
        pauseLabel.text = paused ? "Resume simulation" : "Pause simulation";
        speedSlider.SetValueWithoutNotify(Mathf.Log(Mathf.Clamp(speed, 1f, 500f), 500f));
    }

    void OnDestroy()
    {
        if (controlsPanel != null) Destroy(controlsPanel);
    }

    private RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private Text Label(Transform parent, string caption, Vector2 position, Vector2 size, int fontSize)
    {
        var text = Rect(parent, "Label", position, size).gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.text = caption;
        text.raycastTarget = false;
        return text;
    }

    private Button MakeButton(Transform parent, string caption, Vector2 position, Vector2 size)
    {
        var rect = Rect(parent, caption, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.10f, 0.23f, 0.28f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        Label(rect, caption, Vector2.zero, size, 20).alignment = TextAnchor.MiddleCenter;
        return button;
    }
}
