// T49: picks the Mobile quality level on phones and sets phone-friendly frame rate/vsync from code.
using UnityEngine;

namespace DuneGlider.World
{
    public static class PlatformQuality
    {
        public static int MobileLevel { get; private set; } = 0;
        public static int PcLevel { get; private set; } = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Apply()
        {
            string[] names = QualitySettings.names;
            int mobile = -1, pc = -1;
            for (int i = 0; i < names.Length; i++)
            {
                if (mobile < 0 && names[i].Contains("Mobile")) mobile = i;
                if (names[i].Contains("PC")) pc = i;
            }
            MobileLevel = mobile >= 0 ? mobile : 0;
            PcLevel = pc >= 0 ? pc : QualitySettings.GetQualityLevel();
            if (Application.isMobilePlatform)
            {
                QualitySettings.SetQualityLevel(MobileLevel, true);
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = 30;
                QualitySettings.antiAliasing = 0;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
            }
            else
            {
                QualitySettings.SetQualityLevel(PcLevel, true);
            }
            QualitySettings.skinWeights = SkinWeights.FourBones;   // T73: 2 bones tore clothes on phones
        }
    }
}
