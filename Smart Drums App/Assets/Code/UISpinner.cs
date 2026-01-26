using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] float speed = 180f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, -speed * Time.deltaTime);
    }
}
