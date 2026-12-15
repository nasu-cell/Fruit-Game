using UnityEngine;
using System;

public class PlayerInput : MonoBehaviour
{
    private GameInput input;
    public float Move { get; private set;}
    [SerializeField]
    private GameManager gameManager;
    public event Action OnDrop;


    private void Awake()
    {
        input = new GameInput();
    }
    private void OnEnable()
    {
        input.Enable();
    }
    private void OnDisable()
    {
        input.Disable();
    }

    private void OnDestroy()
    {
        input.Dispose();   
    }


    // Update is called once per frame
    void Update()
    {
        if (gameManager.IsPlaying)
        {
            Move = input.GamePlay.Move.ReadValue<float>();
            if (input.GamePlay.Drop.WasPressedThisFrame())
            {
                OnDrop?.Invoke();
            }
        }
    }

}
