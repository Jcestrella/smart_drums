using UnityEngine;

public class UISpinner : MonoBehaviour
{
    [SerializeField] float speed = 180f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, -speed * Time.deltaTime);
    }
}
