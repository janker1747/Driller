using DG.DemiLib;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StartMenuPanel : MonoBehaviour
{
    [SerializeField] private Button _startGame;
    [SerializeField] private Button _backVillage;

    private void Awake()
    {
        _startGame.onClick.AddListener(GameStart);
        _backVillage.onClick.AddListener(BackToVillage);

    }

    private void GameStart()
    {
        GameManagerState.Instance.SetState(GameState.Drilling);
    }

    private void BackToVillage()
    {
        GameManagerState.Instance.SetState(GameState.Village);
    }

}