using UnityEngine;

public class SoundController : MonoBehaviour
{
    public AudioSource popSound;
    public AudioSource meowSound;

    public void playPopSound()
    {
        popSound.Play();
    }

    public void playMeowSound()
    {
        meowSound.Play();
    }
}
