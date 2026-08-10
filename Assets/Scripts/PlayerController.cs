using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GymGrid gymGrid;

    [Header("UI")]
    [SerializeField] private TMP_Text interactionPromptText;

    [Header("Starting Position")]
    [SerializeField] private Vector2Int startingCoordinates;

    private Vector2Int currentCoordinates;

    public Vector2Int CurrentCoordinates => currentCoordinates;

    private bool inputEnabled = true;

    private void Start()
    {
        if (gymGrid == null)
        {
            Debug.LogError(
                "PlayerController requires a GymGrid reference.",
                this
            );

            enabled = false;
            return;
        }

        if (!gymGrid.IsInsideGrid(startingCoordinates))
        {
            Debug.LogError(
                $"Starting position {startingCoordinates} is outside the grid.",
                this
            );

            enabled = false;
            return;
        }

        currentCoordinates = startingCoordinates;
        UpdateWorldPosition();
        UpdateInteractionPrompt();
    }

    private Vector2Int facingDirection = Vector2Int.up;

    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;

        if (!inputEnabled)
        {
            HideInteractionPrompt();
        }
        else
        {
            UpdateInteractionPrompt();
        }
    }

    private void UpdateInteractionPrompt()
    {
        if (interactionPromptText == null)
        {
            return;
        }

        Vector2Int targetCoordinates =
            currentCoordinates + facingDirection;

        GridNode targetNode =
            gymGrid.GetNode(targetCoordinates);

        if (targetNode == null ||
            targetNode.Interactable == null)
        {
            HideInteractionPrompt();
            return;
        }

        interactionPromptText.text =
            targetNode.Interactable.InteractionPrompt;

        interactionPromptText.gameObject.SetActive(true);
    }

    private void HideInteractionPrompt()
    {
        if (interactionPromptText != null)
        {
            interactionPromptText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!inputEnabled)
        {
            return;
        }

        Vector2Int movement = ReadMovementInput();

        if (movement != Vector2Int.zero)
        {
            facingDirection = movement;
            TryMove(movement);
            UpdateInteractionPrompt();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private Vector2Int ReadMovementInput()
    {
        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
        {
            return Vector2Int.up;
        }

        if (Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow))
        {
            return Vector2Int.down;
        }

        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
        {
            return Vector2Int.left;
        }

        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            return Vector2Int.right;
        }

        return Vector2Int.zero;
    }

    private void TryMove(Vector2Int direction)
    {
        Vector2Int targetCoordinates = currentCoordinates + direction;
        GridNode targetNode = gymGrid.GetNode(targetCoordinates);

        if (targetNode == null || !targetNode.IsWalkable)
        {
            return;
        }

        currentCoordinates = targetCoordinates;
        UpdateWorldPosition();
        UpdateInteractionPrompt();
    }

    private void TryInteract()
    {
        Vector2Int targetCoordinates = currentCoordinates + facingDirection;

        GridNode targetNode = gymGrid.GetNode(targetCoordinates);

        if (targetNode == null || targetNode.Interactable == null)
        {
            return;
        }

        targetNode.Interactable.Interact();

        UpdateInteractionPrompt();
    }

    private void UpdateWorldPosition()
    {
        transform.position =
            gymGrid.GridToWorldPosition(currentCoordinates);
    }
}