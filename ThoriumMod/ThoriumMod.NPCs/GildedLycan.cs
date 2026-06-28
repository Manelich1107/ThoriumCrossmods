using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class GildedLycan : ModNPC
{
	public bool light;

	public bool mad;

	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 10;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<GildedBat>()));
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.damage = 20;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.lifeMax = 200;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath8;
		((ModNPC)this).NPC.rarity = 2;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 1, 0, 0);
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<GoldLycanBanner>();
		((ModNPC)this).AIType = 21;
		((ModNPC)this).AnimationType = 482;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5)
		{
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/GildedLycan_Glow", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.8f, ((ModNPC)this).NPC.rotation, new Vector2(25f, 32f), 1f, (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0), 0f);
		}
	}

	public override void AI()
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5)
		{
			((ModNPC)this).NPC.aiStyle = 26;
			((ModNPC)this).NPC.knockBackResist = 0.1f;
			if (!mad)
			{
				((ModNPC)this).NPC.damage = (int)((float)((ModNPC)this).NPC.damage * 1.2f);
				mad = true;
			}
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X + 2f, ((Entity)((ModNPC)this).NPC).position.Y + 2f) - ((Entity)((ModNPC)this).NPC).velocity * 0.5f, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, ((Entity)((ModNPC)this).NPC).velocity.X, -3f, 100, default(Color), 1f);
			Dust obj = Main.dust[num234];
			obj.scale *= 0.8f + (float)Main.rand.Next(10) * 0.1f;
			Dust obj2 = Main.dust[num234];
			obj2.velocity *= 0.2f;
			Main.dust[num234].noGravity = true;
		}
		else
		{
			((ModNPC)this).NPC.aiStyle = 3;
			((ModNPC)this).NPC.knockBackResist = 0.5f;
			int num235 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X + 2f, ((Entity)((ModNPC)this).NPC).position.Y + 2f) - ((Entity)((ModNPC)this).NPC).velocity * 0.5f, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 0f, -3f, 100, default(Color), 0.75f);
			Dust obj3 = Main.dust[num235];
			obj3.scale *= 0.8f + (float)Main.rand.Next(10) * 0.1f;
			Dust obj4 = Main.dust[num235];
			obj4.velocity *= 0.2f;
			Main.dust[num235].noGravity = true;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || !SpawnInfoUtils.InCaverns(spawnInfo) || !SpawnInfoUtils.NoBiome(spawnInfo))
		{
			return 0f;
		}
		return 0.003f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if ((double)((ModNPC)this).NPC.life == (double)((ModNPC)this).NPC.lifeMax * 0.5 && !light)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 2.5f * (float)hit.HitDirection, -5f, 0, default(Color), 1f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 64, 2.5f * (float)hit.HitDirection, -5f, 0, default(Color), 0.75f);
			}
			light = true;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 64, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.6f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("GildedLycanGore1").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("GildedLycanGore2").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("GildedLycanGore2").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("GildedLycanGore3").Type, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(19, 1, 1, 2));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new CommonDrop(ModContent.ItemType<GlitteringChestplate>(), 20, 1, 1, 3));
	}
}
