using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "AquamarineWineGlass" })]
public class MarineWineGlass : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<AquaticAbility>(2);
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.damage = 22;
		base.InspirationCost = 5;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AquamarineWineGlassPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override float PlayingSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 0.5f;
	}

	public override bool CanPlayInstrument(Player player)
	{
		if ((player.altFunctionUse != 2 || player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1) && (player.altFunctionUse == 2 || player.ownedProjectileCounts[((ModItem)this).Item.shoot] >= 6))
		{
			return false;
		}
		return true;
	}

	public override void BardUseAnimation(Player player)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = ThoriumSounds.WineGlass_Sound;
			((ModItem)this).Item.noUseGraphic = false;
			base.InspirationCost = 5;
		}
		else
		{
			((ModItem)this).Item.UseSound = SoundID.Item19;
			((ModItem)this).Item.noUseGraphic = true;
			base.InspirationCost = 0;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		if (player.altFunctionUse == 2)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == ((ModItem)this).Item.shoot)
				{
					projectile.Kill();
				}
			}
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 8);
		obj.AddTile(16);
		obj.Register();
	}
}
