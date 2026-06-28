using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class BrownRecluseBabyWall : BrownRecluseBabyBase
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[238];
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModNPC)this).NPC).width = 22;
		((Entity)((ModNPC)this).NPC).height = 22;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).AnimationType = 238;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void SafeAI(Player player)
	{
		((ModNPC)this).NPC.SpiderWallMovement(player, 0.12f, 0.009f, 2f);
	}
}
