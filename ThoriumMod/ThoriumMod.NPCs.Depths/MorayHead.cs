using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Banners;

namespace ThoriumMod.NPCs.Depths;

public class MorayHead : ModNPC
{
	private bool TailSpawned;

	public override void SetStaticDefaults()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		ThoriumCacheHandler.HostileFishNPCs.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.CustomTexturePath = "ThoriumMod/Textures/Moray_Bestiary";
		value.Position = new Vector2(20f, 29f);
		value.PortraitPositionXOverride = 0f;
		value.PortraitPositionYOverride = 10f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 24;
		((Entity)((ModNPC)this).NPC).height = 28;
		((ModNPC)this).NPC.damage = 24;
		((ModNPC)this).NPC.defense = 2;
		((ModNPC)this).NPC.lifeMax = 90;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit19;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 6, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<MorayBanner>();
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.aiStyle = 6;
		((ModNPC)this).AnimationType = 10;
		((ModNPC)this).NPC.netAlways = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.behindTiles = true;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 10))
		{
			target.AddBuff(70, 120, true, false);
		}
	}

	public override void AI()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!TailSpawned && Main.netMode != 1)
		{
			int Previous = ((Entity)((ModNPC)this).NPC).whoAmI;
			for (int num36 = 0; num36 < 8; num36++)
			{
				IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				int lol = ((num36 < 0 || num36 >= 7) ? NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<MorayTail>(), ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0f, 255) : NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<MorayBody>(), ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0f, 255));
				Main.npc[lol].realLife = ((Entity)((ModNPC)this).NPC).whoAmI;
				Main.npc[lol].ai[2] = ((Entity)((ModNPC)this).NPC).whoAmI;
				Main.npc[lol].ai[1] = Previous;
				Main.npc[Previous].ai[0] = lol;
				NetMessage.SendData(23, -1, -1, (NetworkText)null, lol, 0f, 0f, 0f, 0, 0, 0);
				Previous = lol;
			}
			TailSpawned = true;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			for (int i = 0; i < 10; i++)
			{
				int dustIndex = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
				Dust dust = Main.dust[dustIndex];
				dust.velocity.X = dust.velocity.X + (float)Main.rand.Next(-20, 20) * 0.01f;
				dust.velocity.Y = dust.velocity.Y + (float)Main.rand.Next(-20, 20) * 0.01f;
				dust.scale *= 1f + (float)Main.rand.Next(-30, 31) * 0.01f;
			}
			if (((ModNPC)this).NPC.life <= 0)
			{
				Gore.NewGore(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("MorayGore1").Type, 1f);
			}
		}
	}
}
