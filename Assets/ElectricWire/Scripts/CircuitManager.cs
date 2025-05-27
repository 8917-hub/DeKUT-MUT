using UnityEngine;
using ElectricWire;

public class CircuitManager : MonoBehaviour
{
    [Header("Circuit Scope")]
    [Tooltip("Only components under this GameObject will be considered in the circuit.")]
    [SerializeField] private Transform circuitScopeRoot;

    [Header("Door Control")]
    [Tooltip("DoorRotator to activate when the circuit is completed.")]
    [SerializeField] private DoorRotator doorRotator;

    [Header("Debug")]
    [SerializeField] private bool verboseLogs = true;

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

        // Manually filter to ensure proper scope
        ElectricComponent[] allComponents = GameObject.FindObjectsOfType<ElectricComponent>(true);
        ElectricSwitch[] allSwitches = GameObject.FindObjectsOfType<ElectricSwitch>(true);
        ElectricLamp[] allLamps = GameObject.FindObjectsOfType<ElectricLamp>(true);

        ElectricComponent[] components = System.Array.FindAll(allComponents, comp => IsUnderScope(comp.transform));
        ElectricSwitch[] switches = System.Array.FindAll(allSwitches, sw => IsUnderScope(sw.transform));
        ElectricLamp[] lamps = System.Array.FindAll(allLamps, lamp => IsUnderScope(lamp.transform));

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

        bool allSwitchesOn = true;
        if (switches.Length == 0)
        {
            if (verboseLogs) Debug.LogWarning($"⚠️ [{name}] No switches found in this circuit.");
            allSwitchesOn = false;
        }
        else
        {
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
    }

    private bool IsUnderScope(Transform obj)
    {
        return obj != null && obj.IsChildOf(circuitScopeRoot);
    }
}
