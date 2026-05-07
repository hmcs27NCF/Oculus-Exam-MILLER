using UnityEngine;

public class BalloonScript : MonoBehaviour
{
    private bool floatUpToggle = false;
    [SerializeField] float floatUpSpeed = 1.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (floatUpToggle)
        {
            FloatBallonUp();
        }
    }

    public void SetFloatUpToggle(bool val)
    {
        floatUpToggle = val;
    }

    public void FloatBallonUp()
    {
        transform.position += new Vector3(0, floatUpSpeed * Time.deltaTime, 0);
    }
}
