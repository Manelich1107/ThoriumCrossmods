using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class ValadiumHeavyScytheWave : ModProjectile
{
	public override string Texture => "ThoriumRework/Projectiles/SlashTexture";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 230;
		((Entity)((ModProjectile)this).Projectile).height = 250;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color val = new Color(95, 33, 160);
		Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.scale = ((ModProjectile)this).Projectile.ai[0];
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).Size = ((Entity)projectile).Size * ((ModProjectile)this).Projectile.ai[0];
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).position = ((Entity)projectile2).position - (((Entity)((ModProjectile)this).Projectile).Size - new Vector2(230f, 250f)) * 0.5f;
			((ModProjectile)this).Projectile.ai[0] = 0f;
			SoundEngine.PlaySound(ref SoundID.Item60, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 1f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 0.4f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			target.AddBuff(thorium.Find<ModBuff>("LightCurse").Type, 180, false);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Vector2 actualSize = ((Entity)((ModProjectile)this).Projectile).Size * 0.4f;
		return Vector2.Distance(Utils.Center(targetHitbox), Utils.Center(projHitbox) - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * actualSize.X * 0.5f) <= actualSize.X && Vector2.Distance(Utils.Center(targetHitbox), Utils.Center(projHitbox) - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (actualSize.Y * 0.5f + 34f * ((ModProjectile)this).Projectile.scale)) > actualSize.Y;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Color color1 = default(Color);
		((Color)(ref color1))._002Ector(141, 45, 193, 0);
		Color color2 = default(Color);
		((Color)(ref color2))._002Ector(95, 33, 160, 0);
		if ((float)(int)((Color)(ref lightColor)).R > MathHelper.Lerp((float)(int)((Color)(ref color2)).R, (float)(int)((Color)(ref color1)).R, (float)((ModProjectile)this).Projectile.timeLeft / 60f))
		{
			((Color)(ref lightColor)).R = (byte)(int)MathHelper.Lerp((float)(int)((Color)(ref color2)).R, (float)(int)((Color)(ref color1)).R, (float)((ModProjectile)this).Projectile.timeLeft / 60f);
		}
		if ((float)(int)((Color)(ref lightColor)).G > MathHelper.Lerp((float)(int)((Color)(ref color2)).G, (float)(int)((Color)(ref color1)).G, (float)((ModProjectile)this).Projectile.timeLeft / 60f))
		{
			((Color)(ref lightColor)).G = (byte)(int)MathHelper.Lerp((float)(int)((Color)(ref color2)).G, (float)(int)((Color)(ref color1)).G, (float)((ModProjectile)this).Projectile.timeLeft / 60f);
		}
		if ((float)(int)((Color)(ref lightColor)).B > MathHelper.Lerp((float)(int)((Color)(ref color2)).B, (float)(int)((Color)(ref color1)).B, (float)((ModProjectile)this).Projectile.timeLeft / 60f))
		{
			((Color)(ref lightColor)).B = (byte)(int)MathHelper.Lerp((float)(int)((Color)(ref color2)).B, (float)(int)((Color)(ref color1)).B, (float)((ModProjectile)this).Projectile.timeLeft / 60f);
		}
		lightColor *= 0.7f;
		for (int i = 0; i < 2; i++)
		{
			lightColor *= (float)((ModProjectile)this).Projectile.timeLeft / 60f;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * 0.8f, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f, new Vector2((float)texture.Width, 0f) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(1f, ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.05f + 1f) * ((i > 0) ? 0.7f : 0.8f), (SpriteEffects)1, 0f);
		}
		lightColor = Color.Lerp(color1, color2, (float)((ModProjectile)this).Projectile.timeLeft / 60f) * 0.7f;
		for (int j = 0; j < 2; j++)
		{
			lightColor *= (float)((ModProjectile)this).Projectile.timeLeft / 60f;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * 0.8f, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f, new Vector2((float)texture.Width, 0f) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(1f, ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.05f + 1f) * ((j > 0) ? 0.7f : 0.8f), (SpriteEffects)1, 0f);
		}
		return false;
	}
}
