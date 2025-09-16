using GoogleMobileAds.Api;

namespace RCS.PluginMediation
{
    public interface IBannerPlugin
    {
        void Initialize(string _leftBannerAdMobId, AdPosition leftPosition, string _rightBannerAdMobId, AdPosition rightPosition);
    }
}
