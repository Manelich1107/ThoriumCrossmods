using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace CalamityBardHealer.Projectiles;

public class Duality : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				12,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(146f);
		((ModProjectile)this).Projectile.scale = 1.1f;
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
			projectile.rotation += base.rotationSpeed * (float)((ModProjectile)this).Projectile.spriteDirection * 2.5f;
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

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Size;
		float size = ((Vector2)(ref val)).Length();
		Vector2 unitY = Vector2.UnitY;
		double num = ((ModProjectile)this).Projectile.rotation;
		val = default(Vector2);
		Vector2 rotation = Utils.RotatedBy(unitY, num, val) * (0f - size);
		if (Collision.CheckAABBvLineCollision(Utils.TopLeft(((Entity)target).Hitbox), Utils.Size(((Entity)target).Hitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + rotation, size, ref point))
		{
			target.AddBuff(153, 120, false);
		}
		else if (Collision.CheckAABBvLineCollision(Utils.TopLeft(((Entity)target).Hitbox), Utils.Size(((Entity)target).Hitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center - rotation, size, ref point))
		{
			Main.player[((ModProjectile)this).Projectile.owner].AddBuff(151, 60, true, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		lightColor *= MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		lightColor = ((((ModProjectile)this).Projectile.spriteDirection > 0) ? Color.Purple : Color.Red) * MathHelper.Lerp(0.25f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		((Color)(ref lightColor)).A = 0;
		texture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/Slash_3", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.75f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.75f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		lightColor = ((((ModProjectile)this).Projectile.spriteDirection < 0) ? Color.Purple : Color.Red) * MathHelper.Lerp(0.25f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		((Color)(ref lightColor)).A = 0;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.75f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.75f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}
}
