using BepInEx.Configuration;
using System;
using System.Collections.Generic;


namespace AltitudeUIElement
{
    public class AltitudeConfig
    {
        public static ConfigEntry<int> altitudeTextLocation;

        //public static ConfigEntry<int> popupInt;


        public static void AllConfigs(ConfigFile cfg)
        {
            altitudeTextLocation = cfg.Bind("General", "Location to display the altitude text. 0 for ", 0);
        }


    }
}
