
using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip walkSound;
    public AudioClip runSound;
    public AudioClip jumpSound;
    public AudioClip attackSound;

    public void PlayWalk()
    {
        audioSource.PlayOneShot(walkSound);
    }

    public void PlayRun()
    {
        audioSource.PlayOneShot(runSound);
    }

    public void PlayJump()
    {
        audioSource.PlayOneShot(jumpSound);
    }

    public void PlayAttack()
    {
        audioSource.PlayOneShot(attackSound);
    }
}
