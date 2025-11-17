using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyUIHandler : MonoBehaviour
{
    public Slider hpSlider;
    public TMP_Text hpText;
    public TMP_Text enemyNameText;
    public Image attackIcons;
    public Sprite[] iconsList;
    private GameManager gameManager;
    
    void Start()
    {
        gameManager = GameManager.instance;
        gameManager.onAttackComplete.AddListener(UpdateHP);
        gameManager.onAttackComplete.AddListener(SetAttackIcon);
        enemyNameText.text = GetComponent<EnemyStat>().GetEntityName();
    }

    public void UpdateHP()
    {
        Debug.Log("Update HP UI");
        hpSlider.value = (float)gameManager.enemyStat.GetHP();
        hpText.text = gameManager.enemyStat.GetHP() + " / " + gameManager.enemyStat.GetMaxHP();
    }
    public void SetAttackIcon()
    {
        switch (gameManager.enemyChoice)
        {
            case "rock":
                attackIcons.sprite = iconsList[0];
                break;
            case "paper":
                attackIcons.sprite = iconsList[1];
                break;
            case "scissors":
                attackIcons.sprite = iconsList[2];
                break;
            default:
                break;
        }
    }
}
