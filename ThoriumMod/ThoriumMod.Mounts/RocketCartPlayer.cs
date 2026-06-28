using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Mounts;

public class RocketCartPlayer : ModPlayer
{
	public override void PostUpdateRunSpeeds()
	{
		Mount mount = ((ModPlayer)this).Player.mount;
		if (mount.Active && mount._shouldSuperCart && mount.Type == ModContent.MountType<RocketCartMount>())
		{
			float balance = 0.5f;
			Player player = ((ModPlayer)this).Player;
			player.maxRunSpeed += ((ModPlayer)this).Player.maxRunSpeed * (RocketCartMount.IncreaseFactorRunSpeed - 1f) * balance;
			Player player2 = ((ModPlayer)this).Player;
			player2.accRunSpeed += ((ModPlayer)this).Player.accRunSpeed * (RocketCartMount.IncreaseFactorDashSpeed - 1f) * balance;
			Player player3 = ((ModPlayer)this).Player;
			player3.runAcceleration += ((ModPlayer)this).Player.runAcceleration * (RocketCartMount.IncreaseFactorAcceleration - 1f) * balance;
		}
	}
}
