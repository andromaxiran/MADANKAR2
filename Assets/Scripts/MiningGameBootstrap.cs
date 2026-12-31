using UnityEngine;
using UnityEngine.UI;

public class MiningGameBootstrap : MonoBehaviour
{
    public static MiningGameBootstrap Instance;
    public int ore = 0;
    public int cash = 12000;
    public int truckLoad = 0;
    Text status;
    Text objective;
    Transform orePile;
    Transform excavatorBucket;
    bool loaded;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        BuildWorld();
        BuildVehicles();
        BuildUI();
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(17, 15, -22);
            cam.transform.LookAt(new Vector3(0, 1, 0));
            cam.gameObject.AddComponent<MineOrbitCamera>();
        }
    }

    Material Mat(Color c, float metallic = 0f)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        m.color = c; m.SetFloat("_Metallic", metallic); return m;
    }

    GameObject Cube(string n, Vector3 p, Vector3 s, Material m, Transform parent = null)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = n; g.transform.SetParent(parent); g.transform.position = p; g.transform.localScale = s;
        g.GetComponent<Renderer>().material = m; return g;
    }

    void BuildWorld()
    {
        var dirt = Mat(new Color(.43f,.29f,.17f));
        var rock = Mat(new Color(.34f,.31f,.28f));
        var copper = Mat(new Color(.12f,.48f,.38f), .35f);
        var sand = Mat(new Color(.68f,.49f,.29f));
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Mine floor"; ground.transform.localScale = new Vector3(9,1,9);
        ground.GetComponent<Renderer>().material = dirt;
        for(int i=0;i<18;i++)
        {
            float a=i*Mathf.PI*2/18f;
            var b=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            b.name="Mine ridge rock"; b.transform.position=new Vector3(Mathf.Cos(a)*34, 3+Random.Range(0,5), Mathf.Sin(a)*34);
            b.transform.localScale=new Vector3(Random.Range(8,14),Random.Range(7,13),Random.Range(8,14));
            b.GetComponent<Renderer>().material=rock;
        }
        for(int i=0;i<7;i++)
        {
            var layer=Cube("Geological bench "+i,new Vector3(0,-.2f+i*.18f,13+i*1.5f),new Vector3(26,.12f,1.2f),i%2==0?sand:rock);
        }
        orePile=new GameObject("Copper ore stockpile").transform;
        orePile.position=new Vector3(-5,0,5);
        for(int i=0;i<22;i++)
        {
            var r=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            r.name="Copper ore"; r.transform.SetParent(orePile);
            r.transform.localPosition=new Vector3(Random.Range(-2f,2f),Random.Range(.1f,1.1f),Random.Range(-1.7f,1.7f));
            r.transform.localScale=Vector3.one*Random.Range(.5f,1.1f);
            r.GetComponent<Renderer>().material=copper;
        }
        Cube("Haul road",new Vector3(9,.02f,-2),new Vector3(35,.08f,5),sand);
        RenderSettings.ambientLight=new Color(.62f,.62f,.62f);
        var sun=new GameObject("Mine sunlight").AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=1.25f; sun.transform.rotation=Quaternion.Euler(48,-35,0);
    }

    void BuildVehicles()
    {
        var yellow=Mat(new Color(.95f,.58f,.06f),.25f);
        var dark=Mat(new Color(.12f,.13f,.14f),.2f);
        var glass=Mat(new Color(.16f,.32f,.38f),.5f);
        var ex=new GameObject("3D Excavator"); ex.transform.position=new Vector3(-7,0,-3);
        Cube("Excavator tracks",new Vector3(-7,.55f,-3),new Vector3(3.3f,.7f,1.5f),dark,ex.transform);
        Cube("Excavator body",new Vector3(-7,1.25f,-3),new Vector3(2.1f,1.1f,1.7f),yellow,ex.transform);
        Cube("Cab",new Vector3(-7.1f,2.1f,-3),new Vector3(1,1,.95f),glass,ex.transform);
        var arm=Cube("Boom",new Vector3(-5.5f,2.5f,-3),new Vector3(3.1f,.32f,.38f),yellow,ex.transform);
        arm.transform.rotation=Quaternion.Euler(0,0,-28);
        var stick=Cube("Dipper",new Vector3(-4.25f,1.7f,-3),new Vector3(.3f,2.1f,.35f),yellow,ex.transform);
        stick.transform.rotation=Quaternion.Euler(0,0,25);
        var bucket=Cube("Bucket",new Vector3(-3.8f,.8f,-3),new Vector3(.85f,.5f,.7f),dark,ex.transform);
        excavatorBucket=bucket.transform;

        var truck=new GameObject("3D Mining Haul Truck"); truck.transform.position=new Vector3(8,0,-2);
        Cube("Truck chassis",new Vector3(8,.9f,-2),new Vector3(4.5f,.6f,2.2f),dark,truck.transform);
        Cube("Truck cab",new Vector3(9.7f,1.8f,-2),new Vector3(1.25f,1.6f,1.8f),yellow,truck.transform);
        Cube("Truck windshield",new Vector3(9.7f,2.05f,-1.05f),new Vector3(.9f,.75f,.08f),glass,truck.transform);
        var bed=Cube("Dump bed",new Vector3(7.3f,1.75f,-2),new Vector3(2.5f,1.1f,2),yellow,truck.transform);
        for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
        {
            var w=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            w.name="Truck tire"; w.transform.position=new Vector3(8+x*1.55f,.55f,-2+z*1.08f);
            w.transform.localScale=new Vector3(.55f,.35f,.55f); w.transform.rotation=Quaternion.Euler(90,0,0);
            w.GetComponent<Renderer>().material=dark;
        }
    }

    void BuildUI()
    {
        var canvasGO=new GameObject("Persian HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvasGO.GetComponent<CanvasScaler>().uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.GetComponent<CanvasScaler>().referenceResolution=new Vector2(1920,1080);
        var panel=new GameObject("Top panel",typeof(Image)); panel.transform.SetParent(canvas.transform,false);
        var pr=panel.GetComponent<RectTransform>(); pr.anchorMin=new Vector2(0,1); pr.anchorMax=new Vector2(1,1); pr.pivot=new Vector2(.5f,1); pr.sizeDelta=new Vector2(0,125);
        panel.GetComponent<Image>().color=new Color(.04f,.07f,.08f,.88f);
        status=MakeText(canvas.transform,"معدنکار ۲  |  سرمایه: "+cash+"  |  سنگ مس: "+ore,new Vector2(.5f,1),new Vector2(0,-35),34);
        objective=MakeText(canvas.transform,"مأموریت: سنگ مس را استخراج و به دامپتراک منتقل کن",new Vector2(.5f,1),new Vector2(0,-85),25);
        MakeButton(canvas.transform,"استخراج سنگ",new Vector2(.83f,.13f),()=>Mine());
        MakeButton(canvas.transform,"بارگیری دامپتراک",new Vector2(.65f,.13f),()=>LoadTruck());
        MakeButton(canvas.transform,"فروش محموله",new Vector2(.47f,.13f),()=>Sell());
        MakeButton(canvas.transform,"راهنما",new Vector2(.12f,.13f),()=>{ objective.text="با چرخاندن دوربین معدن را بررسی کن؛ استخراج، بارگیری و فروش را انجام بده."; });
    }

    Text MakeText(Transform parent,string value,Vector2 anchor,Vector2 pos,int size)
    {
        var go=new GameObject("Persian text",typeof(Text)); go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>(); rt.anchorMin=anchor;rt.anchorMax=anchor;rt.pivot=new Vector2(.5f,1);rt.anchoredPosition=pos;rt.sizeDelta=new Vector2(1500,60);
        var t=go.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=size;t.alignment=TextAnchor.MiddleCenter;t.color=Color.white;return t;
    }

    void MakeButton(Transform parent,string label,Vector2 anchor,UnityEngine.Events.UnityAction action)
    {
        var go=new GameObject(label,typeof(Image),typeof(Button));go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.sizeDelta=new Vector2(270,78);
        go.GetComponent<Image>().color=new Color(.72f,.38f,.08f,.96f);
        go.GetComponent<Button>().onClick.AddListener(action);
        var t=MakeText(go.transform,label,new Vector2(.5f,.5f),Vector2.zero,24);t.rectTransform.sizeDelta=new Vector2(260,70);
    }

    void Mine()
    {
        if(ore>=100){objective.text="ظرفیت استخراج این مرحله تکمیل شده است.";return;}
        ore+=10;
        if(orePile!=null && orePile.childCount>0) Destroy(orePile.GetChild(orePile.childCount-1).gameObject);
        status.text="معدنکار ۲  |  سرمایه: "+cash+"  |  سنگ مس: "+ore;
        objective.text="۱۰ واحد سنگ مس استخراج شد. حالا دامپتراک را بارگیری کن.";
    }
    void LoadTruck()
    {
        if(ore==0){objective.text="ابتدا سنگ مس استخراج کن.";return;}
        truckLoad+=ore;ore=0;
        status.text="معدنکار ۲  |  سرمایه: "+cash+"  |  بار دامپتراک: "+truckLoad;
        objective.text="دامپتراک بارگیری شد. محموله را بفروش.";
    }
    void Sell()
    {
        if(truckLoad==0){objective.text="دامپتراک خالی است.";return;}
        cash+=truckLoad*180;truckLoad=0;
        status.text="معدنکار ۲  |  سرمایه: "+cash+"  |  سنگ مس: "+ore;
        objective.text="محموله فروخته شد؛ درآمد به حساب معدن اضافه شد.";
    }
}
