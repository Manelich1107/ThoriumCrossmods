using System;
using MacroBardHealer.Projectiles;
using Macrocosm.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace MacroBardHealer.Items;

public class TyphiumTop : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = false;
		((ModItem)this).Item.damage = 90;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 62;
		((Entity)((ModItem)this).Item).height = 74;
		((ModItem)this).Item.value = 10000;
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 6;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::MacroBardHealer.Projectiles.TyphiumTop>();
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void HoldItem(Player player)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!((float)player.itemAnimation <= 0f))
		{
			player.compositeFrontArm.enabled = true;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			player.compositeFrontArm.rotation = MathHelper.SmoothStep(-(float)Math.PI / 2f * (float)((Entity)player).direction, 0f, (float)player.itemAnimation / (float)player.itemAnimationMax);
		}
	}

	public override bool CanUseItem(Player player)
	{
		if (player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 10)
		{
			return ((ThoriumItem)this).CanUseItem(player);
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<TyphiumBar>(12).AddTile(412)
			.Register();
	}
}
