using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

[LegacyName(new string[] { "SolarPriest", "SolarPriestess" })]
public class SunPriestess : ModNPC
{
	public byte blast;

	public int counting;

	public int counter;

	public bool Casting => blast > 0;

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(blast);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		blast = reader.ReadByte();
	}

	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 9;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 50;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 425;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit26;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath29;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 8, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SunPriestessBanner>();
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).NPC.scale = 1f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheTemple });
	}

	public override void FindFrame(int frameHeight)
	{
		counting++;
		if (!Casting)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.X == 0f)
			{
				((ModNPC)this).NPC.frame.Y = 0;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight;
				return;
			}
			if (counting >= 42)
			{
				counting = 0;
				counter = 2;
			}
			if (counting >= 6 && counting < 12)
			{
				counter = 3;
			}
			if (counting >= 12 && counting < 18)
			{
				counter = 4;
			}
			if (counting >= 18 && counting < 24)
			{
				counter = 5;
			}
			if (counting >= 24 && counting < 30)
			{
				counter = 6;
			}
			if (counting >= 30 && counting < 36)
			{
				counter = 7;
			}
			else
			{
				((ModNPC)this).NPC.frame.Y = counter * frameHeight;
			}
		}
		else
		{
			((ModNPC)this).NPC.frame.Y = 8 * frameHeight;
		}
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		int dir = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		((ModNPC)this).NPC.spriteDirection = dir;
		if (!Casting)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0.65f * (float)dir;
		}
		if (!player.dead && ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 160000f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			blast++;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 5f;
			if (blast >= 21)
			{
				if (!player.dead && Main.netMode != 1)
				{
					IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
					Vector2 pos = default(Vector2);
					((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 34f);
					Vector2 toPlayer = ((Entity)player).DirectionFrom(pos);
					Projectile.NewProjectile(source_Death, pos, toPlayer * 10f, ModContent.ProjectileType<SolarOrbPro>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source_Death, pos, Vector2.Zero, ModContent.ProjectileType<SolarOrb>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					((ModNPC)this).NPC.netUpdate = true;
				}
				blast = 1;
			}
		}
		else
		{
			blast = 0;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || !NPC.downedPlantBoss || !spawnInfo.Lihzahrd)
		{
			return 0f;
		}
		return 0.2f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SolPriestessGore1").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SolPriestessGore2").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DownedPlantera downedPlantera = new DownedPlantera();
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, ModContent.ItemType<SolarPebble>(), 2, 1, 2, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, 2766, 7, 1, 3, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, 1293, 50, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, 1172, 1000, 1, 1, 1));
	}
}
