using UnityEngine;

public class Chasing : State
{
    private float unseenTime;
    private Vector3 lastSeenPosition;

    public Chasing(AiController owner): base(owner)
    {
        
    }

    public override void Enter()
    {
        unseenTime = 0.0f;
        Transform player = owner.Player;

        if (player == null)
        {
            Debug.LogError("Chasing cannot find the Player");
            return;
        }

        lastSeenPosition = player.position;

        Debug.Log("Begin Chasing");

        base.Enter();
    }

    public override void Tick()
    {
        EnemyViewpoint viewpoint = owner.Viewpoint;
        Transform player = owner.Player;
        float chaseSpeed = owner.ChaseSpeed;
        float loseSightDelay = owner.LoseSightDelay;

        if (viewpoint == null)
        {
            Debug.LogError("Chasing cannot find  EnemyViewpoint");
            return;
        }

        if (player == null)
        {
            Debug.LogError("Chasing cannot find the player.");
            return;
        }


        float distanceToPlayer = Vector3.Distance(owner.transform.position, player.position);

        if (distanceToPlayer < owner.CatchDistance)
        {
            Debug.Log("Player Caught");
            GameManager.Instance.Lose();
            return;
        }

        bool canSeePlayer = viewpoint.CanSee(player);
        if (canSeePlayer == true)
        {
            unseenTime = 0.0f;
            lastSeenPosition = player.position;
            owner.MoveTowards(lastSeenPosition, chaseSpeed);
            return;
        }

        unseenTime += Time.deltaTime;
        owner.MoveTowards(lastSeenPosition, chaseSpeed);

        if (unseenTime >= loseSightDelay)
        {
            Patrol patrol = new Patrol(owner);
            owner.ChangeState(new Patrol(owner));
        }
    }

    public override void Exit()
    {
        Debug.Log("Stop chasing");
    }
}
