using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyRed: MonoBehaviour 
{
    [SerializeField, Header("移動間隔")]
    private float _moveInterval;
    [SerializeField, Header("発射間隔")]
    private float _shotInterval;
    [SerializeField, Header("EnemyRed弾")]
    private GameObject _enemyRedShot;
    [SerializeField, Header("HP")]
    private int _enemyRedHP;

    private int _beforeHP;
    private Player _player;
    private GameManager _gameManager;

    private void Start()
    {
        _player = FindAnyObjectByType<Player>();
        _gameManager = FindAnyObjectByType<GameManager>();
        StartCoroutine(_Move());
        StartCoroutine(_makingShot());
        _beforeHP = _enemyRedHP;
    }

    private IEnumerator _Move()
    {
        while (true)
        {
            yield return new WaitForSeconds(_moveInterval);
            transform.position = new Vector3(UnityEngine.Random.Range(-2.2f, 2.2f), UnityEngine.Random.Range(2.0f, 4.5f), 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "PlayerShot")
        {
            _beforeHP = Math.Max(0, _beforeHP - _player._playerPower);

            if(_beforeHP == 0)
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
            GameObject EnemyRedShot = Instantiate(_enemyRedShot);
            EnemyRedShot.transform.position = transform.position;
        }
    }

}
