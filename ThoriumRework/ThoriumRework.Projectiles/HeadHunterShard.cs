using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumRework.Items;

namespace ThoriumRework.Projectiles;

public class HeadHunterShard : ModProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/AncientFrostPro3";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 6;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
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
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((Entity)((ModProjectile)this).Projectile).whoAmI % Main.projFrames[((ModProjectile)this).Projectile.type], 0, 0), Color.White * ((float)(((ModProjectile)this).Projectile.oldPos.Length - i) / (float)((ModProjectile)this).Projectile.oldPos.Length) * ((i == 0) ? 1f : 0.25f), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.75f, (SpriteEffects)0, 0f);
		}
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
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((Entity)player).direction == 1 && ((ModProjectile)this).Projectile.localAI[0] < 1f)
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.1f;
		}
		else if (((Entity)player).direction == -1 && ((ModProjectile)this).Projectile.localAI[0] > -1f)
		{
			((ModProjectile)this).Projectile.localAI[0] -= 0.1f;
		}
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			if (!((ModProjectile)this).Projectile.tileCollide)
			{
				((ModProjectile)this).Projectile.tileCollide = !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height);
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		}
		else
		{
			Vector2 destination = player.MountedCenter + Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI / 4f * (((ModProjectile)this).Projectile.ai[0] - 1.5f) * 0.5f), default(Vector2)) * 48f * new Vector2(0f - ((ModProjectile)this).Projectile.localAI[0], 1f);
			if (((ModProjectile)this).Projectile.timeLeft > 540)
			{
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(destination - ((Entity)((ModProjectile)this).Projectile).Center) + (float)Math.PI / 2f;
				((Entity)((ModProjectile)this).Projectile).Center = Vector2.SmoothStep(new Vector2(((ModProjectile)this).Projectile.ai[1], ((ModProjectile)this).Projectile.ai[2]), destination, 1f - (float)(((ModProjectile)this).Projectile.timeLeft - 540) / 60f);
			}
			else if (((ModProjectile)this).Projectile.timeLeft < 540)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.timeLeft++;
				((Entity)((ModProjectile)this).Projectile).Center = destination;
				player.statDefense += 5;
				if (Main.myPlayer == ((Entity)player).whoAmI && (player.altFunctionUse == 2 || !(player.HeldItem.ModItem is global::ThoriumRework.Items.HeadHunter)))
				{
					destination = Main.MouseWorld;
					float maxRange = 640f;
					Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
					while (enumerator.MoveNext())
					{
						NPC npc = enumerator.Current;
						if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc).Distance(Main.MouseWorld) < maxRange)
						{
							maxRange = ((Entity)npc).Distance(Main.MouseWorld);
							destination = ((Entity)npc).Center + ((Entity)npc).velocity;
						}
					}
					((ModProjectile)this).Projectile.ai[0] = -1f;
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(destination - ((Entity)((ModProjectile)this).Projectile).Center) * 16f;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(player.MountedCenter - ((Entity)((ModProjectile)this).Projectile).Center) + (float)Math.PI / 2f;
			}
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				Enumerator<Projectile> enumerator2 = Main.ActiveProjectiles.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Projectile projectile2 = enumerator2.Current;
					if (((Entity)projectile2).whoAmI > ((Entity)((ModProjectile)this).Projectile).whoAmI && projectile2.ai[0] == ((ModProjectile)this).Projectile.ai[0] && projectile2.type == ((ModProjectile)this).Type && projectile2.owner == ((ModProjectile)this).Projectile.owner)
					{
						((ModProjectile)this).Projectile.ai[0] -= 1f;
						((ModProjectile)this).Projectile.ai[1] = ((Entity)((ModProjectile)this).Projectile).Center.X;
						((ModProjectile)this).Projectile.ai[2] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
						((ModProjectile)this).Projectile.timeLeft = 540;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						break;
					}
				}
			}
		}
		if (Utils.NextBool(Main.rand, 4))
		{
			for (int i = 0; i < 2; i++)
			{
				int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y) - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 185, 0f, 0f, 0, default(Color), 0.75f);
				Dust obj = Main.dust[num234];
				obj.velocity *= 0.2f;
				Main.dust[num234].noGravity = true;
			}
			for (int j = 0; j < 2; j++)
			{
				int num235 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y) - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, 0f, 0f, 255, default(Color), 1f);
				Dust obj2 = Main.dust[num235];
				obj2.velocity *= 0.2f;
				Main.dust[num235].noGravity = true;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		int numDusts = Main.rand.Next(15, 25);
		for (int i = 0; i < numDusts; i++)
		{
			Dust dust = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 185, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.25f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.25f, 0, default(Color), 1.25f);
			dust.fadeIn = 1.3f + Utils.NextFloat(Main.rand) * 0.2f;
			dust.noGravity = true;
			dust.position += dust.velocity * 4f;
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
