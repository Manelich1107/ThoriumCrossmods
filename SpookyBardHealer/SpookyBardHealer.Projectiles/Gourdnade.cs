using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class Gourdnade : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation -= (float)((Entity)((ModProjectile)this).Projectile).direction / (((ModProjectile)this).Projectile.ai[0] + 1f) * 0.4f;
		if (((ModProjectile)this).Projectile.rotation > (float)Math.PI)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= (float)Math.PI * 2f;
			((ModProjectile)this).Projectile.ai[0] += 1f;
			SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.rotation < -(float)Math.PI)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += (float)Math.PI * 2f;
			((ModProjectile)this).Projectile.ai[0] += 1f;
			SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.96f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.17f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.07f;
			((ModProjectile)this).Projectile.ai[0] += 1f;
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.rotation *= 0.9f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 11; i++)
		{
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 8f, 8f) * ((ModProjectile)this).Projectile.scale, 189, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale);
			obj.velocity = Utils.NextVector2Circular(Main.rand, 2f, 2f);
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale + 1f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		float trueRotation = Math.Abs(((ModProjectile)this).Projectile.rotation);
		if (trueRotation <= (float)Math.PI / 20f && trueRotation > float.Epsilon)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = trueRotation * ((ModProjectile)this).Projectile.rotation;
			if (((ModProjectile)this).Projectile.timeLeft % 10 == 0 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Top + Utils.NextVector2Circular(Main.rand, 12f, 12f), Utils.NextVector2Circular(Main.rand, 3f, 3f), ModContent.ProjectileType<GourdnadeFly>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			return false;
		}
		return true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor * MathHelper.Lerp(0.6f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.oldRot[i], new Vector2((float)(texture.Width / 2), (float)(texture.Height - texture.Width / 2)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(texture.Width / 2), (float)(texture.Height - texture.Width / 2)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
