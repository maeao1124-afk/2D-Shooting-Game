using System;
using System.Collections;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class EnemyBlue: MonoBehaviour 
{
    [SerializeField, Header("移動速度")]
    private float _enemyBlueSpeed;
    [SerializeField, Header("発射間隔")]
    private float _shotInterval;
    [SerializeField, Header("EnemyBlue弾")]
    private GameObject _enemyBlueShot;
    [SerializeField, Header("HP")]
    private int _enemyBlueHP;

    private Rigidbody2D _rigid;
    private float _xSpeed;
    private int _beforeHP;
    private Player _player;
    private GameManager _gameManager;

    private void Start()
    {
        _player = FindAnyObjectByType<Player>();
        _gameManager = FindAnyObjectByType<GameManager>();
        _xSpeed = _enemyBlueSpeed;
        _rigid = GetComponent<Rigidbody2D>();
        StartCoroutine(_makingShot());
        _beforeHP = _enemyBlueHP;
    }
    private void Update()
    {
        _MoveReflection();
        _Move();
    }

    private void _Move()
    {
        _rigid.linearVelocity = new Vector2(_xSpeed, 0);
    }

    private void _MoveReflection()
    {
        if (transform.position.x - 2.2f > 0.01f)
        {
            _xSpeed = -_enemyBlueSpeed;

        }
        else if (transform.position.x + 2.2f < -0.01f)
        {
            _xSpeed = _enemyBlueSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.tag == "PlayerShot")
        {
            _beforeHP = Math.Max(0, _beforeHP - _player._playerPower);
            if (_beforeHP == 0)
            {
                _gameManager._enemyScoreCount += 1;
                Destroy(gameObject);
            }
        }
    }

    private IEnumerator _makingShot()
    {
        while (true)
        {
            yield return new WaitForSeconds(_shotInterval);
            GameObject EnemyBlueShot = Instantiate(_enemyBlueShot);
            EnemyBlueShot.transform.position = transform.position;
        }
    }

}
