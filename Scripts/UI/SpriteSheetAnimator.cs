using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSheetAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 8f;

    private SpriteRenderer sr;
    private float timer;
    private int index;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float step = 1f / framesPerSecond;
        if (timer < step) return;
        timer -= step;

        index = (index + 1) % frames.Length;
        Vector2 size = sr.size;   // le mode Tiled peut réinitialiser la taille
        sr.sprite = frames[index];
        sr.size = size;
    }
}