using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class KrakenHook : BaseHook
{
	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 20;
	}

	public override void AI()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 3))
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position + new Vector2(3f) - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ((Entity)((ModProjectile)this).Projectile).width - 8, ((Entity)((ModProjectile)this).Projectile).height - 8, 39, 0f, 0f, 0, default(Color), 1f);
			obj.scale *= 1.4f + (float)Main.rand.Next(10) * 0.1f;
			obj.velocity *= 0.2f;
			obj.noGravity = true;
			obj.shader = GameShaders.Armor.GetSecondaryShader(Main.player[((ModProjectile)this).Projectile.owner].cGrapple, Main.player[((ModProjectile)this).Projectile.owner]);
		}
	}

	public override float GrappleRange()
	{
		return 430f;
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 10;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 17f;
	}

	public override bool? CanUseGrapple(Player player)
	{
		int hooksOut = 0;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			if (((Entity)Main.projectile[i]).active && Main.projectile[i].owner == Main.myPlayer && Main.projectile[i].type == ((ModProjectile)this).Projectile.type)
			{
				hooksOut++;
			}
		}
		if (hooksOut > 10)
		{
			return false;
		}
		return true;
	}
}
