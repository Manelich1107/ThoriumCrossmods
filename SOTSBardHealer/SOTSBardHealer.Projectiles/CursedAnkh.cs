using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS;
using SOTS.NPCs.Boss.Curse;
using SOTSBardHealer.DamageTypes;
using SOTSBardHealer.Items;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class CursedAnkh : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 15;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidRadiant>();
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected O, but got Unknown
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * 0.24f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.96f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.netMode != 2 && ((Entity)player).active)
		{
			for (int j = 0; j < 10; j++)
			{
				SOTSPlayer.ModPlayer(player).foamParticleList1.Add(new CurseFoam(((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(new Vector2(0f, 0f - Utils.NextFloat(Main.rand, 0.75f, 2f)), (double)MathHelper.ToRadians(Utils.NextFloat(Main.rand, 360f)), default(Vector2)) + ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, 1.15f * ((ModProjectile)this).Projectile.Opacity, true));
			}
		}
		if (player.itemTime == player.itemTimeMax - 1)
		{
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				float dist = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				if (!npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) || dist > 320f)
				{
					continue;
				}
				if (Main.netMode != 2 && ((Entity)player).active)
				{
					for (int k = 0; (float)k < dist; k++)
					{
						bool num;
						if (!((float)k < dist / 4f))
						{
							if (!((float)k < dist / 3f))
							{
								if (!((float)k < dist / 2f))
								{
									goto IL_021d;
								}
								num = k % 2 == 0;
							}
							else
							{
								num = k % 3 == 0;
							}
						}
						else
						{
							num = k % 4 == 0;
						}
						if (!num)
						{
							continue;
						}
						goto IL_021d;
						IL_021d:
						SOTSPlayer.ModPlayer(player).foamParticleList1.Add(new CurseFoam(Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)npc).Center, (float)k / dist), ((Entity)((ModProjectile)this).Projectile).velocity * (1f - (float)k / dist), MathHelper.Lerp(1.15f, 0.01f, (float)k / dist), true));
					}
				}
				Vector2 oldPos = ((Entity)((ModProjectile)this).Projectile).Center;
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
				((ModProjectile)this).Projectile.Damage();
				((Entity)((ModProjectile)this).Projectile).Center = oldPos;
			}
		}
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X / 45f;
		if (player.itemAnimation > 0 && player.HeldItem.ModItem is CursedAnkhStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 15;
			if (((ModProjectile)this).Projectile.alpha > 0)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.alpha -= 51;
			}
		}
		else if (((ModProjectile)this).Projectile.alpha < 255)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha += 17;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		float maxRange = 320f;
		int who = ((ModProjectile)this).Projectile.owner;
		Player player = Main.player[who];
		if (Main.netMode > 0)
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player healable = enumerator.Current;
				if (((Entity)player).whoAmI != ((Entity)healable).whoAmI && healable.team == player.team && healable.statLife < healable.statLifeMax2 && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)healable).Center) < maxRange)
				{
					maxRange = ((Entity)healable).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					who = ((Entity)healable).whoAmI;
				}
			}
		}
		player = Main.player[who];
		if (who != ((ModProjectile)this).Projectile.owner && !(((Entity)player).Distance(((Entity)((ModProjectile)this).Projectile).Center) >= 320f))
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (float)((Entity)((ModProjectile)this).Projectile).width, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * 6f, ModContent.ProjectileType<AnkhHealing>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)who, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + (float)Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f)) * 0.02f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overPlayers.Add(index);
	}
}
