using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public abstract class MusicPlayerUpgradedItemBase : BardItem
{
	public static readonly int DurationIncrease = 2;

	public static readonly int Level = 1;

	public override string LocalizationCategory => "Items.MusicPlayers";

	public virtual BardInstrumentType InstrumentCategory => BardInstrumentType.Other;

	public static LocalizedText CommonDisplayNameText { get; private set; }

	public static LocalizedText CommonTooltipText { get; private set; }

	[field: CloneByReference]
	public LocalizedText PrefixNameText { get; private set; }

	public override LocalizedText DisplayName => CommonDisplayNameText.WithFormatArgs(new object[1] { PrefixNameText });

	public override LocalizedText Tooltip
	{
		get
		{
			if (InstrumentCategory != BardInstrumentType.Other)
			{
				return CommonTooltipText.WithFormatArgs(new object[3]
				{
					DurationIncrease,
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
		PrefixNameText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "PrefixName", (Func<string>)null);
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
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
		SafeSetBardDefaults();
	}

	public virtual void SafeSetBardDefaults()
	{
	}

	public sealed override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardBuffDuration += (short)(60 * DurationIncrease);
		if (!hideVisual)
		{
			SpawnNoteEffect(player);
		}
		if (InstrumentCategory != BardInstrumentType.Other)
		{
			thoriumPlayer.musicPlayerShared[InstrumentCategory] = true;
			thoriumPlayer.musicPlayerLevels[InstrumentCategory] = Level;
		}
		SafeUpdateAccessory(thoriumPlayer, player, hideVisual);
	}

	public virtual void SafeUpdateAccessory(ThoriumPlayer thoriumPlayer, Player player, bool hideVisual)
	{
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		player.face = EquipLoader.GetEquipSlot(((ModType)this).Mod, "TrackPlayer_Face", (EquipType)12);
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
			recipe.AddIngredient(1225, 5);
			recipe.AddIngredient(1344, 5);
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
