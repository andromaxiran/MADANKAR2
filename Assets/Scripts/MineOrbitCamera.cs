using UnityEngine;

public class MineOrbitCamera : MonoBehaviour
{
    public float distance=29f, minDistance=12f, maxDistance=55f, sensitivity=.22f;
    float yaw=35f, pitch=28f;
    Vector2 last;
    void LateUpdate()
    {
        if(Input.touchCount==1)
        {
            var t=Input.GetTouch(0);
            if(t.phase==TouchPhase.Moved){yaw+=t.deltaPosition.x*sensitivity;pitch-=t.deltaPosition.y*sensitivity;pitch=Mathf.Clamp(pitch,8,75);}
        }
        else if(Input.touchCount>=2)
        {
            var a=Input.GetTouch(0);var b=Input.GetTouch(1);
            float delta=(a.position-b.position).magnitude-(a.position-a.deltaPosition-b.position+b.deltaPosition).magnitude;
            distance=Mathf.Clamp(distance-delta*.025f,minDistance,maxDistance);
        }
        else
        {
            if(Input.GetMouseButtonDown(0))last=Input.mousePosition;
            if(Input.GetMouseButton(0)){Vector2 p=Input.mousePosition;Vector2 d=p-last;yaw+=d.x*sensitivity;pitch-=d.y*sensitivity;pitch=Mathf.Clamp(pitch,8,75);last=p;}
            distance=Mathf.Clamp(distance-Input.mouseScrollDelta.y*2,minDistance,maxDistance);
        }
        var target=new Vector3(0,1,0);
        var rot=Quaternion.Euler(pitch,yaw,0);
        transform.position=target+rot*new Vector3(0,0,-distance);
        transform.rotation=rot;
    }
}
