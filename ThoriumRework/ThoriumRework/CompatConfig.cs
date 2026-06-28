using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace ThoriumRework;

public class CompatConfig : ModConfig
{
	[DefaultValue(1f)]
	[Range(1f, 10f)]
	[Slider]
	public float healthScale;

	[DefaultValue(1f)]
	[Range(1f, 10f)]
	[Slider]
	public float damageScale;

	[DefaultValue(1f)]
	[Range(1f, 2f)]
	[Slider]
	public float speedScale;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool terraItemsFix;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool extraItems;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool extraPotions;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool extraPrefixes;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool masterDrops;

	[DefaultValue(false)]
	public bool masterDropsAreNonExclusive;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool itemReworks;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool postDoGRag;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool vanillaBard;

	[DefaultValue(false)]
	[ReloadRequired]
	public bool DoD;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool thorlamityBR;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool defenseDamage;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool eternityModeOnly;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool infernumModeOnly;

	public override ConfigScope Mode => (ConfigScope)0;
}
