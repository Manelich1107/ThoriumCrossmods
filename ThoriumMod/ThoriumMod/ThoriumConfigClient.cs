using System.ComponentModel;
using System.Runtime.Serialization;
using Terraria;
using Terraria.ModLoader.Config;
using ThoriumMod.UI.HealthOverlays;

namespace ThoriumMod;

public class ThoriumConfigClient : ModConfig
{
	public static ThoriumConfigClient Instance;

	public const float DRShieldDefaultY = 0.87f;

	public const float BardIconDefaultY = 0.7f;

	public const float HealerIconDefaultY = 0.78f;

	public const float TechniquePointOpacityDefault = 1f;

	public override ConfigScope Mode => (ConfigScope)1;

	[Header("GeneralOptions")]
	[DefaultValue(true)]
	public bool ShowClassTags { get; set; }

	[DefaultValue(true)]
	public bool ShowDonatorItemColor { get; set; }

	[DefaultValue(true)]
	public bool ShowAccessoryDamage { get; set; }

	[DefaultValue(true)]
	public bool ShowLifeShield { get; set; }

	[DefaultValue(false)]
	public bool ShowCombatStatusIcon { get; set; }

	[DefaultValue(HealthOverlayStyle.Outline)]
	[DrawTicks]
	public HealthOverlayStyle LifeShieldStyle { get; set; }

	[DefaultValue(true)]
	public bool ShowDRShieldIcon { get; set; }

	[DefaultValue(0.87f)]
	public float DRShieldOffsetY { get; set; }

	[Header("BardOptions")]
	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(false)]
	public bool ShowInstrumentTypeTags { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(false)]
	[TooltipArgs(new object[] { "Shift" })]
	public bool ShowFullEmpowermentTooltip { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowEmpowermentOrbsInTooltip { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowEmpowermentOrbs { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowOthersEmpowermentOrbs { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowEmpowermentNotice { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowOthersEmpowermentNotice { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowEmpowermentBar { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowInspirationWheel { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[Range(0.5f, 1f)]
	[Increment(0.05f)]
	[DefaultValue(1f)]
	public float InspirationWheelScale { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(false)]
	public bool MoveInspirationWheelToTop { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(false)]
	public bool MoveInstrumentTimerToMouse { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(false)]
	public bool HideInstrumentTimerMouse { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool toggleBigInstrumentMetronome { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool toggleBigInstrumentMissNoise { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(1f)]
	public float InstrumentSoundVolume { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(1f)]
	public float OthersInstrumentSoundVolume { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(true)]
	public bool ShowBardIcon { get; set; }

	[BackgroundColor(0, 179, 90, 255)]
	[DefaultValue(0.7f)]
	public float BardIconOffsetY { get; set; }

	[Header("HealerOptions")]
	[BackgroundColor(179, 179, 64, 255)]
	[DefaultValue(true)]
	public bool ShowHealStreak { get; set; }

	[BackgroundColor(179, 179, 64, 255)]
	[DefaultValue(true)]
	public bool ShowHealerIcon { get; set; }

	[BackgroundColor(179, 179, 64, 255)]
	[DefaultValue(0.78f)]
	public float HealerIconOffsetY { get; set; }

	[Header("ThrowerOptions")]
	[BackgroundColor(255, 125, 35, 255)]
	[DefaultValue(1f)]
	public float TechniquePointOpacity { get; set; }

	[OnDeserialized]
	internal void OnDeserializedMethod(StreamingContext context)
	{
		InstrumentSoundVolume = Utils.Clamp<float>(InstrumentSoundVolume, 0f, 1f);
		OthersInstrumentSoundVolume = Utils.Clamp<float>(OthersInstrumentSoundVolume, 0f, 1f);
		InspirationWheelScale = Utils.Clamp<float>(InspirationWheelScale, 0.5f, 1f);
	}
}
