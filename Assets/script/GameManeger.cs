using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Player _player;

    private void Start()
    {
        
        _player = new Player();
    }

    private void Update()
    {
        _player?.ManualUpdate(Time.deltaTime);
    }
}
