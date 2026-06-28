using System.Collections.Generic;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.String;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace RagnarokMod.Items.BardItems.String;

public class WulfrumGuitar : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<DamageReduction>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 14;
		((BardItem)this).InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityBlueBuyPrice;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = ThoriumSounds.String_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<WulfrumGuitarPro>();
		((ModItem)this).Item.shootSpeed = 6f;
		((ModItem)this).Item.holdStyle = 5;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			List<int> toReturn = new List<int>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (((Entity)proj).active && proj.owner == ((Entity)player).whoAmI && proj.type == type && proj.ModProjectile is WulfrumGuitarPro { returning: false })
				{
					toReturn.Add(i);
				}
			}
			foreach (int index in toReturn)
			{
				Projectile proj2 = Main.projectile[index];
				if (((Entity)proj2).active && proj2.ModProjectile is WulfrumGuitarPro modProj2)
				{
					modProj2.ReturnProjectile();
				}
			}
			return false;
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<WulfrumGuitarPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override float UseTimeMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 0.5f : 1f;
	}

	public override float UseAnimationMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 0.5f : 1f;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<WulfrumMetalScrap>(10).AddTile(16)
			.Register();
	}
}
