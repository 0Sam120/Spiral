using System.Linq;
using UnityEngine;

public class SpriteLook : MonoBehaviour
{
    private Transform target;

    private void Awake()
    {
        target = GameObject.FindWithTag("Player")?.transform;
    }

    private void Update()
    {
        Vector3 modifiedTarget = target.position;
        modifiedTarget.y = transform.position.y;
        transform.LookAt(modifiedTarget);
    }
}
