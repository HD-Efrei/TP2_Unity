using UnityEngine;

public class SpawnBehavior : MonoBehaviour
{
    [SerializeField]

    private GameObject pillarPrefab;

    [SerializeField]
    private float rate = 2f;
    [SerializeField]
    private float gap_tuyau = 3f;
    [SerializeField]
    private float padding = 0.6f;
    [SerializeField]
    private float extendOffscreen = 0.8f;

    [SerializeField]
    private Material defaultPipeMaterial;
    public static Material CurrentPipeMaterial;

    private float nextTime = 0f;

    void Start()
    {
        nextTime = Time.time + rate;
        if (CurrentPipeMaterial == null)
        {
            CurrentPipeMaterial = defaultPipeMaterial;
        }
    }
    void Update()
    {
        if (Time.time >= nextTime)
        {
            SpawnPair();
            nextTime = Time.time + rate;
        }
    }
    void SpawnPair()
    {
        // Bornes monde de l’écran
        var cam = Camera.main;
        float bottomY = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).y - extendOffscreen;
        float topY = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).y + extendOffscreen;

        // Centre aléatoire dans l'écran
        float minCenter = bottomY + padding + gap_tuyau * 0.5f;
        float maxCenter = topY - padding - gap_tuyau * 0.5f;
        float centerY = Random.Range(minCenter, maxCenter);

        float bottomHeight = (centerY - gap_tuyau * 0.5f) - bottomY;
        float topHeight = topY - (centerY + gap_tuyau * 0.5f);

        //Tuyau du bas
        var bottom = Instantiate(pillarPrefab, transform.position, Quaternion.Euler(0f, 0f, 180f));
        ResizeToHeight(bottom, bottomHeight);
        bottom.transform.position = new Vector3(transform.position.x, bottomY + bottomHeight * 0.5f, 0f);
        SetPipeMaterial(bottom);

        //Tuyau du haut
        var top = Instantiate(pillarPrefab, transform.position, Quaternion.Euler(0f, 0f, 0f));
        ResizeToHeight(top, topHeight);
        top.transform.position = new Vector3(transform.position.x, topY - topHeight * 0.5f, 0f);
        SetPipeMaterial(top);
    }

    void SetPipeMaterial(GameObject go)
    {
        var pb = go.GetComponent<PillarBehaviour>();
        if (pb) pb.SetMaterial(CurrentPipeMaterial);
    }


    void ResizeToHeight(GameObject go, float targetHeight)
    { // 1) Si SpriteRenderer en mode Tiled/Sliced → on change la 'size' (idéal, pas d'étirement du motif)
      var sr = go.GetComponent<SpriteRenderer>();
        if (sr && sr.drawMode != SpriteDrawMode.Simple)
        {
            sr.size = new Vector2(sr.size.x, targetHeight);
            go.transform.localScale = new Vector3(go.transform.localScale.x, 1f, go.transform.localScale.z);
            return;
        } 
        // 2) Sinon → on scale en Y en gardant le centre
        var rend = go.GetComponentInChildren<Renderer>();
        if (!rend) return; float currentH = Mathf.Max(0.0001f, rend.bounds.size.y);
        float factor = targetHeight / currentH;
        go.transform.localScale = new Vector3(go.transform.localScale.x, 
            go.transform.localScale.y * factor, go.transform.localScale.z); }

    }
