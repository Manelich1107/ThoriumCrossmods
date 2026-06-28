using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Mounts;

public class MediumRareSteakMount : ModMount
{
	private int timer;

	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = 127;
		((ModMount)this).MountData.buff = ModContent.BuffType<MediumRareSteakBuff>();
		((ModMount)this).MountData.heightBoost = 0;
		((ModMount)this).MountData.fallDamage = 0f;
		((ModMount)this).MountData.runSpeed = 10f;
		((ModMount)this).MountData.dashSpeed = 10f;
		((ModMount)this).MountData.flightTimeMax = 1800;
		((ModMount)this).MountData.fatigueMax = 300;
		((ModMount)this).MountData.jumpHeight = 10;
		((ModMount)this).MountData.acceleration = 0.35f;
		((ModMount)this).MountData.jumpSpeed = 2f;
		((ModMount)this).MountData.blockExtraJumps = true;
		((ModMount)this).MountData.totalFrames = 13;
		((ModMount)this).MountData.usesHover = true;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 12;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 0;
		((ModMount)this).MountData.bodyFrame = 3;
		((ModMount)this).MountData.yOffset = 0;
		((ModMount)this).MountData.playerHeadOffset = 4;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 0;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 7;
		((ModMount)this).MountData.runningFrameDelay = 30;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 6;
		((ModMount)this).MountData.flyingFrameDelay = 3;
		((ModMount)this).MountData.flyingFrameStart = 7;
		((ModMount)this).MountData.inAirFrameCount = 6;
		((ModMount)this).MountData.inAirFrameDelay = 3;
		((ModMount)this).MountData.inAirFrameStart = 7;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 0;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = ((ModMount)this).MountData.inAirFrameCount;
		((ModMount)this).MountData.swimFrameDelay = ((ModMount)this).MountData.inAirFrameDelay;
		((ModMount)this).MountData.swimFrameStart = ((ModMount)this).MountData.inAirFrameStart;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.backTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.backTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		player.noFallDmg = true;
		timer++;
		if (timer <= 4)
		{
			return;
		}
		timer = 0;
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false) && (((Entity)npc).Center.X - ((Entity)player).Center.X) * (float)((Entity)player).direction > 0f && ((Entity)player).DistanceSQ(((Entity)npc).Center) < 90000f && Collision.CanHit(((Entity)player).Center, 1, 1, ((Entity)npc).Center, 1, 1))
			{
				index = i;
			}
		}
		if (index == -1)
		{
			return;
		}
		int direction = 28 * ((Entity)player).direction;
		Vector2 projectileOrigin = default(Vector2);
		((Vector2)(ref projectileOrigin))._002Ector(((Entity)player).Center.X + (float)direction, ((Entity)player).Center.Y);
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			Vector2 vector = ((Entity)Main.npc[index]).Center - ((Entity)player).Center;
			float speed = 5f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			int fireBall = Projectile.NewProjectile(((Entity)player).GetSource_FromThis((string)null), projectileOrigin.X, projectileOrigin.Y, vector.X, vector.Y, ModContent.ProjectileType<MediumRareSteakPro>(), 45, 1f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Main.projectile[fireBall].timeLeft = 180;
		}
	}
}
