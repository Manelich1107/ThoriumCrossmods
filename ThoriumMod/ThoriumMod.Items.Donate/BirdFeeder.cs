using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public abstract class BirdFeeder : ThoriumItem
{
	public static readonly int PylonRestrictionTotalPlaceable = 3;

	public override string Texture => "ThoriumMod/Items/Donate/BirdFeeder";

	public abstract bool IsGrounded { get; }

	public abstract int ConvertToItemType { get; }

	public abstract int TileType { get; }

	public static LocalizedText CommonTooltipText { get; private set; }

	public static LocalizedText ConvertTooltipText { get; private set; }

	public static LocalizedText GroundedText { get; private set; }

	public static LocalizedText HangingText { get; private set; }

	public static LocalizedText PylonRestrictionText { get; private set; }

	public static LocalizedText SeedTooltipReplacementText { get; private set; }

	public static LocalizedText SeedTooltipFallbackText { get; private set; }

	public static LocalizedText TileMouseoverText { get; private set; }

	public static HashSet<int> IsBirdFeeder { get; private set; }

	public override LocalizedText Tooltip => CommonTooltipText;

	public override void Load()
	{
		IsBirdFeeder = new HashSet<int>();
	}

	public override void Unload()
	{
		IsBirdFeeder = null;
	}

	public sealed override void SetStaticDefaults()
	{
		string category = ((ModItem)this).LocalizationCategory + ".BirdFeeder.";
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ((ModType)this).Mod.GetLocalization(category + "CommonTooltip", (Func<string>)null);
		}
		if (ConvertTooltipText == null)
		{
			ConvertTooltipText = ((ModType)this).Mod.GetLocalization(category + "ConvertTooltip", (Func<string>)null);
		}
		if (GroundedText == null)
		{
			GroundedText = ((ModType)this).Mod.GetLocalization(category + "Grounded", (Func<string>)null);
		}
		if (HangingText == null)
		{
			HangingText = ((ModType)this).Mod.GetLocalization(category + "Hanging", (Func<string>)null);
		}
		if (PylonRestrictionText == null)
		{
			PylonRestrictionText = ((ModType)this).Mod.GetLocalization(category + "PylonRestriction", (Func<string>)null);
		}
		if (SeedTooltipReplacementText == null)
		{
			SeedTooltipReplacementText = ((ModType)this).Mod.GetLocalization(category + "SeedTooltipReplacement", (Func<string>)null);
		}
		if (SeedTooltipFallbackText == null)
		{
			SeedTooltipFallbackText = ((ModType)this).Mod.GetLocalization(category + "SeedTooltipFallback", (Func<string>)null);
		}
		if (TileMouseoverText == null)
		{
			TileMouseoverText = ((ModType)this).Mod.GetLocalization(category + "TileMouseover", (Func<string>)null);
		}
		IsBirdFeeder.Add(((ModItem)this).Type);
		ThoriumCacheHandler.ItemPlaceStyleCycleData[((ModItem)this).Type] = new PlaceStyleCycleData(16, (Player player) => player.GetThoriumPlayer().birdFeederCycle, delegate(Player player, int count)
		{
			player.GetThoriumPlayer().birdFeederCycle = count;
		});
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(TileType, 0);
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(1);
		ThoriumPlayer thoriumPlayer = default(ThoriumPlayer);
		if (Main.netMode != 2 && Main.LocalPlayer.TryGetModPlayer<ThoriumPlayer>(ref thoriumPlayer))
		{
			((ModItem)this).Item.placeStyle = thoriumPlayer.birdFeederCycle;
		}
	}

	public override bool CanUseItem(Player player)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		int pylonCount = Main.PylonSystem.Pylons.Count + 1;
		int birdFeederCount = 0;
		foreach (TileEntity entity in TileEntity.ByID.Values)
		{
			if (BirdFeederTile.IsBirdFeederTileEntity.Contains(entity.type))
			{
				birdFeederCount++;
			}
		}
		if (birdFeederCount >= pylonCount * PylonRestrictionTotalPlaceable)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI && Main.mouseLeft && Main.mouseLeftRelease)
			{
				Main.NewText((object)PylonRestrictionText.Format(new object[2]
				{
					PylonRestrictionTotalPlaceable,
					pylonCount * PylonRestrictionTotalPlaceable
				}), (Color?)new Color(255, 255, 0));
			}
			return false;
		}
		return base.CanUseItem(player);
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		int index = -1;
		for (int m = 0; m < tooltips.Count; m++)
		{
			if (tooltips[m].Name.StartsWith("Tooltip"))
			{
				index = m;
			}
		}
		if (index > -1)
		{
			tooltips.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "ConvertTooltipText", ConvertTooltipText.Format(new object[1] { IsGrounded ? HangingText : GroundedText })));
		}
	}

	public sealed override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ConvertToItemType, 1);
		obj.Register();
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleBirdFeeder, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(RecipeGroupID.Wood, 20);
		donatorRecipe.AddIngredient(1727, 10);
		donatorRecipe.AddIngredient(75, 1);
		donatorRecipe.AddTile(18);
		donatorRecipe.Register();
		SafeAddRecipes();
	}

	public virtual void SafeAddRecipes()
	{
	}
}
