using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModifier : MonoBehaviour
{
    [SerializeField] int _width; // это красивые для пощьзователя значение отображаемое на табле
    [SerializeField] int _height;
    [SerializeField] AudioSource _upSound; // реализация работыф со звуками через код
    [SerializeField] AudioSource _downSound;

    float _widthMultiplier = 0.0005f; // это коафиценты конвертации в рост этих значений
    float _heightMultiplier = 0.0005f; 

    [SerializeField] Renderer _renderer;

    private void Start()
    {
        SetWidth(Progress.Instance.Width);
        SetHeight(Progress.Instance.Height);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            AddWidth(20);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            AddHeight(20);
        }
    }
    public void AddWidth(int value) // функции физического увеличения толщины
    {
        _width += value;
        UpdateWidth();
        if (value > 0)
        {
            _upSound.Play(); // да, этозаставит звук проиграть через кодовое действие
        }
        if (value < 0)
        {
            _downSound.Play();
        }
    }
    public void AddHeight(int value)
    {
        _height += value;
        transform.localScale += new Vector3(0, _height * _heightMultiplier, 0);
        if (value > 0)
        {
            _upSound.Play(); // да, этозаставит звук проиграть через кодовое действие
        }
        if (value < 0)
        {
            _downSound.Play();
        }
    }

    public void SetWidth(int value)
    {
        _width += value;
        UpdateWidth();
        _upSound.Play();
    }
    public void SetHeight(int value)
    {
        AddHeight(value);
    }
    public void HitBarrier() // сначала губим высоту, потом обьем
    {
        if (_height > 0)
        {
            _height -= 50;
        }else if (_width > 0)
        {
            _width -= 50;
            UpdateWidth();
        }
        else
        {
            Die();
        }

    }
    void UpdateWidth() // более хорошая практика
    {
        _renderer.material.SetFloat("_PushValue", _width * _widthMultiplier);// реализация увеличения объема через дополнительный рендер (скачанный), к нему мы обращаемся по стандарту именяем значения
    }
    void Die()
    {
        Destroy(gameObject);
        FindObjectOfType<GameManager>().ShowFinishWindow();
    }
}
