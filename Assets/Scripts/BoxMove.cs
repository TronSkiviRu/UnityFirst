using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxMove : MonoBehaviour
{
    [SerializeField] float _height; // сериалай ст делает приватные поля видимыми
    [SerializeField] int _numberOfCoins;
    [SerializeField] string _name;
    [SerializeField] private Color _bodyColor;
    [SerializeField] Vector3 _startPosition;
    [SerializeField] bool _isAlive;

    //[SerializeField] Light _sun;
    //[SerializeField] Camera _camera;
    [SerializeField] Transform _ball;

    void Start()
    {
        transform.position = new Vector3(0, 2, 0); // присвоение позиции всегда так
        //transform.eulerAngles = new Vector3(); вертит
        //transform.localScale = new Vector3(); домножает по длине

        transform.localScale = new Vector3(1, _height, 1);
        gameObject.name = _name;
        gameObject.GetComponent<Renderer>().material.color = _bodyColor; // обращение к цвету
        transform.position = _startPosition;
        gameObject.SetActive(_isAlive);

        //_sun.intensity = 2;
        //_sun.color = _bodyColor;
        //_camera.fieldOfView = 120f;

    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.W))// давн или ап дадут одноразовость выполнения
        {
            transform.position += new Vector3(0, 0.02f, 0);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position -= new Vector3(0, 0.02f, 0);
        }
        if (Input.GetMouseButtonDown(0))
        {
            transform.eulerAngles += new Vector3(0, 30, 0);
        }
        _ball.position = transform.position + new Vector3(0f, 3f, 0f);
        //transform.position = new Vector3(Input.mousePosition.x, 0, 0);
    }
}
