using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// A "Fancy" version of the Score Display that adds "Juiciness" to the HUD.
/// Features: Smooth score counting (Ticker), UI Shake, and Pulse feedback.
/// </summary>
public class FancyScoreDisplay : UIelement
{
    [Header("UI Components")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Fancy Settings")]
    [Tooltip("How fast the numbers roll up to the current score")]
    [SerializeField] private float countDuration = 0.5f;

    [Tooltip("The color used when the player gains points")]
    [SerializeField] private Color gainColor = Color.green;

    [Header("Juice/Animation")]
    [SerializeField] private float shakeIntensity = 5f;
    [SerializeField] private float pulseScale = 1.25f;

    private int _displayedScore = 0;
    private int _lastActualScore = 0;
    private Vector3 _originalPosition;
    private Vector3 _originalScale;
    private Color _originalColor;

    private Coroutine _countRoutine;
    private Coroutine _shakeRoutine;

    private void Start()
    {
        if (scoreText != null)
        {
            _originalPosition = scoreText.transform.localPosition;
            _originalScale = scoreText.transform.localScale;
            _originalColor = scoreText.color;
        }
        UpdateHighScoreUI();
    }

    /// <summary>
    /// Triggered whenever the UI needs a refresh. 
    /// Instead of snapping numbers, we check if we need to start a "Count Up" effect.
    /// </summary>
    public void DisplayScore()
    {
        if (scoreText == null) return;

        int actualScore = GameManager.score;

        // If the score actually changed, start the fancy effects
        if (actualScore != _lastActualScore)
        {
            TriggerFancyEffects(actualScore);
            _lastActualScore = actualScore;
            UpdateHighScore(actualScore);
        }
    }

    private void TriggerFancyEffects(int targetScore)
    {
        // 1. Start the smooth number rolling (Ticker effect)
        if (_countRoutine != null) StopCoroutine(_countRoutine);
        _countRoutine = StartCoroutine(CountToScore(targetScore));

        // 2. Start the UI Shake and Pulse
        if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
        _shakeRoutine = StartCoroutine(ShakeAndPulseRoutine());
    }

    private IEnumerator CountToScore(int target)
    {
        int startScore = _displayedScore;
        float elapsed = 0;

        while (elapsed < countDuration)
        {
            elapsed += Time.deltaTime;
            // Smoothly interpolate between the old and new score
            _displayedScore = (int)Mathf.Lerp(startScore, target, elapsed / countDuration);
            scoreText.text = $"Score: {_displayedScore}";
            yield return null;
        }

        _displayedScore = target;
        scoreText.text = $"Score: {target}";
    }

    private IEnumerator ShakeAndPulseRoutine()
    {
        float elapsed = 0;
        float duration = 0.2f;

        // Feedback: Change color and scale immediately
        scoreText.color = gainColor;
        scoreText.transform.localScale = _originalScale * pulseScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // Generate a small random offset for the "Shake" effect
            Vector3 randomOffset = new Vector3(
                Random.Range(-1f, 1f) * shakeIntensity,
                Random.Range(-1f, 1f) * shakeIntensity,
                0
            );
            scoreText.transform.localPosition = _originalPosition + randomOffset;

            yield return null;
        }

        // Reset to original state
        scoreText.transform.localPosition = _originalPosition;
        scoreText.transform.localScale = _originalScale;
        scoreText.color = _originalColor;
    }

    private void UpdateHighScore(int score)
    {
        int best = PlayerPrefs.GetInt("HighScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("HighScore", score);
            UpdateHighScoreUI();
        }
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            highScoreText.text = $"Best: {PlayerPrefs.GetInt("HighScore", 0)}";
        }
    }

    public override void UpdateUI()
    {
        base.UpdateUI();
        DisplayScore();
    }
}