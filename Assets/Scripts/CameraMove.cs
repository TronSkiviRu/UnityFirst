using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] Transform _target;
    private void Start()
    {
        transform.parent = null; // камера перестанет наследовать действия от родителя
    }

    void LateUpdate()//этот апдейд тут исправляет ошибку потрясывания, данное действие в одном кадре должно быть последним, а не рандомным
    {
        if (_target)
        {
            transform.position = _target.position;
        }   
    }
}
