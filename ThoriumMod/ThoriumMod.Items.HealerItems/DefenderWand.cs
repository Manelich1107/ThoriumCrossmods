using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class DefenderWand : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 25;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.UseSound = SoundID.Item8;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-2f, 0f);
	}

	public override bool? UseItem(Player player)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 15; i++)
		{
			Dust.NewDustDirect(((Entity)player).position, 20, 20, 86, (float)Main.rand.Next(-5, 6), (float)Main.rand.Next(-5, 6), 100, default(Color), 1.25f).noGravity = true;
		}
		int totalHeal = 25 + player.GetThoriumPlayer().healBonus;
		for (int j = 0; j < Main.maxNPCs; j++)
		{
			NPC target = Main.npc[j];
			if (!((Entity)target).active || (!target.townNPC && target.type != 548) || target.life >= target.lifeMax || !(((Entity)target).DistanceSQ(((Entity)player).Center) < 360000f))
			{
				continue;
			}
			int heal = totalHeal;
			bool overHeal = target.life + heal > target.lifeMax;
			if (target.type == 548)
			{
				IEntitySource source = player.GetSource_ItemUse(((ModItem)this).Item, (string)null);
				for (int l = 0; l < 6; l++)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, Utils.NextFloat(Main.rand, -4f, 4f), -3f, ModContent.ProjectileType<DefenderWandPro>(), 50, 5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			if (Main.netMode != 1)
			{
				target.HealLife(heal, requestOrBroadcast: true);
			}
			for (int k = 0; k < (overHeal ? 25 : 10); k++)
			{
				Dust.NewDustDirect(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 86, (float)Main.rand.Next(-3, 4), (float)Main.rand.Next(-3, 4), 100, default(Color), 1.25f).noGravity = true;
			}
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3828, 1);
		obj.AddIngredient(3817, 10);
		obj.AddIngredient(ModContent.ItemType<SentinelWand>(), 1);
		obj.AddTile(134);
		obj.Register();
	}
}
