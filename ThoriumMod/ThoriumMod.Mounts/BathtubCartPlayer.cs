using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Mounts;

public class BathtubCartPlayer : ModPlayer
{
	public override void PostUpdateRunSpeeds()
	{
		Mount mount = ((ModPlayer)this).Player.mount;
		if (((Entity)((ModPlayer)this).Player).wet && mount.Active && mount._shouldSuperCart && mount.Type == ModContent.MountType<BathtubCartMount>())
		{
			Player player = ((ModPlayer)this).Player;
			player.maxRunSpeed *= BathtubCartMount.IncreaseFactorRunSpeed;
			Player player2 = ((ModPlayer)this).Player;
			player2.accRunSpeed *= BathtubCartMount.IncreaseFactorDashSpeed;
			Player player3 = ((ModPlayer)this).Player;
			player3.runAcceleration *= BathtubCartMount.IncreaseFactorAcceleration;
		}
	}
}
