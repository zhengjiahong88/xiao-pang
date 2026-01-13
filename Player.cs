using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject cloud;
    private static Rigidbody2D _rigidbody;
    
    private void Start() => _rigidbody = GetComponent<Rigidbody2D>();
    
    private void Update()
    {
        var x = Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue();
        _rigidbody.AddForceX(x);
        floor.transform.position = new Vector3(_rigidbody.position.x, -5);
        cloud.transform.position = new Vector3(Mathf.Round(_rigidbody.position.x / 20) * 20, 3);
        if (_rigidbody.position.y < -4 && Keyboard.current.spaceKey.wasPressedThisFrame) _rigidbody.AddForceY(256);
    }
}
