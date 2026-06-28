using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace ThoriumRework;

public class ReworkTogglesConfig : ModConfig
{
	[DefaultValue(true)]
	[ReloadRequired]
	public bool bird;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool jelly;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool bat;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool champ;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool ges;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool scout;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool strider;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool coznix;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool lich;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool abyssion;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool requireAbyssion;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool rag;

	[DefaultValue(3)]
	[Range(0, 4)]
	[Slider]
	public int terminalLucidity;

	public override ConfigScope Mode => (ConfigScope)0;
}
