using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] float _rotationSpeed;
    [SerializeField] GameObject _effectPrefab;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, _rotationSpeed * Time.deltaTime, 0); // лучший способ вращения объекта часто
    }
    void OnTriggerEnter(Collider other) // тригеры взаимодействуют только с физическими телами (RigidBody)
    {
        FindObjectOfType<CoinManager>().AddOne(); // дегко вызовет из другого скрипта с имененем, метод который создали, добавит +1 к очкам
        Destroy(gameObject);
        Instantiate(_effectPrefab, transform.position, transform.rotation); // создаст объект эффекта на сцене
    }
}
