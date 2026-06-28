using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class MastersLibramPro6 : MastersLibramShooter
{
	private int shotCount;

	public override void SafeSetDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		shoot = ModContent.ProjectileType<MastersLibramPro6Shoot>();
		shootCool = 10;
		backColor = new Color(254, 202, 80);
	}

	public override bool Shoot(IEntitySource source, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockBack)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		shotCount++;
		if (shotCount > 3)
		{
			if (shotCount > 9)
			{
				shotCount = 0;
			}
			return false;
		}
		damage = (int)((float)damage * 0.5f);
		MiscHelper.ModifyVelocityForGravity(position, targetPos, 0.075f, ref velocity);
		position -= 2f * velocity + ((Entity)((ModProjectile)this).Projectile).velocity;
		return base.Shoot(source, ref position, ref velocity, ref type, ref damage, ref knockBack);
	}
}
