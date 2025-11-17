using System.Collections.Generic;
using UnityEngine;

public class EnemiesSpawner : MonoBehaviour
{
    public List<StatSO> enemiesStatSOList;
    public GameObject enemyPrefab;
    public EnemyStat SpawnEnemy()
    {
        int random = Random.Range(0, enemiesStatSOList.Count);
        GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        enemy.GetComponent<EnemyStat>().SetStat(enemiesStatSOList[random]);
        return enemy.GetComponent<EnemyStat>();
    }
}
