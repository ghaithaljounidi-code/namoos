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
            bool night = mood == "night", eve = mood == "sunset"; Light s = new GameObject("Sun").AddComponent<Light>(); s.transform.SetParent(owner, false); s.type = LightType.Directional; s.shadows = LightShadows.Soft; s.shadowStrength = night ? .7f : .85f; s.color = night ? Data.Hex(0x9DB8FF) : eve ? Data.Hex(0xFFC48A) : Data.Hex(0xFFF1DE); s.intensity = night ? .42f : eve ? 1.55f : 1.75f; s.transform.rotation = Quaternion.Euler(night ? 48 : eve ? 24 : 46, eve ? -52 : -34, 0);
            if (mood == "winter") { s.color = Data.Hex(0xF4F2FF); s.intensity = 1.35f; s.transform.rotation = Quaternion.Euler(28, -34, 0); } if (mood == "haze") { s.color = Data.Hex(0xFFE3B4); s.intensity = 1.3f; s.shadowStrength = .65f; }
            RenderSettings.sun = s; RenderSettings.skybox = Resources.Load<Material>("Mats/Sky_" + mood); Material sky = RenderSettings.skybox; if (sky != null) sky.SetVector("_SunDir", s.transform.forward * -1);
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = night ? Data.Hex(0x1E2A4C) : eve ? Data.Hex(0x8C86A8) : Data.Hex(0x8FB0D2); RenderSettings.ambientEquatorColor = night ? Data.Hex(0x1C2238) : eve ? Data.Hex(0xB08672) : Data.Hex(0xB3A896); RenderSettings.ambientGroundColor = night ? Data.Hex(0x141522) : eve ? Data.Hex(0x7A5444) : Data.Hex(0x8A6C50);
            Fire(Vector3.zero, 0, Color.clear); if (sky != null) { Shader.SetGlobalColor("_NmTop", sky.GetColor("_Top")); Shader.SetGlobalColor("_NmMid", sky.GetColor("_Mid")); Shader.SetGlobalColor("_NmLow", sky.GetColor("_Low")); } RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Fog(mood); RenderSettings.fogStartDistance = 170; RenderSettings.fogEndDistance = 1150;
            if (mood == "winter") { RenderSettings.ambientSkyColor = Data.Hex(0xB4C6E0); RenderSettings.ambientEquatorColor = Data.Hex(0xCBD2DA); RenderSettings.ambientGroundColor = Data.Hex(0xA49C90); } if (mood == "haze") { RenderSettings.fogStartDistance = 70; RenderSettings.fogEndDistance = 780; RenderSettings.ambientSkyColor = Data.Hex(0xC9BFA6); }
            UniversalAdditionalCameraData u = cam.GetUniversalAdditionalCameraData(); u.renderPostProcessing = true; u.antialiasing = AntialiasingMode.FastApproximateAntialiasing; Volume v = new GameObject("Look").AddComponent<Volume>(); v.transform.SetParent(owner); v.isGlobal = true; v.priority = 10; VolumeProfile p = ScriptableObject.CreateInstance<VolumeProfile>(); v.profile = p;
            Tonemapping t = p.Add<Tonemapping>(true); t.mode.Override(TonemappingMode.ACES); Bloom b = p.Add<Bloom>(true); b.threshold.Override(1.05f); b.intensity.Override(.35f); b.scatter.Override(.6f); ColorAdjustments c = p.Add<ColorAdjustments>(true); c.postExposure.Override(night ? .55f : .42f); c.contrast.Override(4); c.saturation.Override(4); Vignette n = p.Add<Vignette>(true); n.intensity.Override(.18f); n.smoothness.Override(.5f); return cam;
        }
        /// Light of a camp fire for every solid thing. reach 0 puts it out.
        public static void Fire(Vector3 p, float reach, Color c) { Shader.SetGlobalVector("_NmFire", new Vector4(p.x, p.y, p.z, reach)); Shader.SetGlobalVector("_NmFireColor", new Vector4(c.r, c.g, c.b, 1)); }
        public static Color Fog(string mood) { return mood == "winter" ? Data.Hex(0xDCE4EE) : mood == "haze" ? Data.Hex(0xE2CDA2) : mood == "night" ? Data.Hex(0x1C2647) : mood == "sunset" ? Data.Hex(0xE3AE84) : Data.Hex(0xDDD6C6); }
    }
}
