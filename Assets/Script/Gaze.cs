using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Gaze : MonoBehaviour
{
    public Transform uiCanvas;
    public Image gazeImg;
    Vector3 defaultScale;
    public float uiCanvasVal = 1f;

    //시선
    bool isHitObj;
    GameObject preHitObj;
    GameObject curHitObj;
    float curgazeTime = 0f;
    public float gazeChargeTime=3f;
    public Video360Player vp360;  //script명 video360play 자체를 참조할 수 있음. why? 스크립트 자체가 public class 이기 때문에

    // Start is called before the first frame update
    void Start()
    {
        curgazeTime = 0f;
        defaultScale = uiCanvas.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = transform.TransformPoint(Vector3.forward);
        Ray ray = new Ray(transform.position, direction);
        RaycastHit hitinfo;
        if(Physics.Raycast(ray, out hitinfo))
        {
            uiCanvas.localScale = defaultScale * uiCanvasVal * hitinfo.distance;
            uiCanvas.position = transform.forward* hitinfo.distance;
            if(hitinfo.transform.tag=="GazeObj")
            {
                isHitObj=true;
            }
            curHitObj=hitinfo.transform.gameObject;
        }
        else
        {
            uiCanvas.localScale = defaultScale * uiCanvasVal;
            uiCanvas.position = transform.position + direction;
        }
        uiCanvas.forward = transform.forward * -1;

        if(isHitObj)
        {
            if(curHitObj == preHitObj)
            {
                curgazeTime += Time.deltaTime;
            }
            else
            {
                preHitObj = curHitObj;
            }

            HitObjChecker(curHitObj , true);             
        }
        else
        {
            if(preHitObj != null)
            {
                HitObjChecker(preHitObj,false);
                preHitObj=null;
            }
            curgazeTime=0;
        }

        curgazeTime=Mathf.Clamp(curgazeTime,0,gazeChargeTime);
        gazeImg.fillAmount = curgazeTime/gazeChargeTime;
        isHitObj = false;
        curHitObj = null;
    }

    void HitObjChecker(GameObject hitObj,bool isActive)
    {
        if(hitObj.GetComponent<VideoPlayer>())
        {
            if(isActive)
            {
                hitObj.GetComponent<VideoFrame>().CheckVideoFrame(true);
            }
            else
            {
                hitObj.GetComponent<VideoFrame>().CheckVideoFrame(false);
            }

            if(gazeImg.fillAmount>=1)
            {
                vp360.SetVideoPlay(hitObj.transform.GetSiblingIndex());
            }
            
        } 
    }
}
