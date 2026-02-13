using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    Vector2 movement;
    [SerializeField] float speed;
    [SerializeField] float xoffset;
    [SerializeField] float yoffset;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float xoffset = -movement.x * speed * Time.deltaTime;
        float zoffset = movement.y * speed * Time.deltaTime;
        transform.localPosition = new Vector3(transform.localPosition.x + xoffset, 0f , transform.localPosition.z + zoffset);
        
       
    }

    public void OnMove(InputValue value)
    {
        Debug.Log(value.Get<Vector2>());
        movement = value.Get<Vector2>();
    }
}

//using UnityEngine;
//using UnityEngine.InputSystem;


//public class PlayerMovement : MonoBehaviour
//{
//    [SerializeField] float speed;
//    Vector2 movement;

//    private void Update()
//    {
//        float zOffset = movement.x * Time.deltaTime * speed;
//        float xOffset = movement.y * Time.deltaTime * speed;
//        transform.localPosition = new Vector3(transform.localPosition.x + xOffset,0,transform.localPosition.z + zOffset);
//    }

//    public void OnMove(InputValue value)
//    {
//        movement = value.Get<Vector2>();
//        Debug.Log(value.Get<Vector2>());
//    }
//}
