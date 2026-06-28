using System.ComponentModel;
using Microsoft.Xna.Framework;
using RagnarokMod.ILEdits;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader.Config;

namespace RagnarokMod.Common.Configs;

public class ClientConfig : ModConfig
{
	public static ClientConfig Instance;

	public override ConfigScope Mode => (ConfigScope)1;

	[Header("WelcomeText")]
	[DefaultValue(true)]
	public bool StartText { get; set; }

	[Header("Audio")]
	[Range(0f, 1f)]
	[Increment(0.05f)]
	[DefaultValue(1f)]
	[DrawTicks]
	[Slider]
	public float RiffMusicVolume { get; set; }

	[DefaultValue(true)]
	public bool RiffsOverrideEventMusic { get; set; }

	[DefaultValue(true)]
	public bool RiffsOverrideBossMusic { get; set; }

	[DefaultValue(0)]
	[Range(-1, 1)]
	[Increment(1)]
	[DrawTicks]
	[Slider]
	public int PlaySoundDuringRiff { get; set; }

	[DefaultValue(false)]
	public bool MissSoundDuringRiff { get; set; }

	[DefaultValue(MissSoundPreset.Default)]
	public MissSoundPreset MissSoundPreset { get; set; }

	[DefaultValue("")]
	public string CustomMissSoundPath { get; set; }

	[DefaultValue(0.5f)]
	[Range(0f, 1f)]
	[Increment(0.05f)]
	[DrawTicks]
	[Slider]
	public float MissSoundVolume { get; set; }

	[Header("Visual")]
	[Range(0f, 1f)]
	[DefaultValue(1f)]
	[Increment(0.01f)]
	[DrawTicks]
	[Slider]
	public float RiffScreenEffectIntensity { get; set; } = 100f;

	[Header("UITweaks")]
	[DefaultValue(32)]
	[ReloadRequired]
	[BackgroundColor(192, 0, 192, 170)]
	[Range(0, 4000)]
	[Increment(1)]
	[DrawTicks]
	public int BardEmpowermentBarOffsetX { get; set; }

	[DefaultValue(130)]
	[ReloadRequired]
	[BackgroundColor(192, 0, 192, 170)]
	[Range(0, 4000)]
	[Increment(1)]
	[DrawTicks]
	public int BardEmpowermentBarOffsetY { get; set; }

	public SoundStyle Resolve()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle result;
		if (MissSoundPreset == MissSoundPreset.Custom && !string.IsNullOrWhiteSpace(CustomMissSoundPath))
		{
			try
			{
				result = new SoundStyle(CustomMissSoundPath, (SoundType)0);
				((SoundStyle)(ref result)).Volume = MissSoundVolume;
				return result;
			}
			catch
			{
				((ModConfig)this).Mod.Logger.Warn((object)("[RagnarokConfig] Invalid CustomMissSoundPath: '" + CustomMissSoundPath + "', falling back to default."));
				Main.NewText((object)("[RagnarokMod] Invalid miss sound path '" + CustomMissSoundPath + "', falling back to default."), (Color?)Color.OrangeRed);
			}
		}
		MissSoundPreset missSoundPreset = MissSoundPreset;
		if (1 == 0)
		{
		}
		SoundStyle val = default(SoundStyle);
		switch (missSoundPreset)
		{
		case MissSoundPreset.Softer:
			val = SoundID.Item106;
			result = ((SoundStyle)(ref val)).WithVolumeScale(MissSoundVolume);
			break;
		case MissSoundPreset.Percussion:
			val = SoundID.Item89;
			result = ((SoundStyle)(ref val)).WithVolumeScale(MissSoundVolume);
			break;
		case MissSoundPreset.Bounce:
			val = SoundID.Item150;
			result = ((SoundStyle)(ref val)).WithVolumeScale(MissSoundVolume);
			break;
		case MissSoundPreset.Meow:
			val = SoundID.Item57;
			result = ((SoundStyle)(ref val)).WithVolumeScale(MissSoundVolume);
			break;
		case MissSoundPreset.Clang:
			((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/pipe", (SoundType)0);
			((SoundStyle)(ref val)).Volume = MissSoundVolume;
			result = val;
			break;
		default:
			val = SoundID.Item16;
			result = ((SoundStyle)(ref val)).WithVolumeScale(MissSoundVolume);
			break;
		}
		if (1 == 0)
		{
		}
		return result;
	}

	public override void OnChanged()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		BigInstrumentPatchSystem.MissSoundStyle = Resolve();
	}
}
