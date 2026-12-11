using UnityEngine;

// Add this component to an empty GameObject in a Unity 3D scene.
// A complete small playable prototype is generated automatically.
public class GrannyPrototypeGame : MonoBehaviour
{
    CharacterController player;
    Transform granny;
    Camera cam;
    float yaw, pitch;
    int keys;
    bool lost, won;
    Vector2 move;

    void Start()
    {
        Application.targetFrameRate = 60;
        RenderSettings.ambientLight = new Color(.23f,.20f,.16f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(.06f,.045f,.03f); RenderSettings.fogDensity=.018f;
        Cube("Wood floor",new Vector3(0,-.15f,0),new Vector3(16,.3f,20),new Color(.28f,.14f,.065f));
        Cube("Back wall",new Vector3(0,2,10),new Vector3(16,4,.3f),new Color(.22f,.20f,.18f));
        Cube("Left wall",new Vector3(-8,2,0),new Vector3(.3f,4,20),new Color(.2f,.18f,.16f));
        Cube("Right wall",new Vector3(8,2,0),new Vector3(.3f,4,20),new Color(.2f,.18f,.16f));
        Cube("Front wall L",new Vector3(-5,2,-10),new Vector3(6,4,.3f),Color.gray);
        Cube("Front wall R",new Vector3(5,2,-10),new Vector3(6,4,.3f),Color.gray);
        Cube("Ceiling",new Vector3(0,4.1f,0),new Vector3(16,.2f,20),new Color(.1f,.09f,.08f));
        Cube("Exit door",new Vector3(0,1.5f,-9.8f),new Vector3(3,3,.2f),new Color(.16f,.07f,.03f));
        for(int z=-8;z<10;z+=2) Cube("Plank seam",new Vector3(0,.012f,z),new Vector3(15,.01f,.025f),new Color(.09f,.045f,.02f));
        Light l=new GameObject("Yellow lamp").AddComponent<Light>(); l.type=LightType.Point; l.color=new Color(1,.65f,.28f); l.intensity=3; l.range=14; l.transform.position=new Vector3(0,3.6f,0);
        GameObject p=new GameObject("Player"); p.transform.position=new Vector3(0,0,-6);
        player=p.AddComponent<CharacterController>(); player.height=1.8f; player.radius=.32f; player.center=Vector3.up*.9f;
        GameObject c=new GameObject("Camera"); c.transform.SetParent(p.transform); c.transform.localPosition=Vector3.up*1.6f; cam=c.AddComponent<Camera>(); cam.fieldOfView=75; c.AddComponent<AudioListener>();
        granny=new GameObject("Granny").transform; granny.position=new Vector3(2,0,4);
        Part("Grey dress",new Vector3(0,.85f,0),new Vector3(.9f,1.5f,.6f),new Color(.38f,.38f,.36f),PrimitiveType.Capsule);
        Part("Head",new Vector3(0,1.85f,0),new Vector3(.6f,.65f,.55f),new Color(.72f,.64f,.57f),PrimitiveType.Sphere);
        Part("Eye L",new Vector3(-.14f,1.95f,.25f),Vector3.one*.07f,Color.black,PrimitiveType.Sphere);
        Part("Eye R",new Vector3(.14f,1.95f,.25f),Vector3.one*.07f,Color.black,PrimitiveType.Sphere);
        Part("Walking stick",new Vector3(.5f,.7f,.1f),new Vector3(.1f,1.25f,.1f),new Color(.12f,.06f,.025f),PrimitiveType.Cylinder);
        GameObject k=GameObject.CreatePrimitive(PrimitiveType.Cube); k.name="Key"; k.transform.position=new Vector3(-4,.6f,2); k.transform.localScale=new Vector3(.2f,.08f,.4f); k.GetComponent<Renderer>().material.color=Color.yellow;
    }
    void Part(string n,Vector3 pos,Vector3 scale,Color color,PrimitiveType type){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(granny);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().material.color=color;Destroy(o.GetComponent<Collider>());}
    void Cube(string n,Vector3 pos,Vector3 scale,Color color){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.position=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().material.color=color;}
    void Update(){
        if(lost||won)return;
        move=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
        if(Input.touchCount>0) for(int i=0;i<Input.touchCount;i++){Touch t=Input.GetTouch(i);if(t.position.x<Screen.width*.48f){Vector2 v=t.position-new Vector2(Screen.width*.2f,Screen.height*.2f);move=new Vector2(Mathf.Clamp(v.x/110,-1,1),Mathf.Clamp(v.y/110,-1,1));}else if(t.phase==TouchPhase.Moved){yaw+=t.deltaPosition.x*.12f;pitch=Mathf.Clamp(pitch-t.deltaPosition.y*.12f,-65,65);}}
        if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*3;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*3,-65,65);}
        player.transform.rotation=Quaternion.Euler(0,yaw,0);cam.transform.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 v=(player.transform.right*move.x+player.transform.forward*move.y);if(v.sqrMagnitude>1)v.Normalize();player.Move((v*3.2f+Vector3.down*2)*Time.deltaTime);
        Vector3 target=player.transform.position;target.y=0;Vector3 d=target-granny.position;d.y=0;if(d.magnitude>.2f){granny.rotation=Quaternion.Slerp(granny.rotation,Quaternion.LookRotation(d),Time.deltaTime*3);granny.position+=d.normalized*1.5f*Time.deltaTime;}
        GameObject key=GameObject.Find("Key");if(key&&Vector3.Distance(player.transform.position,key.transform.position)<1.5f&&(Input.GetKeyDown(KeyCode.E)||Tap())){keys=1;Destroy(key);}
        if(keys==1&&Vector3.Distance(player.transform.position,new Vector3(0,0,-9.5f))<2&&(Input.GetKeyDown(KeyCode.E)||Tap()))won=true;
        if(Vector3.Distance(player.transform.position,granny.position)<.8f)lost=true;
    }
    bool Tap(){return Input.touchCount>0&&Input.GetTouch(0).phase==TouchPhase.Began;}
    void OnGUI(){GUIStyle s=new GUIStyle(GUI.skin.label);s.fontSize=Mathf.Max(18,Screen.width/38);s.normal.textColor=Color.white;GUI.Label(new Rect(15,12,Screen.width-20,45),"المفتاح: "+keys+" | اجمع المفتاح وافتح باب الخروج",s);GUI.Label(new Rect(15,Screen.height-55,Screen.width-20,45),"يسار الشاشة للحركة • يمين الشاشة للنظر • E للتفاعل",s);if(lost)GUI.Label(new Rect(Screen.width/2-100,Screen.height/2,300,60),"انتهت اللعبة!",s);if(won)GUI.Label(new Rect(Screen.width/2-100,Screen.height/2,300,60),"نجحت في الهروب!",s);}
}