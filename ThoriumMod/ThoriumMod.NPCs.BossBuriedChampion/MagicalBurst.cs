using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.NPCs.BossBuriedChampion;

public class MagicalBurst : ModNPC
{
	public int timer;

	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.NeedsExpertScaling[((ModNPC)this).NPC.type] = true;
		Sets.ProjectileNPC[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.damage = 60;
		((Entity)((ModNPC)this).NPC).width = 26;
		((Entity)((ModNPC)this).NPC).height = 26;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.knockBackResist = 0f;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Sword_Indicator", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, Color.White, 0f, new Vector2(13f, 50f), 1f, (SpriteEffects)0, 0f);
	}

	public override bool? CanBeHitByProjectile(Projectile projectile)
	{
		return false;
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void OnHitByItem(Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		TryReflect(player, item, hit, damageDone);
	}

	public void TryReflect(Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		for (int u = 0; u < 10; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		int index = -1;
		int type1 = ModContent.NPCType<FallenChampion1>();
		int type2 = ModContent.NPCType<FallenChampion2>();
		float maxDistSQ = float.MaxValue;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC other = Main.npc[i];
			if (((Entity)other).whoAmI != ((Entity)((ModNPC)this).NPC).whoAmI && (other.type == type1 || other.type == type2))
			{
				float distSQ = ((Entity)other).DistanceSQ(((Entity)((ModNPC)this).NPC).Center);
				if (distSQ < maxDistSQ)
				{
					maxDistSQ = distSQ;
					index = i;
				}
			}
		}
		if (index != -1)
		{
			IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			Vector2 vector = ((Entity)Main.npc[index]).Center - ((Entity)((ModNPC)this).NPC).Center;
			float speed = 16f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center, vector, ModContent.ProjectileType<MagicalBurstReflectedPro>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public override void AI()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		timer++;
		if (timer >= 60)
		{
			((ModNPC)this).NPC.life = 1;
			((ModNPC)this).NPC.AddBuff(20, 60, false);
			for (int u = 0; u < 10; u++)
			{
				int dust3 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1f);
				Main.dust[dust3].noGravity = true;
			}
		}
		int num234 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y) - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, 0f, 0f, 150, default(Color), 1.25f);
		_ = Main.dust[num234];
		Dust obj = Main.dust[num234];
		obj.velocity *= 0f;
		Main.dust[num234].noGravity = true;
		int num235 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y) - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 173, 0f, 0f, 150, default(Color), 1.25f);
		_ = Main.dust[num235];
		Dust obj2 = Main.dust[num235];
		obj2.velocity *= 0f;
		Main.dust[num235].noGravity = true;
		((ModNPC)this).NPC.rotation = Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity) - (float)Math.PI / 2f;
		Vector2 vec = default(Vector2);
		((Vector2)(ref vec))._002Ector(((ModNPC)this).NPC.ai[0], ((ModNPC)this).NPC.ai[1]);
		if (timer < 2)
		{
			Vector2 vector = vec - ((Entity)((ModNPC)this).NPC).Center;
			float speed = 8f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			((Entity)((ModNPC)this).NPC).velocity = vector;
		}
	}
}
