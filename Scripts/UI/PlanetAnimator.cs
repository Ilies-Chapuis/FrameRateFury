using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlanetAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 12f;

    private SpriteRenderer sr;
    private float timer;
    private int index;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (frames.Length > 0) sr.sprite = frames[0];
    }

    void Update()
    {
        if (frames.Length == 0) return;

        timer += Time.deltaTime;
        float step = 1f / framesPerSecond;
        while (timer >= step)
        {
            timer -= step;
            index = (index + 1) % frames.Length;
        }
        sr.sprite = frames[index];
    }
}