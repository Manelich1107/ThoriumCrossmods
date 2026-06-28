using System;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace RagnarokMod.Projectiles;

public class GuardianHealer : ModProjectile
{
	private float visualDirection = 1f;

	public bool shift;

	public int yOffset = -146;

	private Vector2 targetCenter;

	public override string Texture => "CalamityMod/NPCs/ProfanedGuardians/ProfanedGuardianHealer";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 10;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 228;
		((Entity)((ModProjectile)this).Projectile).height = 164;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.scale = 0.5f;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 1f, 1f, 1f);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.4f, 0.1f);
		if (!((Entity)player).active || player.dead || !player.GetRagnarokModPlayer().tarraHealer)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		float bob = MathF.Sin((float)Main.GameUpdateCount * 0.05f) * 12f;
		targetCenter = ((Entity)player).Center + new Vector2(0f, (float)yOffset + bob);
		((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, targetCenter, 0.15f);
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((Entity)((ModProjectile)this).Projectile).direction = -((Entity)player).direction;
		visualDirection = MathHelper.Lerp(visualDirection, (float)(-((Entity)player).direction), 0.1f);
		((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
		((ModProjectile)this).Projectile.rotation = MathF.Sin((float)Main.GameUpdateCount * 0.03f) * 0.08f;
		if (!shift)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 2;
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 2;
		}
		if (((ModProjectile)this).Projectile.alpha > 75 && !shift)
		{
			shift = true;
		}
		if (((ModProjectile)this).Projectile.alpha <= 0)
		{
			shift = false;
		}
		if (Utils.NextBool(Main.rand, 20))
		{
			Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 40f, 40f), ModContent.DustType<HolyFireDust>(), (Vector2?)null, 0, default(Color), 1f);
			dust.noGravity = true;
			dust.velocity = Vector2.Zero;
			dust.fadeIn = 0.5f;
		}
		if (!(((ModProjectile)this).Projectile.ai[1] >= 120f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && target != player && target.statLife < target.statLifeMax2 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 4000000f && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
			{
				Vector2 vector = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float speed = 15f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				int direct = 2 + 12 * ((Entity)player).direction;
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + (float)direct, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f, vector.X, vector.Y, ModContent.ProjectileType<LifeEssenceBeam>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter >= 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects spriteEffects = (SpriteEffects)(!(visualDirection > 0f));
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		int startY = frameHeight * ((ModProjectile)this).Projectile.frame;
		Rectangle sourceRectangle = default(Rectangle);
		((Rectangle)(ref sourceRectangle))._002Ector(0, startY, texture.Width, frameHeight);
		Vector2 origin = Utils.Size(sourceRectangle) / 2f;
		Color drawColor = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)sourceRectangle, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects spriteEffects = (SpriteEffects)(!(visualDirection > 0f));
		Color drawColor = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "Glow", (AssetRequestMode)2).Value;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		int startY = frameHeight * ((ModProjectile)this).Projectile.frame;
		Rectangle sourceRectangle = default(Rectangle);
		((Rectangle)(ref sourceRectangle))._002Ector(0, startY, texture.Width, frameHeight);
		Vector2 origin = Utils.Size(sourceRectangle) / 2f;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)sourceRectangle, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "Glow2", (AssetRequestMode)2).Value;
		frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		startY = frameHeight * ((ModProjectile)this).Projectile.frame;
		((Rectangle)(ref sourceRectangle))._002Ector(0, startY, texture.Width, frameHeight);
		origin = Utils.Size(sourceRectangle) / 2f;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)sourceRectangle, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
	}
}
