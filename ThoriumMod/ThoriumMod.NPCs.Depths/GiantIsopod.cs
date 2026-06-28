using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;

namespace ThoriumMod.NPCs.Depths;

public class GiantIsopod : ModNPC
{
	private int counter;

	public override void SetStaticDefaults()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 11;
		Sets.CountsAsCritter[((ModNPC)this).NPC.type] = true;
		Sets.ShimmerTransformToNPC[((ModNPC)this).Type] = 677;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.IsWet = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((Entity)((ModNPC)this).NPC).width = 22;
		((Entity)((ModNPC)this).NPC).height = 20;
		((ModNPC)this).NPC.aiStyle = 7;
		((ModNPC)this).NPC.npcSlots = 0.25f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).AIType = 625;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life > 0)
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 20.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
			return;
		}
		for (int j = 0; j < 10; j++)
		{
			Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)(2 * hit.HitDirection), -2f, 0, default(Color), 1f);
		}
		IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
		Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width + 2), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
		Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("GiantIsopodGore1").Type, 1f);
		pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 2), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
		Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("GiantIsopodGore2").Type, 1f);
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
		int crawlSpeed = 7;
		int swimSpeed = 4;
		if (((Entity)((ModNPC)this).NPC).velocity.X == 0f)
		{
			swimSpeed = 8;
		}
		int swimFrameStart = 0;
		int swimFrameEnd = 8;
		int crawlFrameStart = 9;
		int crawlFrameEnd = 10;
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			if (((ModNPC)this).NPC.frame.Y < frameHeight * swimFrameStart)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * swimFrameStart;
			}
			counter++;
			if (counter > swimSpeed)
			{
				counter = 0;
				((ModNPC)this).NPC.frame.Y += frameHeight;
				if (((ModNPC)this).NPC.frame.Y > frameHeight * swimFrameEnd)
				{
					((ModNPC)this).NPC.frame.Y = frameHeight * swimFrameStart;
				}
			}
			return;
		}
		if (((ModNPC)this).NPC.frame.Y > frameHeight * crawlFrameEnd)
		{
			((ModNPC)this).NPC.frame.Y = frameHeight * crawlFrameStart;
		}
		counter++;
		if (counter > crawlSpeed)
		{
			counter = 0;
			((ModNPC)this).NPC.frame.Y += frameHeight;
			if (((ModNPC)this).NPC.frame.Y > frameHeight * crawlFrameEnd)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * crawlFrameStart;
			}
		}
		if (((Entity)((ModNPC)this).NPC).velocity.X == 0f)
		{
			counter = 0;
			((ModNPC)this).NPC.frame.Y = frameHeight * crawlFrameStart;
		}
	}
}
