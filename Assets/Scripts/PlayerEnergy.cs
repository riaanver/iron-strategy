using TMPro;
using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Energy")]
    [SerializeField, Min(1)] private int maximumEnergy = 100;

    [Header("UI")]
    [SerializeField] private TMP_Text energyText;

    private int currentEnergy;

    public int CurrentEnergy => currentEnergy;
    public int MaximumEnergy => maximumEnergy;

    private void Start()
    {
        currentEnergy = maximumEnergy;
        UpdateEnergyUI();
    }

    public bool TrySpendEnergy(int amount)
    {
        if (amount <= 0)
        {
            return true;
        }

        if (currentEnergy < amount)
        {
            Debug.Log("Not enough energy!");
            return false;
        }

        currentEnergy -= amount;
        UpdateEnergyUI();

        return true;
    }

    public void RestoreEnergy(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentEnergy = Mathf.Min(
            currentEnergy + amount,
            maximumEnergy
        );

        UpdateEnergyUI();
    }

    public void ResetEnergy()
    {
        currentEnergy = maximumEnergy;
        UpdateEnergyUI();
    }

    private void UpdateEnergyUI()
    {
        if (energyText != null)
        {
            energyText.text =
                $"Energy: {currentEnergy}/{maximumEnergy}";
        }
    }
}