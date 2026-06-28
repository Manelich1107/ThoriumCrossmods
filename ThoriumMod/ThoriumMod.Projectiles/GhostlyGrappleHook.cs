using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GhostlyGrappleHook : BaseHook
{
	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
	}

	public override float GrappleRange()
	{
		return 550f;
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 2;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 22f;
	}

	public override void GrapplePullSpeed(Player player, ref float speed)
	{
		speed = 16f;
	}

	public override bool? CanUseGrapple(Player player)
	{
		int hooksOut = 0;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			if (((Entity)Main.projectile[i]).active && Main.projectile[i].owner == Main.myPlayer && Main.projectile[i].type == ((ModProjectile)this).Projectile.type && Main.projectile[i].ai[0] != 2f)
			{
				hooksOut++;
			}
		}
		if (hooksOut > 1)
		{
			return false;
		}
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AI()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 3))
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position + new Vector2(3f) - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ((Entity)((ModProjectile)this).Projectile).width - 8, ((Entity)((ModProjectile)this).Projectile).height - 8, 172, 0f, 0f, 0, default(Color), 1f);
			obj.scale *= 1.4f + (float)Main.rand.Next(10) * 0.1f;
			obj.velocity *= 0.2f;
			obj.noGravity = true;
			obj.shader = GameShaders.Armor.GetSecondaryShader(Main.player[((ModProjectile)this).Projectile.owner].cGrapple, Main.player[((ModProjectile)this).Projectile.owner]);
		}
	}
}
