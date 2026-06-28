using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

/// <summary>
/// ai0 gets set on button press
/// </summary>
public class ShockAbsorberPro : BardProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Fill", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Color color = ((Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().accShockAbsorberStorage < 1000) ? (Color.White * 0.35f) : (Color.White * 0.5f)) * ((ModProjectile)this).Projectile.Opacity;
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, ((Entity)((ModProjectile)this).Projectile).Size / 2f, 1f, (SpriteEffects)0, 0f);
	}

	public override void AI()
	{
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		bool shouldBeVisible = ((ModProjectile)this).Projectile.owner == Main.myPlayer;
		if (!shouldBeVisible)
		{
			((ModProjectile)this).Projectile.alpha = 255;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && (player.dead || !modPlayer.accShockAbsorber.Active || player.ownedProjectileCounts[((ModProjectile)this).Projectile.type] > 1))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		int capacity = ShockAbsorber.Capacity;
		if (modPlayer.accShockAbsorberStorage < capacity)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			if (shouldBeVisible)
			{
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 88, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1.15f).noGravity = true;
				}
			}
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		if (shouldBeVisible)
		{
			if (modPlayer.accShockAbsorberStorage >= capacity)
			{
				((ModProjectile)this).Projectile.frame = 5;
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f, 0.15f, 0.35f);
			}
			else if ((float)(int)modPlayer.accShockAbsorberStorage >= (float)capacity * 0.8f)
			{
				((ModProjectile)this).Projectile.frame = 4;
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.1f, 0.25f);
			}
			else if ((float)(int)modPlayer.accShockAbsorberStorage >= (float)capacity * 0.6f)
			{
				((ModProjectile)this).Projectile.frame = 3;
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.1f, 0.2f);
			}
			else if ((float)(int)modPlayer.accShockAbsorberStorage >= (float)capacity * 0.4f)
			{
				((ModProjectile)this).Projectile.frame = 2;
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.05f, 0.05f, 0.15f);
			}
			else if ((float)(int)modPlayer.accShockAbsorberStorage >= (float)capacity * 0.2f)
			{
				((ModProjectile)this).Projectile.frame = 1;
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.05f, 0.05f, 0.1f);
			}
			else
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.35f, 0.35f, 0.1f);
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		if (((ModProjectile)this).Projectile.localAI[0] >= 10f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		Vector2 vector103 = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
		vector103.X += 40 * ((Entity)((ModProjectile)this).Projectile).direction;
		vector103.Y -= 40f;
		float num886 = ((Vector2)(ref vector103)).Length();
		if (num886 > 1000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		float num887 = 3f;
		float num888 = 4f;
		if (num886 > 200f)
		{
			num888 += (num886 - 200f) * 0.1f;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		if (num886 < num888)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.25f;
			num888 = num886;
		}
		if (vector103.X != 0f || vector103.Y != 0f)
		{
			((Vector2)(ref vector103)).Normalize();
			vector103 *= num888;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (num887 - 1f) + vector103) / num887;
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 6f)
		{
			float num889 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
			if ((double)Math.Abs(((ModProjectile)this).Projectile.rotation - num889) >= 3.14)
			{
				if (num889 < ((ModProjectile)this).Projectile.rotation)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					projectile2.rotation -= 6.28f;
				}
				else
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					projectile3.rotation += 6.28f;
				}
			}
			((ModProjectile)this).Projectile.rotation = (((ModProjectile)this).Projectile.rotation * 4f + num889) / 5f;
		}
		else
		{
			if ((double)((ModProjectile)this).Projectile.rotation > 3.14)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.rotation -= 6.28f;
			}
			if ((double)((ModProjectile)this).Projectile.rotation > -0.01 && (double)((ModProjectile)this).Projectile.rotation < 0.01)
			{
				((ModProjectile)this).Projectile.rotation = 0f;
				return;
			}
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.rotation *= 0.9f;
		}
	}
}
