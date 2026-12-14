using UnityEngine;

public class PlaneEngine : MonoBehaviour
{
    public Transform propeller;
    public float maxThrust = 3600, cutoffSpeed = 78;
    public float Lever { get; set; }
    public float Thrust { get; private set; }
    Rigidbody body;
    float rpmFraction;
    void Awake() => body = GetComponent<Rigidbody>();
    void FixedUpdate()
    {
        rpmFraction = Mathf.MoveTowards(rpmFraction,Lever,.65f*Time.fixedDeltaTime);
        float speed = Vector3.Dot(body.linearVelocity,transform.forward);
        Thrust = maxThrust*rpmFraction*Mathf.Clamp01(1-speed/cutoffSpeed);
        body.AddForce(transform.forward*Thrust);
    }
    void Update() => propeller.Rotate(0,0,1200*rpmFraction*Time.deltaTime);
    public void Stop() => Lever = Thrust = rpmFraction = 0;
}
