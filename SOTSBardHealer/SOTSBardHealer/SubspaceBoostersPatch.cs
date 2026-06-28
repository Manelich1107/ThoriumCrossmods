using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace SOTSBardHealer;

public class SubspaceBoostersPatch : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "SOTS")
		{
			ModProjectile modProjectile2 = projectile.ModProjectile;
			return ((modProjectile2 != null) ? ((ModType)modProjectile2).Name : null) == "SubspaceBoosterProj";
		}
		return false;
	}

	public override bool PreAI(Projectile projectile)
	{
		Player player = Main.player[projectile.owner];
		int subspaceBoots = player.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode;
		if (subspaceBoots >= 0)
		{
			int ogShoes = player.cShoe;
			if (subspaceBoots == 0 || ogShoes == 0)
			{
				player.cShoe = GameShaders.Armor.GetShaderIdFromItemId(subspaceBoots switch
				{
					2 => 3025, 
					3 => 2885, 
					4 => 3042, 
					5 => ModLoader.GetMod("ThoriumMod").Find<ModItem>("ShootingStarDye").Type, 
					0 => 2870, 
					_ => Utils.NextBool(Main.rand) ? 2864 : 3040, 
				});
			}
			ModProjectile modProjectile = projectile.ModProjectile;
			if (modProjectile != null)
			{
				modProjectile.AI();
			}
			((Entity)player).velocity.X *= 1.05f;
			player.cShoe = ogShoes;
			return false;
		}
		return true;
	}
}
