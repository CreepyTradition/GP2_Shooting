using UnityEngine;
using UnityEngine.InputSystem;

public class PlyerFootsteps : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip moveSound;

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1;
            if (Keyboard.current.sKey.isPressed) input.y -= 1;
            if (Keyboard.current.aKey.isPressed) input.x -= 1;
            if (Keyboard.current.dKey.isPressed) input.x += 1;
        }

        bool isMoving = input != Vector2.zero;

        if (isMoving)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.clip = moveSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}
