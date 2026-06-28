using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.PlayerLayers;

namespace ThoriumMod.Mounts;

public class AmphibianEggMount : ModMount
{
	public bool SuperJump;

	public override void SetStaticDefaults()
	{
		if (!Main.dedServ)
		{
			TransformationHeadLayer.RegisterHeadIcon(((ModMount)this).Type, new TransformationHeadLayer.HeadIconInfo
			{
				IconAsset = ModContent.Request<Texture2D>(((ModMount)this).Texture + "_HeadIcon", (AssetRequestMode)2),
				FixedDirection = (SpriteEffects)0
			});
		}
		((ModMount)this).MountData.spawnDust = 157;
		((ModMount)this).MountData.buff = ModContent.BuffType<AmphibianEggBuff>();
		((ModMount)this).MountData.heightBoost = -26;
		((ModMount)this).MountData.fallDamage = 0.25f;
		((ModMount)this).MountData.runSpeed = 3f;
		((ModMount)this).MountData.dashSpeed = 4f;
		((ModMount)this).MountData.flightTimeMax = 0;
		((ModMount)this).MountData.fatigueMax = 0;
		((ModMount)this).MountData.jumpHeight = 25;
		((ModMount)this).MountData.acceleration = 0.25f;
		((ModMount)this).MountData.jumpSpeed = 7f;
		((ModMount)this).MountData.blockExtraJumps = false;
		((ModMount)this).MountData.totalFrames = 11;
		((ModMount)this).MountData.constantJump = false;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 0;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 0;
		((ModMount)this).MountData.bodyFrame = 0;
		((ModMount)this).MountData.yOffset = 2;
		((ModMount)this).MountData.playerHeadOffset = 0;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 0;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 5;
		((ModMount)this).MountData.runningFrameDelay = 15;
		((ModMount)this).MountData.runningFrameStart = 6;
		((ModMount)this).MountData.flyingFrameCount = 1;
		((ModMount)this).MountData.flyingFrameDelay = 0;
		((ModMount)this).MountData.flyingFrameStart = 7;
		((ModMount)this).MountData.inAirFrameCount = 1;
		((ModMount)this).MountData.inAirFrameDelay = 0;
		((ModMount)this).MountData.inAirFrameStart = 7;
		((ModMount)this).MountData.idleFrameCount = 5;
		((ModMount)this).MountData.idleFrameDelay = 10;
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
