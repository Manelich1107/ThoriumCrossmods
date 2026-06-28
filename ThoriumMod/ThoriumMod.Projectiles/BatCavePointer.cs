using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;
using ThoriumMod.WorldGeneration;

namespace ThoriumMod.Projectiles;

public class BatCavePointer : ModProjectile
{
	public bool shift;

	public static LocalizedText NoAltarText { get; private set; }

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
		NoAltarText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "NoAltar", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (WorldGenerationSystem.HasAltar)
		{
			return ((ModProjectile)this).GetAlpha(lightColor);
		}
		return Color.White * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2(0f, -42f);
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if (!thoriumPlayer.holdingGrimPointer.Active)
		{
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		if (WorldGenerationSystem.HasAltar)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.1f, 0.1f);
			shift = false;
			((ModProjectile)this).Projectile.alpha = 0;
			((ModProjectile)this).Projectile.frame = 0;
			((ModProjectile)this).Projectile.ai[0] = 0f;
			Vector2 altarPosition = WorldGenerationSystem.AltarPosition;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(altarPosition - ((Entity)((ModProjectile)this).Projectile).Center);
			int dir = Utils.ToDirectionInt(altarPosition.X > ((Entity)((ModProjectile)this).Projectile).Center.X);
			((ModProjectile)this).Projectile.scale = dir;
			((ModProjectile)this).Projectile.spriteDirection = dir;
			return;
		}
		((ModProjectile)this).Projectile.rotation = 0f;
		((ModProjectile)this).Projectile.frame = 1;
		if (!shift)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 5;
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 5;
		}
		if (((ModProjectile)this).Projectile.alpha > 200 && !shift)
		{
			shift = true;
		}
		if (((ModProjectile)this).Projectile.alpha <= 0)
		{
			shift = false;
		}
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] > 90f)
		{
			CombatText.NewText(((ModProjectile)this).Projectile.getRect(), Color.Red, ((object)NoAltarText).ToString(), true, false);
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
	}
}
