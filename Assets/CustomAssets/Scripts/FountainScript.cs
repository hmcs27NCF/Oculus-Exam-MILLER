using UnityEngine;

public class FountainScript : MonoBehaviour
{
    private bool canScore = true;
    [SerializeField] private ScoreController scoreController;

    void OnTriggerEnter(Collider other)
    {
        if (canScore && other.transform.root.CompareTag("MainCamera"))
        {
            canScore = false;
            scoreController.addScore();
        }
    }
}