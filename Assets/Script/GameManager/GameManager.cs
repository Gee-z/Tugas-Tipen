using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    
    public static GameManager instance;
    public EnemiesSpawner enemiesSpawner;

    public UnityEvent onAttackComplete;
    public UnityEvent onBattleStart;
    public UnityEvent onPlayerDeath;

    public int currentRound { get; private set; }
    [SerializeField] public EnemyStat enemyStat ;
    [SerializeField] public PlayerStat playerStat ;
    
    public string playerChoice { get; private set; }
    public string enemyChoice { get; private set; }
    private bool isRoundActive;
    private void Awake()
    {
        currentRound = 1;
        instance = this;
        NextRound();
    }

    public void CheckRound(string type)
    {
        if (isRoundActive)
            return;


        enemyChoice = RandomEnemyType();
        playerChoice = type;
        
        currentRound++;
        

        if (type == enemyChoice)
        {
            Debug.Log("Tie");
        }
        else if (IsPlayerWinner(type, enemyChoice))
        {
            Debug.Log("Player Win");
            enemyStat.TakeDamage(playerStat.DealDamage());
        }
        else
        {
            Debug.Log("Enemy Win");
            playerStat.TakeDamage(enemyStat.DealDamage());
        }
        onAttackComplete.Invoke();
    }

    public void PlayerDeath()
    {
        ScoreManager.instance.saveScore();
        onPlayerDeath.Invoke();
    }

    public void LockAttack()
    {
        isRoundActive = true;
    }

    string RandomEnemyType()
    {
        string[] types = { "rock", "paper", "scissors" };
        int randomIndex = Random.Range(0, types.Length);
        return types[randomIndex];
    }

    bool IsPlayerWinner(string p, string e)
    {
        return (p == "rock" && e == "scissors") ||
               (p == "paper" && e == "rock") ||
               (p == "scissors" && e == "paper");
    }

    public void NextRound()
    {
        if(currentRound > 1)
            ScoreManager.instance.AddScore();

        isRoundActive = false;
        enemyStat = enemiesSpawner.SpawnEnemy();
        onBattleStart.Invoke();
    }
}
