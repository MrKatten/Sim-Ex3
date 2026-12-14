using UnityEngine;

public class AeroSurface : MonoBehaviour
{
    public float area = 10, liftSlope = 5, zeroLift = -3;
    public float baseDrag = .032f, inducedDrag = .065f;
    public float stallAngle = 15, maxDeflection = 5;
    public float Command { get; set; }
    public float Alpha { get; private set; }
    public bool Stalled => Mathf.Abs(Alpha-zeroLift) > stallAngle;
    Rigidbody body;
    void Awake() => body = GetComponentInParent<Rigidbody>();

    void FixedUpdate()
    {
        // Local X runs along the span. Ignore spanwise flow in the section model.
        Vector3 velocity = body.GetPointVelocity(transform.position);
        Vector3 v = Vector3.ProjectOnPlane(velocity, transform.right);
        Alpha = 0;
        if (v.sqrMagnitude < .01f) return;
        float geometric = Mathf.Atan2(-Vector3.Dot(v,transform.up),
                                      Vector3.Dot(v,transform.forward))*Mathf.Rad2Deg;
        Alpha = Mathf.DeltaAngle(0, geometric + Command*maxDeflection);
        float angle = Mathf.DeltaAngle(zeroLift,Alpha);
        float abs = Mathf.Abs(angle);
        float peak = liftSlope*stallAngle*Mathf.Deg2Rad;
        float cl = liftSlope*Mathf.Clamp(angle,-stallAngle,stallAngle)*Mathf.Deg2Rad;
        float cd = baseDrag + inducedDrag*cl*cl;
        if (abs > stallAngle)
        {
            float t = Mathf.InverseLerp(stallAngle,45,abs);
            cl = Mathf.Sign(angle)*peak*Mathf.Lerp(1,.18f,t)*Mathf.Clamp01((90-abs)/45);
            cd += 1.45f*Mathf.InverseLerp(stallAngle,90,abs);
        }
        Vector3 lift = Vector3.Cross(v.normalized,transform.right);
        float qS = .5f*1.225f*v.sqrMagnitude*area;
        body.AddForceAtPosition(qS*(cl*lift-cd*v.normalized),transform.position);
    }
}
