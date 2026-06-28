using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class SpittingFishPro : ModProjectile
{
	public bool hoverDown = true;

	public int hoverAmount;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 48;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)((ModProjectile)this).Projectile).wet && ((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/SpittingFishPro_EffectFront", (AssetRequestMode)2).Value;
			Vector2 drawOrigin = Utils.Size(value) / 2f;
			Vector2 drawPos = new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((ModProjectile)this).Projectile.ai[2]) - Main.screenPosition;
			Main.EntitySpriteDraw(value, drawPos, (Rectangle?)null, lightColor, 0f, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)((ModProjectile)this).Projectile).wet && ((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/SpittingFishPro_EffectBack", (AssetRequestMode)2).Value;
			Vector2 drawOrigin = Utils.Size(value) / 2f;
			Vector2 drawPos = new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((ModProjectile)this).Projectile.ai[2]) - Main.screenPosition;
			Main.EntitySpriteDraw(value, drawPos, (Rectangle?)null, lightColor, 0f, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).wet)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y -= 0.01f;
			((ModProjectile)this).Projectile.ai[1] = 1f;
		}
		else
		{
			int num155 = (int)(((Entity)((ModProjectile)this).Projectile).Center.X / 16f);
			int num156 = (int)(((Entity)((ModProjectile)this).Projectile).Center.Y / 16f);
			Tile val = ((Tilemap)(ref Main.tile))[num155, num156 + 2];
			if (((Tile)(ref val)).LiquidAmount == byte.MaxValue)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
			}
			Vector2 position = default(Vector2);
			((Vector2)(ref position))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f);
			float maxDistSQ = 160000f;
			int index = -1;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.CanBeChasedBy((object)null, false))
				{
					float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
					if (distSQ < maxDistSQ && Collision.CanHit(position, 1, 1, ((Entity)npc).Center, 1, 1))
					{
						maxDistSQ = distSQ;
						index = i;
					}
				}
			}
			if (index != -1)
			{
				NPC npc2 = Main.npc[index];
				((ModProjectile)this).Projectile.spriteDirection = ((((Entity)npc2).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X) ? 1 : (-1));
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.frameCounter++;
				if (((ModProjectile)this).Projectile.frameCounter > 6)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					projectile2.frame++;
					if (((ModProjectile)this).Projectile.frame >= 4)
					{
						((ModProjectile)this).Projectile.frame = 3;
					}
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				int attackSpeed = ((((ModProjectile)this).Projectile.ai[1] == 1f) ? 30 : 60);
				((ModProjectile)this).Projectile.ai[0] += 1f;
				if (((ModProjectile)this).Projectile.ai[0] > (float)attackSpeed)
				{
					((ModProjectile)this).Projectile.ai[0] = 0f;
					((ModProjectile)this).Projectile.frame = 0;
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
						int offSet = ((ModProjectile)this).Projectile.spriteDirection * 8;
						Vector2 pos = position + new Vector2((float)offSet, 0f);
						Vector2 targetPos = ((Entity)npc2).Center;
						Vector2 vector = targetPos - pos;
						float speed = 5.5f;
						float mag = ((Vector2)(ref vector)).Length();
						if (mag > speed)
						{
							mag = speed / mag;
							vector *= mag;
						}
						MiscHelper.ModifyVelocityForGravity(pos, targetPos, 0.1f, ref vector, 14);
						Projectile.NewProjectile(source_FromThis, pos, vector, ModContent.ProjectileType<SpittingFishPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					}
				}
			}
			else
			{
				((ModProjectile)this).Projectile.frame = 2;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
		}
		if (hoverDown)
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y += 1f;
			}
			if (hoverAmount > 30)
			{
				hoverDown = false;
				hoverAmount = 0;
			}
		}
		else
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y -= 1f;
			}
			if (hoverAmount > 30)
			{
				hoverDown = true;
				hoverAmount = 0;
			}
		}
	}
}
