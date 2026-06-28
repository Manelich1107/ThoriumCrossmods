using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Vanity;

namespace ThoriumMod.NPCs.Depths;

/// <summary>
/// Uses ai[3] (unused by aiStyle = 16) to track the about-to-be-transformed-on-hit state
/// </summary>
public class AbyssalAngler : ModNPC
{
	private const int TransformOnHitValue = 1;

	public bool TransformOnHit
	{
		get
		{
			return ((ModNPC)this).NPC.ai[3] == 1f;
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = (value ? 1f : 0f);
		}
	}

	public override void SetStaticDefaults()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 6;
		ThoriumCacheHandler.HostileFishNPCs.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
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
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<AbyssalAnglerBanner>();
		((ModNPC)this).AIType = 58;
		((ModNPC)this).AnimationType = 58;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 10) && Main.expertMode)
		{
			target.AddBuff(148, Main.rand.Next(1800, 5400), true, false);
		}
		if (!TransformOnHit)
		{
			if (Main.netMode == 0)
			{
				TransformOnHit = true;
			}
			else if (Main.netMode == 1)
			{
				ThoriumNetHandler.SyncNPCAISend(((ModNPC)this).NPC, 0f, has0: false, 0f, has1: false, 0f, has2: false, 1f, has3: true);
			}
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
			((ModNPC)this).NPC.alpha = 100;
		}
		else if (distSQ <= 62500f)
		{
			((ModNPC)this).NPC.alpha = 175;
		}
		else
		{
			((ModNPC)this).NPC.alpha = 255;
		}
		if (((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax || TransformOnHit)
		{
			((ModNPC)this).NPC.Transform(ModContent.NPCType<AbyssalAngler2>());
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
