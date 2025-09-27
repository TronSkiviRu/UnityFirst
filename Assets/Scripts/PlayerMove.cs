using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _speed = 5;
    private float _oldMousePositionX;
    private float _eulerY;
    [SerializeField] Animator _animator; // позволит обратиться к аниматору
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // уберет слегка видимое дергание
        {
            _oldMousePositionX = Input.mousePosition.x;
            _animator.SetBool("Run", true); // влияние на анимацию
        }

        if (Input.GetMouseButton(0)) // 0 - левая кнопка мыши
        {
            Vector3 newPosition = transform.position + transform.forward * _speed * Time.deltaTime; // Форвард, всегда вперед от локальных координат персонажа
            newPosition.x = Mathf.Clamp(newPosition.x, -2.5f, 2.5f); // удивительно что позиция и скорость на столько связаны
            transform.position = newPosition;

            float deltaX = Input.mousePosition.x - _oldMousePositionX; // 5 строк вниз опишут логику вектора направления по Y по которой будет движение
            _oldMousePositionX = Input.mousePosition.x;
            _eulerY += deltaX;
            _eulerY = Mathf.Clamp(_eulerY, -70, 70); // теперь эта переменная не сможет взять значения выходящие за диапозон
            transform.eulerAngles = new Vector3(0, _eulerY, 0);
        }
        if (Input.GetMouseButtonUp(0))
        {
            _animator.SetBool("Run", false);
        }
    }
}
