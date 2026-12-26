using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{

    [SerializeField, Header("RedEnemy")]
    private GameObject _enemyRed;
    [SerializeField, Header("BlueEnemy")]
    private GameObject _enemyBlue;
    [SerializeField, Header("RedEnemySpawnInterval")]
    private float _redEnemySpawnInterval;
    [SerializeField, Header("BlueEnemySpawnInterval")]
    private float _blueEnemySpawnInterval;


    private void Start()
    {
        StartCoroutine(_RedEnemySpawn());
        StartCoroutine(_BlueEnemySpawn());
    }

    private IEnumerator _RedEnemySpawn()
    {
        while (true)
        {
            GameObject enemyRed = Instantiate(_enemyRed);
            _enemyRed.transform.position = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(2.0f, 4.5f), 0);
            yield return new WaitForSeconds(_redEnemySpawnInterval);
        }
    }

    private IEnumerator _BlueEnemySpawn()
    {
        while (true)
        {
            GameObject enemyBlue = Instantiate(_enemyBlue);
            _enemyBlue.transform.position = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(2.0f, 4.5f), 0);
            yield return new WaitForSeconds(_blueEnemySpawnInterval);
        }
    }
}
