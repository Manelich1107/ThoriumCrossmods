using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class PalmCrossPro : ThoriumProjectile
{
	public int empower;

	public const int empowerMax = 5;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 20;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (ThoriumCacheHandler.SkeletonRepellentNPCs.Contains(target.type) || ThoriumCacheHandler.ZombieRepellentNPCs.Contains(target.type) || ThoriumCacheHandler.MiscUndeadNPCs.Contains(target.type))
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 2f;
			SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			if (player.GetThoriumPlayer().darkAura)
			{
				target.AddBuff(153, 60, false);
			}
			else
			{
				target.AddBuff(ModContent.BuffType<Singed>(), 90, false);
			}
		}
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += (float)empower * 0.2f;
		((HitModifiers)(ref modifiers)).HitDirectionOverride = Utils.ToDirectionInt(((Entity)target).Center.X >= ((Entity)player).Center.X);
		if (!Collision.CanHitLine(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
		{
			ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
			sourceDamage2 *= 0.5f;
		}
	}

	public override void AI()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int dustType = 87;
		float scale = 3.5f + (float)empower * 0.5f;
		if (player.GetThoriumPlayer().darkAura)
		{
			dustType = 86;
			scale = 3.5f + (float)empower * 0.5f;
		}
		int num6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, 0f, 0f, 100, default(Color), 0.5f + (float)empower * 0.1f);
		Dust obj = Main.dust[num6];
		obj.noGravity = true;
		obj.velocity *= 0.75f;
		int num7 = Main.rand.Next(-20, 21);
		int num8 = Main.rand.Next(-20, 21);
		obj.position.X += num7;
		obj.position.Y += num8;
		obj.velocity.X = (float)(-num7) * (0.035f + (float)empower * 0.0065f);
		obj.velocity.Y = (float)(-num8) * (0.035f + (float)empower * 0.0065f);
		int interval = (int)(12f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance));
		SoundStyle val;
		if (((ModProjectile)this).Projectile.ai[1]++ >= (float)interval)
		{
			if (empower < 5)
			{
				empower++;
				if (empower == 5)
				{
					val = SoundID.MaxMana;
					val = ((SoundStyle)(ref val)).WithVolumeScale(0.75f);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
					if (dustType > 0)
					{
						float count = 30f;
						for (int i = 0; (float)i < count; i++)
						{
							Vector2 vector = Vector2.Zero;
							vector += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / count), default(Vector2)) * new Vector2(16f, 16f);
							Dust obj2 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, dustType, 0f, 0f, 255, default(Color), 1f);
							obj2.noGravity = true;
							obj2.position = ((Entity)((ModProjectile)this).Projectile).Center + vector;
							obj2.velocity = Utils.SafeNormalize(vector, Vector2.UnitY) * 1f;
						}
					}
				}
				else
				{
					SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				}
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		player.SetDummyItemTime(2);
		if (player.channel && !player.noItems && !player.CCed)
		{
			((ModProjectile)this).Projectile.timeLeft = 10;
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - 18f;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - 5f + (float)(((Entity)player).direction * 80);
			((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				player.ChangeDir(Utils.ToDirectionInt(Main.MouseWorld.X > ((Entity)player).Center.X));
			}
		}
		else
		{
			if (((ModProjectile)this).Projectile.timeLeft <= 6)
			{
				return;
			}
			if (((ModProjectile)this).Projectile.localAI[0] == 0f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 1f;
				((ModProjectile)this).Projectile.friendly = true;
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				((ModProjectile)this).Projectile.tileCollide = false;
				((ModProjectile)this).Projectile.alpha = 255;
				Vector2 oldCenter = ((Entity)((ModProjectile)this).Projectile).Center;
				((Entity)((ModProjectile)this).Projectile).Size = new Vector2((float)(45 + empower * 14));
				((Entity)((ModProjectile)this).Projectile).Center = oldCenter;
			}
			((ModProjectile)this).Projectile.timeLeft = 6;
			val = ThoriumSounds.BasicSpell;
			((SoundStyle)(ref val)).Volume = 1.07f;
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			float num102 = 50f;
			for (int j = 0; (float)j < num102; j++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(2f, 2f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, dustType, 0f, 0f, 0, default(Color), 1.35f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * scale;
			}
			if (empower >= 5)
			{
				float num202 = 50f;
				for (int k = 0; (float)k < num202; k++)
				{
					Vector2 vector13 = Vector2.UnitX * 0f;
					vector13 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)k * ((float)Math.PI * 2f / num202)), default(Vector2)) * new Vector2(2f, 2f);
					vector13 = Utils.RotatedBy(vector13, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
					int num204 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, dustType, 0f, 0f, 0, default(Color), 1.35f);
					Main.dust[num204].noGravity = true;
					Main.dust[num204].position = ((Entity)((ModProjectile)this).Projectile).Center + vector13;
					Main.dust[num204].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * (scale / 3f);
				}
				float num302 = 50f;
				for (int l = 0; (float)l < num302; l++)
				{
					Vector2 vector14 = Vector2.UnitX * 0f;
					vector14 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)l * ((float)Math.PI * 2f / num302)), default(Vector2)) * new Vector2(2f, 2f);
					vector14 = Utils.RotatedBy(vector14, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
					int num304 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, dustType, 0f, 0f, 0, default(Color), 1.35f);
					Main.dust[num304].noGravity = true;
					Main.dust[num304].position = ((Entity)((ModProjectile)this).Projectile).Center + vector14;
					Main.dust[num304].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector14, Vector2.UnitY) * (scale / 3f);
				}
			}
		}
	}
}
