using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Namoos
{
    /// Sun, sky, haze and colours for each time of day.
    public static class Look
    {
        public static Camera Apply(Transform owner, string mood)
        {
            GameObject g = new GameObject("Camera"); g.transform.SetParent(owner, false); g.tag = "MainCamera"; Camera cam = g.AddComponent<Camera>(); g.AddComponent<AudioListener>(); cam.nearClipPlane = .15f; cam.farClipPlane = 2600; cam.fieldOfView = 60; cam.allowHDR = true;
            bool night = mood == "night", eve = mood == "sunset"; Light s = new GameObject("Sun").AddComponent<Light>(); s.transform.SetParent(owner, false); s.type = LightType.Directional; s.shadows = LightShadows.Soft; s.shadowStrength = night ? .7f : .85f; s.color = night ? Data.Hex(0x9DB8FF) : eve ? Data.Hex(0xFFC48A) : Data.Hex(0xFFF1DE); s.intensity = night ? 1.0f : eve ? 1.1f : 1.0f; s.transform.rotation = Quaternion.Euler(night ? 48 : eve ? 24 : 46, eve ? -52 : -34, 0);
            if (mood == "winter") { s.color = Data.Hex(0xF4F2FF); s.intensity = .98f; s.transform.rotation = Quaternion.Euler(28, -34, 0); } if (mood == "haze") { s.color = Data.Hex(0xFFE3B4); s.intensity = .95f; s.shadowStrength = .65f; }
            RenderSettings.sun = s; RenderSettings.skybox = Resources.Load<Material>("Mats/Sky_" + mood); Material sky = RenderSettings.skybox; if (sky != null) sky.SetVector("_SunDir", s.transform.forward * -1);
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = night ? Data.Hex(0x3A4C86) : eve ? Data.Hex(0xA98BB0) : Data.Hex(0xA9CBEA); RenderSettings.ambientEquatorColor = night ? Data.Hex(0x3C4470) : eve ? Data.Hex(0xD69A80) : Data.Hex(0xD9CDBB); RenderSettings.ambientGroundColor = night ? Data.Hex(0x2C2C48) : eve ? Data.Hex(0x9A6450) : Data.Hex(0xB08C6A);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Fog(mood); RenderSettings.fogStartDistance = 170; RenderSettings.fogEndDistance = 1150;
            if (mood == "winter") { RenderSettings.ambientSkyColor = Data.Hex(0xB4C6E0); RenderSettings.ambientEquatorColor = Data.Hex(0xCBD2DA); RenderSettings.ambientGroundColor = Data.Hex(0xA49C90); } if (mood == "haze") { RenderSettings.fogStartDistance = 70; RenderSettings.fogEndDistance = 780; RenderSettings.ambientSkyColor = Data.Hex(0xC9BFA6); }
            UniversalAdditionalCameraData u = cam.GetUniversalAdditionalCameraData(); u.renderPostProcessing = true; u.antialiasing = AntialiasingMode.FastApproximateAntialiasing; Volume v = new GameObject("Look").AddComponent<Volume>(); v.transform.SetParent(owner); v.isGlobal = true; v.priority = 10; VolumeProfile p = ScriptableObject.CreateInstance<VolumeProfile>(); v.profile = p;
            Tonemapping t = p.Add<Tonemapping>(true); t.mode.Override(TonemappingMode.Neutral); Bloom b = p.Add<Bloom>(true); b.threshold.Override(1.05f); b.intensity.Override(.35f); b.scatter.Override(.6f); ColorAdjustments c = p.Add<ColorAdjustments>(true); c.postExposure.Override(night ? .30f : .16f); c.contrast.Override(8); c.saturation.Override(14); Vignette n = p.Add<Vignette>(true); n.intensity.Override(.18f); n.smoothness.Override(.5f); return cam;
        }
        public static Color Fog(string mood) { return mood == "winter" ? Data.Hex(0xDCE4EE) : mood == "haze" ? Data.Hex(0xE2CDA2) : mood == "night" ? Data.Hex(0x35457F) : mood == "sunset" ? Data.Hex(0xF3B07E) : Data.Hex(0xF3E3C3); }
    }
}
