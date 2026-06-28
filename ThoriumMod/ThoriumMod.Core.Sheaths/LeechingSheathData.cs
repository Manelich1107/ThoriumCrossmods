using System;
using Terraria;
using ThoriumMod.Items.MeleeItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.Sheaths;

public class LeechingSheathData : SheathData
{
	public override float DamageMultiplier => 10f;

	public override int DustType => 182;

	public override int DustAlpha => 255;

	public override float DustScale => 1.25f;

	protected override void OnHit(Player player, NPC target, HitInfo hit, int damageDone, int hitCount)
	{
		if (target.IsHostile() && hitCount == 0)
		{
			int healAmount = Math.Max(1, (int)((float)(player.statLifeMax2 - player.statLife) * ((float)LeechingSheath.MissingHealthHeal / 100f)));
			if (player.statLife < player.statLifeMax2)
			{
				player.HealLife(healAmount);
			}
		}
	}
}
