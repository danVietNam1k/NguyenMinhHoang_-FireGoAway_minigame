
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private Text[] levelTxt;
    [SerializeField] private Text rotationTxt;
    [SerializeField] private Text startRewardTxt;

    //BTN
    
    // Start is called before the first frame update
    void Start()
    {
        InitTextUI();
    }
    void InitTextUI()
    {
        if (levelTxt.Length > 0)
        {
            foreach (var txt in levelTxt) {
                txt.text = txt.text+" " + DataManager.Instance.level.ToString();
            }
        }
        rotationTxt.text = rotationTxt.text+ DataManager.Instance.rotationLimit.ToString();

    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateTxt()
    {
        int ro = DataManager.Instance.curentRot;
        rotationTxt.text = "Rotations: " + ro.ToString();
        startRewardTxt.text = ro.ToString();
    }
    public void ReplayBNT()
    {
        SceneManager.LoadSceneAsync(DataManager.Instance.level);
    }
    public void NextLevelBNT()
    {
        SceneManager.LoadSceneAsync(DataManager.Instance.level +1);
    }
    public void HomeBNT()
    {
        SceneManager.LoadSceneAsync(0);
    }
    
}
