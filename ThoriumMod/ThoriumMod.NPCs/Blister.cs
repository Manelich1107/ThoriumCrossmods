using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class Blister : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[49];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<BlisterPod>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 30;
		((ModNPC)this).NPC.damage = 15;
		((ModNPC)this).NPC.defense = 2;
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((Entity)((ModNPC)this).NPC).width = 32;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath22;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
		((ModNPC)this).AnimationType = 49;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.UndergroundCrimson });
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/Blister_Effect", (AssetRequestMode)2).Value;
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 4));
		Color color = new Color(255, 255, 255, 0) * 1f;
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, color, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.5f;
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(69, 600, true, false);
		SoundEngine.PlaySound(ref SoundID.NPCDeath22, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		int type = ModContent.ProjectileType<IchorPulse>();
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, 1f, type, 15);
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 1f, 0f, type, 15);
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, -1f, type, 15);
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -1f, 0f, type, 15);
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0.75f, 0.75f, type, 15);
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -0.75f, -0.75f, type, 15);
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0.75f, -0.75f, type, 15);
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -0.75f, 0.75f, type, 15);
		((ModNPC)this).NPC.Despawn();
	}

	public override bool CheckDead()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
		int type = ModContent.ProjectileType<IchorPulse>();
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, 1f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 1f, 0f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, -1f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -1f, 0f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0.75f, 0.75f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -0.75f, -0.75f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0.75f, -0.75f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -0.75f, 0.75f, type, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
		return true;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.6f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}
}
