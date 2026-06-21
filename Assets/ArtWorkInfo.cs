using UnityEngine;

public class ArtworkInfo : MonoBehaviour
{
    [Header("Artwork Information")]
    public string artworkTitle;

    [TextArea(5, 10)]
    public string artworkDescription;

    [Header("Artwork Image")]
    public Sprite artworkImage;

    [Header("Audio")]
    public AudioClip artworkAudio;
}