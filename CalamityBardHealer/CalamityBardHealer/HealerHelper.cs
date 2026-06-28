using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace CalamityBardHealer;

public class HealerHelper
{
	public static bool HealPlayer(Player healer, Player target, int healAmount = 1, int recoveryTime = 0, bool healEffects = true, Action<Player> extraEffects = null, Func<Player, bool> canHealTarget = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (canHealTarget != null && !canHealTarget(target))
		{
			return false;
		}
		int type = ModContent.ProjectileType<HealNoEffects>();
		if (healEffects)
		{
			type = ModContent.ProjectileType<Heal>();
		}
		if (((Entity)healer).whoAmI == Main.myPlayer)
		{
			int p = Projectile.NewProjectile(((Entity)healer).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, type, 0, 0f, ((Entity)healer).whoAmI, ModContent.GetInstance<BalanceConfig>().healing * (float)healAmount, (float)((Entity)target).whoAmI, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if (recoveryTime > 0)
		{
			PlayerHelper.GetThoriumPlayer(target).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)recoveryTime, true);
			target.AddBuff(ModContent.BuffType<QuickRecovery>(), recoveryTime, true, false);
		}
		extraEffects?.Invoke(target);
		return true;
	}
}
