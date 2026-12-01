using System;
using UnityEngine;

// L'ennemi descend, a des PV, et prévient le WaveManager quand il disparaît
public class Enemy : MonoBehaviour
{
    [Header("Réglages par défaut")]
    [SerializeField] private int maxHp = 1;
    [SerializeField] private float speed = 2f;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private int contactDamage = 1;

    public int Hp { get; private set; }

    public event Action<Enemy> Released;

    private float despawnY;
    private bool released;

    // Appelé par le WaveManager juste après la création
    public void Init(int hp, float moveSpeed, float bottomY)
    {
        Hp = hp > 0 ? hp : maxHp;
        speed = moveSpeed > 0f ? moveSpeed : speed;
        despawnY = bottomY;
        released = false;
    }

    private void Update()
    {
        transform.position += Vector3.down * (speed * Time.deltaTime);

        // Sorti par le bas de l'écran : pas de points, on le retire
        if (transform.position.y < despawnY) Release();
    }

    // Contact avec le joueur : perd des pv et l'ennemi meurt
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (released) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null) return;

        player.TakeDamage(contactDamage);
        Release();
    }

    public void TakeDamage(int amount)
    {
        if (released) return;

        Hp -= amount;
        if (Hp > 0) return;

        if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);
        Release();
    }

    private void Release()
    {
        if (released) return; // évite de compter deux fois la même disparition
        released = true;
        Released?.Invoke(this);
    }
}
