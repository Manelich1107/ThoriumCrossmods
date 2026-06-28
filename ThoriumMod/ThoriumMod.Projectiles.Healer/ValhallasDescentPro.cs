using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class ValhallasDescentPro : ModProjectile
{
	public int frameCounter;

	public int counter;

	public bool hoverDown = true;

	public int hoverAmount;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 54;
		((Entity)((ModProjectile)this).Projectile).height = 62;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.light = 0.25f;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1);
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Wings", (AssetRequestMode)2).Value;
		Rectangle wingFrame = Utils.Frame(value, 1, 4, 0, counter, 0, 0);
		int offSet = ((((ModProjectile)this).Projectile.spriteDirection == -1) ? 14 : (-14));
		Main.EntitySpriteDraw(value, new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X + (float)offSet, ((Entity)((ModProjectile)this).Projectile).Center.Y) - Main.screenPosition, (Rectangle?)wingFrame, lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(33f, 25f), 1f, effects, 0f);
		Texture2D effect = ModContent.Request<Texture2D>("ThoriumMod/Textures/Circle408", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)effect.Width * 0.5f, (float)effect.Height * 0.5f);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Color color = new Color(255, 175, 100, 50) * 0.35f;
			Main.EntitySpriteDraw(effect, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, color, 0f, drawOrigin, 1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 90f)
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				if (((Entity)target).active && !target.dead && target.statLife < target.statLifeMax2 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 40000f)
				{
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 1f, (float)((Entity)target).whoAmI, 0f);
						Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<CurePro>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 1f, 0f);
					}
					float num102 = 25f;
					for (int i = 0; (float)i < num102; i++)
					{
						Vector2 vector12 = Vector2.UnitX * 0f;
						vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(18f, 18f);
						vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)target).velocity), default(Vector2));
						int num104 = Dust.NewDust(((Entity)target).Center, 0, 0, 87, 0f, 0f, 0, default(Color), 1f);
						Main.dust[num104].noGravity = true;
						Main.dust[num104].position = ((Entity)target).Center + vector12;
						Main.dust[num104].velocity = -(((Entity)target).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 4f);
					}
					SoundEngine.PlaySound(ref SoundID.Item68, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
					frameCounter = 20;
					((ModProjectile)this).Projectile.frame = 1;
					((ModProjectile)this).Projectile.spriteDirection = ((((Entity)target).position.X > ((Entity)((ModProjectile)this).Projectile).position.X) ? 1 : (-1));
					break;
				}
			}
		}
		if (frameCounter > 0)
		{
			((ModProjectile)this).Projectile.frame = 1;
			frameCounter--;
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
			frameCounter = 0;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 8)
		{
			counter++;
			if (counter >= 4)
			{
				counter = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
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
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 15; k++)
		{
			int DustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 88, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.25f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.25f, 0, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
