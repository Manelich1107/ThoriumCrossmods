using System;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Projectiles.Boss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class ProfanedScythePro : ScythePro2
{
	public override void SafeSetDefaults()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(362f, 384f);
		dustOffset = new Vector2(-80f, 32f);
		dustCount = 4;
		dustType = 87;
		rotationSpeed = 0.25f;
		((ModProjectile)this).Projectile.light = 1f;
		((ThoriumProjectile)this).fadeOutSpeed = 30;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 6;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<HolyFlames>(), 300, false);
	}

	public override bool PreAI()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 DustCenterBase = default(Vector2);
		((Vector2)(ref DustCenterBase))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width / 2f, (float)((Entity)((ModProjectile)this).Projectile).height / 2f);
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
			float widthScale = 1.4f;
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
			((ModProjectile)this).Projectile.localAI[1] += 1f;
			if (((ModProjectile)this).Projectile.localAI[1] >= 4f)
			{
				Vector2 randomDirection = default(Vector2);
				for (int i = 0; i < 2; i++)
				{
					float speed = 24f;
					float randomAngle = Utils.NextFloat(Main.rand, 0f, (float)Math.PI * 2f);
					((Vector2)(ref randomDirection))._002Ector((float)Math.Cos(randomAngle), (float)Math.Sin(randomAngle));
					Vector2 randomVelocity = randomDirection * speed;
					if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
					{
						int proj = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, randomVelocity, ModContent.ProjectileType<MoltenBlob>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.25f), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
						if (proj >= 0 && Utils.IndexInRange<Projectile>(Main.projectile, proj))
						{
							Main.projectile[proj].DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
							Main.projectile[proj].friendly = true;
							Main.projectile[proj].hostile = false;
							Main.projectile[proj].tileCollide = true;
							Main.projectile[proj].timeLeft = 90;
							Main.projectile[proj].usesLocalNPCImmunity = true;
							Main.projectile[proj].localNPCHitCooldown = 20;
							Main.projectile[proj].usesIDStaticNPCImmunity = false;
						}
					}
				}
				((ModProjectile)this).Projectile.localAI[1] = 0f;
			}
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

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		lightColor *= MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Color scytheColor = Color.OrangeRed * MathHelper.Lerp(0.15f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		((Color)(ref scytheColor)).A = 0;
		Texture2D slashTexture = (Texture2D)ModContent.Request<Texture2D>("RagnarokMod/Effects/Assets/Slash_3", (AssetRequestMode)2);
		float slashScale = 4.65f;
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}
}
