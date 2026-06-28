using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Projectiles.Magic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.CalamityOverrides;

public class AcidicSaxBubbleOverride : BardProjectile, ILocalizedModType, IModType
{
	public float counter;

	public float counter2;

	public int killCounter;

	public override string Texture => "CalamityMod/Projectiles/Magic/AcidicSaxBubble";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 7;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
	}

	public override void AI()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame > 6)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			if (counter >= 120f)
			{
				counter = 0f;
				Vector2 mistRandDirection = default(Vector2);
				((Vector2)(ref mistRandDirection))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
				((Vector2)(ref mistRandDirection)).Normalize();
				mistRandDirection *= (float)Main.rand.Next(50, 401) * 0.01f;
				StatModifier totalDamage = Main.player[((ModProjectile)this).Projectile.owner].GetTotalDamage<MagicDamageClass>();
				int damage = (int)((StatModifier)(ref totalDamage)).ApplyTo(32f);
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, mistRandDirection.X, mistRandDirection.Y, ModContent.ProjectileType<AcidicSaxMist>(), damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			else
			{
				counter += 1f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 6f)
			{
				if (((ModProjectile)this).Projectile.alpha > 0)
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					projectile3.alpha -= 20;
				}
				if (((ModProjectile)this).Projectile.alpha < 80)
				{
					((ModProjectile)this).Projectile.alpha = 80;
				}
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 45f)
			{
				((ModProjectile)this).Projectile.ai[1] = 45f;
				if (counter2 < 1f)
				{
					counter2 += 0.002f;
					Projectile projectile4 = ((ModProjectile)this).Projectile;
					projectile4.scale += 0.002f;
					((Entity)((ModProjectile)this).Projectile).width = (int)(30f * ((ModProjectile)this).Projectile.scale);
					((Entity)((ModProjectile)this).Projectile).height = (int)(30f * ((ModProjectile)this).Projectile.scale);
				}
				else
				{
					((Entity)((ModProjectile)this).Projectile).width = 60;
					((Entity)((ModProjectile)this).Projectile).height = 60;
				}
				if (((Entity)((ModProjectile)this).Projectile).wet)
				{
					if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.98f;
					}
					if (((Entity)((ModProjectile)this).Projectile).velocity.Y > -1f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - 0.2f;
					}
				}
				else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > -2f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - 0.05f;
				}
			}
			killCounter++;
			if (killCounter >= 200)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		((BardProjectile)this).WindHomingCommon((NPC)null, 384f, (float?)null, (float?)null, false);
		((ModProjectile)this).Projectile.StickyProjAI(15);
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		((ModProjectile)this).Projectile.ModifyHitNPCSticky(3);
	}

	public override bool? CanDamage()
	{
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			return ((ModProjectile)this).CanDamage();
		}
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
		{
			((Rectangle)(ref targetHitbox)).Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
		}
		return null;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D13 = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		int framing = TextureAssets.Projectile[((ModProjectile)this).Type].Value.Height / Main.projFrames[((ModProjectile)this).Type];
		int y6 = framing * ((ModProjectile)this).Projectile.frame;
		Main.spriteBatch.Draw(texture2D13, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)new Rectangle(0, y6, texture2D13.Width, framing), ((ModProjectile)this).Projectile.GetAlpha(lightColor), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture2D13.Width / 2f, (float)framing / 2f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Irradiated>(), 180, false);
		if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			target.AddBuff(20, 180, false);
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<Irradiated>(), 180, true, false);
		if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			target.AddBuff(20, 180, true, false);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 64);
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		SoundEngine.PlaySound(ref SoundID.Item54, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 25; i++)
		{
			int toxicDust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 75, 0f, 0f, 0, default(Color), 1f);
			Main.dust[toxicDust].position = (Main.dust[toxicDust].position + ((Entity)((ModProjectile)this).Projectile).position) / 2f;
			Main.dust[toxicDust].velocity = new Vector2((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
			((Vector2)(ref Main.dust[toxicDust].velocity)).Normalize();
			Dust obj = Main.dust[toxicDust];
			obj.velocity *= (float)Main.rand.Next(1, 30) * 0.1f;
			Main.dust[toxicDust].alpha = ((ModProjectile)this).Projectile.alpha;
		}
		((ModProjectile)this).Projectile.maxPenetrate = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.Damage();
	}
}
