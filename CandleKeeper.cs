using UnityEngine;

namespace Oxide.Plugins
{
    [Info("CandleKeeper", "C470", "1.0.0")]
    [Description("Prevents placed candle sets from burning down.")]
    public class CandleKeeper : RustPlugin
    {
        private const string SmallCandleSetPrefab = "assets/prefabs/misc/halloween/candles/smallcandleset.prefab";
        private const string LargeCandleSetPrefab = "assets/prefabs/misc/halloween/candles/largecandleset.prefab";

        private void Init()
        {
            Puts("CandleKeeper loaded successfully.");
        }

        private void OnEntityBuilt(Planner planner, GameObject gameObject)
        {
            BaseEntity entity = gameObject?.ToBaseEntity();

            if (!IsCandleSet(entity))
            {
                return;
            }

            Candle candle = entity as Candle;

            if (candle == null)
            {
                return;
            }

            ProtectCandle(candle);
        }

        private bool IsCandleSet(BaseEntity entity)
        {
            if (entity == null)
            {
                return false;
            }

            if (!(entity is Candle))
            {
                return false;
            }

            return entity.PrefabName == SmallCandleSetPrefab
                || entity.PrefabName == LargeCandleSetPrefab;
        }

        private void ProtectCandle(Candle candle)
        {
            candle.SetHealth(candle.MaxHealth());
            candle.lifeTimeSeconds = 999999f;
            candle.burnRate = 0f;
            candle.SendNetworkUpdate();
        }

        private void DumpCandleData(Candle candle)
        {
            Puts($"lifeTimeSeconds: {candle.lifeTimeSeconds}");
            Puts($"burnRate: {candle.burnRate}");
            Puts($"IsOn: {candle.IsOn()}");
            Puts($"Health: {candle.Health()}");
        }
    }
}