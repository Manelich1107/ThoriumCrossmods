using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public class BossDummy : AggroDummy
{
	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModNPC)this).NPC.boss = true;
	}
}
