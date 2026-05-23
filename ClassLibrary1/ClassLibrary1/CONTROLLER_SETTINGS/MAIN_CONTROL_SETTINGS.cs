using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization; // Added for easy searching in the list




namespace CEViS_FlexibleLightControl
{
    [Serializable]

    public enum ControllerType { Controller1, Controller2 }

    [XmlInclude(typeof(DimmerLight))]
    [Serializable]
    public abstract class ControllerSettings
    {
        // Added Type here so each setting knows which controller it belongs to
        public ControllerType Type { get; set; }
        public int Intensity { get; set; }
    
        public string ComPort { get; set; }
        public abstract bool IsValid();
    }

    [Serializable]
    public class DimmerLight : ControllerSettings
    {
        public DimmerLight() { }
        public DimmerLight(ControllerType type, int intensity, string comPort)
        {
            Type = type;
            Intensity = intensity;
            ComPort = comPort;
        }

        public override bool IsValid() => Intensity >= 0 && Intensity <= 100;


        public void UpdateSettings(ControllerType type, int intensity)
        {

        }
    }

    [Serializable]
    public class SettingsManager
    {
        public List<ControllerSettings> AllSettings { get; set; } = new List<ControllerSettings>();

    }
}

