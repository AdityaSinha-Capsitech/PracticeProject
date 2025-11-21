using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float speed;
    public float horizonatInput;
    private GameObject camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GameObject.Find("Main Camera");
    }

    // Update is called once per frame
    void Update()
    {
         horizonatInput = Input.GetAxis("Horizontal");


        camera.transform.Translate(Vector3.right * horizonatInput * speed * Time.deltaTime);
    }
}
