using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public abstract class MusicPlayerItemBase : BardItem
{
	public static readonly int Level = 1;

	public override string LocalizationCategory => "Items.TrackPlayers";

	public virtual BardInstrumentType InstrumentCategory => BardInstrumentType.Other;

	public virtual bool UsesDefaultDisplayName => false;

	public static LocalizedText CommonDisplayNameText { get; private set; }

	public static LocalizedText CommonTooltipText { get; private set; }

	[field: CloneByReference]
	public LocalizedText PrefixNameText { get; private set; }

	public override LocalizedText DisplayName
	{
		get
		{
			if (!UsesDefaultDisplayName)
			{
				return CommonDisplayNameText.WithFormatArgs(new object[1] { PrefixNameText });
			}
			return ((ModItem)this).DisplayName;
		}
	}

	public override LocalizedText Tooltip
	{
		get
		{
			if (InstrumentCategory != BardInstrumentType.Other)
			{
				return CommonTooltipText.WithFormatArgs(new object[2]
				{
					((object)ThoriumLocalization.GetEnumText(InstrumentCategory)).ToString().ToLower(),
					Level
				});
			}
			return ((ModItem)this).Tooltip;
		}
	}

	public sealed override void SetStaticDefaults()
	{
		string category = ((ModItem)this).LocalizationCategory + ".Common.";
		if (CommonDisplayNameText == null)
		{
			CommonDisplayNameText = ((ModType)this).Mod.GetLocalization(category + "DisplayName", (Func<string>)null);
		}
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ((ModType)this).Mod.GetLocalization(category + "Tooltip", (Func<string>)null);
		}
		if (!UsesDefaultDisplayName)
		{
			PrefixNameText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "PrefixName", (Func<string>)null);
		}
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetBardDefaults()
	{
		accessoryType = AccessoryType.SoundDevice;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 75, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
		SafeSetBardDefaults();
	}

	public virtual void SafeSetBardDefaults()
	{
	}

	public sealed override void UpdateAccessory(Player player, bool hideVisual)
	{
		if (!hideVisual)
		{
			SpawnNoteEffect(player);
		}
		if (InstrumentCategory != BardInstrumentType.Other)
		{
			player.GetThoriumPlayer().musicPlayerLevels[InstrumentCategory] = Level;
		}
		SafeUpdateAccessory(player, hideVisual);
	}

	public virtual void SafeUpdateAccessory(Player player, bool hideVisual)
	{
	}

	public sealed override void EquipFrameEffects(Player player, EquipType type)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		player.face = EquipLoader.GetEquipSlot(((ModType)this).Mod, "TrackPlayer_Face", (EquipType)12);
		SafeUpdateVanity(player, type);
	}

	public virtual void SafeUpdateVanity(Player player, EquipType type)
	{
	}

	protected void SpawnNoteEffect(Player player)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2 && Utils.NextBool(Main.rand, 50))
		{
			Gore.NewGoreDirect(player.GetSource_Accessory(((ModItem)this).Item, (string)null), ((Entity)player).Center, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("NoteEffect").Type, 0.5f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), -2f);
		}
	}

	public sealed override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		if (ModifyDefaultRecipe(recipe))
		{
			recipe.AddIngredient(ModContent.ItemType<MusicPlayerNotActivated>(), 1);
			recipe.AddIngredient(530, 10);
			recipe.AddTile(114);
			recipe.Register();
		}
	}

	/// <summary>
	/// Use this hook to populate the default recipe with ingredients.
	/// <para>Return true to enable the default recipe.</para>
	/// </summary>
	public virtual bool ModifyDefaultRecipe(Recipe recipe)
	{
		return false;
	}
}
