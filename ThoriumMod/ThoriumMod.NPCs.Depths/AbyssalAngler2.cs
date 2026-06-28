using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Vanity;

namespace ThoriumMod.NPCs.Depths;

public class AbyssalAngler2 : ModNPC
{
	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 6;
		ThoriumCacheHandler.HostileFishNPCs.Add(((ModNPC)this).NPC.type);
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 80;
		((ModNPC)this).NPC.damage = 75;
		((ModNPC)this).NPC.defense = 20;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((Entity)((ModNPC)this).NPC).width = 32;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = 16;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
		((ModNPC)this).Banner = ModContent.NPCType<AbyssalAngler>();
		((ModNPC)this).BannerItem = ModContent.ItemType<AbyssalAnglerBanner>();
		((ModNPC)this).AIType = 58;
		((ModNPC)this).AnimationType = 58;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		int bestiaryEntryType = ((ModNPC)this).NPC.type;
		int secondaryType = ModContent.NPCType<AbyssalAngler>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new HighestOfMultipleUICollectionInfoProvider((IBestiaryUICollectionInfoProvider[])(object)new IBestiaryUICollectionInfoProvider[2]
		{
			(IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[bestiaryEntryType], false),
			(IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[secondaryType], false)
		});
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 10) && Main.expertMode)
		{
			target.AddBuff(148, Main.rand.Next(1800, 5400), true, false);
		}
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 5, (float)Main.rand.Next(-9, 9), (float)Main.rand.Next(-9, 9), 100, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/Depths/AbyssalAngler_Glow", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White, ((ModNPC)this).NPC.rotation, new Vector2(23f, 12f), 1f, (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0), 0f);
	}

	public override void AI()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.2f, 0.25f, 0.05f);
		float distSQ = ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center);
		if (distSQ < 22500f)
		{
			((ModNPC)this).NPC.alpha = 0;
		}
		else if (distSQ <= 40000f)
		{
			((ModNPC)this).NPC.alpha = 50;
		}
		else if (distSQ <= 62500f)
		{
			((ModNPC)this).NPC.alpha = 100;
		}
		else
		{
			((ModNPC)this).NPC.alpha = 150;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 15; i++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(73, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AbyssalChitin>(), 3, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<LootLurer>(), 20, 1, 1));
	}
}
