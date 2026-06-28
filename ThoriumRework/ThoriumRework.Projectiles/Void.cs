using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class Void : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 0;
		((Entity)((ModProjectile)this).Projectile).height = 0;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] % 30f == 0f && ((ModProjectile)this).Projectile.ai[0] > 60f && ((ModProjectile)this).Projectile.localAI[0] >= 10f)
		{
			int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, ((ModProjectile)this).Projectile.ai[1] * 50f, ((ModProjectile)this).Projectile.ai[1] * 50f), Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * ((ModProjectile)this).Projectile.ai[1] * 0.5f, ModContent.ProjectileType<VoidEyeF>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		if ((((ModProjectile)this).Projectile.ai[0] -= 1f) <= 0f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((ModProjectile)this).Projectile.localAI[0] < 10f)
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < 17; i++)
		{
			Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
			Color black = Color.Black;
			((Color)(ref black)).A = (byte)(255 - i * 15);
			Main.EntitySpriteDraw(texture, val, (Rectangle?)null, black, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.ai[1] * (((ModProjectile)this).Projectile.scale + (float)i / 17f) * ((ModProjectile)this).Projectile.localAI[0] * 0.1f, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindProjectiles.Add(index);
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
