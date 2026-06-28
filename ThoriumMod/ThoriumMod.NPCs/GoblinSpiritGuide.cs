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
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Banners;
using ThoriumMod.Projectiles.Enemy;

namespace ThoriumMod.NPCs;

public class GoblinSpiritGuide : ModNPC
{
	public bool casting;

	public short allow;

	public byte blast;

	public byte counter;

	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 21;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.BelongsToInvasionGoblinArmy[((ModNPC)this).NPC.type] = true;
		Sets.InvasionSlotCount[((ModNPC)this).NPC.type] = 5;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 46;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.lifeMax = 525;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 10, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<GoblinSpiritGuideBanner>();
		((ModNPC)this).NPC.knockBackResist = 0.25f;
		((ModNPC)this).NPC.aiStyle = 3;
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
		if (counter < 16)
		{
			counter = 16;
			((ModNPC)this).NPC.frameCounter = -2.0;
		}
		NPC nPC = ((ModNPC)this).NPC;
		if ((nPC.frameCounter += 1.0) > 4.0)
		{
			counter++;
			if (counter >= 21)
			{
				counter = 17;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModNPC)this).NPC.target];
		bool num = casting;
		casting = Main.invasionType == 1 && ++allow > 300 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 90000f;
		if (((ModNPC)this).NPC.confused)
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
			((ModNPC)this).NPC.spriteDirection = ((((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
			((ModNPC)this).NPC.aiStyle = -1;
			((ModNPC)this).AIType = 0;
			((ModNPC)this).AnimationType = 0;
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			}
			if (++blast <= 180)
			{
				return;
			}
			bool doEffect = false;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.type == ModContent.ProjectileType<GoblinSpirit>() && ((Entity)projectile).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 250000f)
				{
					if (Main.netMode != 1)
					{
						NPC.NewNPC(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), (int)((Entity)projectile).Center.X, (int)((Entity)projectile).Center.Y - 2, ModContent.NPCType<ShadowflameRevenant>(), 0, 0f, 0f, 0f, 0f, 255);
						projectile.Kill();
					}
					doEffect = true;
				}
			}
			if (doEffect && !Main.dedServ)
			{
				for (int k = 0; k < 15; k++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 27, (float)Main.rand.Next(-7, 8), (float)Main.rand.Next(-7, 8), 150, default(Color), 1.5f).noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.Item104, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			allow = 0;
			blast = 0;
		}
		else
		{
			((ModNPC)this).NPC.aiStyle = 3;
			((ModNPC)this).AIType = 28;
			((ModNPC)this).AnimationType = 28;
			blast = 0;
			counter = 0;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write((short)((allow << 1) + Utils.ToInt(casting)));
		writer.Write(blast);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		short tempData = reader.ReadInt16();
		casting = (tempData & 1) == 1;
		allow = (short)(tempData >> 1);
		blast = reader.ReadByte();
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (Main.invasionType != 1 || !spawnInfo.Invasion || !Main.hardMode)
		{
			return 0f;
		}
		return 0.1f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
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
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.75f);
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
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(161, 2, 1, 5));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<YewWood>(), 2, 1, 2));
	}
}
