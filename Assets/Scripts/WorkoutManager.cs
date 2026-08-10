using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

[Serializable]
public class WorkoutObjective
{
    public string exerciseName;

    [Min(1)]
    public int requiredRepititions = 3;

    [HideInInspector]
    public int completedRepititions;

    public bool IsComplete =>
        completedRepititions >= requiredRepititions;
}

[Serializable]
public class WorkoutDay
{
    public string dayName = "Workout Day";

    [Min(1f)]
    public float duration = 60f;

    public List<WorkoutObjective> objectives =
        new List<WorkoutObjective>();
}

public class WorkoutManager : MonoBehaviour
{
    [Header("Workout Days")]
    [SerializeField] private List<WorkoutDay> workoutDays =
        new List<WorkoutDay>();

    [Header("Player")]
    [SerializeField] private PlayerEnergy playerEnergy;

    [Header("UI")]
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject nextDayButton;

    private int currentDayIndex;
    private float remainingTime;
    private bool workoutEnded;

    private WorkoutDay CurrentDay =>
        workoutDays[currentDayIndex];

    private void Start()
    {
        if (workoutDays.Count == 0)
        {
            Debug.LogError(
                "WorkoutManager requires at least one workout day.",
                this
            );

            enabled = false;
            return;
        }

        currentDayIndex = 0;
        StartCurrentDay();
    }

    private void Update()
    {
        if  (workoutEnded)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            FailWorkout();
        }

        UpdateTimerUI();
    }

    public void RecordExercise(string exerciseName)
    {
        if (workoutEnded)
        {
            return;
        }

        WorkoutObjective objective =
            CurrentDay.objectives.Find(item =>
                item.exerciseName == exerciseName);

        if (objective == null || objective.IsComplete)
        {
            return;
        }

        objective.completedRepititions++;

        UpdateObjectiveUI();
        CheckForWorkoutCompletion();
    }

    public void StartNextDay()
    {
        if (!workoutEnded)
        {
            return;
        }

        if (currentDayIndex >= workoutDays.Count - 1)
        {
            return;
        }

        currentDayIndex++;
        StartCurrentDay();
    }

    private void StartCurrentDay()
    {
        workoutEnded = false;
        remainingTime = CurrentDay.duration;

        foreach (WorkoutObjective objective in CurrentDay.objectives)
        {
            objective.completedRepititions = 0;
        }

        if (playerEnergy != null)
        {
            playerEnergy.ResetEnergy();
        }

        if (resultText != null)
        {
            resultText.gameObject.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        if (nextDayButton != null)
        {
            nextDayButton.SetActive(false);
        }

        UpdateObjectiveUI();
        UpdateTimerUI();
    }
    
    public bool IsExerciseRequired(string exerciseName)
    {
        if (workoutEnded)
        {
            return false;
        }

        WorkoutObjective objective =
            CurrentDay.objectives.Find(item =>
                item.exerciseName == exerciseName);

        return objective != null && !objective.IsComplete;
    }

    private void CheckForWorkoutCompletion()
    {
        bool allComplete =
            CurrentDay.objectives.Count > 0 &&
            CurrentDay.objectives.TrueForAll(
                objectiveText => objectiveText.IsComplete
            );

        if (allComplete)
        {
            CompleteWorkout();
        }
    }

    private void CompleteWorkout()
    {
        workoutEnded = true;

        bool hasAnotherDay =
            currentDayIndex < workoutDays.Count - 1;

        if (hasAnotherDay)
        {
            ShowResult(
                $"{CurrentDay.dayName} Complete!",
                Color.green
            );

            if (nextDayButton != null)
            {
                nextDayButton.SetActive(true);
            }
        }

        else
        {
            ShowResult(
                "All Workouts Complete!",
                Color.green
            );

            if (restartButton != null)
            {
                restartButton.SetActive(true);
            }
        }
    }

    private void FailWorkout()
    {
        workoutEnded = true;

        ShowResult("Workout Failed", Color.red);

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    private void ShowResult(string message, Color color)
    {
        if (resultText == null)
        {
            Debug.LogError(
                "Result Text has not been assigned!",
                this
            );

            return;
        }

        resultText.text = message;
        resultText.color = color;
        resultText.gameObject.SetActive(true);
    }

    private void UpdateObjectiveUI()
    {
        if (objectiveText == null)
        {
            return;
        }

        StringBuilder display = new StringBuilder();

        display.AppendLine(CurrentDay.dayName.ToUpper());

        foreach (WorkoutObjective objective in CurrentDay.objectives)
        {
            string status = objective.IsComplete ? "✓" : "•";

            display.AppendLine(
                $"{status} {objective.exerciseName}: " +
                $"{objective.completedRepititions}/" +
                $"{objective.requiredRepititions}"
            );
        }

        objectiveText.text = display.ToString();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null)
        {
            return;
        }

        int totalSeconds =
            Mathf.CeilToInt(remainingTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text =
            $"Time: {minutes:00}:{seconds:00}";

        timerText.color =
            remainingTime <= 10f ? Color.red : Color.white;
    }
}