using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.NPCs.Depths;

public class Globee : Fish
{
	public int counter;

	public override void SetStaticDefaults()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 4;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 6f);
		value.PortraitPositionYOverride = 6f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public Globee()
	{
		speed = 1f;
		speedY = 1f;
		acceleration = 0.05f;
		accelerationY = 0.05f;
		idleSpeed = 0.35f;
		bounces = false;
	}

	public override void SetDefaults()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 150;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).NPC.rarity = 3;
		((Entity)((ModNPC)this).NPC).width = 28;
		((Entity)((ModNPC)this).NPC).height = 28;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.alpha = 50;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit25;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath28;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 2, 0);
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<Globee>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		base.AI();
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.5f, 1f, 1.4f);
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 7.0)
		{
			counter++;
			if (counter >= 4)
			{
				counter = 0;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.6f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)hit.HitDirection, -1f, 0, default(Color), 0.7f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DeeplightTorch>(), 1, 25, 55));
	}
}
