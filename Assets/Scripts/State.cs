using UnityEngine;

public abstract class State
{
    protected AiController owner;

    public State(AiController owner)
    {
        this.owner = owner;
    }

    public virtual void Enter(){}
    public abstract void Tick();
    public virtual void Exit(){}
}
