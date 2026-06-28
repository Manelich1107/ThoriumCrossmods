using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace RagnarokMod.Common.Configs;

public class ItemBalancerConfig : ModConfig
{
	[Header("ItemBalanceChanges")]
	[DefaultValue(true)]
	[ReloadRequired]
	public bool genericweaponchanges;

	[DefaultValue(true)]
	public bool OmegaCore;

	public override ConfigScope Mode => (ConfigScope)0;
}
