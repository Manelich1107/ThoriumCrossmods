using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace ThoriumRework;

public class ReworkConfig : ModConfig
{
	[DefaultValue(1f)]
	[Range(0f, 1f)]
	[Slider]
	public float flash;

	[DefaultValue(0.2f)]
	[Range(0f, 1f)]
	[Slider]
	public float overlay;

	[DefaultValue(true)]
	public bool seizures;

	[DefaultValue(true)]
	public bool bossRenames;

	[DefaultValue(true)]
	public bool starScouterEnrageText;

	[DefaultValue(true)]
	public bool starScouterEnrageVisuals;

	[DefaultValue(0.25f)]
	[Range(0f, 1f)]
	[Slider]
	public float lichOutline;

	public override ConfigScope Mode => (ConfigScope)1;
}
