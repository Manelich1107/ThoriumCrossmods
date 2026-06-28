using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace RagnarokMod.Common.Configs;

public class BossConfig : ModConfig
{
	[Header("BossChanges")]
	[DefaultValue(true)]
	public bool bossstatstweak;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode bossrush;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode bird;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode jelly;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode viscount;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode granite;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode champion;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode scouter;

	[DefaultValue(ThoriumBossRework_selection_mode.Auto)]
	[ReloadRequired]
	public ThoriumBossRework_selection_mode strider;

	public override ConfigScope Mode => (ConfigScope)0;
}
