using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUIHandler : MonoBehaviour
{
    public Slider hpSlider;
    public TextMeshProUGUI hpText;
    public Image attackIcons;
    public Sprite[] iconsList;
    private GameManager gameManager;
    
    void Start()
    {
        gameManager = GameManager.instance;
        gameManager.onAttackComplete.AddListener(UpdateHP);
        gameManager.onAttackComplete.AddListener(SetAttackIcon);
    }

    public void UpdateHP()
    {
        hpSlider.value = (float)gameManager.playerStat.GetHP();
        hpText.text = gameManager.playerStat.GetHP() + " / " + gameManager.playerStat.GetMaxHP();
    }
    public void SetAttackIcon()
    {
        switch (gameManager.playerChoice)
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
