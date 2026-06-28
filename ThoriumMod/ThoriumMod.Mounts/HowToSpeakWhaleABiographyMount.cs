using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

public class HowToSpeakWhaleABiographyMount : ModMount
{
	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = 33;
		((ModMount)this).MountData.buff = ModContent.BuffType<HowToSpeakWhaleABiographyBuff>();
		((ModMount)this).MountData.heightBoost = 0;
		((ModMount)this).MountData.fallDamage = 1f;
		((ModMount)this).MountData.swimSpeed = 15f;
		((ModMount)this).MountData.runSpeed = 2f;
		((ModMount)this).MountData.dashSpeed = 2f;
		((ModMount)this).MountData.fatigueMax = 1;
		((ModMount)this).MountData.jumpHeight = 10;
		((ModMount)this).MountData.acceleration = 0.25f;
		((ModMount)this).MountData.jumpSpeed = 0f;
		((ModMount)this).MountData.blockExtraJumps = false;
		((ModMount)this).MountData.constantJump = false;
		((ModMount)this).MountData.usesHover = true;
		((ModMount)this).MountData.totalFrames = 4;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 2;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = -16;
		((ModMount)this).MountData.bodyFrame = 3;
		((ModMount)this).MountData.yOffset = 24;
		((ModMount)this).MountData.playerHeadOffset = 0;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 10;
		((ModMount)this).MountData.standingFrameStart = 1;
		((ModMount)this).MountData.runningFrameCount = 1;
		((ModMount)this).MountData.runningFrameDelay = 10;
		((ModMount)this).MountData.runningFrameStart = 1;
		((ModMount)this).MountData.flyingFrameCount = 1;
		((ModMount)this).MountData.flyingFrameDelay = 10;
		((ModMount)this).MountData.flyingFrameStart = 1;
		((ModMount)this).MountData.inAirFrameCount = 1;
		((ModMount)this).MountData.inAirFrameDelay = 10;
		((ModMount)this).MountData.inAirFrameStart = 1;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 10;
		((ModMount)this).MountData.idleFrameStart = 1;
		((ModMount)this).MountData.swimFrameCount = 4;
		((ModMount)this).MountData.swimFrameDelay = 10;
		((ModMount)this).MountData.swimFrameStart = 0;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.backTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.backTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		if (((Entity)player).wet)
		{
			player.ignoreWater = true;
			((ModMount)this).MountData.usesHover = true;
			((ModMount)this).MountData.jumpSpeed = 1f;
			((ModMount)this).MountData.runSpeed = 5f;
			((ModMount)this).MountData.dashSpeed = 5f;
			((ModMount)this).MountData.flightTimeMax = 999999;
		}
		else
		{
			player.ignoreWater = false;
			((ModMount)this).MountData.usesHover = false;
			((ModMount)this).MountData.jumpSpeed = 0f;
			((ModMount)this).MountData.runSpeed = 0f;
			((ModMount)this).MountData.dashSpeed = 0f;
			((ModMount)this).MountData.flightTimeMax = 0;
		}
	}
}
