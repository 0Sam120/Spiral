using UnityEngine;
using UnityEngine.Events;

public class Gun : MonoBehaviour
{
    public UnityEvent onGunShoot;
    public float fireCooldown;

    public bool automatic;

    private float currentCooldown;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentCooldown = fireCooldown;
    }

    private void Update()
    {
        // Decrease the cooldown timer
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
        }
    }

    public void TryShoot()
    {
        if (currentCooldown <= 0f)
        {
            Debug.Log("Shots fired");
            onGunShoot?.Invoke();
            currentCooldown = fireCooldown;
        }
    }
}
