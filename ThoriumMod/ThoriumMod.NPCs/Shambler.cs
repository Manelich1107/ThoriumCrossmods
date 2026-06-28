using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class Shambler : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[21];
		Sets.Skeletons[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<RagingMinotaur>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.lifeMax = 90;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit2;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath2;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 1, 30);
		((ModNPC)this).NPC.knockBackResist = 0.35f;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<ShamblerBanner>();
		((ModNPC)this).AIType = 3;
		((ModNPC)this).AnimationType = 21;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheDungeon });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		return SpawnCondition.DungeonNormal.Chance * ((NPC.downedPlantBoss && Main.hardMode) ? 0.025f : 0.1f);
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 26, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, 42, 1f);
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, 43, 1f);
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, 44, 1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 26, (float)hit.HitDirection, -1f, 0, default(Color), 0.75f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(154, 1, 1, 3), ItemDropRule.Common(154, 1, 2, 6)));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BallnChain>(), 20, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(327, 65, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(932, 250, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(1307, 300, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(959, 450, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3095, 100, 1, 1));
	}

	public override void OnKill()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		byte playerIndex = (byte)((ModNPC)this).NPC.lastInteraction;
		Player target = Main.player[playerIndex];
		if (playerIndex != byte.MaxValue && (!((Entity)target).active || target.dead || target.GetThoriumPlayer().ballnChain || ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)target).Center) > 62500f))
		{
			playerIndex = byte.MaxValue;
		}
		Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).Center, Vector2.UnitY * 2f, ModContent.ProjectileType<ShambleBall>(), 0, 0f, Main.myPlayer, 0f, (float)(int)playerIndex, 0f);
	}
}
