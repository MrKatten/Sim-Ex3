using UnityEngine;

public class PlaneHud : MonoBehaviour
{
    public PlaneController plane;
    public Camera view;
    Vector3 previous;
    float load;
    bool valid;
    public void ResetSample() { valid = false; load = 0; }
    void FixedUpdate()
    {
        var v = plane.Body.linearVelocity;
        if (valid)
        {
            Vector3 acceleration = (v-previous)/Time.fixedDeltaTime;
            float g = Vector3.Dot(acceleration-Physics.gravity,transform.up)/9.81f;
            load = Mathf.Lerp(load,g,.18f);
        }
        previous = v;
        valid = true;
    }
    void LateUpdate()
    {
        var flat = Vector3.ProjectOnPlane(transform.forward,Vector3.up).normalized;
        if (flat.sqrMagnitude < .01f) flat = Vector3.forward;
        view.transform.position = transform.position - flat*23 + Vector3.up*6;
        view.transform.LookAt(transform.position + transform.forward*6);
    }
    void OnGUI()
    {
        var v = plane.Body.linearVelocity;
        var local = transform.InverseTransformDirection(v);
        float aoa = v.magnitude < 1 ? 0 : Mathf.Atan2(-local.y,local.z)*Mathf.Rad2Deg;
        var e = transform.eulerAngles;
        GUI.Box(new Rect(12,12,302,220),"");
        var style = new GUIStyle(GUI.skin.label) { fontSize = 16 };
        GUI.Label(new Rect(24,20,280,205),
            $"АН-2     /     ГАЗ  {plane.engine.Lever:P0}\n"+
            $"Скорость    {v.magnitude:F1} м/с    {v.magnitude*3.6f:F0} км/ч\n"+
            $"Угол атаки    {aoa:F1}°\nТяга    {plane.engine.Thrust/1000:F2} кН\n"+
            $"Вертикальная    {v.y:F1} м/с\n"+
            $"Крен    {-Mathf.DeltaAngle(0,e.z):F1}°\nТангаж    {-Mathf.DeltaAngle(0,e.x):F1}°\n"+
            $"Курс    {e.y:F0}°     Перегрузка    {load:F2} g\nВысота    {transform.position.y-2.73f:F1} м",style);
        if(plane.WingStall)
        {
            GUI.backgroundColor = Color.red;
            GUI.Box(new Rect(Screen.width/2-120,24,240,40),"СРЫВ   •   W + Shift");
            GUI.backgroundColor = Color.white;
        }
    }
}
