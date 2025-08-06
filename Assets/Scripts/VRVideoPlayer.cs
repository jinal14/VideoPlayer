using UnityEngine;
using UnityEngine.Video;

public class VRVideoPlayer : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        string videoPath = System.IO.Path.Combine(Application.streamingAssetsPath, "180Video1.mp4");
        videoPlayer.url = videoPath;
        videoPlayer.Play();
    }
}
