using UnityEngine;
using UnityEngine.Video; //시험문제로도 나오니까 꼭 기억, video 콘텐츠 필수 요소

public class VideoFrame : MonoBehaviour
{
    VideoPlayer vp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //비디오 가져와서 정지시키기
        //객체.stop() >> 시작하자마자 영상이 재생되지 않도록 제한하기 위해서 사용
        //VideoFrame > VIdeoClip 을 멈추기 위해서는 VideoPlayer를 멈춰야 한다.
        vp = GetComponent<VideoPlayer>();
        vp.Stop();
        

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.S))
        {
            vp.Stop();
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            if(vp.isPlaying)
            {
                vp.Pause();
            }
            else
            {
                vp.Play();
            }
        }
    }
    public void CheckVideoFrame (bool Checker)
    {
        if(Checker)
        {
            if(!vp.isPlaying)
            {
                vp.Play();
            }
        }
        else
        {
            vp.Stop();
        }
    }
}
