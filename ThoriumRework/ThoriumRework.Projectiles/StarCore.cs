using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Buffs;

namespace ThoriumRework.Projectiles;

public class StarCore : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 32);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.penetrate = -1;
	}

	public override void AI()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.HasBuff(ModContent.BuffType<StarCalled>()) && !player.dead)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		Vector2 hoverPos = ((Entity)player).Top - Vector2.UnitY * (float)((Entity)player).height;
		int target = -1;
		float maxRange = 1000f;
		if (player.HasMinionAttackTargetNPC && Main.npc[player.MinionAttackTargetNPC].CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.npc[player.MinionAttackTargetNPC]).Center) < maxRange)
		{
			target = player.MinionAttackTargetNPC;
		}
		else
		{
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)npc).Center) < maxRange)
				{
					maxRange = ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)npc).Center);
					target = ((Entity)npc).whoAmI;
				}
			}
		}
		if (target >= 0)
		{
			NPC targeted = Main.npc[target];
			if ((((ModProjectile)this).Projectile.ai[1] += 1f) > 270f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 240f && ((ModProjectile)this).Projectile.ai[1] % 10f == 0f)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					int p = ModContent.ProjectileType<VaporizingFlames>();
					if (((ModProjectile)this).Projectile.ai[2] == 1f)
					{
						p = ModContent.ProjectileType<VaporizingPoison>();
					}
					else if (((ModProjectile)this).Projectile.ai[2] == 2f)
					{
						p = ModContent.ProjectileType<VaporizingFreeze>();
					}
					p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(((Entity)targeted).Center + ((Entity)targeted).velocity * MathHelper.Min(16f, ((Entity)targeted).Distance(((Entity)((ModProjectile)this).Projectile).Center) / 16f) - ((Entity)((ModProjectile)this).Projectile).Center) * 16f, p, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
					Projectile obj = Main.projectile[p];
					((Entity)obj).position = ((Entity)obj).position + ((Entity)Main.projectile[p]).velocity;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			hoverPos = ((Entity)targeted).Top;
		}
		else
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 210f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.9f;
		}
		else if (((Entity)((ModProjectile)this).Projectile).Distance(hoverPos) > 160f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity + Vector2.Normalize(hoverPos - ((Entity)((ModProjectile)this).Projectile).Center) * 0.84f;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.96f;
		}
		Enumerator<Projectile> enumerator2 = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			Projectile projectile5 = enumerator2.Current;
			Rectangle hitbox = ((Entity)projectile5).Hitbox;
			if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox) && projectile5.type == ((ModProjectile)this).Type && ((Entity)projectile5).whoAmI != ((Entity)((ModProjectile)this).Projectile).whoAmI)
			{
				if (((Entity)((ModProjectile)this).Projectile).Center == ((Entity)projectile5).Center && Main.myPlayer == ((Entity)player).whoAmI)
				{
					Projectile projectile6 = ((ModProjectile)this).Projectile;
					((Entity)projectile6).velocity = ((Entity)projectile6).velocity + Utils.NextVector2Circular(Main.rand, 1f, 1f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				Projectile projectile7 = ((ModProjectile)this).Projectile;
				((Entity)projectile7).velocity = ((Entity)projectile7).velocity - Vector2.Normalize(((Entity)projectile5).Center - ((Entity)((ModProjectile)this).Projectile).Center);
				break;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		string actualTexturePath = "ThoriumMod/NPCs/BossStarScouter/";
		actualTexturePath = ((((ModProjectile)this).Projectile.ai[2] == 2f) ? (actualTexturePath + "Cryo") : ((((ModProjectile)this).Projectile.ai[2] != 1f) ? (actualTexturePath + "Pyro") : (actualTexturePath + "Bio")));
		actualTexturePath += "Core";
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(actualTexturePath, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		lightColor = Color.White;
		texture = (Texture2D)ModContent.Request<Texture2D>(actualTexturePath + "_Glow", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
