using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Donate;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public abstract class TarantulaBase : WallTransformerBase
{
	private const int projSpawnCDMax = 20;

	private int projSpawnCD;

	protected override int InitMainType()
	{
		return ModContent.NPCType<Tarantula>();
	}

	protected override int InitWallType()
	{
		return ModContent.NPCType<TarantulaWall>();
	}

	public override void SetStaticDefaults()
	{
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 26;
		((Entity)((ModNPC)this).NPC).height = 38;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.defense = 40;
		((ModNPC)this).NPC.lifeMax = 450;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).Banner = base.MainType;
		((ModNPC)this).BannerItem = ModContent.ItemType<TarantulaBanner>();
		((ModNPC)this).NPC.SpawnWithHigherTime(2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NoInvasion(spawnInfo) || !Main.hardMode || !ThoriumWorld.downedBoreanStrider || !spawnInfo.SpiderCave)
		{
			return 0f;
		}
		return 0.4f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			return;
		}
		for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
		{
			Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, (float)hit.HitDirection, -1f, 0, default(Color), 0.8f);
		}
		if (projSpawnCD == 0)
		{
			projSpawnCD = 20;
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				int type = ModContent.ProjectileType<TaranHair>();
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, 10f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 10f, 0f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, -10f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -10f, 0f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 8f, 8f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -8f, -8f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 8f, -8f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -8f, 8f, type, 35, 1f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}

	public override void SafeAI(Player player)
	{
		if (projSpawnCD > 0)
		{
			projSpawnCD--;
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(2607, 2, 1, 3), (IItemDropRule)new CommonDrop(2607, 10, 1, 3, 9)));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4020, 30, 1, 1));
		if (ThoriumConfigServer.Instance.donatorWeapons.toggleArthropod)
		{
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Arthropod>(), 20, 1, 1));
		}
	}
}
