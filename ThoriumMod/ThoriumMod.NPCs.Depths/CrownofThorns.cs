using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.NPCs.Depths;

public class CrownofThorns : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[220];
		ThoriumCacheHandler.RoyalGelNoAggroNPCs.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
	}

	public override void SetDefaults()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 200;
		((ModNPC)this).NPC.damage = 125;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0.1f;
		((ModNPC)this).NPC.scale = 1f;
		((Entity)((ModNPC)this).NPC).width = 24;
		((Entity)((ModNPC)this).NPC).height = 24;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 3, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<CrownofThornsBanner>();
		((ModNPC)this).AIType = 220;
		((ModNPC)this).AnimationType = 220;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 146, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)hit.HitDirection, -1f, 0, default(Color), 0.8f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AbyssalChitin>(), 3, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BrackishClump>(), 3, 2, 8));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SpinyShell>(), 25, 1, 1));
	}
}
