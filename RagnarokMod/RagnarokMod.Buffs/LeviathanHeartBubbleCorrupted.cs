using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class LeviathanHeartBubbleCorrupted : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += 0.1f;
		player.endurance -= 0.05f;
		LeviathanHeartBubble.EnsureBubbleProjectile(player, isCorrupted: true);
	}
}
