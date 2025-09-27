using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum DeformationType // создаст выпадающий список в инспекторе
{
    Width, Height // да, тут не надо ';'
}

public class GateAppearaence : MonoBehaviour
{// ниже будут передаваемые регулируемые для построкий значения, все что ниже отвечает за визуал
    [SerializeField] TextMeshProUGUI _text; 

    [SerializeField] Image _topImage;
    [SerializeField] Image _glassImage;

    [SerializeField] Color _colorPositive;
    [SerializeField] Color _colorNegative;

    [SerializeField] GameObject _expandLable; //уменьшение или увеличение ширины
    [SerializeField] GameObject _shrinkLable;

    [SerializeField] GameObject _upLable; //уменьшения или увеличения высоты
    [SerializeField] GameObject _downLable;

    public void UpdateVisual(DeformationType deformationType, int value)// мы создали метод который вызывается из другого кода для простоты восприятия
    {
        string prefix = "";

        if (value > 0)
        {
            prefix = "+";
            SetColor(_colorPositive);
        }
        else if (value == 0)
        {
            SetColor(Color.grey);
        }
        else
        {
            SetColor(_colorNegative);
        }
        _text.text = prefix + value.ToString();
        _expandLable.SetActive(false);
        _shrinkLable.SetActive(false);
        _upLable.SetActive(false);
        _downLable.SetActive(false);

        if (deformationType == DeformationType.Width) // код представленный ниже отвечает на вопрос а так можно было? и показывает функционал
        {
            if (value > 0)
            {
                _expandLable.SetActive(true);
            }
            else
            {
                _shrinkLable.SetActive(true);
            }
        }
        else if (deformationType == DeformationType.Height)
        {
            if (value > 0)
            {
                _upLable.SetActive(true);
            }
            else
            {
                _downLable.SetActive(true);
            }
        }
    }
    void SetColor(Color color)
    {
        _topImage.color = color;
        _glassImage.color = new Color(color.r, color.g, color.b, 0.5f); // придаст прозрачности для одного цвета
    }
}
//OnValidate() - удивительный метод который срабатывает и обновляет сцену по изменению этих параметров в инспекторе