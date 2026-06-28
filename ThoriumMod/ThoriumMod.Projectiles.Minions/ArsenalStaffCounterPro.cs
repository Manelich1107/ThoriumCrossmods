using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.EmpoweredMinionHandler;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class ArsenalStaffCounterPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		EmpoweredMinionModPlayer.CounterProjectiles.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		return false;
	}

	public override void AI()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		CheckActive(player, modPlayer);
		((ModProjectile)this).Projectile.friendly = false;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		int type1 = ModContent.ProjectileType<ArsenalStaffPro1>();
		int type2 = ModContent.ProjectileType<ArsenalStaffPro2>();
		if (((Entity)player).whoAmI == Main.myPlayer && (player.ownedProjectileCounts[type1] == 0 || player.ownedProjectileCounts[type2] == 0))
		{
			bool alreadySummoned1 = false;
			bool alreadySummoned2 = false;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile other = Main.projectile[i];
				if (((Entity)other).active && other.owner == ((ModProjectile)this).Projectile.owner)
				{
					if (other.type == type1)
					{
						alreadySummoned1 = true;
					}
					else if (other.type == type2)
					{
						alreadySummoned2 = true;
					}
					if (alreadySummoned1 && alreadySummoned2)
					{
						break;
					}
				}
			}
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			if (!alreadySummoned1)
			{
				Projectile.NewProjectile(source, ((Entity)player).Top, Vector2.Zero, type1, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (!alreadySummoned2)
			{
				Projectile.NewProjectile(source, ((Entity)player).Top, Vector2.Zero, type2, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
		else
		{
			((ModProjectile)this).Projectile.hostile = false;
		}
	}

	private void CheckActive(Player player, ThoriumPlayer modPlayer)
	{
		if (!((Entity)player).active || player.dead)
		{
			modPlayer.minionArsenalStaff = false;
		}
		if (modPlayer.minionArsenalStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}
}
