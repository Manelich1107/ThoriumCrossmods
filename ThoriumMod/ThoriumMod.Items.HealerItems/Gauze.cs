using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "Guaze" })]
public class Gauze : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		healType = HealType.Ally;
		healAmount = 2;
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 5);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item32;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GauzePro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int choice = Main.rand.Next(3);
		int visual = ModContent.ProjectileType<GauzeProVisual>();
		float x = ((Entity)player).Center.X;
		float y = ((Entity)player).Center.Y;
		int dir = ((Entity)player).direction;
		switch (choice)
		{
		case 0:
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 45), y - 20f, 0f, 1f, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 55), y, (float)dir * -1f, 0f, visual, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 45), y - 20f, 0.5f, 0.5f, visual, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			break;
		case 1:
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 45), y + 20f, (float)dir * 1f, 0f, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 45), y, (float)dir * -1f, 0f, visual, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 45), y - 20f, (float)dir * 1f, 0f, visual, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			break;
		case 2:
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 50), y - 10f, 0f, 1f, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 45), y, (float)dir * 1f, 0f, visual, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, x + 5f + (float)(dir * 40), y + 10f, 0f, -1f, visual, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			break;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(20);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
