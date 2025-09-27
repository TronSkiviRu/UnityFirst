using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// для простоты решено что этот корд отвечает за логику, аналог за графику, вот так
public class Gate : MonoBehaviour
{
    [SerializeField] int _value;
    [SerializeField] DeformationType _deformationType; // да, надо
    [SerializeField] GateAppearaence _gateAppearaence;

    private void OnValidate() // а уже этот метод вызывается при изменении  инспекторе
    {
        _gateAppearaence.UpdateVisual(_deformationType, _value); // для разделения обязаностей мы взяли свойственные смтроки кода, создали этот скрипт и вызываем этот объект из другого места
    }
    private void OnTriggerEnter(Collider other)
    {
        PlayerModifier playerModifier = other.attachedRigidbody.GetComponent<PlayerModifier>(); //объект игрока
        if (playerModifier) // если вошел в триггер игрок
        {
            if (_deformationType == DeformationType.Width)
            {
                playerModifier.AddWidth(_value);
            }
            else if (_deformationType == DeformationType.Height)
            {
                playerModifier.AddHeight(_value);
            }
            Destroy(gameObject);
        }
    }
}
