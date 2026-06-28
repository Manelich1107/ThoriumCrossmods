using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class GraveBusterPro2 : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
		if (!Collision.CanHitLine(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 0.5f;
		}
	}

	public override void AI()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] < 1f && ((Entity)(object)((ModProjectile)this).Projectile).IsOnStandableGround())
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			((ModProjectile)this).Projectile.friendly = true;
			((ModProjectile)this).Projectile.alpha = 0;
			((ModProjectile)this).Projectile.timeLeft = 40;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.35f;
			for (int k = 0; k < 6; k++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height + 12, 27, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-4, -1), 255, default(Color), 1f);
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)) ? 1 : (-1)));
			if (((ModProjectile)this).Projectile.timeLeft < 10)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.alpha += 20;
			}
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
		{
			((ModProjectile)this).Projectile.frame = Main.projFrames[((ModProjectile)this).Projectile.type] - 1;
		}
	}
}
