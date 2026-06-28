using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

public class MassiveCrabClawMount : ModMount
{
	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = 29;
		((ModMount)this).MountData.buff = ModContent.BuffType<MassiveCrabClawBuff>();
		((ModMount)this).MountData.heightBoost = 32;
		((ModMount)this).MountData.fallDamage = 1f;
		((ModMount)this).MountData.runSpeed = 3f;
		((ModMount)this).MountData.dashSpeed = 5f;
		((ModMount)this).MountData.swimSpeed = 6f;
		((ModMount)this).MountData.acceleration = 0.12f;
		((ModMount)this).MountData.jumpHeight = 10;
		((ModMount)this).MountData.jumpSpeed = 5f;
		((ModMount)this).MountData.totalFrames = 8;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 32;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = -4;
		((ModMount)this).MountData.bodyFrame = 6;
		((ModMount)this).MountData.yOffset = 7;
		((ModMount)this).MountData.playerHeadOffset = 38;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 12;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 7;
		((ModMount)this).MountData.runningFrameDelay = 12;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 2;
		((ModMount)this).MountData.flyingFrameDelay = 12;
		((ModMount)this).MountData.flyingFrameStart = 7;
		((ModMount)this).MountData.inAirFrameCount = 1;
		((ModMount)this).MountData.inAirFrameDelay = 12;
		((ModMount)this).MountData.inAirFrameStart = 7;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 12;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = 1;
		((ModMount)this).MountData.swimFrameDelay = 12;
		((ModMount)this).MountData.swimFrameStart = 7;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.frontTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.frontTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		if (((Entity)player).wet)
		{
			((ModMount)this).MountData.runSpeed = ((ModMount)this).MountData.swimSpeed;
		}
		else
		{
			((ModMount)this).MountData.runSpeed = 3f;
		}
	}
}
