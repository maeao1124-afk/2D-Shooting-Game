using System.Collections;
using System.Drawing;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField, Header("高速移動速度")]
    private float _highMovespeed;
    [SerializeField, Header("低速移動速度")]
    private float _lowMovespeed;
    [SerializeField, Header("Player弾")]
    private GameObject _playerShot;
    [SerializeField, Header("発射間隔")]
    private float _shotInterval;
    [SerializeField, Header("攻撃力")]
    public int _playerPower;
    [SerializeField, Header("スペシャルアタック回数")]
    private int _specialAttackCount;
    [SerializeField, Header("爆破画像")]
    private Sprite _explosionImage;
    [SerializeField, Header("GameOverInputAction")]
    private PlayerInput _gameOverInputAction;

    private Rigidbody2D _rigid;
    private float _movespeed;
    private Vector2 _inputDirection;
    private GameManager _gameManager;
    public AudioClip _lasersound;
    public AudioClip _specialAttackSound;
    public AudioClip _playerDamageSound;
    private AudioSource _audioSource;
    private SpriteRenderer _spriteRenderer;

    void Start()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _movespeed = _highMovespeed;
        _gameManager = FindObjectOfType<GameManager>();
        StartCoroutine(_makingShot());
        _audioSource = GetComponent<AudioSource>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Debug.Log("Update");
        _Move();
    }

    private void _Move()
    {

        if (_spriteRenderer.sprite == _explosionImage)
        {
            _rigid.linearVelocity = Vector2.zero;
            return;
        }

        _rigid.linearVelocity = _inputDirection * _movespeed;

        if(transform.position.x - 2.2f > 0.01f)
        {
            transform.position = new Vector3(2.2f, transform.position.y, 0);
        }
        else if (transform.position.x + 2.2f < -0.01f)
        {
            transform.position = new Vector3(-2.2f, transform.position.y, 0);
        }

        if (transform.position.y  > 4.5f)
        {
            transform.position = new Vector3(transform.position.x, 4.5f, 0);
        }
        else if (transform.position.y + 4.6f < -0.01f)
        {
            transform.position = new Vector3(transform.position.x, -4.6f, 0);
        }
    }

    public void _OnMove(InputAction.CallbackContext context)
    {
        Debug.Log("Move");
        _inputDirection = context.ReadValue<Vector2>();
    }

    public void _SpeedChange(InputAction.CallbackContext context)
    {
        Debug.Log("SpeedChange");
        if (context.performed)
        {
            _movespeed = _lowMovespeed;
            return;
        }
        _movespeed = _highMovespeed;
    }

    private IEnumerator _makingShot()
    {
        while(true)
        {
            yield return new WaitForSeconds(_shotInterval);
            GameObject playerShot = Instantiate(_playerShot);
            _audioSource.PlayOneShot(_lasersound);
            if (_spriteRenderer.sprite == _explosionImage) yield break;

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "EnemyShot" || collision.gameObject.tag == "Enemy")
        {
            StartCoroutine(_Dead());
        }
    }

    public void _SpacialAttack(InputAction.CallbackContext context)
    {
        Debug.Log("SpacialAttack");
        if (_spriteRenderer.sprite == _explosionImage) return;
        if (context.performed　&& _specialAttackCount > 0)
        {
            GameObject[] _enemyShot = GameObject.FindGameObjectsWithTag("EnemyShot");
            for(int i = 0; i < _enemyShot.Length; i++)
            {
                Destroy(_enemyShot[i]);
            }
            _audioSource.PlayOneShot(_specialAttackSound, 4.0f);
            _specialAttackCount--;
            StartCoroutine(_gameManager._BomEfeect());
        }
    }

    private IEnumerator _Dead()
    {
        _spriteRenderer.sprite = _explosionImage;
        _audioSource.PlayOneShot(_playerDamageSound, 2.0f);
        yield return new WaitForSeconds(1.0f);
        Destroy(gameObject);
        GameObject[] _plyerShot = GameObject.FindGameObjectsWithTag("PlayerShot");
        for (int i = 0; i < _plyerShot.Length; i++)
        {
            Destroy(_plyerShot[i]);
        }
        _gameOverInputAction.enabled = true;
        _gameManager._GameOver();
    }
}
