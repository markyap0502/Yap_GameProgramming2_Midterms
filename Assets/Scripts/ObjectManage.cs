using Unity.VisualScripting;
using UnityEngine;

public class ObjectManage : MonoBehaviour
{
    private GameObject obj;
    private float moveSpeed = 4f;
    private Vector3 start;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        obj = gameObject;
        start = obj.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (start.x < 0)
        {
            obj.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }
        else
        {
            obj.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Collectible" || collision.tag == "Enemy")
        {
            
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
