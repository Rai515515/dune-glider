// T88: what the job in hand looks like on Sora: a parcel on his back, a lantern on his belt, or nothing
// (letters and messages are in the satchel). Pure rules, tested in CargoLookTests.
namespace DuneGlider.Courier
{
    public static class CargoLook
    {
        static readonly string[] Paper = { "letter", "message", "answer", "request" };

        public static bool ShowParcel(DeliveryJob job)
        {
            if (job == null || string.IsNullOrEmpty(job.cargoName) || IsGuideLight(job)) return false;
            foreach (var word in Paper) if (job.cargoName.Contains(word)) return false;
            return true;
        }

        // The two story runs where the families follow Sora's light.
        public static bool IsGuideLight(DeliveryJob job)
        {
            return job != null && (job.id == StoryFlow.GuideId || job.id == StoryFlow.LanternId);
        }

        public static bool ShowLantern(Progress p)
        {
            return p.Has(ItemBook.Lantern) || (p.hasJob && IsGuideLight(p.job));
        }
    }
}
