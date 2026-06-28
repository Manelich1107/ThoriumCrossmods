using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Steel;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ObsidianScale : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 2;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		player.fireWalk = true;
		player.GetThoriumPlayer().accReducedKnockback = true;
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (!target.CanBeChasedBy((object)null, false) || !(((Entity)player).DistanceSQ(((Entity)target).Center) < 30625f))
			{
				continue;
			}
			int hellfire = 323;
			if (!((Entity)target).wet && !target.buffImmune[hellfire] && !target.HasBuff(hellfire))
			{
				for (int i = 0; i < 15; i++)
				{
					int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 174, 0f, 0f, 125, default(Color), 1.35f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-50, 51);
					int num8 = Main.rand.Next(-50, 51);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
				}
			}
			target.AddBuff(hellfire, 30, false);
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BlacksmithsBarrier>(), 1);
		obj.AddIngredient(193, 1);
		obj.AddIngredient(ModContent.ItemType<MoltenScale>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
