using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class LaunchJumperPro2 : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * (0.85f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		modifiers.SourceDamage.Flat += 65535f;
		((HurtModifiers)(ref modifiers)).SetMaxDamage(10);
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.AddBuff(ModContent.BuffType<Singed>(), 30, true, false);
		((Entity)player).velocity.Y = (0f - ((Entity)((ModProjectile)this).Projectile).velocity.Y) * 150f;
		((Entity)player).velocity.X = (0f - ((Entity)((ModProjectile)this).Projectile).velocity.X) * 150f;
		NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.scale += 0.025f;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.alpha += 8;
		if (((ModProjectile)this).Projectile.timeLeft > 13)
		{
			((ModProjectile)this).Projectile.hostile = true;
			return;
		}
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}
}
