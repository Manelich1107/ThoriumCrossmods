using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Buffs;

public class ScytheWaterBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		player.GetAttackSpeed(DamageClass.Generic) += 0.05f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.05f;
		if (Utils.NextBool(Main.rand, 2))
		{
			Vector2 dustPos = ((Entity)player).position + new Vector2(Utils.NextFloat(Main.rand, (float)((Entity)player).width), Utils.NextFloat(Main.rand, (float)((Entity)player).height));
			Dust dust = Dust.NewDustDirect(dustPos, 0, 0, 33, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -0.5f, 0.5f), 0, default(Color), 1f);
			dust.noGravity = true;
			dust.scale = 1.1f;
			dust.alpha = 0;
		}
	}
}
