using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumRework.Projectiles;

public class JellyfishJam : BardProjectile
{
	public override string Texture => "Terraria/Images/NPC_64";

	public override string GlowTexture => "Terraria/Images/NPC_63";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = Main.npcFrameCount[64];
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void AI()
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 17)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 15;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		if (++projectile3.frameCounter > 4)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			if (++projectile4.frame > Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			if (((ModProjectile)this).Projectile.ai[1] < -9f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f - ((ModProjectile)this).Projectile.ai[0];
				((ModProjectile)this).Projectile.ai[1] = -9f;
			}
			else if (((ModProjectile)this).Projectile.ai[1] > 9f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f - ((ModProjectile)this).Projectile.ai[0];
				((ModProjectile)this).Projectile.ai[1] = 9f;
			}
			((ModProjectile)this).Projectile.ai[1] += ((ModProjectile)this).Projectile.ai[0];
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1]), default(Vector2));
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>((((ModProjectile)this).Projectile.ai[2] == 1f) ? ((ModProjectile)this).GlowTexture : ((ModProjectile)this).Texture, (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[2] > 1f)
		{
			texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/NPC_103", (AssetRequestMode)2);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
