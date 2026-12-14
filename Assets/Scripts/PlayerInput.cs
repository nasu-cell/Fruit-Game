using UnityEngine;
using System;

public class PlayerInput : MonoBehaviour
{
    private GameInput input;
    public float Move { get; private set;}
    [SerializeField]
    private CloudController cloudController;
    public event Action OnDrop;


    private void Awake()
    {
        input = new GameInput();
    }
    private void OnEnable()
    {
        input.Enable();
    }


    // Update is called once per frame
    void Update()
    {
        Move = input.GamePlay.Move.ReadValue<float>();
        if (input.GamePlay.Drop.WasPressedThisFrame())
        {
            OnDrop?.Invoke();
        }
    }

}
