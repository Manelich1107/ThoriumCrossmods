using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class TheBlackCaneBladePro : ModProjectile
{
	public bool justSummoned = true;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(388);
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = 66;
		((ModProjectile)this).Projectile.scale = 0.9f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 0.5f;
		((ModProjectile)this).AIType = 388;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		((ModProjectile)this).DrawOffsetX = -12;
		((ModProjectile)this).DrawOriginOffsetX = 0f;
		((ModProjectile)this).DrawOriginOffsetY = -4;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (target.IsHostile())
		{
			player.AddBuff(ModContent.BuffType<DarknessWithin>(), 600, true, false);
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			thoriumPlayer.darkFocus++;
			if (thoriumPlayer.darkFocus >= 50)
			{
				target.AddBuff(ModContent.BuffType<Wither>(), 180, false);
			}
		}
	}

	public override void AI()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.FixProjectileOverlap(1f, 0.04f);
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.minionTheBlackCane = false;
		}
		if (modPlayer.minionTheBlackCane)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		else if (!justSummoned && ((ModProjectile)this).Projectile.timeLeft <= 2)
		{
			((ModProjectile)this).AIType = -1;
		}
		justSummoned = false;
	}

	public override bool MinionContactDamage()
	{
		return ((ModProjectile)this).Projectile.ai[0] == 2f;
	}
}
