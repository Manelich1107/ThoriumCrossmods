using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace ThoriumMod.Projectiles;

public class Lightning : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 90;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 7;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Trail", (AssetRequestMode)2).Value;
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero)
			{
				return false;
			}
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + ((Entity)((ModProjectile)this).Projectile).Size / 2f;
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, new Color(255, 255, 255, 0) * ((ModProjectile)this).Projectile.Opacity, 0f, ((Entity)((ModProjectile)this).Projectile).Size / 2f, 0.65f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length && !(((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero); k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + ((Entity)((ModProjectile)this).Projectile).Size / 2f;
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, new Color(255, 255, 255, 0) * ((ModProjectile)this).Projectile.Opacity, 0f, ((Entity)((ModProjectile)this).Projectile).Size / 2f, 0.5f, (SpriteEffects)0, 0f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 4;
	}

	public override void AI()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) > 1000000f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
		{
			float num35 = ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f + (Utils.NextBool(Main.rand, 2) ? (-1f) : 1f) * ((float)Math.PI / 2f);
			float num36 = (float)Main.rand.NextDouble() * 1.25f + 1.25f;
			Vector2 vector3 = default(Vector2);
			((Vector2)(ref vector3))._002Ector((float)Math.Cos(num35) * num36, (float)Math.Sin(num35) * num36);
			int num37 = Dust.NewDust(((ModProjectile)this).Projectile.oldPos[((ModProjectile)this).Projectile.oldPos.Length - 1], 0, 0, 229, vector3.X, vector3.Y, 0, default(Color), 1f);
			Main.dust[num37].noGravity = true;
			Main.dust[num37].scale = 1f;
		}
		if (((ModProjectile)this).Projectile.timeLeft >= 596)
		{
			return;
		}
		if (((ModProjectile)this).Projectile.localAI[1] == 0f && ((ModProjectile)this).Projectile.ai[0] >= 900f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 1000f;
			((ModProjectile)this).Projectile.localAI[1] = -1f;
		}
		int num38 = ((ModProjectile)this).Projectile.frameCounter;
		((ModProjectile)this).Projectile.frameCounter = num38 + 1;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.45f, 0.5f);
		if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
		{
			if (((ModProjectile)this).Projectile.frameCounter >= ((ModProjectile)this).Projectile.extraUpdates * 2)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				bool flag37 = true;
				for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
				{
					if (((ModProjectile)this).Projectile.oldPos[i] != ((ModProjectile)this).Projectile.oldPos[0])
					{
						flag37 = false;
					}
				}
				if (flag37)
				{
					((ModProjectile)this).Projectile.Kill();
				}
			}
			if (Utils.NextBool(Main.rand, ((ModProjectile)this).Projectile.extraUpdates) && (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero || Utils.NextBool(Main.rand, (((ModProjectile)this).Projectile.localAI[1] == 2f) ? 2 : 6)))
			{
				Vector2 vector98 = default(Vector2);
				for (int j = 0; j < 2; j++)
				{
					float num865 = ((ModProjectile)this).Projectile.rotation + (Utils.NextBool(Main.rand, 2) ? (-1f) : 1f) * ((float)Math.PI / 2f);
					float num866 = (float)Main.rand.NextDouble() * 0.8f + 1f;
					((Vector2)(ref vector98))._002Ector((float)Math.Cos(num865) * num866, (float)Math.Sin(num865) * num866);
					int num867 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 226, vector98.X, vector98.Y, 0, default(Color), 1f);
					Main.dust[num867].noGravity = true;
					Main.dust[num867].scale = 1.2f;
				}
				if (Utils.NextBool(Main.rand, 5))
				{
					Vector2 value40 = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, 1.5707963705062866, default(Vector2)) * ((float)Main.rand.NextDouble() - 0.5f) * (float)((Entity)((ModProjectile)this).Projectile).width;
					int num868 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center + value40 - Vector2.One * 4f, 8, 8, 31, 0f, 0f, 100, default(Color), 1.5f);
					Dust obj = Main.dust[num868];
					obj.velocity *= 0.5f;
					Main.dust[num868].velocity.Y = 0f - Math.Abs(Main.dust[num868].velocity.Y);
				}
			}
		}
		else
		{
			if (((ModProjectile)this).Projectile.frameCounter < ((ModProjectile)this).Projectile.extraUpdates * 2)
			{
				return;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
			float num869 = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			UnifiedRandom unifiedRandom2 = new UnifiedRandom((int)((ModProjectile)this).Projectile.ai[1]);
			int num870 = 0;
			Vector2 vector99 = -Vector2.UnitY;
			while (true)
			{
				int num871 = unifiedRandom2.Next();
				((ModProjectile)this).Projectile.ai[1] = num871;
				num871 %= 100;
				Vector2 vector100 = Utils.ToRotationVector2((float)num871 / 100f * ((float)Math.PI * 2f));
				if (vector100.Y > 0f)
				{
					vector100.Y *= -1f;
				}
				bool flag38 = false;
				if (vector100.Y > -0.02f)
				{
					flag38 = true;
				}
				if (vector100.X * (float)((ModProjectile)this).Projectile.MaxUpdates * 2f * num869 + ((ModProjectile)this).Projectile.localAI[0] > 25f)
				{
					flag38 = true;
				}
				if (vector100.X * (float)((ModProjectile)this).Projectile.MaxUpdates * 2f * num869 + ((ModProjectile)this).Projectile.localAI[0] < -25f)
				{
					flag38 = true;
				}
				if (flag38)
				{
					if (num870++ >= 100)
					{
						((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
						if (((ModProjectile)this).Projectile.localAI[1] < 1f)
						{
							((ModProjectile)this).Projectile.localAI[1] += 2f;
						}
						break;
					}
					continue;
				}
				vector99 = vector100;
				break;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
			{
				((ModProjectile)this).Projectile.localAI[0] += vector99.X * (float)((ModProjectile)this).Projectile.MaxUpdates * 2f * num869;
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(vector99, (double)(((ModProjectile)this).Projectile.ai[0] + (float)Math.PI / 2f), default(Vector2)) * num869;
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
				if (Utils.NextBool(Main.rand, 5) && Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.localAI[1] == 0f)
				{
					float num872 = (float)Main.rand.Next(-1, 1) * ((float)Math.PI / 3f) / 3f;
					Vector2 vector101 = Utils.RotatedBy(Utils.ToRotationVector2(((ModProjectile)this).Projectile.ai[0]), (double)num872, default(Vector2)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
					int proj = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X - vector101.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - vector101.Y, vector101.X, vector101.Y, ((ModProjectile)this).Projectile.type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, Utils.ToRotation(vector101) + 1000f, ((ModProjectile)this).Projectile.ai[1], 0f);
					Main.projectile[proj].timeLeft = 240;
				}
			}
		}
	}

	public override bool? CanDamage()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero))
		{
			return false;
		}
		return null;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		return false;
	}
}
