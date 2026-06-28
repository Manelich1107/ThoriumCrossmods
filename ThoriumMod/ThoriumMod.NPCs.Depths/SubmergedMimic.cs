using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.BossMini;

namespace ThoriumMod.NPCs.Depths;

[LegacyName(new string[] { "DepthMimic" })]
public class SubmergedMimic : ModNPC
{
	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[473];
		ThoriumCacheHandler.MiniBosses.Add(((ModNPC)this).NPC.type);
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 28;
		((Entity)((ModNPC)this).NPC).height = 44;
		((ModNPC)this).NPC.damage = 90;
		((ModNPC)this).NPC.defense = 34;
		((ModNPC)this).NPC.lifeMax = 3500;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit4;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath6;
		((ModNPC)this).NPC.rarity = 5;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 3, 0, 0);
		((ModNPC)this).NPC.knockBackResist = 0.1f;
		((ModNPC)this).NPC.aiStyle = 87;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).AnimationType = 473;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SubmergedMimicBanner>();
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 29, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2.4f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.4f);
			}
			for (int j = 0; j < 5; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
			}
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 29, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(499, 1, 10, 10));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(500, 1, 10, 10));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.OneFromOptions(1, new int[4]
		{
			ModContent.ItemType<PoseidonCharge>(),
			ModContent.ItemType<SSDevastator>(),
			ModContent.ItemType<HydromancerCatalyst>(),
			ModContent.ItemType<NeptuneGrasp>()
		}));
	}
}
