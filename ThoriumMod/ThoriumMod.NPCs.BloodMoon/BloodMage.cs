using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Misc;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BloodMoon;

[LegacyName(new string[] { "NecroticImbuer" })]
public class BloodMage : ModNPC
{
	public int casting;

	public const int castingMax = 240;

	public const int castingDuration = 100;

	public override void SetStaticDefaults()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 17;
		Sets.Zombies[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.5f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<Abomination>()));
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 300;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath2;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<BloodMageBanner>();
		((ModNPC)this).NPC.knockBackResist = 0.6f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).AnimationType = 21;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Events.BloodMoon });
	}

	public override void FindFrame(int frameHeight)
	{
		if (casting >= 240)
		{
			((ModNPC)this).NPC.frame.Y = (Main.npcFrameCount[((ModNPC)this).NPC.type] - 1) * frameHeight;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write((short)casting);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		casting = reader.ReadInt16();
	}

	public override void AI()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 3))
		{
			int DustID = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 150, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
			Main.dust[DustID].fadeIn = 0.5f;
		}
		if (!Main.dayTime)
		{
			Cast();
		}
	}

	private void Cast()
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		casting++;
		if (((ModNPC)this).NPC.confused)
		{
			casting = 0;
		}
		if (casting < 240)
		{
			return;
		}
		float castDistSQ = 640000f;
		if (casting == 240 && Main.netMode != 1)
		{
			bool canCast = false;
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target = Main.npc[u];
				if (((Entity)target).active && !target.friendly && !target.CountsAsACritter && target.life < target.lifeMax && ((Entity)target).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < castDistSQ)
				{
					canCast = true;
					break;
				}
			}
			if (!canCast)
			{
				casting -= 60;
				((ModNPC)this).NPC.netUpdate = true;
				return;
			}
			Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 40f, 0f, 0f, ModContent.ProjectileType<BloodMagePro>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		((Entity)((ModNPC)this).NPC).velocity.X = 0.01f * (float)((Entity)((ModNPC)this).NPC).direction;
		((Entity)((ModNPC)this).NPC).velocity.Y = 5f;
		if (casting < 340)
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target2 = Main.npc[i];
			if (((Entity)target2).active && !target2.friendly && !target2.CountsAsACritter && target2.life < target2.lifeMax && ((Entity)target2).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < castDistSQ)
			{
				target2.HealLife(50);
			}
		}
		casting = 0;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.Sky || !Main.hardMode || !Main.bloodMoon || !SpawnInfoUtils.NoInvasion(spawnInfo))
		{
			return 0f;
		}
		return 0.05f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 3; i++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, 724, 1f);
			}
			for (int j = 0; j < 1; j++)
			{
				Vector2 pos2 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, 723, 1f);
			}
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new IsHardmode(), ModContent.ItemType<BloodCell>(), 4, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3212, 150, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3213, 200, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4271, 100, 1, 1));
	}
}
