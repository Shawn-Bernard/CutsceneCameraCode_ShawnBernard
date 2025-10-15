using UnityEngine;

public class CutsceneState : IState
{
    #region Singleton Instance

    public static GameManager gameManager => GameManager.instance;

    private static readonly CutsceneState instance = new CutsceneState();

    public static CutsceneState Instance = instance;

    #endregion
    public void EnterState()
    {

    }

    public void ExitState()
    {

    }

    public void FixedUpdateState()
    {

    }

    public void LateUpdateState()
    {

    }

    public void UpdateState()
    {

    }
}
