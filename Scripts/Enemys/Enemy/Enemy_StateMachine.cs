using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_StateMachine
{
    public Enemy_State currentState;

    public void ChangeState(Enemy_State newState)
    {
        if (newState == null || newState == currentState)
            return;
        if (currentState != null)
        {
            currentState.ExitState();
        }
        currentState = newState;
        currentState.EnterState();
    }
    public void InitState(Enemy_State starteState)
    {
        currentState = starteState;
        currentState.EnterState();
    }
}
