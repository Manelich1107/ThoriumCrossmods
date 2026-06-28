using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class MageHandPro : ModProjectile
{
	private const int inRangeSQ = 250000;

	private const int veryCloseRangeSQ = 1225;

	private const int closeRangeSQ = 1600;

	public int manaTimer;

	public float farAway = 0.75f;

	public bool grabbing;

	public int UseTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public bool InUse => UseTimer > 0;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 42;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 50) * farAway * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (InUse)
		{
			ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, ((ModProjectile)this).Projectile.GetAlpha(lightColor), ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(texture, ((Entity)player).Center + new Vector2(0f, player.gfxOffY) - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * 0.1f, 0f, Utils.Size(texture) / 2f, 2f, (SpriteEffects)0, 0f);
		}
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}

	public static bool SuitableNPC(NPC npc)
	{
		if (npc.CanBeMoved())
		{
			if (!npc.IsHostile())
			{
				return npc.townNPC;
			}
			return true;
		}
		return false;
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (InUse)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			((ModProjectile)this).Projectile.Opacity = 1f;
		}
		else if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Opacity = 0f;
		}
		if (!player.TryGetMousePosition(out var mousePosition))
		{
			return;
		}
		if (!InUse)
		{
			((Entity)((ModProjectile)this).Projectile).Center = mousePosition;
		}
		else if (Main.netMode == 0)
		{
			((Entity)((ModProjectile)this).Projectile).Center = mousePosition;
		}
		else
		{
			Vector2 toMouse = mousePosition - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 6f;
			if (((Vector2)(ref toMouse)).Length() > speed)
			{
				toMouse = Utils.SafeNormalize(toMouse, Vector2.Zero) * speed;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = toMouse;
		}
		if (InUse && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			UseTimer--;
			if (!InUse)
			{
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X));
		((ModProjectile)this).Projectile.frame = (InUse ? 1 : 0);
		((ModProjectile)this).Projectile.friendly = InUse;
		float num = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center);
		if (num < 250000f)
		{
			farAway = 0.75f;
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.35f, 0.6f);
		}
		else
		{
			farAway = 0.1f;
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.04f, 0.12f, 0.25f);
		}
		if (!(num < 250000f) || !InUse || player.statMana <= 0)
		{
			return;
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && SuitableNPC(npc))
			{
				float distanceToNPCSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distanceToNPCSQ < 1225f)
				{
					((Entity)npc).position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - 19f;
					((Entity)npc).position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - 15f;
					((Entity)npc).velocity = Vector2.Zero;
					break;
				}
				if (distanceToNPCSQ < 1600f)
				{
					float speed2 = 25f;
					Vector2 directionTo = ((Entity)npc).DirectionTo(((Entity)((ModProjectile)this).Projectile).Center);
					int inertia = 5;
					((Entity)npc).velocity = (((Entity)npc).velocity * (float)(inertia - 1) + directionTo * speed2) / (float)inertia;
					break;
				}
			}
		}
		for (int j = 0; j < Main.maxItems; j++)
		{
			Item item = Main.item[j];
			if (((Entity)item).active && item.noGrabDelay == 0 && item.shimmerTime == 0f && (!item.shimmered || !(((Vector2)(ref ((Entity)item).velocity)).LengthSquared() >= 0.040000003f)))
			{
				float distanceToNPCSQ2 = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)item).Center);
				if (distanceToNPCSQ2 < 1225f)
				{
					item.beingGrabbed = true;
					item.shimmered = false;
					((Entity)item).Center = ((Entity)((ModProjectile)this).Projectile).Center - new Vector2(4f);
					((Entity)item).velocity = Vector2.Zero;
				}
				else if (distanceToNPCSQ2 < 1600f)
				{
					item.beingGrabbed = true;
					item.shimmered = false;
					float speed3 = 20f;
					Vector2 directionTo2 = ((Entity)item).DirectionTo(((Entity)((ModProjectile)this).Projectile).Center);
					int inertia2 = 5;
					((Entity)item).velocity = (((Entity)item).velocity * (float)(inertia2 - 1) + directionTo2 * speed3) / (float)inertia2;
				}
			}
		}
	}
}
