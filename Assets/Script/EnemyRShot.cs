using UnityEngine;

public class EnemyRShot: MonoBehaviour
{
    [SerializeField, Header("縦方向の弾速")]
    private float _enemyAShotSpeed;
    [SerializeField, Header("横方向の弾速")]
    private float _xShotSpeed;

    private Rigidbody2D _rigid;

    void Start()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _rigid.linearVelocity = new Vector2(Random.Range(- _xShotSpeed, _xShotSpeed), -_enemyAShotSpeed);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
