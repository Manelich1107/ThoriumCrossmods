using System.Collections.Generic;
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
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class SnowFlinxMatriarch : ModNPC
{
	public bool enrage;

	public override void SetStaticDefaults()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[185];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.5f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<SnowBall>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 44;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.damage = 65;
		((ModNPC)this).NPC.defense = 20;
		((ModNPC)this).NPC.lifeMax = 400;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SnowFlinxMatriarchBanner>();
		((ModNPC)this).AIType = 185;
		((ModNPC)this).AnimationType = 185;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.UndergroundSnow });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.InCaverns(spawnInfo) || !spawnInfo.Player.ZoneSnow || !Main.hardMode || !SpawnInfoUtils.NoInvasion(spawnInfo))
		{
			return 0f;
		}
		return 0.02f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			if (Main.netMode != 2)
			{
				for (int k = 0; k < 15; k++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.5f);
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 16, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
				}
				Gore.NewGore(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SnowFlinxMatriarchGore1").Type, 1.1f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 16, (float)hit.HitDirection, -1f, 0, default(Color), 0.75f);
			}
		}
		if (!((float)((ModNPC)this).NPC.life < (float)((ModNPC)this).NPC.lifeMax * 0.5f) || enrage)
		{
			return;
		}
		((Entity)((ModNPC)this).NPC).velocity.X = 0f;
		SoundEngine.PlaySound(ref SoundID.Zombie100, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		for (int j = 0; j < 30; j++)
		{
			int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 20, 20, 15, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-2, 2), 255, default(Color), 2f);
			Main.dust[dust].noGravity = true;
		}
		if (Main.netMode != 1)
		{
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			for (int l = 0; l < 3; l++)
			{
				if (l != 1)
				{
					NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X - 24 + l * 24, (int)((Entity)((ModNPC)this).NPC).Center.Y - 12, 185, 0, 0f, 0f, 0f, 0f, 255);
				}
			}
		}
		enrage = true;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(951, 150, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(393, 50, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(5070, 1, 2, 4), ItemDropRule.Common(5070, 1, 2, 6)));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(1306, 100, 1, 1));
	}
}
