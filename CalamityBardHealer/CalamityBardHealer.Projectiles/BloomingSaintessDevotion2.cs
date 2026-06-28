using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class BloomingSaintessDevotion2 : ModProjectile
{
	public override string GlowTexture => "CalamityBardHealer/Projectiles/BloomingSaintessDevotion3";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				10,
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

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.ignoreWater = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
	}

	public override void AI()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.frame < 90)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frame += 3;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color pink = Color.Pink;
		Lighting.AddLight(center, ((Color)(ref pink)).ToVector3());
	}

	public override void OnKill(int timeLeft)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			for (int i = 0; i < 8; i++)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)i * ((float)Math.PI / 4f)), default(Vector2)) * 5f, Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)i * ((float)Math.PI / 4f)), default(Vector2)) * 10f, ModContent.ProjectileType<BloomingSaintessDevotion3>(), ((ModProjectile)this).Projectile.damage / 2, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.Violet;
		DrawFlower(lightColor);
		((Color)(ref lightColor)).A = 0;
		DrawFlower(lightColor);
		return false;
	}

	private void DrawFlower(Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 10) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 30) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI * 3f / 4f, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 50) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation - (float)Math.PI * 3f / 4f, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 70) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 20) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 40) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 60) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f, new Vector2(0f, (float)texture.Height), ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(((ModProjectile)this).Projectile.frame - 80) / 10f, 0f, 1f), (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)((ModProjectile)this).Projectile.frame / 10f, 0f, 1f), (SpriteEffects)0, 0f);
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
