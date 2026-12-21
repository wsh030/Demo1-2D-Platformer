
using TMPro;
using UnityEngine;

public class ContinueGameUI : MonoBehaviour
{
    private TMP_Text Text;
    string continueText = "继续游戏";
    string beginText = "开始游戏";
    private void Awake()
    {
        Text = GetComponentInChildren<TMP_Text>();
    }
    

    public void ChangeButtonTextToContinue()
    {
        Text.text = continueText;
    }
    public void ChangeButtonTextToBegin()
    {
        Text.text = beginText;
    }
    //怎么触发UI变更？1，第二关胜利，触发。2，读取关卡数据，第二个通关，触发。可放Win里面。感觉放哪里都不行
    //，应该是开始游戏，继续游戏是完了一关，不管同没通关，都是变成继续游戏。绑到本身onClick。
    //点继续游戏后，从最后一次游玩但没通关的关卡开始玩，或者通关的游戏下一关开始。
    //但这样又没必要，搞成点击后到最新一关更好。
}
