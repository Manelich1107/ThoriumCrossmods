using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public abstract class Empowerment : ModTexturedType, ILocalizedModType, IModType
{
	public string LocalizationCategory => EmpowermentLoader.LocalizationCategory;

	/// <summary>
	/// The type ID of this empowerment.
	/// Assigned automatically when this empowerment is added.
	/// </summary>
	public byte EmpowermentType { get; internal set; }

	/// <summary>
	/// The display name of this empowerment.
	/// Defaults to the class name separated by spaces before uppercase letters
	/// </summary>
	public virtual LocalizedText DisplayName => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "DisplayName", (Func<string>)((ModType)this).PrettyPrintName);

	public virtual LocalizedText Tooltip => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Tooltip", (Func<string>)null);

	/// <summary>
	/// The type of instrument the empowerment is primarily associated with. This determines which music player level increase to use for updates and tooltips.
	/// Defaults to <see cref="F:ThoriumMod.BardInstrumentType.Other" />, which means no association.
	/// </summary>
	public virtual BardInstrumentType InstrumentType => BardInstrumentType.Other;

	/// <summary>
	/// The maximum level this empowerment can reach.
	/// Defaults to 4.
	/// </summary>
	public virtual byte MaxLevel => 4;

	protected override void Register()
	{
		EmpowermentLoader.AddEmpowerment(this);
	}

	public sealed override void SetupContent()
	{
		((ModType)this).SetStaticDefaults();
	}

	/// <summary>
	/// Allows you to modify the text that will appear when the player receives this empowerment.
	/// </summary>
	/// <param name="thoriumPlayer">The player.</param>
	/// <param name="level">The current level of this empowerment.</param>
	/// <param name="text">The text to show above the player. Defaults to "not implemented".</param>
	/// <param name="color">The color of the text to show above the player. Defaults to gray.</param>
	public virtual void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
	}

	/// <summary>
	/// Allows modifying the level, duration and delay of the empowerment. Also allows you to make things happen when this empowerment is applied.
	/// </summary>
	/// <param name="target">The player receiving the empowerment.</param>
	/// <param name="level">The level of this empowerment being applied.</param>
	/// <param name="duration">The duration of this empowerment being applied.</param>
	/// <param name="delay">The delay of this empowerment being applied.</param>
	public virtual void ModifyApplication(ThoriumPlayer target, ref byte level, ref short duration, ref short delay)
	{
	}

	/// <summary>
	/// Allows you to make stuff happen when the player has this empowerment.
	/// </summary>
	/// <param name="thoriumPlayer">The player.</param>
	/// <param name="level">The level of this empowerment being applied.</param>
	public virtual void Update(ThoriumPlayer thoriumPlayer, int level)
	{
	}
}
