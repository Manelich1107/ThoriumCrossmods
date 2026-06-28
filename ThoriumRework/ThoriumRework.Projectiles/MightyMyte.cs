using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Projectiles;

public class MightyMyte : ModProjectile
{
	public override string Texture => "ThoriumMod/NPCs/BossBoreanStrider/BoreanMyte";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				4,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame % Main.projFrames[((ModProjectile)this).Projectile.type], 0, 0), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.85f, (SpriteEffects)0, 0f);
		texture = ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2).Value;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame % Main.projFrames[((ModProjectile)this).Projectile.type], 0, 0), Color.White, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.85f, (SpriteEffects)0, 0f);
		return false;
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		List<float> angles = new List<float>();
		int count = 0;
		Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Projectile projectile = enumerator.Current;
			if (((Entity)projectile).whoAmI != ((Entity)((ModProjectile)this).Projectile).whoAmI && projectile.type == ((ModProjectile)this).Type && projectile.owner == ((ModProjectile)this).Projectile.owner)
			{
				angles.Add(projectile.ai[0]);
				count++;
			}
		}
		int tries = count * 10;
		while (angles.Contains(((ModProjectile)this).Projectile.ai[0]) && --tries > 0)
		{
			if ((((ModProjectile)this).Projectile.ai[0] -= 1f) <= 0f)
			{
				((ModProjectile)this).Projectile.ai[0] = count;
			}
		}
		if (tries < count * 10)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void AI()
	{
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((Entity)player).direction == 1 && ((ModProjectile)this).Projectile.localAI[0] < 1f)
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.1f;
		}
		else if (((Entity)player).direction == -1 && ((ModProjectile)this).Projectile.localAI[0] > -1f)
		{
			((ModProjectile)this).Projectile.localAI[0] -= 0.1f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 6)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			if (((ModProjectile)this).Projectile.ai[0] < -1f)
			{
				NPC obj = Main.npc[(int)(0f - ((ModProjectile)this).Projectile.ai[0]) - 2];
				double rotOff = Utils.ToRotation(((Entity)obj).Center - ((Entity)((ModProjectile)this).Projectile).Center) - Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				if (rotOff > 3.1415927410125732)
				{
					rotOff -= 6.2831854820251465;
				}
				if (rotOff < -3.1415927410125732)
				{
					rotOff += 6.2831854820251465;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, rotOff * 0.10000000149011612, default(Vector2));
				if (!((Entity)obj).active)
				{
					((ModProjectile)this).Projectile.ai[0] = -1f;
				}
			}
			if (!((ModProjectile)this).Projectile.tileCollide)
			{
				((ModProjectile)this).Projectile.tileCollide = !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height);
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
			return;
		}
		Vector2 destination = player.MountedCenter - Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI / 4f * (((ModProjectile)this).Projectile.ai[0] - 1f) * 0.6f), default(Vector2)) * 48f * new Vector2(((ModProjectile)this).Projectile.localAI[0], 1f);
		if (((ModProjectile)this).Projectile.timeLeft > 540)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(player.MountedCenter - ((Entity)((ModProjectile)this).Projectile).Center) - (float)Math.PI / 2f;
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.SmoothStep(((Entity)player).Top, destination, 1f - (float)(((ModProjectile)this).Projectile.timeLeft - 540) / 60f);
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 540)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.timeLeft++;
			((Entity)((ModProjectile)this).Projectile).Center = destination;
			if (Main.myPlayer == ((Entity)player).whoAmI && player.itemAnimation == 0 && player.itemTime == 0 && !player.channel)
			{
				((ModProjectile)this).Projectile.ai[0] = -1f;
				float maxRange = 640f;
				Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NPC npc = enumerator.Current;
					if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc).Distance(Main.MouseWorld) < maxRange)
					{
						maxRange = ((Entity)npc).Distance(Main.MouseWorld);
						((ModProjectile)this).Projectile.ai[0] = -((Entity)npc).whoAmI - 2;
					}
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).Center - player.MountedCenter) * 16f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(player.MountedCenter - ((Entity)((ModProjectile)this).Projectile).Center) - (float)Math.PI / 2f;
		}
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		Enumerator<Projectile> enumerator2 = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			Projectile projectile4 = enumerator2.Current;
			if (((Entity)projectile4).whoAmI > ((Entity)((ModProjectile)this).Projectile).whoAmI && projectile4.ai[0] == ((ModProjectile)this).Projectile.ai[0] && projectile4.type == ((ModProjectile)this).Type && projectile4.owner == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.ai[0] -= 1f;
				((ModProjectile)this).Projectile.timeLeft = 540;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				break;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<IceAnomaly>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[0] < 0f))
		{
			return false;
		}
		return null;
	}
}
