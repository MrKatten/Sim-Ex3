using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody),typeof(PlaneEngine))]
public class PlaneController : MonoBehaviour
{
    public InputActionAsset controls;
    public AeroSurface left, right, tail, fin;
    public PlaneEngine engine;
    public Rigidbody Body { get; private set; }
    InputActionMap map;
    InputAction pitch, roll, yaw, throttle;
    Vector3 start;
    Quaternion initial;
    public bool WingStall => (left.Stalled || right.Stalled) && Body.linearVelocity.magnitude > 3;

    void Awake()
    {
        Body = GetComponent<Rigidbody>();
        Body.centerOfMass = new Vector3(0,0,.7f);
        Body.inertiaTensorRotation = Quaternion.identity;
        Body.inertiaTensor = new Vector3(3400,7200,5200);
        start = Body.position;
        initial = Body.rotation;
        map = controls.FindActionMap("Plane",true);
        pitch = map.FindAction("Pitch",true);
        roll = map.FindAction("Roll",true);
        yaw = map.FindAction("Yaw",true);
        throttle = map.FindAction("Throttle",true);
    }
    void OnEnable() => map.Enable();
    void OnDisable() => map?.Disable();
    void Update()
    {
        engine.Lever = Mathf.Clamp01(engine.Lever + throttle.ReadValue<float>()*.5f*Time.deltaTime);
        tail.Command = -pitch.ReadValue<float>();
        left.Command = roll.ReadValue<float>();
        right.Command = -left.Command;
        // Fin rotated +90 degrees around Z, its local up points left.
        fin.Command = yaw.ReadValue<float>();
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        bool training = keyboard.tKey.wasPressedThisFrame;
        if (training || keyboard.rKey.wasPressedThisFrame)
        {
            Body.position = start + Vector3.up*(training ? 250 : 0);
            Body.rotation = initial;
            Body.angularVelocity = Vector3.zero;
            Body.linearVelocity = training ? initial*Vector3.forward*35 : Vector3.zero;
            engine.Stop();
            GetComponent<PlaneHud>().ResetSample();
        }
    }
}
