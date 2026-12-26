using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager: MonoBehaviour
{

    [SerializeField, Header("ゲームオーバーUI")]
    private GameObject _gameOverUI;
    [SerializeField, Header("爆破エフェクト")]
    private GameObject _bombEffect;
    [SerializeField, Header("得点倍率")]
    private int _scoreMagnification;


    private bool _isGameOver;
    private float _surviveTime;
    public int _enemyScoreCount;
    private int _totalScore;
    public TextMeshProUGUI _timeText;
    public TextMeshProUGUI _enemyDefeatedText;
    public TextMeshProUGUI _totalScoreText;

    public void Start()
    {
        _isGameOver = false;
        _surviveTime = 0.0f;
    }

    public void Update()
    {
        if (_isGameOver) return;
        _surviveTime += Time.deltaTime;
    }

    public void _GameOver()
    {
        _gameOverUI.SetActive(true);
        _isGameOver = true;
        _Score();

    }

    public void _GameStart(InputAction.CallbackContext context)
    {
        if (context.performed && _isGameOver)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
            _isGameOver = false;
        }
    }

    private void _Score()
    {
        _totalScore = (int)_surviveTime * _scoreMagnification + (_enemyScoreCount * _scoreMagnification);
        _timeText.text = "Survive Time: " + (int)_surviveTime + "  s";
        _enemyDefeatedText.text = "Enemies Defeated: " + _enemyScoreCount;
        _totalScoreText.text = "Total Score: " + _totalScore;
    }

    public IEnumerator _BomEfeect()
    {
        _bombEffect.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        _bombEffect.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        _bombEffect.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        _bombEffect.SetActive(false);
    }
}
