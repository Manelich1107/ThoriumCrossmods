using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public class HealingDummy : ModNPC
{
	public int counter;

	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 2;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 28;
		((Entity)((ModNPC)this).NPC).height = 52;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.lifeMax = 5000;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.aiStyle = -1;
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).velocity.Y = 5f;
		if (((ModNPC)this).NPC.localAI[0] <= -1f)
		{
			counter = 0;
		}
		else if (((ModNPC)this).NPC.localAI[0] == 0f)
		{
			((ModNPC)this).NPC.localAI[0] -= 1f;
			CombatText.NewText(((Entity)((ModNPC)this).NPC).Hitbox, CombatText.HealLife, ((ModNPC)this).NPC.life - 1 + " life/5 sec", true, false);
			((ModNPC)this).NPC.life = 1;
			counter = 0;
		}
		else
		{
			((ModNPC)this).NPC.localAI[0] -= 1f;
			counter = 1;
		}
	}
}
