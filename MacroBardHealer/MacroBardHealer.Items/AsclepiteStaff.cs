using MacroBardHealer.Projectiles;
using Macrocosm.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace MacroBardHealer.Items;

public class AsclepiteStaff : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Item.staff[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		base.isHealer = true;
		base.healType = (HealType)3;
		base.healAmount = 5;
		base.healDisplay = true;
		base.radiantLifeCost = 2;
		((Entity)((ModItem)this).Item).width = 84;
		((Entity)((ModItem)this).Item).height = 84;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 155;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = 10000;
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.mana = 13;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AsclepiteSnake>();
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.UseSound = SoundID.Item42;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int a = Projectile.NewProjectile((IEntitySource)(object)source, position + ((Entity)((ModItem)this).Item).Size * Vector2.Normalize(velocity), velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, a, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<AsclepiteBar>(12).AddTile(412)
			.Register();
	}
}
