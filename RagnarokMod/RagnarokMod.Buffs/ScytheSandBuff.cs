using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Buffs;

public class ScytheSandBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += 0.05f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += 0.05f;
		if (Utils.NextBool(Main.rand, 2))
		{
			Vector2 dustPos = ((Entity)player).position + new Vector2(Utils.NextFloat(Main.rand, (float)((Entity)player).width), Utils.NextFloat(Main.rand, (float)((Entity)player).height));
			Dust dust = Dust.NewDustDirect(dustPos, 0, 0, 32, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -0.5f, 0.5f), 0, default(Color), 1f);
			dust.noGravity = true;
			dust.scale = 1.1f;
			dust.alpha = 0;
		}
	}
}
