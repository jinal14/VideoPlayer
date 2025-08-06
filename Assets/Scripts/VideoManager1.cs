using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoManager1 : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject backButton;
    public GameObject videoScreen; // Quad or sphere for 180° video
    public VideoPlayer videoPlayer;

    public VideoClip threesixteeClip;
    public VideoClip[] clips;
    public RenderTexture normal, ThreeSixtee;

    public GameObject img;

    private int currentVideoIndex;
    private float timer;
    public LayerMask layermask;

    private bool checkExit = true;
    private bool playing;

    bool skyboxPlaying = false;

    public MeshRenderer quadMesh;

    public Text text;
    public GameObject[] videoPlayButtons;
    public GameObject[] playPauseButtons;

    public GameObject[] extraObjects;

    public Camera mainCam;

    public GameObject menuButtonsPanel; // ✅ Added: panel holding the 4 menu buttons

    private void Start()
    {
        videoPlayer.playOnAwake = false;
       // text.text = "Play 360" + "\u00B0";
    }

    public void DisableForThreeSixtee()
    {
        quadMesh.enabled = false;
        videoPlayer.targetTexture = ThreeSixtee;
        mainCam.clearFlags = CameraClearFlags.Skybox;

        for (int i = 0; i < extraObjects.Length; i++)
        {
            extraObjects[i].SetActive(false);
        }
    }

    public void EnableForThreeSictee()
    {
        quadMesh.enabled = true;
        mainCam.clearFlags = CameraClearFlags.SolidColor;
        mainCam.backgroundColor = Color.black;
        videoPlayer.targetTexture = normal;
        for (int i = 0; i < extraObjects.Length; i++)
        {
            extraObjects[i].SetActive(true);
        }
    }

    public void DisableButtons()
    {
        for (int i = 0; i < videoPlayButtons.Length; i++)
        {
            videoPlayButtons[i].SetActive(false);
        }

        /*for (int i = 0; i < playPauseButtons.Length; i++)
        {
            playPauseButtons[i].SetActive(true);
        }*/
    }

    public void EnableButtons()
    {
        Debug.Log("EnabledButtons");
        for (int i = 0; i < videoPlayButtons.Length; i++)
        {
            videoPlayButtons[i].SetActive(true);
        }

        /*for (int i = 0; i < playPauseButtons.Length; i++)
        {
            playPauseButtons[i].SetActive(false);
        }*/

        /*if (skyboxPlaying)
        {
            EnableForThreeSictee();
            skyboxPlaying = false;
        }*/
    }

    private void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100))
        {
            if (hit.collider.CompareTag("Finish") && checkExit)
            {
                img.SetActive(true);
                timer += Time.deltaTime;

                if (timer >= 2f)
                {
                    hit.collider.GetComponent<Button>().onClick.Invoke();
                    playing = true;
                    checkExit = false;
                }
            }

        }
        else
        {
            playing = false;
            timer = 0;
            img.SetActive(false);
            if (!checkExit)
            {
                checkExit = true;
            }
        }
    }

    public void Pause()
    {
        videoPlayer.Pause();
    }

    public void Play()
    {
        videoPlayer.Play();
    }

    public void PlayVideo(int index)
    {
        //img.SetActive(false);
        DisableButtons();
        //menuButtonsPanel.SetActive(false); // ✅ Added: Hide 4-button panel
        currentVideoIndex = index;
        videoScreen.SetActive(true);
        videoPlayer.Stop();

        videoPlayer.targetTexture = normal;
        videoPlayer.clip = clips[currentVideoIndex];
        videoPlayer.Play();
        

        menuPanel.SetActive(false);
        backButton.SetActive(true);
    }

    public void GoBackToMenu()
    {
        EnableButtons();
        videoPlayer.Stop();
        videoScreen.SetActive(false);
        menuPanel.SetActive(true);
        backButton.SetActive(false);
        menuButtonsPanel.SetActive(true); // ✅ Added: Show 4-button panel again
    }
}
