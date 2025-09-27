using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Progress : MonoBehaviour
{
    public int Coins;
    public int Width;
    public int Height;

    public static Progress Instance; // начиная с этого момента начинает пишется работа сингл тона
    private void Awake()
    {
        if (Instance == null)
        {
            transform.parent = null; // объект не принимает наследие родителя и наоборот
            DontDestroyOnLoad(gameObject);// эта строка позволит значения этого скрипта сохоанять и не удалять при загрузки сцены
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }// тут сингл тон кончается, позволяет легче обращаться к сохраненным значениям
    }
}