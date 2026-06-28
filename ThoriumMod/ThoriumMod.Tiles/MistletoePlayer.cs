using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Tiles;

public class MistletoePlayer : ModPlayer
{
	public bool mistletoe;

	public override void PostUpdateMiscEffects()
	{
		if (mistletoe)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<MistletoeBuff>(), 2, true, false);
		}
	}
}
