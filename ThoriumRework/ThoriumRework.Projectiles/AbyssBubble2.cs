using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class AbyssBubble2 : ModProjectile
{
	public override string Texture => "ThoriumRework/Projectiles/BubblePulse";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().abyssion;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.light = 0.25f;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		((ModProjectile)this).Projectile.Kill();
	}

	public override void AI()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			SoundStyle item = SoundID.Item111;
			((SoundStyle)(ref item)).MaxInstances = 15;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		int dir = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)dir * 0.05f;
		((ModProjectile)this).Projectile.spriteDirection = dir;
		if (Utils.NextBool(Main.rand, 3))
		{
			int DustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 29, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 0.75f);
			Main.dust[DustID].noGravity = true;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity + Utils.ToRotationVector2(((ModProjectile)this).Projectile.ai[0]) * 0.11f;
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.99f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 10; i++)
		{
			int DustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * 2f * (float)i / 10f), default(Vector2)) * 6f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 29, 0f, 0f, 100, default(Color), 0.75f);
			Main.dust[DustID].noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float scale = ((ModProjectile)this).Projectile.scale;
		if (((ModProjectile)this).Projectile.timeLeft > 270)
		{
			scale *= 1f - (float)(((ModProjectile)this).Projectile.timeLeft - 270) / 30f;
		}
		Color waterColor = Colors._liquidColors[0];
		if (((Color)(ref lightColor)).R > ((Color)(ref waterColor)).R)
		{
			((Color)(ref lightColor)).R = ((Color)(ref waterColor)).R;
		}
		if (((Color)(ref lightColor)).G > ((Color)(ref waterColor)).G)
		{
			((Color)(ref lightColor)).G = ((Color)(ref waterColor)).G;
		}
		if (((Color)(ref lightColor)).B > ((Color)(ref waterColor)).B)
		{
			((Color)(ref lightColor)).B = ((Color)(ref waterColor)).B;
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, scale, (SpriteEffects)0, 0f);
		return false;
	}
}
