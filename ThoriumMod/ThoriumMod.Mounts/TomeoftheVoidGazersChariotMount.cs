using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.Dusts;

namespace ThoriumMod.Mounts;

public class TomeoftheVoidGazersChariotMount : ModMount
{
	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = ModContent.DustType<BeholderGaze1>();
		((ModMount)this).MountData.buff = ModContent.BuffType<TomeoftheVoidGazersChariotBuff>();
		((ModMount)this).MountData.heightBoost = 20;
		((ModMount)this).MountData.fallDamage = 0f;
		((ModMount)this).MountData.runSpeed = 6f;
		((ModMount)this).MountData.dashSpeed = 10f;
		((ModMount)this).MountData.flightTimeMax = 320;
		((ModMount)this).MountData.fatigueMax = 320;
		((ModMount)this).MountData.jumpHeight = 10;
		((ModMount)this).MountData.acceleration = 0.08f;
		((ModMount)this).MountData.jumpSpeed = 1f;
		((ModMount)this).MountData.blockExtraJumps = true;
		((ModMount)this).MountData.totalFrames = 9;
		((ModMount)this).MountData.usesHover = true;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 20;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 60;
		((ModMount)this).MountData.bodyFrame = 3;
		((ModMount)this).MountData.yOffset = -10;
		((ModMount)this).MountData.playerHeadOffset = 22;
		((ModMount)this).MountData.standingFrameCount = 5;
		((ModMount)this).MountData.standingFrameDelay = 12;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 4;
		((ModMount)this).MountData.runningFrameDelay = 35;
		((ModMount)this).MountData.runningFrameStart = 5;
		((ModMount)this).MountData.flyingFrameCount = 5;
		((ModMount)this).MountData.flyingFrameDelay = 4;
		((ModMount)this).MountData.flyingFrameStart = 0;
		((ModMount)this).MountData.inAirFrameCount = 5;
		((ModMount)this).MountData.inAirFrameDelay = 4;
		((ModMount)this).MountData.inAirFrameStart = 0;
		((ModMount)this).MountData.idleFrameCount = 5;
		((ModMount)this).MountData.idleFrameDelay = 12;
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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(((Entity)player).velocity.X) > 4f)
		{
			Rectangle rect = player.getRect();
			Dust.NewDust(new Vector2((float)rect.X, (float)rect.Y), rect.Width, rect.Height, ModContent.DustType<BeholderGaze1>(), 0f, 0f, 0, default(Color), 1f);
			Dust.NewDust(new Vector2((float)rect.X, (float)rect.Y), rect.Width, rect.Height, ModContent.DustType<BeholderGaze2>(), 0f, 0f, 0, default(Color), 1f);
		}
	}
}
