using System.Collections;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private GameObject peaPrefab;
    [SerializeField] private GameObject player;
    private static Rigidbody2D _player;
    private static float _shooingGap;

    private void Start()
    {
        _player = player.GetComponent<Rigidbody2D>();
        _shooingGap = PlayerPrefs.GetFloat("Shooting Gap", 1);
        StartCoroutine(Shoot());
    }

    private IEnumerator Shoot()
    {
        while (true)
        {
            var theta = Random.Range(0, Mathf.PI);
            Instantiate(peaPrefab, 16 * new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)) + _player.position,
                Quaternion.identity).GetComponent<Pea>().player = _player;
            yield return new WaitForSeconds(_shooingGap);
        }
    }
}
