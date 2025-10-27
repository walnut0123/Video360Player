using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class Video360Player : MonoBehaviour
{

    VideoPlayer vp;
    public VideoClip[] vclist;
    int curVCidx=0;
    // Start is called before the first frame update
    void Start()
    {
        vp=GetComponent<VideoPlayer>();
        vp.clip=vclist[0];
        vp.Stop();

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftBracket))
        {
            curVCidx = (curVCidx - 1 + vclist.Length) % vclist.Length;
            SetVideoPlay(curVCidx);
            
        }
        if(Input.GetKeyDown(KeyCode.RightBracket))
        {
            curVCidx = (curVCidx + 1) % vclist.Length;
            SetVideoPlay(curVCidx);
        }
        vp.Play();
        //[] 키로 통제.
    }
    public void SetVideoPlay(int idxVideo)
    {
        if(curVCidx != idxVideo)
        {
            idxVideo = idxVideo % vclist.Length;
            vp.Stop();
            vp.clip = vclist[idxVideo];
            curVCidx = idxVideo;
            vp.Play();
        }
        
    }
}
