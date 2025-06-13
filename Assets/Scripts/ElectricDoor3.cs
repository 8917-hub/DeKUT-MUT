using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElectricWire
{
    public class ElectricDoor3 : ElectricComponent
    {
        public bool oneSideOnlyConnection = false;

        [Tooltip("Exact name of the scene to load when door opens")]
        public string nextSceneName = "ROOM2";

        private bool previousState = false;

        #region IWire interface

        public override void DisconnectWire(bool isInput, int index)
        {
            base.DisconnectWire(isInput, index);
            GetSetIsEnergized = false;
            SetIsOn(GetSetIsEnergized);
        }

        public override bool IsWireConnected(bool isInput, int index)
        {
            if (!oneSideOnlyConnection)
                return base.IsWireConnected(isInput, index);
            else
                return wireInputIsConnected.Length > index && (wireInputIsConnected[0] || wireInputIsConnected[1]);
        }

        public override void EnergizeByWire(bool onOff, int index)
        {
            Debug.Log("EnergizeByWire called. onOff = " + onOff);
            GetSetIsEnergized = onOff;
            SetIsOn(GetSetIsEnergized);
        }

        #endregion

        public override void SetIsOn(bool isOn)
        {
            base.SetIsOn(isOn);
            Debug.Log("SetIsOn called with isOn = " + isOn);

            if (isOn && !previousState)
            {
                previousState = true;
                Debug.Log("Door opened!");

                if (!string.IsNullOrEmpty(nextSceneName) && SceneManager.GetActiveScene().name != nextSceneName)
                {
                    var cm = GameObject.FindObjectOfType<CircuitManager>();
                    if (cm != null)
                    {
                        cm.TriggerSceneTransition(nextSceneName);
                    }
                    else
                    {
                        SceneManager.LoadScene(nextSceneName);
                    }
                }
            }
            else if (!isOn)
            {
                previousState = false;
            }
        }

        private void OnMouseDown()
        {
            if (ElectricManager.electricManager.CanTriggerComponent())
            {
                Debug.Log("Mouse click toggled door state.");
                SetIsOn(!IsOn());
            }
        }
    }
}
