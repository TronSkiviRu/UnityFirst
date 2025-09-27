using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// этот скрипт в ответе за то что будет перед достижения финиша
public class PreFinishBehaviour : MonoBehaviour
{
    
    void Update()
    {
        // смена позиции по x до 0, приятным образом, при достижении финишного триггера
        float x = Mathf.MoveTowards(transform.position.x, 0, Time.deltaTime * 2f); // мов товардс имба, нужна для плвности изменения значения
        float z = transform.position.z + 3f * Time.deltaTime; // "просто его позиция в следующем кадре", двигает вперед
        transform.position = new Vector3(x, 0, z);

        // смена поворота по y до 0, приятным образом
        float rot = Mathf.MoveTowardsAngle(transform.eulerAngles.y, 0, Time.deltaTime * 100f); // эта мов товардс англ нужна для углов, будет меньше ошибок
        transform.localEulerAngles = new Vector3(0, rot, 0); // подстановка значений

    }
}
