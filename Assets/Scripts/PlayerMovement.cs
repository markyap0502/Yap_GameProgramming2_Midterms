using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Transform point;
    private Vector3 rotationSpeed = new(0, 0, -200f);

    // Update is called once per frame
    void Update()
    {
        point = gameObject.transform;
        point.Rotate (rotationSpeed * Time.deltaTime);
        if (Input.GetMouseButtonDown(0))
        {
            rotationSpeed *= -1;
        }
    }
}
