using UnityEngine;

public class RecoveryStation : MonoBehaviour, IGridInteractable
{
    [Header("Grid")]
    [SerializeField] private GymGrid gymGrid;
    [SerializeField] private Vector2Int gridCoordinates;

    [Header("Recovery")]
    [SerializeField] private PlayerEnergy playerEnergy;
    [SerializeField, Min(1)] private int recoveryAmount = 25;

    private void Start()
    {
        GridNode node = gymGrid.GetNode(gridCoordinates);

        if (node == null)
        {
            Debug.LogError(
                $"Recovery station is outside the grid at {gridCoordinates}.",
                this
            );

            return;
        }

        node.IsWalkable = false;
        node.Interactable = this;

        transform.position =
            gymGrid.GridToWorldPosition(gridCoordinates)
            + Vector3.up;
    }

    public string InteractionPrompt
    {
        get
        {
            if (playerEnergy != null && 
            playerEnergy.CurrentEnergy >= 
            playerEnergy.MaximumEnergy)
            {
                return "Energy is full";
            }

            return $"Press E to drink water: (+{recoveryAmount} Energy)";
        }
    }

    public void Interact()
    {
        if (playerEnergy == null)
        {
            Debug.LogError(
                "RecoveryStation requires a PlayerEnergy reference.",
                this
            );

            return;
        }

        if (playerEnergy.CurrentEnergy >= playerEnergy.MaximumEnergy)
        {
            Debug.Log("Energy is already full.");
            return;
        }

        playerEnergy.RestoreEnergy(recoveryAmount);

        Debug.Log($"Recovered {recoveryAmount} energy.");
    }
}
