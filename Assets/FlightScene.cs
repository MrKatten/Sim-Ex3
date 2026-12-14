using UnityEngine;

using UnityEngine.InputSystem;


public class FlightScene : MonoBehaviour
{
    static Material Paint(string name, string hex)
    {
        var m = new Material(Shader.Find("Standard")) { name = name };
        ColorUtility.TryParseHtmlString("#"+hex,out Color color);
        m.color = color;
#if UNITY_EDITOR
        if (!Application.isPlaying)
            UnityEditor.AssetDatabase.CreateAsset(m,"Assets/Finish/"+name+".mat");
#endif
        return m;
    }

    static Transform Part(Transform parent,string name,Material mat,float x,float y,float z,
        float w,float h,float d,PrimitiveType type=PrimitiveType.Cube)
    {
        var g = GameObject.CreatePrimitive(type);
        g.name = name;
        var col = g.GetComponent<Collider>();
        col.enabled = false;
        if (Application.isPlaying) Object.Destroy(col);
        else Object.DestroyImmediate(col);
        g.GetComponent<Renderer>().sharedMaterial = mat;
        g.transform.SetParent(parent,false);
        g.transform.localPosition = new Vector3(x,y,z);
        g.transform.localScale = new Vector3(w,h,d);
        return g.transform;
    }

    static AeroSurface Surface(Transform plane,string name,Vector3 point,float area,
        float zero,float deflection,float stall=15)
    {
        var t = new GameObject(name).transform;
        t.SetParent(plane,false);
        t.localPosition = point;
        var a = t.gameObject.AddComponent<AeroSurface>();
        a.area = area;
        a.zeroLift = zero;
        a.maxDeflection = deflection;
        a.stallAngle = stall;
        return a;
    }

    // Combine faceted scenery by material, keeping the flight model independent.
    class Batch
    {
        readonly System.Collections.Generic.List<Vector3> points = new System.Collections.Generic.List<Vector3>();
        public void Tri(Vector3 a, Vector3 b, Vector3 c)
        {
            points.Add(a); points.Add(b); points.Add(c);
        }
        public void Cone(Vector3 p,float radius,float height,int sides)
        {
            for(int i=0;i<sides;i++)
            {
                float a = 2*Mathf.PI*i/sides, b = 2*Mathf.PI*(i+1)/sides;
                Tri(p+radius*new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)),p+height*Vector3.up,
                    p+radius*new Vector3(Mathf.Cos(b),0,Mathf.Sin(b)));
            }
        }
        public void Finish(Transform parent,Material mat)
        {
            var obj = new GameObject(mat.name);
            obj.transform.SetParent(parent,false);
            var mesh = new Mesh {name=mat.name, indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            mesh.SetVertices(points);
            int[] ids = new int[points.Count];
            for(int i=0;i<ids.Length;i++) ids[i]=i;
            mesh.triangles=ids;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
#if UNITY_EDITOR
            if (!Application.isPlaying)
                UnityEditor.AssetDatabase.CreateAsset(mesh,"Assets/Finish/"+mat.name+"Mesh.asset");
#endif
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
    }

    static void Valley(Transform land,Material white,Material orange,Material blue,Material glass)
    {
        var rng = new System.Random(33);
        float R(float min,float max) => Mathf.Lerp(min,max,(float)rng.NextDouble());
        var rock=new Batch(); var snow=new Batch(); var hills=new Batch();
        var fir=new Batch(); var pine=new Batch();
        for(int i=0;i<44;i++)
        {
            float angle=i*2.4f, radius=R(980,1790);
            var center=new Vector3(Mathf.Cos(angle)*radius,-6,Mathf.Sin(angle)*radius);
            float h=R(245,620), width=R(370,650);
            var peak=center+new Vector3(R(-90,90),h,R(-90,90));
            var foot=new Vector3[10]; var cap=new Vector3[10];
            for(int k=0;k<10;k++)
            {
                float a=k*Mathf.PI/5;
                foot[k]=center+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*width*R(.75f,1.15f);
                cap[k]=Vector3.Lerp(foot[k],peak,R(.55f,.86f));
            }
            for(int k=0;k<10;k++)
            {
                int n=(k+1)%10;
                rock.Tri(foot[k],cap[k],foot[n]);
                rock.Tri(foot[n],cap[k],cap[n]);
                snow.Tri(cap[k],peak,cap[n]);
            }
        }
        for(int i=0;i<55;i++)
        {
            float a=R(0,6.284f);
            hills.Cone(new Vector3(780*Mathf.Cos(a),-2,900*Mathf.Sin(a)),R(125,260),R(50,165),9);
        }
        var lake=new Batch(); var beach=new Batch();
        Vector3 Shore(int i,float scale,float y)
        {
            float a=i*Mathf.PI/64;
            float r=scale*(1+.072f*Mathf.Sin(5*a)+.035f*Mathf.Cos(9*a));
            return new Vector3(340+265*r*Mathf.Cos(a),y,85+500*r*Mathf.Sin(a));
        }
        for(int i=0;i<128;i++)
        {
            lake.Tri(new Vector3(340,.025f,85),Shore(i+1,1,.025f),Shore(i,1,.025f));
            beach.Tri(new Vector3(340,0,85),Shore(i+1,1.025f,0),Shore(i,1.025f,0));
        }
        for(int i=0;i<3900;i++)
        {
            float x=R(-730,730),z=R(-800,800);
            if(Mathf.Abs(x)<52 || (x<0 && x>-140 && Mathf.Abs(z)<255)) continue;
            if(Mathf.Pow((x-340)/300,2)+Mathf.Pow((z-85)/570,2)<1) continue;
            if(Mathf.PerlinNoise(x*.009f+10,z*.009f+10)<.39f) continue;
            float h=R(5,19);
            var p=new Vector3(x,-.1f,z);
            var trees=i%2==0?fir:pine;
            trees.Cone(p,h*.25f,h*.73f,6);
            trees.Cone(p+Vector3.up*h*.33f,h*.19f,h*.67f,6);
        }
        lake.Finish(land,Paint("Lake","228FA9"));
        beach.Finish(land,Paint("Shore","DFC697"));
        fir.Finish(land,Paint("Fir","174943"));
        pine.Finish(land,Paint("Pine","31705B"));
        hills.Finish(land,Paint("Ridge","467764"));
        rock.Finish(land,Paint("Granite","65788F"));
        snow.Finish(land,Paint("Snow","F3FAFF"));
        var apron=Paint("Concrete","879596");
        Part(land,"Перрон",apron,-58,0,-80,88,.055f,185);
        for(int i=0;i<3;i++)
        {
            float z=-105+45*i;
            Part(land,"Ангар",white,-75,5,z,34,10,32);
            Part(land,"Ворота",blue,-57.9f,4,z,.3f,8,26);
            for(int j=-1;j<=1;j+=2)
                Part(land,"Крыша",blue,-75,11.8f,z+j*8,36,.65f,17.8f).Rotate(j*13,0,0);
            for(int j=-3;j<=3;j++)
                Part(land,"Окна",glass,-57.7f,6,z+j*3.5f,.2f,1.3f,3);
        }
        Part(land,"Башня",white,-43,9,-150,6,18,6);
        Part(land,"КДП",glass,-43,19,-150,10,4,10);
        Part(land,"Карниз",orange,-43,21.3f,-150,11,.7f,11);
        Part(land,"Антенна",white,-43,24,-150,.25f,6,.25f);
        Part(land,"Маяк",orange,-43,27,-150,1,1,1,PrimitiveType.Sphere);
        foreach(int side in new[]{-1,1})
        {
            Part(land,"Край ВПП",white,side*13,.05f,0,.24f,.025f,498);
            for(int j=-12;j<=12;j++)
                Part(land,"Огонь",orange,side*15,.28f,j*20,.48f,.55f,.48f);
            for(int j=0;j<5;j++)
                foreach(int end in new[]{-1,1})
                    Part(land,"Порог",white,side*(2+j*2),.052f,end*232,1.15f,.03f,18);
        }
    }

    void Awake() => Assemble();
    public void Assemble()
    {
        var input = Resources.Load<InputActionAsset>("Controls");
        if (!input) { Debug.LogError("Controls.inputactions missing"); return; }
        var blue = Paint("Cobalt","1251A2");
        var red = Paint("Tangerine","FF641B");
        var dark = Paint("Graphite","243343");
        var glass = Paint("Glass","112F48");
        var white = Paint("Ivory","F5FAFC");
        var ball = PrimitiveType.Sphere;
        var plane = new GameObject("Ан-2 • Алтай").transform;
        var go = plane.gameObject;
        go.SetActive(false);
        var rb = go.AddComponent<Rigidbody>();
        rb.mass = 500;
        rb.linearDamping = .025f;
        rb.angularDamping = .08f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        var hull = go.AddComponent<CapsuleCollider>();
        hull.direction = 2;
        hull.radius = 1.15f;
        hull.height = 10.1f;
        var friction = new PhysicsMaterial("Roll");
        friction.staticFriction = friction.dynamicFriction = .025f;
        friction.frictionCombine = PhysicsMaterialCombine.Minimum;
#if UNITY_EDITOR
        if (!Application.isPlaying)
            UnityEditor.AssetDatabase.CreateAsset(friction,"Assets/Finish/Roll.asset");
#endif
        var engine = go.AddComponent<PlaneEngine>();
        var flight = go.AddComponent<PlaneController>();
        flight.engine = engine;
        flight.controls = input;
        flight.left = Surface(plane,"Левая консоль",new Vector3(-4,0,.6f),10,-3,4);
        flight.right = Surface(plane,"Правая консоль",new Vector3(4,0,.6f),10,-3,4);
        flight.tail = Surface(plane,"Руль высоты",new Vector3(0,0,-5.3f),3.5f,.5f,19,24);
        flight.fin = Surface(plane,"Руль направления",new Vector3(0,1,-5.3f),2,0,10);
        flight.fin.transform.localRotation = Quaternion.Euler(0,0,90);
        var hud = go.AddComponent<PlaneHud>();
        hud.plane = flight;
        Part(plane,"Фюзеляж",white,0,0,0,2.38f,2.62f,10.8f,ball);
        Part(plane,"Хвостовая балка",blue,0,.24f,-3.6f,1.42f,1.44f,6.6f,ball);
        Part(plane,"Киль",blue,0,1,-5.7f,.24f,3.55f,2.1f,ball);
        Part(plane,"Стабилизатор",white,0,.42f,-5.5f,6.3f,.21f,2,ball);
        Part(plane,"Кабина",glass,0,1,2.45f,2.1f,1.6f,2.6f,ball);
        Part(plane,"Переплёт",blue,0,1,2.45f,.09f,1.65f,2.68f,ball);
        Part(plane,"Капот",blue,0,0,4,2.16f,.92f,2.16f,PrimitiveType.Cylinder).Rotate(90,0,0);
        Part(plane,"Двигатель",dark,0,0,4.93f,1.85f,1.85f,.2f,ball);
        Part(plane,"Полоса капота",red,0,0,4.7f,2.18f,.12f,2.18f,PrimitiveType.Cylinder).Rotate(90,0,0);
        Part(plane,"Гребень киля",red,0,2.43f,-5.7f,.28f,.61f,1.63f,ball);
        Part(plane,"Руль",white,0,1.35f,-6.27f,.26f,2.05f,.82f,ball);
        Part(plane,"Синий пояс",blue,0,-.26f,0,2.41f,.56f,10.5f,ball);
        Part(plane,"Мачта",dark,0,1.16f,-2.6f,.06f,1.15f,.06f).Rotate(-23,0,0);
        foreach(int side in new[]{-1,1})
        {
            Part(plane,"Обтекатель",blue,side*1.5f,-2,0,.68f,.78f,1.65f,ball);
            Part(plane,"Хвостовая метка",red,side*2.73f,.42f,-5.5f,.95f,.23f,1.22f,ball);
            Part(plane,"Расчалка",white,side*3.47f,.4f,.12f,.044f,5.47f,.044f).Rotate(0,0,-side*63);
        }
        var hub = new GameObject("Винт").transform;
        hub.SetParent(plane,false);
        hub.localPosition = new Vector3(0,0,5.15f);
        engine.propeller = hub;
        Part(hub,"Кок",white,0,0,0,.56f,.56f,.8f,ball);
        for(int i=0;i<2;i++)
            Part(hub,"Лопасти",dark,0,0,0,.28f,3.62f,.13f,ball).Rotate(0,0,45+i*90);
        for(int i=0;i<2;i++)
        {
            float height = i==0 ? 1.65f : -.83f;
            float span = i==0 ? 18 : 14;
            Part(plane,i==0?"Верхнее крыло":"Нижнее крыло",i==0?white:blue,0,height,1,span,.19f,2.5f);
            foreach(int s in new[]{-1,1})
            {
                Part(plane,"Полоса",blue,s*(span/2-1.6f),height,1,1.15f,.22f,2.53f);
                Part(plane,"Метка",red,s*(span/2-.53f),height,1,1.05f,.23f,2.54f);
                Part(plane,"Элерон",blue,s*(span/2-3),height,-.31f,4.9f,.14f,.38f);
                Part(plane,"Законцовка",red,s*span/2,height,1,1.6f,.2f,2.5f,ball);
            }
        }
        foreach(int s in new[]{-1,1})
        {
            for(int j=0;j<4;j++)
            {
                float z = 1.45f-j*.92f;
                Part(plane,"Иллюминатор",glass,s*(1.17f-.023f*z*z),.25f,z,.18f,.54f,.54f,ball);
            }
            foreach(float z in new[]{.1f,1.9f})
                Part(plane,"Стойка",dark,5.9f*s,.41f,z,.13f,2.5f,.14f);
            Part(plane,"Опора",dark,s,-1.45f,0,.15f,1.85f,.17f).Rotate(0,0,s*31);
            Part(plane,"Колесо",dark,1.5f*s,-2.2f,0,1.06f,.19f,1.06f,PrimitiveType.Cylinder).Rotate(0,0,90);
            Part(plane,"Ступица",white,1.7f*s,-2.2f,0,.08f,.52f,.52f,ball);
        }
        Part(plane,"Передняя стойка",dark,0,-1.6f,3.8f,.14f,1.52f,.14f);
        Part(plane,"Переднее колесо",dark,0,-2.35f,3.8f,.76f,.14f,.76f,PrimitiveType.Cylinder).Rotate(0,0,90);
        foreach(var center in new[]{new Vector3(-1.5f,-2.2f,0),new Vector3(1.5f,-2.2f,0),new Vector3(0,-2.35f,3.8f)})
        {
            var wheel = new GameObject("Контакт шасси").transform;
            wheel.SetParent(plane,false);
            wheel.localPosition = center;
            var sphere = wheel.gameObject.AddComponent<SphereCollider>();
            sphere.radius = center.z>0 ? .38f : .53f;
            sphere.sharedMaterial = friction;
        }
        plane.position = new Vector3(0,2.77f,-215);
        var land = new GameObject("Горная долина").transform;
        Part(land,"Луг",Paint("Grass","8BA965"),0,-.55f,0,16000,1,16000);
        var ground = land.gameObject.AddComponent<BoxCollider>();
        ground.size = new Vector3(16000,1,16000);
        ground.center = new Vector3(0,-.46f,0);
        ground.sharedMaterial = friction;
        Valley(land,white,red,blue,glass);
        Part(land,"Полоса",dark,0,.02f,0,28,.04f,500);
        for(int j=-12;j<=12;j++) Part(land,"Разметка",white,0,.06f,j*20,1,.04f,9);
        var sun = new GameObject("Солнце").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(31,-38,0);
        sun.color = new Color(1f,.91f,.77f);
        sun.intensity = 1.18f;
        sun.shadows = LightShadows.Soft;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.62f,.65f,.7f);
        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.gameObject.AddComponent<AudioListener>();
        cam.farClipPlane = 3600;
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.55f,.79f,.95f);
        cam.transform.position = plane.position + new Vector3(0,6,-23);
        cam.transform.LookAt(plane);
        hud.view = cam;
        RenderSettings.fog = true;
        RenderSettings.fogColor = cam.backgroundColor;
        RenderSettings.fogDensity = .00072f;
        go.SetActive(true);
    }
}
