using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class AnglerBowlPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CastLightOpen;
	}

	public int bubbleFrameCounter;

	public int bubbleFrame;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)((ModProjectile)this).Projectile).wet)
		{
			Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Bubble2_4Frame", (AssetRequestMode)2).Value;
			Rectangle frame = Utils.Frame(value, 1, 4, 0, bubbleFrame, 0, 0);
			Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
			Vector2 drawOrigin = Utils.Size(frame) / 2f;
			Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 100) * 0.25f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AI()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.lightPetAngler = false;
		}
		if (modPlayer.lightPetAngler)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		float glow = 0f;
		if (((Entity)player).wet)
		{
			glow = 0.4f;
		}
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2) + (float)(30 * ((Entity)player).direction);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - 40f;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((Entity)((ModProjectile)this).Projectile).direction = -((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
		DelegateMethods.v3_1 = new Vector3(0.45f + glow, 0.6f + glow, 0.7f + glow);
		Vector2 end = ((Entity)player).Center - new Vector2((float)(((Entity)player).direction * 16), 0f);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		object obj = _003C_003EO._003C0_003E__CastLightOpen;
		if (obj == null)
		{
			TileActionAttempt val = DelegateMethods.CastLightOpen;
			_003C_003EO._003C0_003E__CastLightOpen = val;
			obj = (object)val;
		}
		Utils.PlotTileLine(center, end, 2f, (TileActionAttempt)obj);
	}

	public override void PostAI()
	{
		bubbleFrameCounter++;
		if (bubbleFrameCounter > 22)
		{
			bubbleFrame++;
			bubbleFrameCounter = 0;
		}
		if (bubbleFrame >= 4)
		{
			bubbleFrame = 0;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 16)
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
}
