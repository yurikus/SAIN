using SPTarkov.Common.Extensions;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;

namespace SAINServerMod
{
    [Injectable(TypePriority = OnLoadOrder.PostDBModLoader)]
    public class PostDBLoad(ConfigServer configServer, DatabaseServer databaseServer, ISptLogger<PostDBLoad> logger) : IOnLoad
    {
        PmcConfig _pmcConfig = configServer.GetConfig<PmcConfig>();
        BotConfig _botConfig = configServer.GetConfig<BotConfig>();

        public Task OnLoad()
        {
            // Only allow `pmcBot` brains to spawn for PMCs
            foreach (var (pmcType, maps) in _pmcConfig.PmcType)
            {
                foreach (var (mapKey, brains) in maps)
                {
                    var brainKeys = brains.Keys.ToList();

                    foreach (var brainKey in brainKeys)
                    {
                        if (brainKey == "pmcBEAR" || brainKey == "pmcUSEC")
                        {
                            brains[brainKey] = 1;
                        }
                        else
                        {
                            brains[brainKey] = 0;
                        }
                    }
                }
            }

            // Only allow `assault` brains for scavs
            foreach (var (map, scavBrains) in _botConfig.AssaultBrainType)
            {
                var brainKeys = scavBrains.Keys.ToList();

                foreach (var brainKey in brainKeys)
                {
                    if (brainKey == "assault")
                    {
                        scavBrains[brainKey] = 1;
                    }
                    else
                    {
                        scavBrains[brainKey] = 0;
                    }
                }
            }

            // Only allow `pmcBot` brains for player scavs
            foreach (var (map, playerScavBrains) in _botConfig.PlayerScavBrainType)
            {
                var brainKeys = playerScavBrains.Keys.ToList();

                foreach (var brainKey in brainKeys)
                {
                    if (brainKey == "pmcBot")
                    {
                        playerScavBrains[brainKey] = 1;
                    }
                    else
                    {
                        playerScavBrains[brainKey] = 0;
                    }
                }
            }

            foreach ((string locationId, object? locationObject) in databaseServer.GetTables().Locations.GetAllPropsAsDict())
            {
                if (locationObject is Location location)
                {
                    if (location?.Base?.BotLocationModifier != null)
                    {
                        location.Base.BotLocationModifier.AccuracySpeed = 1;
                        location.Base.BotLocationModifier.GainSight = 1;
                        location.Base.BotLocationModifier.Scattering = 1;
                        location.Base.BotLocationModifier.VisibleDistance = 1;
                    }
                }
            }

            return Task.CompletedTask;
        }
    }
}
