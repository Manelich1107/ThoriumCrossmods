using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace SpiritBardHealer;

[Label("Balance Settings")]
public class BalanceConfig : ModConfig
{
	[Label("Throwing weapons damage multiplier")]
	[Tooltip("Damage multiplier for throwing weapons\n(World restart required for this to take effect!)")]
	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float thrower;

	[Label("Bard weapons damage multiplier")]
	[Tooltip("Damage multiplier for bard weapons\n(World restart required for this to take effect!)")]
	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float bard;

	[Label("Radiant weapons damage multiplier")]
	[Tooltip("Damage multiplier for offense healer weapons\n(World restart required for this to take effect!)")]
	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float radiant;

	[Label("Soul essence multiplier")]
	[Tooltip("Granted soul essence multiplier for offense healer weapons\nCapped at 5\n(World restart required for this to take effect!)")]
	[Range(0, 10)]
	[DefaultValue(1)]
	[Slider]
	public int soulEssence;

	[Label("Healing multiplier")]
	[Tooltip("Healinng multiplier for healing spells\nA value of 0 means it will only heal 1 life\n(World restart required for this to take effect!)")]
	[Range(0f, 10f)]
	[DefaultValue(1f)]
	public float healing;

	public override ConfigScope Mode => (ConfigScope)0;
}
