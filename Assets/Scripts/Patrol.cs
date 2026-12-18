using UnityEngine;

public class Patrol : State
{
    public Patrol(AiController owner) : base(owner)
    {
        
    }

    public override void Enter()
    {
        Debug.Log("Patrolling now");
        base.Enter();
    }

    public override void Tick()
    {
        bool canSeePlayer = owner.Viewpoint.CanSee(owner.Player);

        if (canSeePlayer == true)
        {
            Chasing chaseState = new Chasing(owner);
            owner.ChangeState(chaseState);
            return;
        }

        int checkpointIndex = owner.CheckpointIndex;
        Transform checkpoint = owner.GetCheckpoint(owner.CheckpointIndex);

        if (checkpoint == null)
        {
            return;
        }

        Vector3 destination = checkpoint.position;
        float patrolSpeed = owner.PatrolSpeed;

        owner.MoveTowards(destination, patrolSpeed);

        bool hasArrived = owner.HasReachedDestination();

        if (hasArrived)
        {
            owner.GoToNextCheckpoint();
        }
    }

    public override void Exit()
    {
        Debug.Log("Stopping Patrol");
    }
}
