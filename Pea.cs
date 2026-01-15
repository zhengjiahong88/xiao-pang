using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Pea : MonoBehaviour
{
    public Rigidbody2D player;
    private static Rigidbody2D _rigidbody;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _rigidbody.AddForce(16 * Time.deltaTime * (player.position - _rigidbody.position));
    }
}
