using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Professional Health Bar that syncs with a Health.cs component.
/// This ensures technical stability by correctly referencing character stats.
/// </summary>
public class HealthDisplay : UIelement
{
    [Header("UI References")]
    public Slider healthSlider;
    public Image fillImage;

    [Header("Target Tracking")]
    [Tooltip("The Health script attached to the Player")]
    public Health playerHealth;

    [Header("Visual Settings")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Color healthyColor = Color.green;
    [SerializeField] private Color criticalColor = Color.red;

    private void Start()
    {
        // Automatically try to find the player's health component if not assigned
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Health>();
            }
        }

        // Initialize the slider value immediately
        if (playerHealth != null && healthSlider != null)
        {
            healthSlider.value = (float)playerHealth.currentHealth / playerHealth.maximumHealth;
        }
    }

    /// <summary>
    /// Updates the slider and color based on the current health state.
    /// This provides clear feedback to the player (HUD and Feedback criteria).
    /// </summary>
    public void UpdateHealthBar()
    {
        if (healthSlider == null || playerHealth == null) return;

        // Calculate target percentage. 
        // NOTE: If your Health.cs uses different names (like 'hp' or 'maxHp'), change them here.
        float targetValue = (float)playerHealth.currentHealth / playerHealth.maximumHealth;

        // Smooth interpolation for a "polished" visual feel
        healthSlider.value = Mathf.MoveTowards(healthSlider.value, targetValue, Time.deltaTime * smoothSpeed);

        // Feedback through color: shifts from Green to Red as health drops
        if (fillImage != null)
        {
            fillImage.color = Color.Lerp(criticalColor, healthyColor, healthSlider.value);
        }
    }

    public override void UpdateUI()
    {
        // Call base logic from the provided UIelement framework
        base.UpdateUI();

        // Execute the fancy health bar logic
        UpdateHealthBar();
    }
}