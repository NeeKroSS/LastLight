using UnityEngine;

[RequireComponent(typeof(Hazard))]
public class BlinkingHazard : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float onTime = 1.4f;
    [SerializeField, Min(0.1f)] private float offTime = 1.2f;
    [SerializeField, Range(0f, 1f)] private float phaseOffset;
    [SerializeField] private SpriteRenderer beam;

    private Hazard hazard;

    private void Awake()
    {
        hazard = GetComponent<Hazard>();
    }

    private void Update()
    {
        float cycle = onTime + offTime;
        float t = Mathf.Repeat(Time.timeSinceLevelLoad + phaseOffset * cycle, cycle);
        bool on = t < onTime;
        bool warning = !on && t > cycle - 0.35f;

        hazard.Active = on;
        if (beam != null)
        {
            beam.enabled = on || warning;
            Color c = beam.color;
            c.a = on ? 1f : 0.3f;
            beam.color = c;
        }
    }
}
