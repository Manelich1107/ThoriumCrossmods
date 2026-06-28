using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace SpookyBardHealer;

[Label("Balance Settings")]
public class BalanceConfig : ModConfig
{
	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float thrower;

	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float bard;

	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float radiant;

	[Range(0, 10)]
	[DefaultValue(1)]
	[Slider]
	public int soulEssence;

	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float healing;

	public override ConfigScope Mode => (ConfigScope)0;
}
