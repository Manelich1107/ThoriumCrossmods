using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Buffs;

public class FlawlessChrysalisEndBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		player.GetAttackSpeed(DamageClass.Generic) += (float)FlawlessChrysalis.Boost / 100f;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)FlawlessChrysalis.Boost / 100f;
		for (int i = 0; i < 8; i++)
		{
			Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 89, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1.6f).noGravity = true;
		}
	}
}
