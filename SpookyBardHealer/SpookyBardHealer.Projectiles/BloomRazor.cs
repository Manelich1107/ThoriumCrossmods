using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class BloomRazor : ModProjectile
{
	public override string Texture => "SpookyBardHealer/Items/BloomRazor";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				10,
				((ModProjectile)this).Type
			});
		}
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.rand.Next(3, 7); i++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 2, 0f, 0f, 0, default(Color), 1f);
			Main.dust[dust].scale = 1.3f;
			Main.dust[dust].noGravity = true;
		}
		SoundEngine.PlaySound(ref SoundID.Grass, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.localAI[1] = 0f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		return false;
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModProjectile)this).Projectile.tileCollide)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			int tileCollide;
			if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				Rectangle hitbox = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Hitbox;
				tileCollide = ((!((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox)) ? 1 : 0);
			}
			else
			{
				tileCollide = 1;
			}
			projectile.tileCollide = (byte)tileCollide != 0;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.2f;
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 51;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 51;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1];
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			else if (((Entity)npc).position != ((Entity)npc).oldPosition)
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				((Entity)projectile5).position = ((Entity)projectile5).position + (((Entity)npc).position - ((Entity)npc).oldPosition) * 0.5f;
			}
			((ModProjectile)this).Projectile.ai[0] -= 1f;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		if (Utils.NextBool(Main.rand))
		{
			if ((((ModProjectile)this).Projectile.localAI[1] += 1f) > 5f || ((ModProjectile)this).Projectile.ai[0] > 0f)
			{
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 16f, 16f),
					MovementVector = -((Entity)((ModProjectile)this).Projectile).velocity,
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Gold).X * 255f)
				}, (int?)null);
			}
		}
		else
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 2, 0f, 0f, 0, default(Color), 1f);
			Main.dust[dust].scale = 1.3f;
			Main.dust[dust].noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Vector2 val = ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
			Color gold = Color.Gold;
			((Color)(ref gold)).A = 0;
			Main.EntitySpriteDraw(texture, val, (Rectangle?)null, gold * ((ModProjectile)this).Projectile.Opacity * (float)(((ModProjectile)this).Projectile.oldPos.Length - i) * 0.5f, ((ModProjectile)this).Projectile.oldRot[i], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Grass, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return;
		}
		if (hit.Crit)
		{
			((ModProjectile)this).Projectile.ai[0] = 20f;
			((ModProjectile)this).Projectile.ai[1] = ((Entity)target).whoAmI + 1;
		}
		else
		{
			float maxRange = 1000f;
			int who = 0;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)npc).Center) > 64f && ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange && ((Entity)npc).whoAmI != ((Entity)target).whoAmI && (float)((Entity)npc).whoAmI != ((ModProjectile)this).Projectile.localAI[2])
				{
					maxRange = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					who = ((Entity)npc).whoAmI + 1;
				}
			}
			((ModProjectile)this).Projectile.localAI[2] = who - 1;
			if (who > 0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)Main.npc[who - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
		}
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] <= 0f;
	}
}
