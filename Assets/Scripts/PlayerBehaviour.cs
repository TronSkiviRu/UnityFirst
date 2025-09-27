using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// этот код отвечает за поведениен персонажа, переходы действий
public class PlayerBehaviour : MonoBehaviour
{
    [SerializeField] PlayerMove _playerMove;
    [SerializeField] PreFinishBehaviour _preFinishBehaviour;
    [SerializeField] Animator _animator;

    void Start()
    {
        _playerMove.enabled = false; // это тот самый код который способен ставить галочку в работе у скрипта
        _preFinishBehaviour.enabled = false;
    }
    public void Play()
    {
        _playerMove.enabled = true;
    }
    public void StartPreFinishBehaviour()
    {
        _playerMove.enabled = false;
        _preFinishBehaviour.enabled = true;
    }
    public void StartFinishBehaviour()
    {
        _preFinishBehaviour.enabled = false;
        _animator.SetTrigger("Dance"); // включит тригер танца у аниматора, вау, так просто
    }
}
