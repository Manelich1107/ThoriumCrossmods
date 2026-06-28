using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class BirdFeederGlobalItem : GlobalItem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_KillTile_ShouldDropSeeds _003C0_003E__On_WorldGen_KillTile_ShouldDropSeeds;
	}

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__On_WorldGen_KillTile_ShouldDropSeeds;
		if (obj == null)
		{
			hook_KillTile_ShouldDropSeeds val = On_WorldGen_KillTile_ShouldDropSeeds;
			_003C_003EO._003C0_003E__On_WorldGen_KillTile_ShouldDropSeeds = val;
			obj = (object)val;
		}
		On_WorldGen.KillTile_ShouldDropSeeds += (hook_KillTile_ShouldDropSeeds)obj;
	}

	private static bool On_WorldGen_KillTile_ShouldDropSeeds(orig_KillTile_ShouldDropSeeds orig, int x, int y)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		bool ret = orig.Invoke(x, y);
		if (WorldGen.gen)
		{
			return ret;
		}
		if (ret)
		{
			return true;
		}
		Player player = Main.player[Player.FindClosest(new Vector2((float)x, (float)y) * 16f, 16, 16)];
		if (player.HasItem(Sets.DropSeedsIfInInventory))
		{
			return false;
		}
		if (!Utils.NextBool(Main.rand))
		{
			return false;
		}
		if (player.GetThoriumPlayer().birdFeederSeedToggleState == 1)
		{
			return true;
		}
		return false;
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		if (item.type != 283)
		{
			return;
		}
		int index = tooltips.FindIndex((TooltipLine line) => line.Mod == "Terraria" && line.Text == Language.GetTextValue("ItemTooltip.Seed"));
		if (index > -1)
		{
			tooltips[index].Text = ((object)BirdFeeder.SeedTooltipReplacementText).ToString();
			return;
		}
		index = tooltips.FindLastIndex((TooltipLine line) => line.Name.StartsWith("Tooltip"));
		if (index > -1)
		{
			tooltips.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "SeedTooltipFallbackText", ((object)BirdFeeder.SeedTooltipFallbackText).ToString()));
		}
	}
}
