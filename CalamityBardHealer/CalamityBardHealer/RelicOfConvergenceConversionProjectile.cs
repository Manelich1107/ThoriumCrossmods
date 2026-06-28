using CalamityMod.Items.Tools;
using CalamityMod.Projectiles.Typeless;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace CalamityBardHealer;

public class RelicOfConvergenceConversionProjectile : GlobalProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		return projectile.ModProjectile is RelicOfConvergenceCrystal;
	}

	public override bool PreAI(Projectile projectile)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.timeLeft == 5)
		{
			int healAmount = PlayerHelper.GetThoriumPlayer(Main.player[projectile.owner]).healBonus;
			ModProjectile modProjectile = projectile.ModProjectile;
			RelicOfConvergenceCrystal roc = (RelicOfConvergenceCrystal)(object)((modProjectile is RelicOfConvergenceCrystal) ? modProjectile : null);
			if (roc != null)
			{
				RelicOfConvergence.HealValue += healAmount;
				for (int playerIndex = 0; playerIndex < 255; playerIndex++)
				{
					Player player = Main.player[playerIndex];
					if (!(Utils.DistanceSQ(((Entity)player).Center, roc.mousePos) >= 19044f) && player.team == Main.player[projectile.owner].team && !roc.healList[playerIndex])
					{
						PlayerHelper.GetThoriumPlayer(player).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)300, true);
						player.AddBuff(ModContent.BuffType<QuickRecovery>(), 300, true, false);
						PlayerHelper.GetThoriumPlayer(Main.player[projectile.owner]).AddHPS(RelicOfConvergence.HealValue + ((playerIndex != projectile.owner) ? (RelicOfConvergence.HealValue / 2) : 0));
					}
				}
				((ModProjectile)roc).AI();
				RelicOfConvergence.HealValue -= healAmount;
			}
			return false;
		}
		return true;
	}
}
