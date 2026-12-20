using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Button))]
public class LevelButtonView : MonoBehaviour//Ω‚À¯◊¥Ã¨
{
    [SerializeField] private int levelNumber = 1;
    //[SerializeField] private TMP_Text label;
    [SerializeField] private Image[] appleImages;// ÷∂Øπ“‘ÿ
    /*private void Awake()
    {
        label = this.GetComponentInChildren<TMP_Text>();
    }*/

    private void Start()
    {
        Button button = GetComponent<Button>();
        bool unlocked = GameProgress.IsLevelUnlocked(levelNumber);

        button.interactable = unlocked;
        //label.color = unlocked
        //    ? Color.black
        //    : new Color(1f, 1f, 1f, 0.5f);
        int bastApples = GameProgress.GetBestApples(levelNumber);
        for(int i = 0; i < appleImages.Length; i++)
        {
            bool eaten = unlocked && i < bastApples;
            appleImages[i].color = eaten ? Color.white : new Color(0.35f, 0.35f, 0.35f, 1f);
        }
    }
}
