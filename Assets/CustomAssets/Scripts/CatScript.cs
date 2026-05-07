using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class CatScript : MonoBehaviour
{
    private int canFeed;
    [SerializeField] private SoundController soundController;

    public TMP_Text TriggerText;

    void Start()
    {
        canFeed = 0;
        TriggerText.text = " ";
    }

    IEnumerator FeedWarning()
    {
        TriggerText.text = "Enough, stop.";
        yield return new WaitForSeconds(2f);
        TriggerText.text = " ";

    }

    /**
     * On collision with an object, if the object is tagged "Treat" and "canFeed" is less that 3,
     * increment canFeed, send message in consle (useless for VR, whoops) and destroy the object.
     * 
     * If canFeed is greater than 3, set the text to display the words "Enough, stop" for 2 seconds, then reset.
     */
    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Treat"))
        {
            if (canFeed < 3)
            {
                canFeed++;
                soundController.playMeowSound();
                Debug.Log("Cat got a treat!");
                Destroy(other.gameObject);
            }
            else
            {
                StartCoroutine(FeedWarning());
            }

        }
    }

    public int getCanFeed()
    {
        return canFeed;
    }
}
