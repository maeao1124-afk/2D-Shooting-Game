using UnityEngine;

public class PlayerShot: MonoBehaviour
{
    [SerializeField, Header("弾速")]
    float _playerShotSpeed;

    private Rigidbody2D _rigid;
    private Player _player;

    void Start()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _player = FindAnyObjectByType<Player>();
        transform.position = _player.transform.position;
        _rigid.linearVelocity = new Vector2(0, _playerShotSpeed);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }

}
