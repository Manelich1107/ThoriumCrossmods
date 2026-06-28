using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.UI.ResourceBars;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "ChaosMirror" })]
public class WishingGlass : ThoriumItem
{
	public static LocalizedText SelectedDestinationText { get; private set; }

	public override void SetStaticDefaults()
	{
		SelectedDestinationText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SelectedDestination", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item6;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(4f, -2f);
	}

	public override void UpdateInfoAccessory(Player player)
	{
		player.accWatch = 3;
		player.accCompass = 1;
		player.accDepthMeter = 1;
		player.accFishFinder = true;
		player.accWeatherRadio = true;
		player.accCalendar = true;
		player.accThirdEye = true;
		player.accJarOfSouls = true;
		player.accCritterGuide = true;
		player.accStopwatch = true;
		player.accOreFinder = true;
		player.accDreamCatcher = true;
	}

	public override void UpdateInventory(Player player)
	{
		player.GetThoriumPlayer().deathGazersGlass = true;
	}

	public override bool CanUseItem(Player player)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse != 2)
		{
			if (thoriumPlayer.itemWishingGlassChoice == WishingGlassChoice.None)
			{
				return false;
			}
			if (thoriumPlayer.itemWishingGlassChoice == WishingGlassChoice.Random && player.HasBuff(ModContent.BuffType<ChaosState>()))
			{
				return false;
			}
			if (thoriumPlayer.itemWishingGlassChoice == WishingGlassChoice.DeathLocation && thoriumPlayer.deathLocation == Vector2.Zero)
			{
				return false;
			}
			if (thoriumPlayer.itemWishingGlassHovering)
			{
				return false;
			}
		}
		return true;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2) ? SoundID.Item9 : SoundID.Item6);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			if (!thoriumPlayer.itemWishingGlassDisplay)
			{
				thoriumPlayer.itemWishingGlassPosition = InterfaceResource.MousePositionUI;
			}
			thoriumPlayer.itemWishingGlassDisplay = !thoriumPlayer.itemWishingGlassDisplay;
		}
		else if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			switch (thoriumPlayer.itemWishingGlassChoice)
			{
			case WishingGlassChoice.Spawn:
				if (Main.netMode == 0)
				{
					player.Shellphone_Spawn();
				}
				else if (Main.netMode == 1)
				{
					NetMessage.SendData(73, -1, -1, (NetworkText)null, 3, 0f, 0f, 0f, 0, 0, 0);
				}
				break;
			case WishingGlassChoice.Home:
				player.DoSpecialTeleport(default(Vector2), ThoriumTeleportType.MagicMirror, broadcast: true);
				break;
			case WishingGlassChoice.DeathLocation:
				DeathGazersGlass.DoTeleport(player);
				break;
			case WishingGlassChoice.Random:
				SorcerersMirror.DoTeleport(player);
				break;
			case WishingGlassChoice.Underworld:
				if (Main.netMode == 0)
				{
					player.DemonConch();
				}
				else if (Main.netMode == 1)
				{
					NetMessage.SendData(73, -1, -1, (NetworkText)null, 2, 0f, 0f, 0f, 0, 0, 0);
				}
				break;
			case WishingGlassChoice.Beach:
				if (Main.netMode == 0)
				{
					player.MagicConch();
				}
				else if (Main.netMode == 1)
				{
					NetMessage.SendData(73, -1, -1, (NetworkText)null, 1, 0f, 0f, 0f, 0, 0, 0);
				}
				break;
			case WishingGlassChoice.Dungeon:
				TheseusThread.DoTeleport(player);
				break;
			case WishingGlassChoice.Temple:
				player.DoSpecialTeleport(default(Vector2), ThoriumTeleportType.JungleTemple, broadcast: true);
				break;
			}
		}
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		string colorString = Utils.Hex3(new Color(50, 220, 555) * alpha);
		string choice = $"[c/{colorString}:{ThoriumLocalization.GetEnumText(Main.LocalPlayer.GetThoriumPlayer().itemWishingGlassChoice)}]";
		tooltips.Add(new TooltipLine(((ModType)this).Mod, "SelectedDestinationText", SelectedDestinationText.Format(new object[1] { choice })));
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleChaosMirror, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnyShellphoneGroup, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<TheseusThread>(), 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<DeathGazersGlass>(), 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<SorcerersMirror>(), 1);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
	}
}
