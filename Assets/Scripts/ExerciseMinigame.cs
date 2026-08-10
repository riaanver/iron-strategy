using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExerciseMinigame : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject minigamePanel;
    [SerializeField] private Slider timingSlider;
    [SerializeField] private TMP_Text instructionText;

    [Header("Timing")]
    [SerializeField, Min(0.1f)] private float markerSpeed = 1.5f;
    [SerializeField, Range(0f, 1f)] private float targetMinimum = 0.4f;
    [SerializeField, Range(0f, 1f)] private float targetMaximum = 0.6f;

    [Header("Player")]
    [SerializeField] private PlayerController playerController;

    private GymEquipment activeEquipment;
    private float markerPosition;
    private float markerDirection = 1f;
    private bool minigameActive;

    private void Start()
    {
        minigamePanel.SetActive(false);
    }

    private void Update()
    {
        if (!minigameActive)
        {
            return;
        }

        MoveMarker();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            CheckTiming();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseMinigame();
        }
    }

    public void StartMinigame(GymEquipment equipment)
    {
        if (minigameActive)
        {
            return;
        }

        activeEquipment = equipment;
        minigameActive = true;

        markerPosition = 0f;
        markerDirection = 1f;
        timingSlider.value = markerPosition;

        instructionText.text = "Press SPACE in the green zone";

        minigamePanel.SetActive(true);
        playerController.SetInputEnabled(false);
    }

    private void MoveMarker()
    {
        markerPosition +=
            markerDirection * markerSpeed * Time.deltaTime;

        if (markerPosition >= 1f)
        {
            markerPosition = 1f;
            markerDirection = -1f;
        }

        else if (markerPosition <= 0f)
        {
            markerPosition = 0f;
            markerDirection = 1f;
        }

        timingSlider.value = markerPosition;
    }

    private void CheckTiming()
    {
        bool hitTarget =
            markerPosition >= targetMinimum &&
            markerPosition <= targetMaximum;

        if (hitTarget)
        {
            instructionText.text = "Good rep!";
            activeEquipment.CompleteRepetition();
        }
        else
        {
            instructionText.text = "Missed!";
        }

        Invoke(nameof(CloseMinigame), 0.5f);
    }

    private void CloseMinigame()
    {
        CancelInvoke(nameof(CloseMinigame));

        minigameActive = false;
        activeEquipment = null;

        minigamePanel.SetActive(false);
        playerController.SetInputEnabled(true);
    }
}