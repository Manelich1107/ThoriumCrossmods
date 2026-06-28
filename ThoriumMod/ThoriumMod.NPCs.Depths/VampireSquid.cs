using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.NPCs.Depths;

/// <summary>
/// Uses ai[3] (unused by aiStyle = 18) to track the engorged state
/// </summary>
public class VampireSquid : ModNPC
{
	private const int Default = 0;

	private const int JustHitToEngorge = 1;

	private const int JustHitToHealAfterEngorged = 2;

	public bool finishedEngorging;

	public int lastLife = -1;

	public bool Engorged
	{
		get
		{
			return ((ModNPC)this).NPC.ai[3] == 1f;
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = (value ? 1 : 0);
		}
	}

	public bool HealedAfterEngorged
	{
		get
		{
			return ((ModNPC)this).NPC.ai[3] == 2f;
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = ((!value) ? 1 : 2);
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[221];
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 325;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 20;
		((ModNPC)this).NPC.knockBackResist = 0.35f;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.alpha = 10;
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).NPC.aiStyle = 18;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit25;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 3, 95);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<VampireSquidBanner>();
		((ModNPC)this).AIType = 221;
		((ModNPC)this).AnimationType = 221;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (!Engorged)
		{
			if (Main.netMode == 0)
			{
				Engorged = true;
			}
			else if (Main.netMode == 1)
			{
				ThoriumNetHandler.SyncNPCAISend(((ModNPC)this).NPC, 0f, has0: false, 0f, has1: false, 0f, has2: false, 1f, has3: true);
			}
		}
		else if (((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
		{
			if (Main.netMode == 0)
			{
				HealedAfterEngorged = true;
			}
			else if (Main.netMode == 1)
			{
				ThoriumNetHandler.SyncNPCAISend(((ModNPC)this).NPC, 0f, has0: false, 0f, has1: false, 0f, has2: false, 2f, has3: true);
			}
		}
	}

	public override void DrawEffects(ref Color drawColor)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (Engorged)
		{
			Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.8f, 0.4f, 0.3f);
		}
	}

	public override void AI()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		if (Engorged && !finishedEngorging)
		{
			finishedEngorging = true;
			((ModNPC)this).NPC.life = ((ModNPC)this).NPC.lifeMax;
			Vector2 oldBottom = ((Entity)((ModNPC)this).NPC).Bottom;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.scale += 0.2f;
			((Entity)((ModNPC)this).NPC).Size = ((Entity)((ModNPC)this).NPC).Size * ((ModNPC)this).NPC.scale;
			((Entity)((ModNPC)this).NPC).Bottom = oldBottom;
			((ModNPC)this).NPC.damage = ((ModNPC)this).NPC.defDamage + (int)((float)((ModNPC)this).NPC.defDamage / 8f);
			((ModNPC)this).NPC.knockBackResist = 0.1f;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (finishedEngorging && HealedAfterEngorged)
		{
			HealedAfterEngorged = false;
			((ModNPC)this).NPC.life = ((ModNPC)this).NPC.lifeMax;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (lastLife > -1 && ((ModNPC)this).NPC.life == ((ModNPC)this).NPC.lifeMax && lastLife < ((ModNPC)this).NPC.life)
		{
			for (int k = 0; k < 8; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 90, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1.6f);
				Main.dust[dust].noGravity = true;
			}
		}
		lastLife = ((ModNPC)this).NPC.life;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 200, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.4f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			Gore.NewGore(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("VampireSquidGore1").Type, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 200, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AbyssalChitin>(), 3, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<VampireGland>(), 20, 1, 1));
	}
}
