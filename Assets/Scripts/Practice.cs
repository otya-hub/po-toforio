using UnityEngine;
using UnityEngine.InputSystem;

public class Practice : MonoBehaviour
{
    private Rigidbody _rb;
    private bool _isWork = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_isWork)
        {
            _rb.AddForce(Vector3.forward * 100f);
        }
        else
        {
            transform.position = new Vector3(0f, 0f, -1500f);
        }
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _isWork = !_isWork;
        }
    }
}
