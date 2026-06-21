using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using DoorScript;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Camera")]
    public Camera playerCamera;

    [Header("Interaction")]
    public float interactionDistance = 5f;

    public GameObject artworkInteractionText;
    public GameObject doorInteractionText;

    [Header("Info Panel")]
    public GameObject infoPanel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public Image artworkImage;

    [Header("Audio")]
    public AudioSource audioSource;

    private ArtworkInfo currentArtwork;
    private Door currentDoor;

    private bool panelOpen = false;

    // Used by PauseMenu to know if the artwork panel is open
    public bool IsPanelOpen => panelOpen;

    void Start()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        if (artworkInteractionText != null)
            artworkInteractionText.SetActive(false);

        if (doorInteractionText != null)
            doorInteractionText.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!panelOpen)
        {
            CheckInteraction();

            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (currentArtwork != null)
                {
                    OpenArtworkInfo();
                }
                else if (currentDoor != null)
                {
                    currentDoor.OpenDoor();
                }
            }
        }

        // Close artwork panel with ESC
        if (panelOpen &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ClosePanel();
        }
    }

    void CheckInteraction()
    {
        currentArtwork = null;
        currentDoor = null;

        if (artworkInteractionText != null)
            artworkInteractionText.SetActive(false);

        if (doorInteractionText != null)
            doorInteractionText.SetActive(false);

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            // Artwork
            ArtworkInfo artwork = hit.collider.GetComponent<ArtworkInfo>();

            if (artwork != null)
            {
                currentArtwork = artwork;

                if (artworkInteractionText != null)
                    artworkInteractionText.SetActive(true);

                return;
            }

            // Door (supports collider on child objects)
            Door door = hit.collider.GetComponentInParent<Door>();

            if (door == null)
                door = hit.collider.GetComponent<Door>();

            if (door != null)
            {
                currentDoor = door;

                if (doorInteractionText != null)
                    doorInteractionText.SetActive(true);

                return;
            }
        }
    }

    void OpenArtworkInfo()
    {
        if (currentArtwork == null)
            return;

        panelOpen = true;

        infoPanel.SetActive(true);

        titleText.text = currentArtwork.artworkTitle;
        descriptionText.text = currentArtwork.artworkDescription;
        artworkImage.sprite = currentArtwork.artworkImage;

        if (artworkInteractionText != null)
            artworkInteractionText.SetActive(false);

        if (doorInteractionText != null)
            doorInteractionText.SetActive(false);

        if (audioSource != null &&
            currentArtwork.artworkAudio != null)
        {
            audioSource.Stop();
            audioSource.clip = currentArtwork.artworkAudio;
            audioSource.Play();
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ClosePanel()
    {
        if (!panelOpen)
            return;

        panelOpen = false;

        infoPanel.SetActive(false);

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}