using UnityEngine;

public class GymEquipment : MonoBehaviour, IGridInteractable
{
    [Header("Grid")]
    [SerializeField] private GymGrid gymGrid;
    [SerializeField] private Vector2Int gridCoordinates;

    [Header("Equipment")]
    [SerializeField] private string equipmentName = "Bench Press";
    [SerializeField, Min(0)] private int energyCost = 10;
    [SerializeField] private PlayerEnergy playerEnergy;
    [SerializeField] private WorkoutManager workoutManager;
    [SerializeField] private ExerciseMinigame exerciseMinigame;

    public string EquipmentName => equipmentName;

    private void Start()
    {
        GridNode node = gymGrid.GetNode(gridCoordinates);

        if (node == null)
        {
            Debug.LogError(
                $"{equipmentName} is outside the grid.",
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
            if (workoutManager != null && 
            !workoutManager.IsExerciseRequired(equipmentName))
            {
                return $"{equipmentName} complete";
            }

            return $"Press E to work out: {equipmentName}";
        }
    }

    public void Interact()
    {
        if (workoutManager == null ||
            !workoutManager.IsExerciseRequired(equipmentName))
        {
            Debug.Log(
                $"{equipmentName} is not currently required."
            );

            return;
        }

        if (playerEnergy == null)
        {
            Debug.LogError(
                $"{equipmentName} requires PlayerEnergy.",
                this
            );

            return;
        }

        if (exerciseMinigame == null)
        {
            Debug.LogError(
                $"{equipmentName} requires an ExerciseMinigame.",
                this
            );

            return;
        }

        if (!playerEnergy.TrySpendEnergy(energyCost))
        {
            return;
        }

        exerciseMinigame.StartMinigame(this);
    }

    public void CompleteRepetition()
    {
        if (workoutManager != null)
        {
            workoutManager.RecordExercise(equipmentName);
        }
    }
}