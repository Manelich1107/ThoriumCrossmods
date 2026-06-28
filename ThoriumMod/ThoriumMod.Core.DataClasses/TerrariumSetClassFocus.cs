using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Core.DataClasses;

public class TerrariumSetClassFocus
{
	/// <summary>
	/// For identification and persistent I/O
	/// </summary>
	public string FullName { get; init; }

	public LocalizedText Name { get; init; }

	public LocalizedText Description { get; init; }

	public Action<Player> Effect { get; init; }

	public Color Color { get; init; }

	public TerrariumSetClassFocus(DamageClass damageClass, LocalizedText name, LocalizedText description, Action<Player> effect, Color color)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		FullName = ((ModType)damageClass).FullName;
		Name = name;
		Description = description;
		Effect = effect;
		Color = color;
	}

	public override string ToString()
	{
		return FullName;
	}
}
