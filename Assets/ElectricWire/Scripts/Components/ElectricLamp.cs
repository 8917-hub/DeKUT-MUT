using System;
using UnityEngine;

namespace ElectricWire
{
    [Serializable]
    public class ElectricLampJsonData
    {
        public bool isOn;

        public ElectricLampJsonData(bool isOn)
        {
            this.isOn = isOn;
        }
    }

    public class ElectricLamp : ElectricComponent, ISaveJsonData
    {
        [SerializeField] private GameObject spotLightObject;
        [SerializeField] private CircuitManager circuitManager;

        #region ISaveJsonData

        public string GetJsonData()
        {
            return JsonUtility.ToJson(new ElectricLampJsonData(GetSetIsOn));
        }

        public void SetupFromJsonData(string jsonData)
        {
            ElectricLampJsonData data = JsonUtility.FromJson<ElectricLampJsonData>(jsonData);
            if (data == null)
            {
                Debug.LogWarning("⚠️ No JSON data found for lamp: " + name + ". Resave might fix this.");
                return;
            }

            GetSetIsOn = data.isOn;
            UpdateLightState();
        }

        #endregion

        #region Interaction and State Logic

        public override void SetIsEnergize(bool newIsEnergized)
        {
            base.SetIsEnergize(newIsEnergized);
            UpdateLightState();
        }

        public override void SetIsOn(bool newIsOn)
        {
            base.SetIsOn(newIsOn);
            UpdateLightState();
        }

        public override void DisconnectWire(bool isInput, int index)
        {
            base.DisconnectWire(isInput, index);
            GetSetIsEnergized = false;
            UpdateLightState();
        }


        //private void OnMouseDown()
        //{
        //    if (ElectricManager.electricManager != null && ElectricManager.electricManager.CanTriggerComponent())
        //    {
        //        GetSetIsOn = !GetSetIsOn;
        //        UpdateLightState();
        //        circuitManager?.CheckCircuitState();
        //    }
        //}

        public void SetLampOn(bool isOn)
        {
            GetSetIsOn = isOn;
            UpdateLightState();
        }

        private void UpdateLightState()
        {
            bool shouldBeLit = GetSetIsOn;

            if (spotLightObject != null)
            {
                spotLightObject.SetActive(shouldBeLit);
            }

            Debug.Log($"{name} light state updated: {(shouldBeLit ? "ON" : "OFF")}");
        }

        #endregion
    }
}
