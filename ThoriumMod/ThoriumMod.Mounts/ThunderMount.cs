using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

public class ThunderMount : ModMount
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.InfiniteFlightMountIDCache.Add(((ModMount)this).Type);
		((ModMount)this).MountData.spawnDust = 15;
		((ModMount)this).MountData.buff = ModContent.BuffType<OldDebt>();
		((ModMount)this).MountData.heightBoost = 36;
		((ModMount)this).MountData.fallDamage = 0f;
		((ModMount)this).MountData.runSpeed = 18f;
		((ModMount)this).MountData.dashSpeed = 18f;
		((ModMount)this).MountData.flightTimeMax = 320;
		((ModMount)this).MountData.fatigueMax = 320;
		((ModMount)this).MountData.jumpHeight = 0;
		((ModMount)this).MountData.acceleration = 0.5f;
		((ModMount)this).MountData.jumpSpeed = 0.15f;
		((ModMount)this).MountData.blockExtraJumps = true;
		((ModMount)this).MountData.totalFrames = 5;
		((ModMount)this).MountData.usesHover = true;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 28;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 4;
		((ModMount)this).MountData.bodyFrame = 3;
		((ModMount)this).MountData.yOffset = 8;
		((ModMount)this).MountData.playerHeadOffset = 32;
		((ModMount)this).MountData.standingFrameCount = 5;
		((ModMount)this).MountData.standingFrameDelay = 10;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 5;
		((ModMount)this).MountData.runningFrameDelay = 8;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 5;
		((ModMount)this).MountData.flyingFrameDelay = 8;
		((ModMount)this).MountData.flyingFrameStart = 0;
		((ModMount)this).MountData.inAirFrameCount = 5;
		((ModMount)this).MountData.inAirFrameDelay = 8;
		((ModMount)this).MountData.inAirFrameStart = 0;
		((ModMount)this).MountData.idleFrameCount = 5;
		((ModMount)this).MountData.idleFrameDelay = 8;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = ((ModMount)this).MountData.inAirFrameCount;
		((ModMount)this).MountData.swimFrameDelay = ((ModMount)this).MountData.inAirFrameDelay;
		((ModMount)this).MountData.swimFrameStart = ((ModMount)this).MountData.inAirFrameStart;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.frontTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.frontTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(((Entity)player).velocity.X) > 4f)
		{
			Rectangle rect = player.getRect();
			Dust.NewDust(new Vector2((float)rect.X, (float)rect.Y), rect.Width, rect.Height, 15, 0f, 0f, 0, default(Color), 1f);
			Dust.NewDust(new Vector2((float)rect.X, (float)rect.Y), rect.Width, rect.Height, 57, 0f, 0f, 0, default(Color), 1f);
		}
	}
}
