using UnityEngine;
using UnityEngine.SceneManagement;
using ElectricWire;

public class CircuitManager : MonoBehaviour
{
    [Header("Circuit Scope")]
    [SerializeField] private Transform circuitScopeRoot;

    [Header("Door Control")]
    [SerializeField] private DoorRotator doorRotator;

    [Header("UI")]
    [SerializeField] private UIManager uiManager;

    [Header("Timer Settings")]
    [SerializeField] private float countdownMinutes = 5f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip winSound;

    [Header("Scene Transition")]
    [Tooltip("Name of the next scene to load when circuit is completed.")]
    [SerializeField] private string nextSceneName;

    [Header("Debug")]
    [SerializeField] private bool verboseLogs = true;

    private bool timerStarted = false;
    private float remainingTime;
    private bool circuitCompletedOnce = false;
    private bool timerExpired = false;
    private bool sceneLoaded = false;

    private void Start()
    {
        if (circuitScopeRoot == null)
        {
            Debug.LogError($"❌ [{name}] Circuit scope root is not assigned.");
            return;
        }

        if (!transform.IsChildOf(circuitScopeRoot))
        {
            Debug.LogWarning($"⚠️ [{name}] CircuitManager is not a child of its assigned scope root '{circuitScopeRoot.name}'. This may lead to unexpected behavior.");
        }

        if (uiManager == null)
        {
            Debug.LogWarning($"⚠️ [{name}] UIManager not assigned. Timer and score won't be updated.");
        }

        remainingTime = countdownMinutes * 60f;
    }

    private void Update()
    {
        if (timerStarted && !circuitCompletedOnce && !timerExpired)
        {
            remainingTime -= Time.deltaTime;
            remainingTime = Mathf.Max(0, remainingTime);

            if (uiManager != null)
            {
                uiManager.UpdateTimerDisplay(remainingTime);
            }

            if (remainingTime <= 0)
            {
                timerExpired = true;
                timerStarted = false;

                if (verboseLogs)
                    Debug.Log($"⌛ [{name}] Time expired! Circuit not completed in time.");
            }
        }
    }

    public void CheckCircuitState()
    {
        if (circuitScopeRoot == null)
        {
            Debug.LogError($"❌ [{name}] Circuit scope root is not assigned.");
            return;
        }

        if (verboseLogs)
        {
            Debug.Log($"🔎 [{name}] Checking circuit under scope: {circuitScopeRoot.name}");
        }

        if (!timerStarted)
        {
            timerStarted = true;
            remainingTime = countdownMinutes * 60f;
            if (verboseLogs) Debug.Log($"⏱️ [{name}] Countdown timer started from {countdownMinutes} minute(s).");
        }

        ElectricComponent[] components = System.Array.FindAll(
            GameObject.FindObjectsByType<ElectricComponent>(FindObjectsInactive.Include, FindObjectsSortMode.None),
            comp => IsUnderScope(comp.transform)
        );

        ElectricSwitch[] switches = System.Array.FindAll(
            GameObject.FindObjectsByType<ElectricSwitch>(FindObjectsInactive.Include, FindObjectsSortMode.None),
            sw => IsUnderScope(sw.transform)
        );

        ElectricLamp[] lamps = System.Array.FindAll(
            GameObject.FindObjectsByType<ElectricLamp>(FindObjectsInactive.Include, FindObjectsSortMode.None),
            lamp => IsUnderScope(lamp.transform)
        );

        bool allConnected = true;
        foreach (var comp in components)
        {
            if (!comp.IsConnected())
            {
                if (verboseLogs) Debug.LogWarning($"❌ [{name}] Component '{comp.name}' is NOT fully connected.");
                allConnected = false;
            }
            else
            {
                if (verboseLogs) Debug.Log($"✅ [{name}] Component '{comp.name}' is connected.");
            }
        }

        bool allSwitchesOn = switches.Length > 0;
        foreach (var sw in switches)
        {
            if (!sw.IsOn())
            {
                if (verboseLogs) Debug.Log($"🔌 [{name}] Switch '{sw.name}' is OFF.");
                allSwitchesOn = false;
            }
            else
            {
                if (verboseLogs) Debug.Log($"🔌 [{name}] Switch '{sw.name}' is ON.");
            }
        }

        bool circuitComplete = allConnected && allSwitchesOn;

        foreach (var lamp in lamps)
        {
            lamp.SetLampOn(circuitComplete);
        }

        if (doorRotator != null)
        {
            doorRotator.TurnOnOff(circuitComplete);
            if (verboseLogs)
                Debug.Log($"🚪 [{name}] Door has been {(circuitComplete ? "opened" : "closed")}.");
        }

        if (verboseLogs)
        {
            Debug.Log(circuitComplete
                ? $"✅✅ [{name}] Circuit completed. All bulbs ON and door activated."
                : $"💤 [{name}] Circuit incomplete. Bulbs OFF and door closed.");
        }

        if (circuitComplete && !circuitCompletedOnce)
        {
            circuitCompletedOnce = true;
            timerStarted = false;

            int score = CalculateScoreFromTime(remainingTime);

            if (uiManager != null)
            {
                uiManager.AddScore(score);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(score);
                GameManager.Instance.timeRemaining = remainingTime;
                GameManager.Instance.RecordLevelCompletion();
            }

            if (winSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(winSound);
            }

            if (verboseLogs)
            {
                Debug.Log($"🎉 [{name}] Score awarded based on remaining time: {remainingTime:F1} seconds.");
            }

            // ✅ Load next scene if specified
            if (!sceneLoaded && !string.IsNullOrEmpty(nextSceneName))
            {
                sceneLoaded = true;
                if (verboseLogs) Debug.Log($"🌐 [{name}] Loading next scene: {nextSceneName}");
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }

    public void TriggerSceneTransition(string sceneName)
    {
        if (!sceneLoaded)
        {
            sceneLoaded = true;
            if (verboseLogs) Debug.Log($"🌐 [{name}] Scene transition triggered externally to: {sceneName}");
            SceneManager.LoadScene(sceneName);
        }
    }

    private bool IsUnderScope(Transform obj)
    {
        return obj != null && obj.IsChildOf(circuitScopeRoot);
    }

    private int CalculateScoreFromTime(float timeLeft)
    {
        if (timeLeft > 240f) return 100;
        if (timeLeft > 180f) return 75;
        if (timeLeft > 120f) return 50;
        return 25;
    }
}
