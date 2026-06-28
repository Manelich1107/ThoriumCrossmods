using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class ShoulderBlade : ModProjectile
{
	public override string Texture => "ThoriumRework/Items/ShoulderBlade";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				12,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
	}

	public override void AI()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.7f;
		if (!(((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero) && (((ModProjectile)this).Projectile.ai[1] += 1f) >= 15f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.9f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[1] > 60f && ((ModProjectile)this).Projectile.ai[1] < 90f && (((ModProjectile)this).Projectile.localAI[0] += 1f) == 1f)
		{
			for (int i = 0; i < 3; i++)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Utils.NextVector2CircularEdge(Main.rand, 12f, 12f), ModContent.ProjectileType<ShoulderBlade2>(), damageDone / 3, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		SpriteEffects s = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0);
		float r = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection;
		Vector2 o = default(Vector2);
		((Vector2)(ref o))._002Ector((((ModProjectile)this).Projectile.spriteDirection < 0) ? ((float)texture.Width - 9f) : 9f, 16f);
		Vector2 p = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		float fade = ((ModProjectile)this).Projectile.ai[1] / 30f;
		Color red;
		for (int i = 0; i < 4; i++)
		{
			Vector2 val = p + Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.Min(1f, fade) * (float)Math.PI + (float)Math.PI / 2f * (float)i), default(Vector2)) * (float)(Math.Sin(MathHelper.Min(1f, fade) * (float)Math.PI) + (double)MathHelper.Min(1f, fade)) * 2f;
			red = Color.Red;
			((Color)(ref red)).A = 0;
			Main.EntitySpriteDraw(texture, val, (Rectangle?)null, red * MathHelper.Min(1f, fade) * ((ModProjectile)this).Projectile.Opacity, r, o, ((ModProjectile)this).Projectile.scale * 1.2f, s, 0f);
		}
		Main.EntitySpriteDraw(texture, p, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, r, o, ((ModProjectile)this).Projectile.scale * 1.2f, s, 0f);
		if (fade > 2f)
		{
			red = Color.Red;
			((Color)(ref red)).A = 0;
			Main.EntitySpriteDraw(texture, p, (Rectangle?)null, red * MathHelper.Min(1f, fade - 2f) * ((ModProjectile)this).Projectile.Opacity, r, o, ((ModProjectile)this).Projectile.scale * 1.2f, s, 0f);
		}
		if (fade > 2f && fade < 3f)
		{
			red = Color.Red;
			((Color)(ref red)).A = 0;
			Main.EntitySpriteDraw(texture, p, (Rectangle?)null, red * ((ModProjectile)this).Projectile.Opacity * (fade - 2f) * 0.5f, r, o, ((ModProjectile)this).Projectile.scale * (1f + (fade - 2f) * 0.5f) * 1.2f, s, 0f);
		}
		return false;
	}
}
