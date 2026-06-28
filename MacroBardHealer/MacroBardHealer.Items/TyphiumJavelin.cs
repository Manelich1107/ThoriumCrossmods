using MacroBardHealer.Projectiles;
using Macrocosm.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace MacroBardHealer.Items;

public class TyphiumJavelin : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = true;
		((Entity)((ModItem)this).Item).width = 70;
		((Entity)((ModItem)this).Item).height = 70;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.damage = 88;
		((ModItem)this).Item.knockBack = 1.6f;
		((ModItem)this).Item.value = 10000;
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::MacroBardHealer.Projectiles.TyphiumJavelin>();
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float swing = ((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useTime : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, swing, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<TyphiumBar>(12).AddTile(412)
			.Register();
	}
}
