using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ArenaMastersBrazierPlayer : ModPlayer
{
	public bool honey;

	public override void PostUpdateMiscEffects()
	{
		if (honey)
		{
			((ModPlayer)this).Player.AddBuff(48, 2, true, false);
		}
	}
}
