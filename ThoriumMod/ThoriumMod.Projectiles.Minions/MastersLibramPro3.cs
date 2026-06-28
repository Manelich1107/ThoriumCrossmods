using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class MastersLibramPro3 : MastersLibramShooter
{
	public override void SafeSetDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		shoot = ModContent.ProjectileType<MastersLibramPro3Shoot>();
		shootCool = 75;
		backColor = new Color(189, 80, 208);
	}

	public override bool Shoot(IEntitySource source, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockBack)
	{
		damage = (int)((float)damage * 1.2f);
		return base.Shoot(source, ref position, ref velocity, ref type, ref damage, ref knockBack);
	}
}
