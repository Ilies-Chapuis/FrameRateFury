using UnityEngine;



[RequireComponent(typeof(SpriteRenderer))]
public class ScrollingLayer : MonoBehaviour
{
    [SerializeField] private float speed = 0.5f;

    private SpriteRenderer sr;
    private float tileHeight;

    private float startY;
    private float distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Camera cam = Camera.main;

        Vector2 tile = sr.sprite.bounds.size;
        tileHeight = tile.y;
        startY = transform.position.y;

        float camH = 2f * cam.orthographicSize;
        float camW = camH * cam.aspect;

        float width = Mathf.Ceil(camW / tile.x)* tile.x;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(width, camH + tileHeight * 2f);
        
    }

    // Update is called once per frame
    void Update()
    {
        distance = Mathf.Repeat(distance + speed * Time.deltaTime, tileHeight);
       Vector3 pos = transform.position;
        pos.y = startY + distance;
        transform.position = pos;
        
    }
}
