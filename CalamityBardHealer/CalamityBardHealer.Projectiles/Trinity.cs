using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace CalamityBardHealer.Projectiles;

public class Trinity : ScythePro
{
	public override string Texture => "CalamityBardHealer/Items/Trinity";

	public override void SafeSetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(144f);
		((ModProjectile)this).Projectile.scale = 1.1f;
		base.scytheCount = 3;
		base.rotationSpeed *= 1.5f;
	}

	public override bool PreAI()
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.ChangeDir((!(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)) ? 1 : (-1));
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += base.rotationSpeed * (float)((ModProjectile)this).Projectile.spriteDirection * 2f;
			if (((ModProjectile)this).Projectile.ai[1] - ((ModProjectile)this).Projectile.ai[2] > (float)((ModProjectile)this).Projectile.timeLeft)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.timeLeft++;
			}
			float attackTime = (((ModProjectile)this).Projectile.ai[2] += 1f) / ((ModProjectile)this).Projectile.ai[1];
			((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + Utils.RotatedBy(Utils.RotatedBy(Vector2.UnitX, (double)(attackTime * ((float)Math.PI * 2f)), default(Vector2)) * new Vector2(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length(), ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * ((ModProjectile)this).Projectile.ai[0] * (float)((ModProjectile)this).Projectile.spriteDirection), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) - ((Entity)((ModProjectile)this).Projectile).velocity;
			if (((ModProjectile)this).Projectile.rotation > (float)Math.PI)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.rotation -= (float)Math.PI * 2f;
			}
			else if (((ModProjectile)this).Projectile.rotation < -(float)Math.PI)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.rotation += (float)Math.PI * 2f;
			}
			return false;
		}
		return true;
	}

	public override void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			for (int i = 0; i < 3; i++)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation + (float)i * ((float)Math.PI * 2f) / 3f) * (float)((Entity)((ModProjectile)this).Projectile).direction * 12f, ModContent.ProjectileType<AstralFlames>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)((Entity)((ModProjectile)this).Projectile).direction, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < 3; i++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI * 2f * (float)i / 3f * (float)((ModProjectile)this).Projectile.spriteDirection, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? (texture.Width - 4) : 4), (float)(texture.Height - 4)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		lightColor = Color.Orange * MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		((Color)(ref lightColor)).A = 0;
		texture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/Slash_1", (AssetRequestMode)2);
		for (int j = 0; j < 3; j++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (-(float)Math.PI / 10f + (float)Math.PI * 2f * (float)j / 3f) * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.75f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		lightColor = Color.Cyan * MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		((Color)(ref lightColor)).A = 0;
		texture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/Slash_2", (AssetRequestMode)2);
		for (int k = 0; k < 3; k++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (-(float)Math.PI / 10f + (float)Math.PI * 2f * (float)k / 3f) * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.6f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		return false;
	}
}
