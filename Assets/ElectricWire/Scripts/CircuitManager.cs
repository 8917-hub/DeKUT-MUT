using UnityEngine;
using ElectricWire;

public class CircuitManager : MonoBehaviour
{
    public static CircuitManager Instance;

    [Header("Circuit Scope")]
    [Tooltip("Only components under this GameObject will be considered in the circuit.")]
    [SerializeField] private Transform circuitScopeRoot;

    [Header("Door Control")]
    [Tooltip("DoorRotator to activate when the circuit is completed.")]
    [SerializeField] private DoorRotator doorRotator;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void CheckCircuitState()
    {
        if (circuitScopeRoot == null)
        {
            Debug.LogError("❌ Circuit scope root is not assigned.");
            return;
        }

        // Get all circuit-relevant components within scope
        ElectricComponent[] components = circuitScopeRoot.GetComponentsInChildren<ElectricComponent>(true);
        ElectricSwitch[] switches = circuitScopeRoot.GetComponentsInChildren<ElectricSwitch>(true);
        ElectricLamp[] lamps = circuitScopeRoot.GetComponentsInChildren<ElectricLamp>(true);

        // 1. Check connectivity
        bool allConnected = true;
        foreach (var comp in components)
        {
            if (!comp.IsConnected())
            {
                Debug.LogWarning($"❌ Component '{comp.name}' is NOT fully connected.");
                allConnected = false;
            }
            else
            {
                Debug.Log($"✅ Component '{comp.name}' is connected.");
            }
        }

        // 2. Check switch states
        bool allSwitchesOn = true;
        if (switches.Length == 0)
        {
            Debug.LogWarning("⚠️ No switches found in this circuit.");
            allSwitchesOn = false;
        }
        else
        {
            foreach (var sw in switches)
            {
                if (!sw.IsOn())
                {
                    Debug.Log($"🔌 Switch '{sw.name}' is OFF.");
                    allSwitchesOn = false;
                }
                else
                {
                    Debug.Log($"🔌 Switch '{sw.name}' is ON.");
                }
            }
        }

        // 3. Determine final circuit state
        bool circuitComplete = allConnected && allSwitchesOn;

        // 4. Update lamps
        foreach (var lamp in lamps)
        {
            lamp.SetLampOn(circuitComplete);
        }

        // 5. Control the door
        if (doorRotator != null)
        {
            doorRotator.TurnOnOff(circuitComplete);
            Debug.Log($"🚪 Door has been {(circuitComplete ? "opened" : "closed")}.");
        }

        // 6. Log status
        if (circuitComplete)
        {
            Debug.Log("✅✅ Circuit completed. All bulbs ON and door activated.");
        }
        else
        {
            Debug.Log("💤 Circuit incomplete. Bulbs OFF and door closed.");
        }
    }
}
