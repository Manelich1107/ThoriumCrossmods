using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class GeomancersBrushPro2 : ThoriumProjectile
{
	public float fade = 1.2f;

	public int attackTimer;

	public bool hoverDown = true;

	public int hoverAmount;

	public bool pulseShift;

	public float pulseAmount;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 900;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 6 && ((ModProjectile)this).Projectile.timeLeft < 899)
		{
			ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, new Color(255, 255, 255, 100) * (1f - 3f * pulseAmount) * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 6 && ((ModProjectile)this).Projectile.timeLeft < 899)
		{
			if (((ModProjectile)this).Projectile.ai[1] > 0f && ((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
				Vector2 drawOrigin = default(Vector2);
				((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
				Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
				for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
				{
					Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
					Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
					Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
				}
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				Texture2D texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/GeomancersBrushPro2_Effect2", (AssetRequestMode)2).Value;
				Vector2 drawOrigin2 = default(Vector2);
				((Vector2)(ref drawOrigin2))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
				Color color2 = Color.White;
				if (((ModProjectile)this).Projectile.ai[0] == 0f)
				{
					((Color)(ref color2))._002Ector(255, 100, 50, 50);
				}
				else if (((ModProjectile)this).Projectile.ai[0] == 1f)
				{
					((Color)(ref color2))._002Ector(10, 255, 50, 50);
				}
				else if (((ModProjectile)this).Projectile.ai[0] == 2f)
				{
					((Color)(ref color2))._002Ector(50, 100, 255, 50);
				}
				Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, color2 * fade, 0f, drawOrigin2, 0.75f, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.ai[1] > 0f && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			target.AddBuff(323, 300, false);
		}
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
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			int alpha = ((thoriumPlayer.itemGeomancersBrushStage == GeomancersBrushStage.Wind) ? 255 : 0);
			int dustType = thoriumPlayer.itemGeomancersBrushStage switch
			{
				GeomancersBrushStage.Earth => 157, 
				GeomancersBrushStage.Wind => 15, 
				_ => 259, 
			};
			Vector2 size = ((Entity)((ModProjectile)this).Projectile).Size;
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center - size / 2f;
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(pos, (int)size.X, (int)size.Y, dustType, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), alpha, default(Color), 1.25f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.NPCHit20, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		if (fade > 0.05f)
		{
			fade -= 0.01f;
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (target.CanBeChasedBy((object)null, false) && ((ModProjectile)this).Projectile.ai[1] < 1f && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 27225f)
			{
				SoundEngine.PlaySound(ref SoundID.Item42, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.timeLeft = 60;
				((ModProjectile)this).Projectile.ai[1] = 1f;
			}
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				float num477 = ((Entity)player).Center.X;
				float num478 = ((Entity)player).Center.Y;
				float num479 = 750f;
				bool flag17 = false;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < num479 * num479)
					{
						float num481 = ((Entity)npc).position.X + (float)(((Entity)npc).width / 2);
						float num482 = ((Entity)npc).position.Y + (float)(((Entity)npc).height / 2);
						float num483 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num482);
						if (num483 < num479)
						{
							num479 = num483;
							num477 = num481;
							num478 = num482;
							flag17 = true;
						}
					}
				}
				if (flag17)
				{
					float num488 = 12f;
					Vector2 vector38 = default(Vector2);
					((Vector2)(ref vector38))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
					float num489 = num477 - vector38.X;
					float num490 = num478 - vector38.Y;
					float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
					if (num491 > 0f)
					{
						num491 = num488 / num491;
					}
					num489 *= num491;
					num490 *= num491;
					((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num489) / 21f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num490) / 21f;
				}
				if (((ModProjectile)this).Projectile.timeLeft <= 4 && attackTimer < 1)
				{
					SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
					((ModProjectile)this).Projectile.friendly = true;
					((ModProjectile)this).Projectile.tileCollide = false;
					((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
					((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 200);
					((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
					for (int j = 0; j < 15; j++)
					{
						int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 259, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1.75f);
						Main.dust[dust].noGravity = true;
					}
					for (int l = 0; l < 20; l++)
					{
						int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 174, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 0, default(Color), 1.25f);
						Main.dust[dust2].noGravity = true;
					}
					attackTimer = 1;
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				attackTimer++;
				if (attackTimer == 1)
				{
					for (int m = 0; m < 20; m++)
					{
						int dust3 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 157, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, 3f, 7f), 0, default(Color), 1.75f);
						Main.dust[dust3].noGravity = true;
					}
				}
				if (attackTimer % 12 == 0 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.UnitY * 10f, ModContent.ProjectileType<GeomancersBrushPro3>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
			else
			{
				attackTimer++;
				if (attackTimer >= 0)
				{
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<GeomancersBrushPro4>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					}
					attackTimer = -90;
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft <= 6)
		{
			((ModProjectile)this).Projectile.alpha = 255;
		}
		if (!pulseShift)
		{
			pulseAmount += 0.003f;
			if (pulseAmount >= 0.3f)
			{
				pulseShift = true;
			}
		}
		else if (pulseShift)
		{
			pulseAmount -= 0.003f;
			if (pulseAmount <= 0f)
			{
				pulseShift = false;
			}
		}
		if (hoverDown)
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y += 1f;
			}
			if (hoverAmount > 90)
			{
				hoverDown = false;
				hoverAmount = 0;
			}
		}
		else
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y -= 1f;
			}
			if (hoverAmount > 90)
			{
				hoverDown = true;
				hoverAmount = 0;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		int dustType = 259;
		int alphaType = 0;
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			dustType = 157;
			alphaType = 0;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			dustType = 15;
			alphaType = 255;
		}
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, dustType, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), alphaType, default(Color), 1.25f).noGravity = true;
		}
	}
}
