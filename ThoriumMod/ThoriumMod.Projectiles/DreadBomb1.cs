using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class DreadBomb1 : ModProjectile
{
	private const int defaultSize = 10;

	private const int VisualSpawnThreshold = 298;

	public int size = 75;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).AIType = 1;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.35f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		target.AddBuff(39, 120, false);
		if (target.IsHostile())
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)player).Center.X, ((Entity)player).Center.Y, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), ModContent.ProjectileType<DreadParticle>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.33f), 4f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		((ModProjectile)this).Projectile.timeLeft = 4;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.timeLeft = 4;
		return true;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.25f, 0.45f, 0.1f);
		if (((ModProjectile)this).Projectile.timeLeft == 298)
		{
			float num102 = 15f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(1f, 4f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 75, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.5f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) * 0.25f;
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && ((ModProjectile)this).Projectile.timeLeft <= 3)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = 255;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			((Entity)((ModProjectile)this).Projectile).width = size;
			((Entity)((ModProjectile)this).Projectile).height = size;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int i = 0; i < 15; i++)
		{
			int dustIndex = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, 0f, 0f, 100, default(Color), 1f);
			Dust obj = Main.dust[dustIndex];
			obj.velocity *= 1.4f;
		}
		for (int j = 0; j < 20; j++)
		{
			int dustIndex2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 75, 0f, 0f, 100, default(Color), 2f);
			Main.dust[dustIndex2].noGravity = true;
			Dust obj2 = Main.dust[dustIndex2];
			obj2.velocity *= 3f;
			dustIndex2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 75, 0f, 0f, 100, default(Color), 1f);
			Dust obj3 = Main.dust[dustIndex2];
			obj3.velocity *= 1f;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int g = 0; g < 2; g++)
		{
			int goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 0.75f);
			Main.gore[goreIndex].scale = 0.6f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X + 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y + 0.75f;
			goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 0.75f);
			Main.gore[goreIndex].scale = 0.8f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X - 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y + 0.75f;
			goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 0.75f);
			Main.gore[goreIndex].scale = 0.6f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X + 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y - 0.75f;
			goreIndex = Gore.NewGore(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 24f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 24f), default(Vector2), Main.rand.Next(61, 64), 0.75f);
			Main.gore[goreIndex].scale = 0.8f;
			Main.gore[goreIndex].velocity.X = Main.gore[goreIndex].velocity.X - 0.75f;
			Main.gore[goreIndex].velocity.Y = Main.gore[goreIndex].velocity.Y - 0.75f;
		}
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
	}
}
