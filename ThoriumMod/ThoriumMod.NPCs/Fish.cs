using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public abstract class Fish : ModNPC
{
	protected float speed = 5f;

	protected float speedY = 5f;

	protected float acceleration = 0.25f;

	protected float accelerationY = 0.2f;

	protected float correction = 0.95f;

	protected float idleSpeed = 2f;

	protected bool bounces = true;

	protected bool targetLineSight = true;

	protected bool targetDryPlayer;

	public override void AI()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModNPC)this).NPC).direction == 0)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			bool flag30 = false;
			((ModNPC)this).NPC.TargetClosest(false);
			if (((Entity)Main.player[((ModNPC)this).NPC.target]).wet && !Main.player[((ModNPC)this).NPC.target].dead)
			{
				if (!targetLineSight)
				{
					flag30 = true;
				}
				else if (targetLineSight && Collision.CanHit(((Entity)((ModNPC)this).NPC).Center, 1, 1, ((Entity)Main.player[((ModNPC)this).NPC.target]).Center, 1, 1))
				{
					flag30 = true;
				}
			}
			if (!flag30)
			{
				if (((ModNPC)this).NPC.collideX)
				{
					((Entity)((ModNPC)this).NPC).velocity.X *= -1f;
					NPC nPC = ((ModNPC)this).NPC;
					((Entity)nPC).direction = ((Entity)nPC).direction * -1;
					((ModNPC)this).NPC.netUpdate = true;
				}
				if (((ModNPC)this).NPC.collideY)
				{
					((ModNPC)this).NPC.netUpdate = true;
					if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y = 0f - ((Entity)((ModNPC)this).NPC).velocity.Y;
						((ModNPC)this).NPC.directionY = -1;
						((ModNPC)this).NPC.ai[0] = -1f;
					}
					else if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y = 0f - ((Entity)((ModNPC)this).NPC).velocity.Y;
						((ModNPC)this).NPC.directionY = 1;
						((ModNPC)this).NPC.ai[0] = 1f;
					}
				}
			}
			if (flag30)
			{
				((ModNPC)this).NPC.TargetClosest(true);
				if (((Entity)((ModNPC)this).NPC).velocity.X * (float)((Entity)((ModNPC)this).NPC).direction < 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X *= correction;
				}
				((Entity)((ModNPC)this).NPC).velocity.X += (float)((Entity)((ModNPC)this).NPC).direction * acceleration;
				((Entity)((ModNPC)this).NPC).velocity.Y += (float)((ModNPC)this).NPC.directionY * accelerationY;
				if (((Entity)((ModNPC)this).NPC).velocity.X > speed)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = speed;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - speed)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = 0f - speed;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.Y > speedY)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = speedY;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f - speedY)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = 0f - speedY;
				}
			}
			else
			{
				if (targetDryPlayer)
				{
					if (((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y > ((Entity)((ModNPC)this).NPC).position.Y)
					{
						((ModNPC)this).NPC.directionY = 1;
					}
					else
					{
						((ModNPC)this).NPC.directionY = -1;
					}
					((Entity)((ModNPC)this).NPC).velocity.X += (float)((Entity)((ModNPC)this).NPC).direction * 0.1f * idleSpeed;
					if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - idleSpeed || ((Entity)((ModNPC)this).NPC).velocity.X > idleSpeed)
					{
						((Entity)((ModNPC)this).NPC).velocity.X *= 0.95f;
					}
					if (((ModNPC)this).NPC.ai[0] == -1f)
					{
						float num356 = -0.3f * idleSpeed;
						if (((ModNPC)this).NPC.directionY < 0)
						{
							num356 = -0.5f * idleSpeed;
						}
						if (((ModNPC)this).NPC.directionY > 0)
						{
							num356 = -0.1f * idleSpeed;
						}
						((Entity)((ModNPC)this).NPC).velocity.Y -= 0.01f * idleSpeed;
						if (((Entity)((ModNPC)this).NPC).velocity.Y < num356)
						{
							((ModNPC)this).NPC.ai[0] = 1f;
						}
					}
					else
					{
						float num357 = 0.3f * idleSpeed;
						if (((ModNPC)this).NPC.directionY < 0)
						{
							num357 = 0.1f * idleSpeed;
						}
						if (((ModNPC)this).NPC.directionY > 0)
						{
							num357 = 0.5f * idleSpeed;
						}
						((Entity)((ModNPC)this).NPC).velocity.Y += 0.01f * idleSpeed;
						if (((Entity)((ModNPC)this).NPC).velocity.Y > num357)
						{
							((ModNPC)this).NPC.ai[0] = -1f;
						}
					}
				}
				else
				{
					((Entity)((ModNPC)this).NPC).velocity.X += (float)((Entity)((ModNPC)this).NPC).direction * 0.1f * idleSpeed;
					if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - idleSpeed || ((Entity)((ModNPC)this).NPC).velocity.X > idleSpeed)
					{
						((Entity)((ModNPC)this).NPC).velocity.X *= 0.95f;
					}
					if (((ModNPC)this).NPC.ai[0] == -1f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y -= 0.01f * idleSpeed;
						if ((double)((Entity)((ModNPC)this).NPC).velocity.Y < -0.3)
						{
							((ModNPC)this).NPC.ai[0] = 1f;
						}
					}
					else
					{
						((Entity)((ModNPC)this).NPC).velocity.Y += 0.01f * idleSpeed;
						if ((double)((Entity)((ModNPC)this).NPC).velocity.Y > 0.3)
						{
							((ModNPC)this).NPC.ai[0] = -1f;
						}
					}
				}
				int num358 = (int)(((Entity)((ModNPC)this).NPC).position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2)) / 16;
				int num359 = (int)(((Entity)((ModNPC)this).NPC).position.Y + (float)(((Entity)((ModNPC)this).NPC).height / 2)) / 16;
				Tile val = ((Tilemap)(ref Main.tile))[num358, num359 - 1];
				if (((Tile)(ref val)).LiquidAmount > 128)
				{
					val = ((Tilemap)(ref Main.tile))[num358, num359 + 1];
					if (((Tile)(ref val)).HasTile)
					{
						((ModNPC)this).NPC.ai[0] = -1f;
					}
					else
					{
						val = ((Tilemap)(ref Main.tile))[num358, num359 + 2];
						if (((Tile)(ref val)).HasTile)
						{
							((ModNPC)this).NPC.ai[0] = -1f;
						}
					}
				}
				if (!targetDryPlayer && ((double)((Entity)((ModNPC)this).NPC).velocity.Y > 0.4 || (double)((Entity)((ModNPC)this).NPC).velocity.Y < -0.4))
				{
					((Entity)((ModNPC)this).NPC).velocity.Y *= 0.95f;
				}
			}
		}
		else
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
			{
				if (!bounces)
				{
					((Entity)((ModNPC)this).NPC).velocity.X *= 0.94f;
					if ((double)((Entity)((ModNPC)this).NPC).velocity.X > -0.2 && (double)((Entity)((ModNPC)this).NPC).velocity.X < 0.2)
					{
						((Entity)((ModNPC)this).NPC).velocity.X = 0f;
					}
				}
				else if (Main.netMode != 1)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = (float)Main.rand.Next(-50, -20) * 0.1f;
					((Entity)((ModNPC)this).NPC).velocity.X = (float)Main.rand.Next(-20, 20) * 0.1f;
					((ModNPC)this).NPC.netUpdate = true;
				}
			}
			((Entity)((ModNPC)this).NPC).velocity.Y += 0.3f;
			if (((Entity)((ModNPC)this).NPC).velocity.Y > 10f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 10f;
			}
			((ModNPC)this).NPC.ai[0] = 1f;
		}
		((ModNPC)this).NPC.rotation = ((Entity)((ModNPC)this).NPC).velocity.Y * (float)((Entity)((ModNPC)this).NPC).direction * 0.1f;
		if ((double)((ModNPC)this).NPC.rotation < -0.2)
		{
			((ModNPC)this).NPC.rotation = -0.2f;
		}
		if ((double)((ModNPC)this).NPC.rotation > 0.2)
		{
			((ModNPC)this).NPC.rotation = 0.2f;
		}
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter %= 24.0;
			((ModNPC)this).NPC.frame.Y = frameHeight * (int)(((ModNPC)this).NPC.frameCounter / 6.0);
			return;
		}
		NPC nPC3 = ((ModNPC)this).NPC;
		nPC3.frameCounter %= 12.0;
		if (((ModNPC)this).NPC.frameCounter < 6.0)
		{
			((ModNPC)this).NPC.frame.Y = frameHeight * 4;
		}
		else
		{
			((ModNPC)this).NPC.frame.Y = frameHeight * 5;
		}
	}
}
