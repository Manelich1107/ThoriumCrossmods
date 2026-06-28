using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class ScoriaDualscythePro : ScythePro2
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 26;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 5;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ThoriumProjectile)this).fadeOutTime = 10;
		((ThoriumProjectile)this).fadeOutSpeed = 30;
		rotationSpeed = 0.2f;
		scytheCount = 4;
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(120f);
		dustOffset = new Vector2(-33f, 6f);
		dustCount = 4;
		dustType = 303;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(323, 180, true, false);
		target.AddBuff(ModContent.BuffType<CrushDepth>(), 180, true, false);
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(323, 180, false);
		target.AddBuff(ModContent.BuffType<CrushDepth>(), 180, false);
	}

	public override bool PreAI()
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		Vector2 DustCenterBase = default(Vector2);
		((Vector2)(ref DustCenterBase))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width / 2f, (float)((Entity)((ModProjectile)this).Projectile).height / 2f);
		base.CanGiveScytheCharge = true;
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X < 0f) ? 1 : (-1));
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.25f * (float)((ModProjectile)this).Projectile.spriteDirection * 2.5f;
			if (((ModProjectile)this).Projectile.ai[1] - ((ModProjectile)this).Projectile.ai[2] > (float)((ModProjectile)this).Projectile.timeLeft)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.timeLeft++;
			}
			float attackTime = (((ModProjectile)this).Projectile.ai[2] += 1f) / ((ModProjectile)this).Projectile.ai[1];
			float v = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			float widthScale = 1.15f;
			float heightScale = 1.5f;
			Vector2 orbit = Utils.RotatedBy(Vector2.UnitX, (double)(attackTime * ((float)Math.PI * 2f)), default(Vector2));
			orbit *= new Vector2(v * widthScale, v * heightScale * Math.Max(((ModProjectile)this).Projectile.ai[0], 0.001f) * (float)((ModProjectile)this).Projectile.spriteDirection);
			orbit = Utils.RotatedBy(orbit, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
			((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + orbit - ((Entity)((ModProjectile)this).Projectile).velocity;
			if ((double)((ModProjectile)this).Projectile.rotation > Math.PI)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.rotation -= (float)Math.PI * 2f;
			}
			else if ((double)((ModProjectile)this).Projectile.rotation < -Math.PI)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.rotation += (float)Math.PI * 2f;
			}
			SpawnDust(((ModProjectile)this).Projectile);
			return false;
		}
		return true;
	}

	private void SpawnDust(Projectile Projectile)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		int num = dustCount;
		int num2 = scytheCount;
		int num3 = dustType;
		Vector2 dustCenter = base.DustCenter;
		if (num2 <= 0 || num <= 0 || num3 <= -1)
		{
			return;
		}
		for (int i = 0; i < num2; i++)
		{
			float num4 = (float)i * ((float)Math.PI * 2f / (float)num2);
			float rotation = Projectile.rotation;
			Vector2 val = dustCenter;
			if (Projectile.spriteDirection < 0)
			{
				val.X = 0f - val.X;
			}
			val = Utils.RotatedBy(val, (double)(rotation + num4), default(Vector2));
			Vector2 val2 = ((Entity)Projectile).Center + new Vector2(0f, Projectile.gfxOffY) + val;
			for (int j = 0; j < num; j++)
			{
				Dust val3 = Dust.NewDustPerfect(val2, num3, (Vector2?)Vector2.Zero, 0, default(Color), 1f);
				val3.noGravity = true;
				val3.noLight = true;
				ModifyDust(Projectile, val3, val2, i);
			}
		}
	}

	public void ModifyDust(Projectile Projectile, Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile modProjectile = Projectile.ModProjectile;
		ScythePro scythePro = (ScythePro)(object)((modProjectile is ScythePro) ? modProjectile : null);
		if (scythePro != null)
		{
			scythePro.ModifyDust(dust, position, scytheIndex);
		}
	}
}
