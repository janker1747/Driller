using System;
using UnityEngine;

internal class UIManager: MonoBehaviour
{
    [SerializeField] private GameOverPanel _gameOver;
    [SerializeField] private GamePanel _gameUI;
    [SerializeField] private StartMenuPanel _startMenu;
    [SerializeField] private UpgradePanel _upgradePanel;

    internal void ShowGameOverUI(bool v)
    {
        _gameOver.gameObject.SetActive(v);
        _gameUI.gameObject.SetActive(!v);
        _startMenu.gameObject.SetActive(!v);
        _upgradePanel.gameObject.SetActive(!v);
    }

    internal void ShowGameUI(bool v)
    {
        _gameOver.gameObject.SetActive(false);
        _gameUI.gameObject.SetActive(v);
        _startMenu.gameObject.SetActive(!v);
        _upgradePanel.gameObject.SetActive(!v);
    }

    internal void ShowStartMenu(bool v)
    {
        _gameOver.gameObject.SetActive(!v);
        _gameUI.gameObject.SetActive(!v);
        _startMenu.gameObject.SetActive(v);
        _upgradePanel.gameObject.SetActive(!v);
    }

    internal void ShowUpgradeMenu(bool v)
    {
        _gameOver.gameObject.SetActive(!v);
        _gameUI.gameObject.SetActive(!v);
        _startMenu.gameObject.SetActive(!v);
        _upgradePanel.gameObject.SetActive(v);
    }
}