using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public class BabySpider : BabySpiderBase
{
	public override void SetStaticDefaults()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[164];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModNPC)this).NPC).width = 22;
		((Entity)((ModNPC)this).NPC).height = 18;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).AnimationType = 164;
	}
}
