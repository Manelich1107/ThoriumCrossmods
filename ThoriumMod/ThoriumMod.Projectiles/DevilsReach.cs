using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class DevilsReach : BaseHook
{
	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 24;
	}

	public override float GrappleRange()
	{
		return 520f;
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 3;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 18f;
	}

	public override void AI()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 3))
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position + new Vector2(0f, 2f), ((Entity)((ModProjectile)this).Projectile).width + 2, ((Entity)((ModProjectile)this).Projectile).height + 2, 6, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 0.8f);
			obj.noGravity = true;
			obj.shader = GameShaders.Armor.GetSecondaryShader(Main.player[((ModProjectile)this).Projectile.owner].cGrapple, Main.player[((ModProjectile)this).Projectile.owner]);
		}
	}
}
