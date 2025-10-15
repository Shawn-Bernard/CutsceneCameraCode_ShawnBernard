using UnityEngine;
using UnityEngine.InputSystem;

public class GameplayState : IState
{
    #region Singleton Instance

    public static GameManager gameManager => GameManager.instance;

    private static readonly GameplayState instance = new GameplayState();

    public static GameplayState Instance = instance;

    #endregion
    public void EnterState() 
    {
        Time.timeScale = 1;

        Debug.Log("Entered gameplay state");

        gameManager.UIManager.EnableGameplayMenu();

        Cursor.visible = false;

        //gameManager.PlayerController.GroundedCheck();
    }

    public void FixedUpdateState()
    {
        
    }

    public void UpdateState()
    {
        GameManager.instance.PlayerController.HandleMovement();
        if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
        {
            Debug.Log("Switched to main menu state");
            GameManager.instance.GameStateManager.SwitchStates(new MainMenuState());
        }
        if (Keyboard.current[Key.Digit2].wasPressedThisFrame)
        {
            Debug.Log("Switched to gameplay state");
            GameManager.instance.GameStateManager.SwitchStates(new GameplayState());
        }
        if (Keyboard.current[Key.Digit3].wasPressedThisFrame)
        {
            Debug.Log("Switched to pause state");
            GameManager.instance.GameStateManager.SwitchStates(new PauseState());
        }
    }

    public void LateUpdateState()
    {
        GameManager.instance.PlayerController.HandleLook();
    }

    public void ExitState()
    {
        Cursor.visible = true;
        Time.timeScale = 0;
    }
}
