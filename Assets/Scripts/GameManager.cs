using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement; // пространство имен для управлению сценами

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject _startMenu;
    [SerializeField] TextMeshProUGUI _levelText;
    [SerializeField] GameObject _finishWindow;
    [SerializeField] CoinManager _coinManager;
    private void Start()
    {
        _levelText.text = SceneManager.GetActiveScene().name;
    }
    public void Play()
    {
        _startMenu.SetActive(false);
        FindObjectOfType<PlayerBehaviour>().Play(); // найдет  в проекте скрипт вызовет в нем метод
    }
    public void ShowFinishWindow() // это легко, можно я е буду это описывать?
    {
        _finishWindow.SetActive(true);
    }
    public void NextLevel() //метод логики прощета смены сцены
    {
        
        
        int next = SceneManager.GetActiveScene().buildIndex + 1; //да, у сцен есть индекс
        if (next < SceneManager.sceneCountInBuildSettings) // предохранит от перехода на несущкествующую сцену и появление ошибки
        {
            _coinManager.SaveToProgress();
            SceneManager.LoadScene(next); // вот так прогружаются сцены
        }
        else
        {
            _coinManager.SaveToProgress();
            SceneManager.LoadScene(0);
        }
        
    }
}
