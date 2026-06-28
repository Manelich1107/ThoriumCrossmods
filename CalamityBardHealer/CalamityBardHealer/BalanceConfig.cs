using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace CalamityBardHealer;

[Label("Balance Settings")]
public class BalanceConfig : ModConfig
{
	[ReloadRequired]
	[DefaultValue(true)]
	public bool expensiveDraedonsForge;

	[DefaultValue(true)]
	public bool rogueThrowerMerge;

	[ReloadRequired]
	[DefaultValue(true)]
	public bool convertItems;

	[ReloadRequired]
	[DefaultValue(true)]
	public bool showItemChanges;

	[ReloadRequired]
	[DefaultValue(true)]
	public bool defenseDamage;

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
