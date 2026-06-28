using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework.Input;
using RagnarokMod.Tiles.Paintings;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Placeables.Paintings;

public class FateoftheGods : ModItem
{
	private readonly string[] donors = new string[4] { "FireFlameJoe", "TheUnknownNerd", "HayWire799", "Aeolus" };

	private readonly string[] artists = new string[8] { "Ochette", "Kyou", "Delly", "e³", "Bence", "TheStormQueen", "Imonthatgudkush", "Pixus" };

	private readonly string[] programmers = new string[6] { "CrafterDaemon", "Patrick1234", "Frogleader", "Akira", "WardrobeHummus", "Ropro0923" };

	private readonly string[] otherDevelopers = new string[3] { "TelosRyu", "Deeno", "Moon_Ditch" };

	public override string Texture => "RagnarokMod/icon";

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = (((Entity)((ModItem)this).Item).height = 80);
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.value = Item.buyPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<CalamityRed>();
		((ModItem)this).Item.createTile = ModContent.TileType<FateoftheGodsTile>();
		CalamityUtils.Calamity(((ModItem)this).Item).donorItem = true;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		if (((KeyboardState)(ref Main.keyState)).IsKeyDown((Keys)160))
		{
			string tooltip = "";
			tooltip = tooltip + "\n[c/96FF96:" + Language.GetTextValue("Mods.RagnarokMod.Items.FateoftheGods.Donors") + "]:\n";
			tooltip += string.Join(", ", donors);
			tooltip = tooltip + "\n[c/FFFF0A:" + Language.GetTextValue("Mods.RagnarokMod.Items.FateoftheGods.Artists") + "]:\n";
			tooltip += string.Join(", ", artists);
			tooltip = tooltip + "\n[c/FF2864:" + Language.GetTextValue("Mods.RagnarokMod.Items.FateoftheGods.Programmers") + "]:\n";
			tooltip += string.Join(", ", programmers);
			tooltip = tooltip + "\n[c/9696FF:" + Language.GetTextValue("Mods.RagnarokMod.Items.FateoftheGods.OtherDevelopers") + "]:\n";
			tooltip += string.Join(", ", otherDevelopers);
			TooltipLine line = tooltips.FirstOrDefault((TooltipLine t) => t.Mod == "Terraria" && t.Name == "Tooltip2");
			if (line != null)
			{
				line.Text = tooltip;
			}
		}
	}
}
