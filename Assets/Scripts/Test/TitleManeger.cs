using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManeger : MonoBehaviour
{
    public void GameStart()
    {
        SceneManager.LoadScene("BattleScene");
    }
}
