using UnityEngine;

public class AsteroidFlyBy : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;                          // unités par seconde
    [SerializeField] private float angleDegrees = 20f;                    // inclinaison de la trajectoire
    [SerializeField] private Vector2 delayRange = new Vector2(3f, 8f);    // pause entre deux passages
    [SerializeField] private Vector2 heightRange = new Vector2(0.4f, 1f); // 0 = bas de l'écran, 1 = haut
    [SerializeField] private Transform rock;                              // la roche (enfant), qui tourne sur elle-même
    [SerializeField] private float spinSpeed = 30f;

    private const float Margin = 2f;

    private Camera cam;
    private SpriteRenderer[] renderers;
    private Vector3 direction;
    private float waitTimer;
    private bool flying;

    void Awake()
    {
        // Récupéré dès l'Awake, avant tout appel à Update
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    void Start()
    {
        cam = Camera.main;

        // Trajectoire vers la gauche et légèrement vers le bas.
        // La flamme (enfant, orientée vers +X) suit la rotation et reste derrière l'astéroïde.
        float rad = angleDegrees * Mathf.Deg2Rad;
        direction = new Vector3(-Mathf.Cos(rad), -Mathf.Sin(rad), 0f);
        transform.rotation = Quaternion.Euler(0f, 0f, angleDegrees);

        EndFlight();
    }

    void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        if (!flying)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f) StartFlight();
            return;
        }

        transform.position += direction * speed * Time.deltaTime;
        if (rock != null) rock.Rotate(0f, 0f, spinSpeed * Time.deltaTime);

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector3 c = cam.transform.position;
        Vector3 p = transform.position;

        if (p.x < c.x - halfW - Margin || p.y < c.y - halfH - Margin)
            EndFlight();
    }

    private void StartFlight()
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector3 c = cam.transform.position;

        float y = c.y + Mathf.Lerp(-halfH, halfH, Random.Range(heightRange.x, heightRange.y));
        transform.position = new Vector3(c.x + halfW + Margin, y, 0f);

        SetVisible(true);
        flying = true;
    }

    private void EndFlight()
    {
        SetVisible(false);
        flying = false;
        waitTimer = Random.Range(delayRange.x, delayRange.y);
    }

    private void SetVisible(bool visible)
    {
        if (renderers == null) return;
        foreach (SpriteRenderer r in renderers)
        {
            if (r != null) r.enabled = visible;
        }
    }
}