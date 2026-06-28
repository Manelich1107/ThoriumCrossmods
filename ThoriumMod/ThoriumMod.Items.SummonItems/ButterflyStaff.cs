using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Projectiles.Minions;

namespace ThoriumMod.Items.SummonItems;

public class ButterflyStaff : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 12;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.buffType = ModContent.BuffType<ButterflyStaffBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ButterflyStaffPro>();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		player.AddBuff(((ModItem)this).Item.buffType, 3600, true, false);
		for (int k = 0; k < 3; k++)
		{
			int choice = Main.rand.Next(11);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, Main.MouseWorld, new Vector2(velocity.X, velocity.Y + Utils.NextFloat(Main.rand, 5f)), ModContent.ProjectileType<ButterflyStaffPro>(), (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, (float)choice, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 8);
		obj.AddIngredient(2891, 1);
		obj.AddTile(16);
		obj.Register();
	}
}
