using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class MastersLibramPro1 : MastersLibramShooter
{
	public override void SafeSetDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		shoot = ModContent.ProjectileType<MastersLibramPro1Shoot>();
		backColor = new Color(73, 130, 195);
	}
}
