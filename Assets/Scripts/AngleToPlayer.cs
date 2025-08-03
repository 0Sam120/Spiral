using System;
using Unity.VisualScripting;
using UnityEngine;

public class AngleToPlayer : MonoBehaviour
{
    private Transform player;
    private Vector3 targetPos;
    private Vector3 targetDir;
    private SpriteRenderer spriteRenderer;

    private float angle;

    public int lastIndex;
    
    void Awake()
    {
        player = GameObject.FindWithTag("Player")?.transform;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);
        targetDir = targetPos - transform.position;

        angle = Vector3.SignedAngle(targetDir, transform.forward, Vector3.up);

        lastIndex = GetIndex(angle);
    }

    private int GetIndex(float angle)
    {
        // Add 22.5° offset so sectors are centered on main directions
        // This makes: front = [-22.5, 22.5], right = [22.5, 67.5], etc.
        float offsetAngle = angle + 22.5f;

        // Handle wraparound at boundaries
        if (offsetAngle > 180f) offsetAngle -= 360f;
        if (offsetAngle <= -180f) offsetAngle += 360f;

        // Convert to sector index (0-7)
        int sector = (int)((offsetAngle + 180f) / 45f);
        sector = Math.Max(0, Math.Min(7, sector)); // Clamp to valid range

        // Map sectors to sprite indices
        // sector 0 = [-180, -135] → index 4 (back)
        // sector 1 = [-135, -90]  → index 3
        // sector 2 = [-90, -45]   → index 2  
        // sector 3 = [-45, 0]     → index 1
        // sector 4 = [0, 45]      → index 0 (front)
        // sector 5 = [45, 90]     → index 7
        // sector 6 = [90, 135]    → index 6
        // sector 7 = [135, 180]   → index 5
        int[] sectorToIndex = { 4, 3, 2, 1, 0, 7, 6, 5 };
        return sectorToIndex[sector];
    }
}
