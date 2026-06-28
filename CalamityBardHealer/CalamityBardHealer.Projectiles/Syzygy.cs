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

public class Syzygy : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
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
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(158f);
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 6;
		((ModProjectile)this).Projectile.ArmorPenetration = 25;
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
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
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
			if (Main.myPlayer == ((Entity)player).whoAmI && ((ModProjectile)this).Projectile.ai[2] % 6f == 0f && ((ModProjectile)this).Projectile.ai[2] > 0f)
			{
				int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<ElementalSyzygy>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, Utils.NextBool(Main.rand, 2) ? (-10f) : 10f, Utils.NextFloat(Main.rand, (float)Math.PI * 2f) - (float)Math.PI, (float)Main.rand.Next(1, 9) * 32f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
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
		((ModProjectile)this).Projectile.rotation = (float)Math.PI * 2f * (float)(-((ModProjectile)this).Projectile.spriteDirection) * (float)player.itemAnimation / (float)player.itemAnimationMax;
		return true;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("ElementalMix").Type, 120, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		for (int i = 3; i > 0; i--)
		{
			float offset = (float)Math.PI / 12f * (float)(i - 2) * (float)((ModProjectile)this).Projectile.spriteDirection;
			float rotation = Utils.ToRotation(Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation - offset));
			if (rotation < 0f)
			{
				rotation += (float)Math.PI * 2f;
			}
			lightColor = Main.hslToRgb(Math.Abs(rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * MathHelper.Min(0.25f, MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f)) * 0.8f;
			((Color)(ref lightColor)).A = 0;
			rotation = Utils.ToRotation(Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation + (float)Math.PI - offset));
			if (rotation < 0f)
			{
				rotation += (float)Math.PI * 2f;
			}
			Color glowColor = Main.hslToRgb(Math.Abs(rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * MathHelper.Min(0.25f, MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f)) * 0.8f;
			((Color)(ref glowColor)).A = 0;
			_ = ((ModProjectile)this).Projectile.spriteDirection;
			_ = 0;
			texture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/Slash_" + i, (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection - offset, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 2.275f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, glowColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * 3f - offset, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 2.275f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		return false;
	}
}
