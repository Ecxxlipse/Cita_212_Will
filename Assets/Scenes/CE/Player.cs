using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int count = 0;

    [SerializeField] float Rotate = .2f;
    void Start()
    {
        //transform.Rotate(0, 0, 45);
        //transform.Translate(1, 25f, 0);
    }

    // Update is called once per frame
    void Update()
    {
        // count = count + 1;
        // Debug.Log("The first C# code in unity!");
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(x, y, 0));
    }
}
