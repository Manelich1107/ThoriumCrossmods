using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace RagnarokMod.Common.Configs;

public class BossProgressionConfig : ModConfig
{
	[Header("BossProgressionChanges")]
	[DefaultValue(true)]
	[ReloadRequired]
	public bool DesertMedallion;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool MarbleGranite;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool OverloadedSludge;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool StarCaller;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool CryoKey;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool MechBosses;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool Lich;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool CharredIdol;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool DeathWhistle;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool DoomSayerCoin;

	private bool _runeOfKos;

	public override ConfigScope Mode => (ConfigScope)0;

	[DefaultValue(true)]
	[ReloadRequired]
	public bool RuneOfKos
	{
		get
		{
			return !ModLoader.HasMod("ThoriumRework") && _runeOfKos;
		}
		set
		{
			_runeOfKos = value;
		}
	}
}
