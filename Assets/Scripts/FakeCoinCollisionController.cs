using UnityEngine;

public class FakeCoinCollisionController : MonoBehaviour
{
    [SerializeField] private float pushSpeed = 5f;
    private Vector3 moveDir;
    private bool isMoving = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            transform.position += moveDir * pushSpeed * Time.deltaTime;
        }
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            moveDir = (transform.position - other.transform.position).normalized;
            isMoving = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isMoving = false;
        }
    }
}
