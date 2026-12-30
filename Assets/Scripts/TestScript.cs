using UnityEngine;

public class TestScript : MonoBehaviour
{
    [SerializeField] private int frameRate = 60;
    void Start()
    {
          Application.targetFrameRate = frameRate;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
