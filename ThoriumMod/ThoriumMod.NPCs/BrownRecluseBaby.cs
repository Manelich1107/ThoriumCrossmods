using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public class BrownRecluseBaby : BrownRecluseBabyBase
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[164];
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModNPC)this).NPC).width = 22;
		((Entity)((ModNPC)this).NPC).height = 18;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).AIType = 524;
		((ModNPC)this).AnimationType = 164;
	}
}
