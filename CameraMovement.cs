using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public GameObject playerTarget;
    private Vector3 velocity = Vector3.zero;
    public float smoothSpeed = 0.125f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 Targetposition = new Vector3(playerTarget.transform.position.x, playerTarget.transform.position.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(Targetposition, transform.position, ref velocity, smoothSpeed);

    }
}
