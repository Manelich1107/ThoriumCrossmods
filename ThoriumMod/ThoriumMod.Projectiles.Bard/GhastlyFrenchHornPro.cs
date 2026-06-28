using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class GhastlyFrenchHornPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 36;
		((Entity)((ModProjectile)this).Projectile).height = 36;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		return (((ModProjectile)this).Projectile.ai[2] == 1f && ((ModProjectile)this).Projectile.timeLeft <= 4) ? (Color.White * 0f) : (Color.White * ((ModProjectile)this).Projectile.Opacity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1);
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(Color.White * 0.01f) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, effects, 0f);
		}
		return true;
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		if (((ModProjectile)this).Projectile.ai[2] == 1f && ((ModProjectile)this).Projectile.timeLeft <= 4)
		{
			((HitModifiers)(ref modifiers)).SetCrit();
		}
	}

	public override void AI()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vec = default(Vector2);
		((Vector2)(ref vec))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(vec) <= 196f && ((ModProjectile)this).Projectile.ai[2] == 0f)
		{
			((ModProjectile)this).Projectile.ai[2] = 1f;
			((ModProjectile)this).Projectile.timeLeft = 60;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		if (((ModProjectile)this).Projectile.ai[2] == 1f && ((ModProjectile)this).Projectile.timeLeft <= 4)
		{
			((ModProjectile)this).Projectile.friendly = true;
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
			((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 200);
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
			for (int k = 0; k < 30; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 8, 8, 180, Utils.NextFloat(Main.rand, -9f, 9f), Utils.NextFloat(Main.rand, -8f, 8f), 0, default(Color), 2.5f);
				Main.dust[dust].noGravity = true;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			((ModProjectile)this).Projectile.friendly = false;
			((ModProjectile)this).Projectile.rotation = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			Vector2 offset = default(Vector2);
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-75, 76), (float)Main.rand.Next(-75, 76));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X - 16f, ((Entity)((ModProjectile)this).Projectile).Center.Y - 16f) + offset, 32, 32, 15, 0f, 0f, 255, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.075f;
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target = Main.npc[u];
				if (target.CanBeChasedBy((object)null, false) && target.CanBeMoved() && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 22500f)
				{
					float pullSpeed = 5f;
					Vector2 toProjectile = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)target).Center, -Vector2.UnitY) * pullSpeed;
					int speedReduction = 5;
					((Entity)target).velocity = (((Entity)target).velocity * (float)(speedReduction - 1) + toProjectile) / (float)speedReduction;
				}
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 4;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.scale += 0.025f;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 8)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frame++;
				if (((ModProjectile)this).Projectile.frame >= 3)
				{
					((ModProjectile)this).Projectile.frame = 3;
				}
			}
			return;
		}
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			for (int i = 0; i < 25; i++)
			{
				Vector2 speed = ((Entity)((ModProjectile)this).Projectile).velocity * new Vector2(Utils.NextFloat(Main.rand, 1f, 2f), Utils.NextFloat(Main.rand, 1f, 2f));
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 88, speed.X, speed.Y, 125, default(Color), 1.75f).noGravity = true;
			}
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (((ModProjectile)this).Projectile.ai[2] == 0f)
		{
			((ModProjectile)this).Projectile.ai[2] = 1f;
			((ModProjectile)this).Projectile.timeLeft = 60;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 180, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1.15f).noGravity = true;
		}
	}
}
