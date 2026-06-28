using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

public class SuperAnvilMount : ModMount
{
	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = 1;
		((ModMount)this).MountData.buff = ModContent.BuffType<SuperAnvilBuff>();
		((ModMount)this).MountData.heightBoost = 0;
		((ModMount)this).MountData.fallDamage = 0f;
		((ModMount)this).MountData.runSpeed = 0.1f;
		((ModMount)this).MountData.dashSpeed = 0f;
		((ModMount)this).MountData.jumpHeight = 0;
		((ModMount)this).MountData.acceleration = 0.1f;
		((ModMount)this).MountData.jumpSpeed = 0f;
		((ModMount)this).MountData.blockExtraJumps = true;
		((ModMount)this).MountData.totalFrames = 1;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 0;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 0;
		((ModMount)this).MountData.bodyFrame = 3;
		((ModMount)this).MountData.yOffset = 16;
		((ModMount)this).MountData.playerHeadOffset = 0;
		((ModMount)this).MountData.standingFrameCount = 0;
		((ModMount)this).MountData.standingFrameDelay = 0;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 0;
		((ModMount)this).MountData.runningFrameDelay = 0;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 0;
		((ModMount)this).MountData.flyingFrameDelay = 0;
		((ModMount)this).MountData.flyingFrameStart = 0;
		((ModMount)this).MountData.inAirFrameCount = 0;
		((ModMount)this).MountData.inAirFrameDelay = 0;
		((ModMount)this).MountData.inAirFrameStart = 0;
		((ModMount)this).MountData.idleFrameCount = 0;
		((ModMount)this).MountData.idleFrameDelay = 1;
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
}
