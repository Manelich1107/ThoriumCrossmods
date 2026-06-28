using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.NPCs.BossThePrimordials;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials;

[LegacyName(new string[] { "RagSymbol" })]
public class DoomSayersCoin : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 3;
		Sets.SortingPriorityBossSpawns[((ModItem)this).Item.type] = 20;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.consumable = true;
	}

	public override bool CanUseItem(Player player)
	{
		if (!Main.IsItDay())
		{
			return !RagnarokHappening();
		}
		return false;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			SoundEngine.PlaySound(ref SoundID.Roar, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<Omnicide>());
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<Aquaius>());
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<SlagFury>());
		}
		MiscHelper.ThoriumChatMessage("ThePrimordialsStart", new Color(175, 75, 255));
		return true;
	}

	private bool RagnarokHappening()
	{
		List<int> bossIDs = new List<int>
		{
			ModContent.NPCType<Omnicide>(),
			ModContent.NPCType<Aquaius>(),
			ModContent.NPCType<SlagFury>(),
			ModContent.NPCType<DreamEater>()
		};
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && bossIDs.Contains(npc.type))
			{
				return true;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarFragment>(), 2);
		obj.AddIngredient(3458, 2);
		obj.AddIngredient(ModContent.ItemType<CelestialFragment>(), 2);
		obj.AddIngredient(ModContent.ItemType<WhiteDwarfFragment>(), 2);
		obj.AddIngredient(3456, 2);
		obj.AddIngredient(3459, 2);
		obj.AddIngredient(3457, 2);
		obj.AddTile(412);
		obj.Register();
	}
}
