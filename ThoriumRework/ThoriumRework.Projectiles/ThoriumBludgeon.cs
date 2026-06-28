using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;

namespace ThoriumRework.Projectiles;

public class ThoriumBludgeon : ThoriumProjectile
{
	public bool hasHit;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(((Entity)((ModProjectile)this).Projectile).width / 3, ((Entity)((ModProjectile)this).Projectile).height / 3);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void AI()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		if (player.dead || player.frozen || player.itemAnimation == 2)
		{
			((ModProjectile)this).Projectile.Kill();
			if (player.itemAnimation == 2)
			{
				player.reuseDelay = 2;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.localAI[0] > 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] -= 1f;
		}
		float num = (float)player.itemAnimation / (float)player.itemAnimationMax;
		float num2 = 1f - num;
		float num3 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		float num4 = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		float num5 = 15f;
		Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, false, true);
		((Entity)((ModProjectile)this).Projectile).Center = vector;
		Vector2 spinningpoint = Utils.RotatedBy(new Vector2(1f, 0f), (double)((float)Math.PI + num2 * ((float)Math.PI * 2f)), default(Vector2)) * new Vector2(num4, ((ModProjectile)this).Projectile.ai[1]);
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + (Utils.RotatedBy(spinningpoint, (double)num3, default(Vector2)) + Utils.RotatedBy(new Vector2(num4 + num5, 0f), (double)num3, default(Vector2)));
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)player).Center);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (hasHit || !target.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
		{
			return;
		}
		int healingOrbType1 = ModContent.ProjectileType<HealingOrbYellow>();
		int healingOrbType2 = ModContent.ProjectileType<HealingOrbTeal>();
		if (player.ownedProjectileCounts[healingOrbType1] + player.ownedProjectileCounts[healingOrbType2] >= 2)
		{
			hasHit = true;
			return;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center.X, ((Entity)target).Center.Y, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), Utils.NextBool(Main.rand) ? healingOrbType1 : healingOrbType2, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 3f), 0f, 0f, 0f, 0, 0, 0);
		}
		for (int u = 0; u < 10; u++)
		{
			int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 226, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 150, default(Color), 1f);
			Main.dust[dust].noGravity = true;
			Main.dust[dust].noLight = true;
		}
		hasHit = true;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain", (Func<Color, Color>)null, false);
		return true;
	}
}
