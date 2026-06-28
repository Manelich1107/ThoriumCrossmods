using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles;

namespace ThoriumMod.NPCs.Depths;

public class Octopus : Fish
{
	public override void SetStaticDefaults()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.CustomTexturePath = "ThoriumMod/Textures/Octopus_Bestiary";
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public Octopus()
	{
		speed = 1f;
		speedY = 1f;
		acceleration = 0.05f;
		accelerationY = 0.05f;
		idleSpeed = 0.5f;
		bounces = false;
		targetLineSight = true;
	}

	public override void SetDefaults()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 90;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((Entity)((ModNPC)this).NPC).width = 28;
		((Entity)((ModNPC)this).NPC).height = 44;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 4, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<OctopusBanner>();
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		base.AI();
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 250000f && !Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
		}
		if (((ModNPC)this).NPC.localAI[0] != 0f)
		{
			return;
		}
		int damage = ((ModNPC)this).NPC.damage / 2;
		if (Main.expertMode)
		{
			damage /= 2;
		}
		if (Main.netMode != 1)
		{
			for (int k = 0; k < 6; k++)
			{
				if (Projectile.NewProjectile((IEntitySource)(object)new TentacleEntitySource((Entity)(object)((ModNPC)this).NPC, k), ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<OctopusArm>(), damage, 0f, Main.myPlayer, 0f, 0f, 0f) == 1000)
				{
					((Entity)((ModNPC)this).NPC).active = false;
					return;
				}
			}
		}
		((ModNPC)this).NPC.localAI[0] = 1f;
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.frame.Y = 0;
		((ModNPC)this).NPC.rotation = 0f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 151, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.7f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("OctopusHead").Type, 1f);
			for (int i = 0; i < 8; i++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("OctopusArm").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 151, (float)hit.HitDirection, -1f, 0, default(Color), 0.7f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SeaNinjaStar>(), 2, 25, 50));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(1119, 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Takoyaki>(), 40, 1, 1));
	}
}
