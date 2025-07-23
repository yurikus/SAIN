using SPTarkov.Server.Core.Models.Spt.Mod;

namespace SAINServerMod
{
    public record ModMetadata : AbstractModMetadata
    {
        public override string Name { get; init; } = "SAIN";
        public override string Author { get; init; } = "zSolarint";
        public override List<string>? Contributors { get; set; }
        public override string Version { get; init; } = "2.4.0";
        public override string SptVersion { get; init; } = "4.0.0";
        public override List<string>? LoadBefore { get; set; }
        public override List<string>? LoadAfter { get; set; }
        public override List<string>? Incompatibilities { get; set; }
        public override Dictionary<string, string>? ModDependencies { get; set; }
        public override string? Url { get; set; }
        public override bool? IsBundleMod { get; set; }
        public override string License { get; init; } = "MIT";
        public override string ModGuid { get; init; } = "SAIN";
    }
}
