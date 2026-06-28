using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class JingleBells : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<AquaticAbility>(3);
		Empowerments.AddInfo<MovementSpeed>(2);
		Empowerments.AddInfo<FlightTime>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 82;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item35;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<JingleBellsPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void BardHoldItem(Player player)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		int projType = ModContent.ProjectileType<JingleBellsPro2>();
		if (((Entity)player).whoAmI == Main.myPlayer && player.ownedProjectileCounts[projType] < 1)
		{
			IEntitySource source = player.GetSource_ItemUse(((ModItem)this).Item, (string)null);
			for (int k = 0; k < 4; k++)
			{
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f, 0f, projType, 0, 0f, ((Entity)player).whoAmI, (float)k, 0f, 0f);
			}
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == projType)
			{
				projectile.timeLeft = 10;
			}
		}
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, -2f);
	}
}
