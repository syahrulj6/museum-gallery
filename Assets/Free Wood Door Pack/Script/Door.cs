using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DoorScript
{
    [RequireComponent(typeof(AudioSource))]
    public class Door : MonoBehaviour
    {
        [Header("Door")]
        public bool open = false;
        public float smooth = 2f;
        public float doorOpenAngle = -90f;
        public float doorCloseAngle = 0f;

        [Header("Audio")]
        public AudioClip openDoor;

        [Header("Scene")]
        public string sceneToLoad = "Museum2";
        public float loadDelay = 1.5f;

        private AudioSource audioSource;
        private bool loadingScene = false;

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }

        void Update()
        {
            float targetAngle = open ? doorOpenAngle : doorCloseAngle;

            Quaternion targetRotation =
                Quaternion.Euler(0, targetAngle, 0);

            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                targetRotation,
                Time.deltaTime * smooth);
        }

        public void OpenDoor()
        {
            // Prevent opening multiple times
            if (loadingScene)
                return;

            loadingScene = true;
            open = true;

            if (audioSource != null && openDoor != null)
            {
                audioSource.clip = openDoor;
                audioSource.Play();
            }

            StartCoroutine(LoadSceneAfterDelay());
        }

        IEnumerator LoadSceneAfterDelay()
        {
            yield return new WaitForSeconds(loadDelay);

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}