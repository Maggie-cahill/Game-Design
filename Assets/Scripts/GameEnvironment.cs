using UnityEngine;
using System.Collections.Generic;

public class GameEnvironment : MonoBehaviour
{
    public static GameEnvironment Instance {get; private set; }

    [SerializeField] private List<Transform> checkpoints = new List<Transform>();

    public int CheckpointCount => checkpoints.Count;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public Transform GetCheckPoint(int index)
    {
        if (index < 0 || index >= checkpoints.Count)
        {
            return null;
        }

        return checkpoints[index];
    }
}
