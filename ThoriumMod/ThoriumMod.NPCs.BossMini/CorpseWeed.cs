using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Projectiles.Enemy;

namespace ThoriumMod.NPCs.BossMini;

public class CorpseWeed : ModNPC
{
	public bool charging;

	public bool attacking;

	public bool aboutToMove;

	public byte counter;

	public byte spawnedWhoAmI = byte.MaxValue;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<CorpseBloom>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.ImmuneToRegularBuffs[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 200;
		((ModNPC)this).NPC.damage = 25;
		((ModNPC)this).NPC.defense = 0;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.npcSlots = 4f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<CorpseBloom>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.UndergroundJungle });
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 1f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier);
	}

	public override void FindFrame(int frameHeight)
	{
		if (aboutToMove)
		{
			if (counter < 17)
			{
				counter = 17;
			}
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				byte counterMax = (byte)(Main.npcFrameCount[((ModNPC)this).NPC.type] - 1);
				if (counter >= counterMax)
				{
					counter = counterMax;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (charging)
		{
			if (counter < 8)
			{
				counter = 8;
			}
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 4.0)
			{
				counter++;
				if (counter > 12)
				{
					counter = 11;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (attacking)
		{
			if (counter < 13)
			{
				counter = 13;
			}
			NPC nPC3 = ((ModNPC)this).NPC;
			nPC3.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 5.0)
			{
				counter++;
				if (counter >= 16)
				{
					counter = 16;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (!attacking && !aboutToMove)
		{
			if (counter >= 8)
			{
				counter = 0;
			}
			NPC nPC4 = ((ModNPC)this).NPC;
			nPC4.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				if (counter > 7)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void OnSpawn(IEntitySource source)
	{
		((ModNPC)this).NPC.ai[0] = 650f;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))[0] = charging;
		((BitsByte)(ref bits))[1] = attacking;
		((BitsByte)(ref bits))[2] = aboutToMove;
		writer.Write(BitsByte.op_Implicit(bits));
		writer.Write(counter);
		writer.Write(spawnedWhoAmI);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		charging = ((BitsByte)(ref bits))[0];
		attacking = ((BitsByte)(ref bits))[1];
		aboutToMove = ((BitsByte)(ref bits))[2];
		counter = reader.ReadByte();
		spawnedWhoAmI = reader.ReadByte();
	}

	public override void AI()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((ModNPC)this).NPC.ai[1] = -120f;
			return;
		}
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.12f, 0.25f, 0.12f);
		((ModNPC)this).NPC.spriteDirection = ((((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
		((Entity)((ModNPC)this).NPC).velocity.Y = 5f;
		((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.93f;
		if ((double)((Entity)((ModNPC)this).NPC).velocity.X > -0.1 && (double)((Entity)((ModNPC)this).NPC).velocity.X < 0.1)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
		}
		((ModNPC)this).NPC.ai[1] += 1f;
		if (!attacking && !charging)
		{
			((ModNPC)this).NPC.ai[0] += 1f;
			if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) > 122500f && ((ModNPC)this).NPC.ai[0] < 556f)
			{
				((ModNPC)this).NPC.ai[0] += 4f;
			}
		}
		if (((ModNPC)this).NPC.ai[0] >= 560f)
		{
			aboutToMove = true;
		}
		else
		{
			aboutToMove = false;
		}
		if (aboutToMove)
		{
			if (counter < 9)
			{
				counter = 9;
			}
			((ModNPC)this).NPC.ai[1] = -120f;
			attacking = false;
			charging = false;
		}
		if (((ModNPC)this).NPC.ai[2] != 0f && ((ModNPC)this).NPC.ai[3] != 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Grass, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1.25f).noGravity = true;
			}
			((Entity)((ModNPC)this).NPC).position.X = ((ModNPC)this).NPC.ai[2] * 16f - (float)(((Entity)((ModNPC)this).NPC).width / 2) + 8f;
			((Entity)((ModNPC)this).NPC).position.Y = ((ModNPC)this).NPC.ai[3] * 16f - (float)((Entity)((ModNPC)this).NPC).height;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.netOffset *= 0f;
			((ModNPC)this).NPC.ai[2] = 0f;
			((ModNPC)this).NPC.ai[3] = 0f;
			((ModNPC)this).NPC.ai[0] = 0f;
			for (int i = 0; i < 25; i++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -10f, -6f), 75, default(Color), 1.5f).noGravity = true;
			}
		}
		if (((ModNPC)this).NPC.ai[0] >= 600f && Main.netMode != 1)
		{
			Point point = Utils.ToTileCoordinates(((Entity)Main.player[((ModNPC)this).NPC.target]).Center);
			Vector2 chosenTile = Vector2.Zero;
			if (((ModNPC)this).NPC.AI_AttemptToFindTeleportSpot(ref chosenTile, point.X, point.Y, 20, 5, 1, false, false))
			{
				((ModNPC)this).NPC.ai[2] = chosenTile.X;
				((ModNPC)this).NPC.ai[3] = chosenTile.Y;
			}
			else
			{
				((ModNPC)this).NPC.ai[0] = 0f;
			}
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (((ModNPC)this).NPC.ai[1] >= 0f)
		{
			charging = true;
		}
		if (((ModNPC)this).NPC.ai[1] >= 60f)
		{
			charging = false;
			attacking = true;
		}
		if (!player.dead && ((ModNPC)this).NPC.ai[1] == 80f)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath9, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				int offSet = ((((ModNPC)this).NPC.spriteDirection == 1) ? 10 : (-10));
				Vector2 pos = default(Vector2);
				((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X + (float)offSet, ((Entity)((ModNPC)this).NPC).Center.Y - 18f);
				Vector2 directionTo = ((Entity)player).DirectionFrom(pos);
				Projectile.NewProjectile(source_FromAI, pos, directionTo * 8f, ModContent.ProjectileType<CorpseWeedPro>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (((ModNPC)this).NPC.ai[1] > 90f)
		{
			charging = false;
			attacking = false;
			((ModNPC)this).NPC.ai[1] = -180f;
			((ModNPC)this).NPC.netUpdate = true;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).Center - new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height));
			for (int j = 0; j < 3; j++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity / 3f, ((ModType)this).Mod.Find<ModGore>("CorpseBloomGore1").Type, 1f);
			}
			for (int l = 0; l < 6; l++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity / 2f, ((ModType)this).Mod.Find<ModGore>("CorpseBloomGore2").Type, 1f);
			}
		}
		else
		{
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)hit.HitDirection, -1f, 0, default(Color), 0.75f);
			}
		}
	}
}
