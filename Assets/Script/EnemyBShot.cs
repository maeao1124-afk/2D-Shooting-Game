using UnityEngine;

public class EnemyBShot : MonoBehaviour
{
    [SerializeField, Header("弾速")]
    float _enemyBShotSpeed;

    private Rigidbody2D _rigid;

    void Start()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _rigid.linearVelocity = new Vector2(0, - _enemyBShotSpeed);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
