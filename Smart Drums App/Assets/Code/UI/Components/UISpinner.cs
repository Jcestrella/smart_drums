using UnityEngine;

public class UISpinner : MonoBehaviour
{
    [SerializeField] private float speed = 180f;

    // Update is called once per frame
    private void Update()
    {
        transform.Rotate(0f, 0f, -speed * Time.deltaTime);
    }
}
