using UnityEngine;
using UnityEngine.Video;

public class VideoManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    [Header("Video URLs")]
    public string defaultVideoURL;
    [TextArea(1, 3)] public string[] videoURLs = new string[5];

    [Header("UI References")]
    public GameObject menuCanvas;   // Canvas with menu buttons
    public GameObject backButton;   // Back button

    private void Start()
    {
        // Play default video at start
        PlayDefaultVideo();

        // Show menu, hide back button
        if (menuCanvas != null)
            menuCanvas.SetActive(true);
        if (backButton != null)
            backButton.SetActive(false);
    }

    public void PlayDefaultVideo()
    {
        videoPlayer.Stop();
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = defaultVideoURL;
        videoPlayer.prepareCompleted -= OnPrepared;
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.Prepare();

        // Show menu, hide back button
        if (menuCanvas != null)
            menuCanvas.SetActive(true);
        if (backButton != null)
            backButton.SetActive(false);
    }

    public void PlayVideoByIndex(int index)
    {
        if (index >= 0 && index < videoURLs.Length)
        {
            videoPlayer.Stop();
            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = videoURLs[index];
            videoPlayer.prepareCompleted -= OnPrepared;
            videoPlayer.prepareCompleted += OnPrepared;
            videoPlayer.Prepare();

            // Hide menu, show back button
            if (menuCanvas != null)
                menuCanvas.SetActive(false);
            if (backButton != null)
                backButton.SetActive(true);
        }
    }

    private void OnPrepared(VideoPlayer vp)
    {
        vp.Play();
    }

    public void BackToMenu()
    {
        // Stop current video and go back to default one
        PlayDefaultVideo();
    }
}
