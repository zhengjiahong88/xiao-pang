using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject cloud;
    [SerializeField] private TMP_Text hitNumber;
    private static Rigidbody2D _rigidbody;
    private static Animator _animator;
    private static AudioSource _audioSource;
    private static int _hitNumber;
    
    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        _hitNumber = PlayerPrefs.GetInt("Hit Number", 0);
        hitNumber.text = $"擊中數量：{++_hitNumber}";
    }
    
    private void Update()
    {
        var x = Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue();
        _rigidbody.AddForceX(x);
        _animator.speed = _rigidbody.linearVelocity.y == 0 ? Mathf.Abs(_rigidbody.linearVelocity.x) / 2 : 1;
        if (x != 0) transform.localScale = new Vector3(x, 1, 1);
        floor.transform.position = new Vector3(_rigidbody.position.x, -5);
        cloud.transform.position = new Vector3(Mathf.Round(_rigidbody.position.x / 20) * 20, 3);
        if (!(_rigidbody.position.y < -4 && Keyboard.current.spaceKey.wasPressedThisFrame)) return;
        _animator.SetTrigger(Animator.StringToHash("Jump"));
        _rigidbody.AddForceY(256);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Pea")) return;
        hitNumber.text = $"擊中數量：{++_hitNumber}";
        PlayerPrefs.SetInt("Hit Number", _hitNumber);
        _audioSource.Play();
        Destroy(collision.gameObject);
    }
}
