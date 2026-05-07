using UnityEngine;

public class RockScript : MonoBehaviour
{
    private bool doDestroy;
    private Rigidbody rb;
    [SerializeField] private ScoreController scoreController;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        doDestroy = true;
    }

    void Update()
    {

    }

    /**
     * This script is meant to do the following:
     * On collision with another object, check if the object has the tag "Rock."
     * 
     * If it does and the "stack" value is less than 3 (for 3 rocks), increase the stack value by 1 and disable doDestroy for both objects.
     * 
     * If it does and the following are true:
     * 1. Stack is greater than or equal to 3
     * 2. doDestroy is true on the object
     * Destroy it.
     * 
     * Sorry this is so messy. Just trying to work with what I know.
     */
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Rock"))
        {
            if (scoreController.getStack() < 3)
            {
                doDestroy = false;
                other.GetComponent<RockScript>().SetDoDestroy(false);
                scoreController.setStack(scoreController.getStack() + 1);
            }
            else if ((scoreController.getStack() >= 3) && (other.GetComponent<RockScript>().GetDoDestroy() == true))
            {
                Destroy(other.gameObject);
            }
        }
    }

    public bool GetDoDestroy()
    {
        return doDestroy;
    }

    public void SetDoDestroy(bool b)
    {
        doDestroy = b;
    }
}
