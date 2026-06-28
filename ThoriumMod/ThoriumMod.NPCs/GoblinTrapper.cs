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
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Enemy;

namespace ThoriumMod.NPCs;

public class GoblinTrapper : ModNPC
{
	public bool casting;

	public byte blast;

	public byte counter;

	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 19;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.BelongsToInvasionGoblinArmy[((ModNPC)this).NPC.type] = true;
		Sets.InvasionSlotCount[((ModNPC)this).NPC.type] = 2;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortBeforeCriterion(ModContent.NPCType<GoblinSpiritGuide>()));
	}

	public override void SetDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 50;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 6;
		((ModNPC)this).NPC.lifeMax = 90;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 2, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<GoblinTrapperBanner>();
		((ModNPC)this).NPC.knockBackResist = 0.6f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).AIType = 28;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Invasions.Goblins });
	}

	public override void FindFrame(int frameHeight)
	{
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((ModNPC)this).AnimationType = 28;
			return;
		}
		if (!casting)
		{
			counter = 0;
			return;
		}
		((ModNPC)this).NPC.frameCounter = 0.0;
		if (blast >= 180)
		{
			counter = (byte)((blast - 180) / 5 % 3 + 16);
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.Y != 0f)
		{
			counter = 1;
		}
		else
		{
			counter = 0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModNPC)this).NPC.target];
		bool num = casting;
		float distSQ = ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center);
		if (Main.invasionType != 1)
		{
			casting = false;
		}
		else if ((!casting && ((Entity)((ModNPC)this).NPC).velocity.Y == 0f && distSQ < 75625f) || (casting && distSQ > 140625f))
		{
			casting = !casting;
		}
		if (((ModNPC)this).NPC.confused)
		{
			casting = false;
		}
		if (casting && (player.dead || !Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height)))
		{
			casting = false;
		}
		if (num != casting)
		{
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (casting)
		{
			((ModNPC)this).NPC.ai[3] = -1f;
			((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
			((ModNPC)this).NPC.aiStyle = -1;
			((ModNPC)this).AIType = 0;
			((ModNPC)this).AnimationType = 0;
			if (blast >= 45)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			}
			if (++blast >= 190 && (blast - 190) % 15 == 0)
			{
				SoundEngine.PlaySound(ref SoundID.Item19, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
					float speed = 6f - (float)((blast - 190) / 15);
					Vector2 velocity = Utils.SafeNormalize(((Entity)player).Center - ((Entity)((ModNPC)this).NPC).Center, -Vector2.UnitY) * speed;
					Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center + new Vector2((float)(8 * ((ModNPC)this).NPC.spriteDirection), -10f), velocity, ModContent.ProjectileType<HostileSpikeBall>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			else if (blast >= 225)
			{
				blast = 0;
			}
		}
		else
		{
			blast = 30;
			((ModNPC)this).NPC.aiStyle = 3;
			((ModNPC)this).AIType = 28;
			((ModNPC)this).AnimationType = 28;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(casting);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		casting = reader.ReadBoolean();
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (Main.invasionType != 1 || !spawnInfo.Invasion)
		{
			return 0f;
		}
		return 0.2f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			if (Main.netMode != 2)
			{
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				}
				IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TrapperGore1").Type, 1f);
				for (int i = 0; i < 2; i++)
				{
					pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
					Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, 49, 1f);
				}
			}
		}
		else
		{
			blast = 30;
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(161, 2, 1, 5));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SpikeBomb>(), 3, 15, 45));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(160, 200, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<YewWood>(), 2, 4, 8));
	}
}
