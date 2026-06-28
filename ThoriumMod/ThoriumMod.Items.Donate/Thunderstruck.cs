using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class Thunderstruck : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override bool CanChangePitch => false;

	public override bool EmpowerOnUse => false;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<Defense>(2);
		Empowerments.AddInfo<InvincibilityFrames>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 160;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = SoundID.Item24;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ThunderstruckPro>();
		((ModItem)this).Item.shootSpeed = 6f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-14f, -6f);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			type = ModContent.ProjectileType<ThunderstruckPro3>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == type)
				{
					projectile.Kill();
				}
			}
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X / 4f, velocity.Y / 4f, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] == 0;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = 20;
		}
		else
		{
			cost = 2;
		}
	}
}
