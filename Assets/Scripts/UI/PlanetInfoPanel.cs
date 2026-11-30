using UnityEngine;
using UnityEngine.UI;

public class PlanetInfoPanel : MonoBehaviour
{
    [SerializeField] private SolarSystemReferences solarSystem;
    [SerializeField] private PlanetInfoDatabase database;
    [SerializeField] private GameObject details;
    [SerializeField] private GameObject emptyState;
    [SerializeField] private Text planetName;
    [SerializeField] private Text planetKind;
    [SerializeField] private Text facts;
    [SerializeField] private Text description;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button[] planetButtons;
    [SerializeField] private Button sunButton;
    private bool sunSelected;

    private SelectionService selection;
    private readonly Color idleColor = new Color(0.075f, 0.12f, 0.17f, 1f);
    private readonly Color activeColor = new Color(0.09f, 0.38f, 0.43f, 1f);

    private Transform highlightedBody;
    private bool highlightSaturn;
    private LineRenderer halo;
    private Material haloMaterial;
    private readonly Vector3[] haloPoints = new Vector3[96];

    private void LateUpdate()
    {
        if (halo == null || highlightedBody == null || solarSystem.mainCamera == null) return;
        var body = highlightedBody;
        float radius = Mathf.Max(body.lossyScale.x, body.lossyScale.y, body.lossyScale.z) * 0.61f;
        if (highlightSaturn) radius *= 2.1f;
        var camera = solarSystem.mainCamera.transform;
        for (int i = 0; i < haloPoints.Length; i++)
        {
            float angle = i * 2f * Mathf.PI / haloPoints.Length;
            haloPoints[i] = body.position + radius *
                (camera.right * Mathf.Cos(angle) + camera.up * Mathf.Sin(angle));
        }
        halo.widthMultiplier = Mathf.Max(0.025f, radius * 0.025f);
        halo.SetPositions(haloPoints);
    }

    private void SetPlanetHighlight(CelestialBody body)
    {
        SetHighlight(body != null ? body.BodyTransform : null,
            body != null && body.planetId == PlanetId.Saturn);
    }

    private void SetHighlight(Transform body, bool saturn = false)
    {
        highlightedBody = body;
        highlightSaturn = saturn;
        if (halo == null && body != null)
        {
            var marker = new GameObject("Planet Selection Halo");
            halo = marker.AddComponent<LineRenderer>();
            haloMaterial = new Material(Shader.Find("Sprites/Default"));
            halo.sharedMaterial = haloMaterial;
            halo.useWorldSpace = true;
            halo.loop = true;
            halo.positionCount = haloPoints.Length;
            halo.startColor = halo.endColor = new Color(0.36f, 1f, 0.92f);
            halo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            halo.receiveShadows = false;
        }
        if (halo != null) halo.enabled = body != null && isActiveAndEnabled;
        LateUpdate();
    }

    private void OnDestroy()
    {
        if (halo != null) Destroy(halo.gameObject);
        if (haloMaterial != null) Destroy(haloMaterial);
    }

    public void Configure(SolarSystemReferences references, PlanetInfoDatabase source,
        GameObject detailRoot, GameObject promptRoot, Text nameLabel, Text kindLabel,
        Text factLabel, Text descriptionLabel, Button dismissButton, Button[] buttons, Button sun = null)
    {
        solarSystem = references;
        database = source;
        details = detailRoot;
        emptyState = promptRoot;
        planetName = nameLabel;
        planetKind = kindLabel;
        facts = factLabel;
        description = descriptionLabel;
        closeButton = dismissButton;
        planetButtons = buttons;
        sunButton = sun;
    }

    private void Awake()
    {
        if (solarSystem == null) solarSystem = FindAnyObjectByType<SolarSystemReferences>();
        selection = solarSystem != null ? solarSystem.selectionService : null;

        if (planetButtons != null)
            for (int i = 0; i < planetButtons.Length; i++)
            {
                int index = i;
                if (planetButtons[i] != null)
                    planetButtons[i].onClick.AddListener(() => SelectByIndex(index));
            }

        if (closeButton != null) closeButton.onClick.AddListener(ClearSelection);
        if (sunButton != null) sunButton.onClick.AddListener(SelectSun);
    }

    private void OnEnable()
    {
        if (selection == null && solarSystem != null) selection = solarSystem.selectionService;
        if (selection != null) selection.SelectionChanged += ShowPlanet;
        if (sunSelected && selection != null && selection.CurrentSelection == null) SelectSun();
        else ShowPlanet(selection != null ? selection.CurrentSelection : null);
    }

    private void OnDisable()
    {
        if (selection != null) selection.SelectionChanged -= ShowPlanet;
        if (halo != null) halo.enabled = false;
    }

    private void SelectByIndex(int index)
    {
        if (selection == null || solarSystem == null || solarSystem.planets == null ||
            index < 0 || index >= solarSystem.planets.Length) return;
        selection.SelectPlanet(solarSystem.planets[index]);
    }

    public void ClearSelection()
    {
        if (selection != null) selection.SelectPlanet(null);
        // Clearing an empty selection does not send another selection event.
        ShowPlanet(null);
    }

    public void SelectSun()
    {
        if (solarSystem == null || solarSystem.sun == null) return;
        ClearSelection();
        sunSelected = true;
        SetHighlight(solarSystem.sun);
        if (details != null) details.SetActive(true);
        if (emptyState != null) emptyState.SetActive(false);
        if (planetName != null) planetName.text = "Sun";
        if (planetKind != null) planetKind.text = "Star / G-type main sequence";
        if (facts != null) facts.text = "DIAMETER (APPROX.)\n1,400,000 km\n\nSURFACE TEMPERATURE (APPROX.)\n5,500 °C\n\nEQUATORIAL ROTATION\nAbout 25 Earth days";
        if (description != null) description.text = "The star at the center of our solar system. Nuclear fusion in its core releases the light and heat that reach the planets.";
        StyleSunButton(true);
    }

    private void StyleSunButton(bool selected)
    {
        if (sunButton == null) return;
        sunButton.image.color = selected ? activeColor : idleColor;
        var border = sunButton.GetComponent<Outline>();
        if (border != null) border.enabled = selected;
    }

    private void ShowPlanet(CelestialBody body)
    {
        sunSelected = false;
        StyleSunButton(false);
        PlanetInfo info = body != null && database != null ? database.Find(body.planetId) : null;
        bool hasInfo = info != null;
        SetPlanetHighlight(body);
        if (details != null) details.SetActive(hasInfo);
        if (emptyState != null) emptyState.SetActive(!hasInfo);

        if (hasInfo)
        {
            if (planetName != null) planetName.text = info.displayName;
            if (planetKind != null) planetKind.text = info.kind;
            if (facts != null)
                facts.text = "DIAMETER\n" + info.diameterKm.ToString("N0") + " km\n\n"
                    + "MEAN DISTANCE FROM SUN\n" + info.meanDistanceMillionKm.ToString("N1")
                    + " million km\n\nORBITAL PERIOD\n" + info.orbitalPeriodDays.ToString("N1") + " Earth days";
            if (description != null) description.text = info.description;
        }

        if (planetButtons != null)
            for (int i = 0; i < planetButtons.Length; i++)
                if (planetButtons[i] != null && planetButtons[i].image != null)
                {
                    bool selected = hasInfo && (int)body.planetId == i;
                    planetButtons[i].image.color = selected ? activeColor : idleColor;
                    var border = planetButtons[i].GetComponent<Outline>();
                    if (border != null) border.enabled = selected;
                    var label = planetButtons[i].GetComponentInChildren<Text>();
                    if (label != null)
                        label.text = ((PlanetId)i).ToString();
                }
    }
}
