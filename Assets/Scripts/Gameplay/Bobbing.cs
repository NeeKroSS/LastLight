using UnityEngine;

public class Bobbing : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.08f;
    [SerializeField] private float speed = 2.2f;

    private Vector3 start;
    private float offset;

    private void Start()
    {
        start = transform.localPosition;
        offset = transform.position.x * 0.7f;
    }

    private void Update()
    {
        transform.localPosition = start + Vector3.up * (Mathf.Sin(Time.time * speed + offset) * amplitude);
    }
}
