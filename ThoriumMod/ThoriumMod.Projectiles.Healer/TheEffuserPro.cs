using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class TheEffuserPro : ThoriumProjectile
{
	public bool hasHit;

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 8;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(((Entity)((ModProjectile)this).Projectile).width / 2, ((Entity)((ModProjectile)this).Projectile).height / 2);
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
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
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
		for (int u = 0; u < 3; u++)
		{
			int num235 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).width / 2, ((Entity)((ModProjectile)this).Projectile).height / 2, ModContent.DustType<HarbingerDust>(), 0f, 0f, 150, default(Color), 1f);
			Main.dust[num235].noGravity = true;
		}
		float num236 = (float)player.itemAnimation / (float)player.itemAnimationMax;
		float num237 = 1f - num236;
		float num238 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		float num239 = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		float num240 = 15f;
		Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, false, true);
		((Entity)((ModProjectile)this).Projectile).Center = vector;
		Vector2 spinningpoint = Utils.RotatedBy(new Vector2(1f, 0f), (double)((float)Math.PI + num237 * ((float)Math.PI * 2f)), default(Vector2)) * new Vector2(num239, ((ModProjectile)this).Projectile.ai[1]);
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + (Utils.RotatedBy(spinningpoint, (double)num238, default(Vector2)) + Utils.RotatedBy(new Vector2(num239 + num240, 0f), (double)num238, default(Vector2)));
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)player).Center);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (hasHit || !target.IsHostile())
		{
			return;
		}
		int orbAmount = 1;
		int healingOrbType = ModContent.ProjectileType<HealingOrbTeal>();
		if (player.ownedProjectileCounts[healingOrbType] >= 10)
		{
			orbAmount = 0;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int k = 0; k < orbAmount; k++)
		{
			Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), healingOrbType, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		if (orbAmount > 0)
		{
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 150, default(Color), 1f);
				Main.dust[dust].noGravity = true;
				Main.dust[dust].noLight = true;
			}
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
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain");
		return true;
	}
}
