using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Shaders;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public class AquaticDepthsDroplet : ModGore
{
	public override void SetStaticDefaults()
	{
		Sets.DrawBehind[((ModGore)this).Type] = true;
		ChildSafety.SafeGore[((ModGore)this).Type] = true;
	}

	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		gore.numFrames = 15;
		gore.timeLeft = Gore.goreTime * 3;
	}

	public override bool Update(Gore gore)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if ((double)gore.position.Y < Main.worldSurface * 16.0 + 8.0)
		{
			gore.alpha = 0;
		}
		else
		{
			gore.alpha = 100;
		}
		int frameDuration = 4;
		gore.frameCounter++;
		Tile val;
		if (gore.frame <= 4)
		{
			int tileX = (int)(gore.position.X / 16f);
			int tileY = (int)(gore.position.Y / 16f) - 1;
			if (WorldGen.InWorld(tileX, tileY, 0))
			{
				val = ((Tilemap)(ref Main.tile))[tileX, tileY];
				if (!((Tile)(ref val)).HasTile)
				{
					gore.active = false;
				}
			}
			if (gore.frame == 0 || gore.frame == 1 || gore.frame == 2)
			{
				frameDuration = 24 + Main.rand.Next(256);
			}
			if (gore.frame == 3)
			{
				frameDuration = 24 + Main.rand.Next(96);
			}
			if (gore.frameCounter >= frameDuration)
			{
				gore.frameCounter = 0;
				gore.frame += 1;
				if (gore.frame == 5)
				{
					Gore obj = Gore.NewGoreDirect((IEntitySource)new EntitySource_Misc("Gore"), gore.position, gore.velocity, gore.type, 1f);
					obj.frame = 9;
					obj.velocity *= 0f;
				}
			}
		}
		else if (gore.frame <= 6)
		{
			frameDuration = 8;
			if (gore.frameCounter >= frameDuration)
			{
				gore.frameCounter = 0;
				gore.frame += 1;
				if (gore.frame == 7)
				{
					gore.active = false;
				}
			}
		}
		else if (gore.frame <= 9)
		{
			frameDuration = 6;
			gore.velocity.Y += 0.2f;
			if (gore.velocity.Y < 0.5f)
			{
				gore.velocity.Y = 0.5f;
			}
			if (gore.velocity.Y > 12f)
			{
				gore.velocity.Y = 12f;
			}
			if (gore.frameCounter >= frameDuration)
			{
				gore.frameCounter = 0;
				gore.frame += 1;
			}
			if (gore.frame > 9)
			{
				gore.frame = 7;
			}
		}
		else
		{
			gore.velocity.Y += 0.1f;
			if (gore.frameCounter >= frameDuration)
			{
				gore.frameCounter = 0;
				gore.frame += 1;
			}
			gore.velocity *= 0f;
			if (gore.frame > 14)
			{
				gore.active = false;
			}
		}
		Vector2 oldVelocity = gore.velocity;
		gore.velocity = Collision.TileCollision(gore.position, gore.velocity, 16, 14, false, false, 1);
		SoundStyle drip;
		if (gore.velocity != oldVelocity)
		{
			if (gore.frame < 10)
			{
				gore.frame = 10;
				gore.frameCounter = 0;
				drip = SoundID.Drip;
				Span<int> span = stackalloc int[2] { 0, 1 };
				((SoundStyle)(ref drip)).Variants = span;
				SoundStyle val2 = drip;
				SoundEngine.PlaySound(ref val2, (Vector2?)(gore.position + new Vector2(8f)), (SoundUpdateCallback)null);
			}
		}
		else if (Collision.WetCollision(gore.position + gore.velocity, 16, 14))
		{
			if (gore.frame < 10)
			{
				gore.frame = 10;
				gore.frameCounter = 0;
				drip = SoundID.Drip;
				Span<int> span = stackalloc int[1] { 2 };
				((SoundStyle)(ref drip)).Variants = span;
				SoundStyle val2 = drip;
				SoundEngine.PlaySound(ref val2, (Vector2?)(gore.position + new Vector2(8f)), (SoundUpdateCallback)null);
				((WaterShaderData)((EffectManager<Filter>)(object)Filters.Scene)["WaterDistortion"].GetShader()).QueueRipple(gore.position + new Vector2(8f, 8f), 1f, (RippleShape)1, 0f);
			}
			int tileX2 = (int)(gore.position.X + 8f) / 16;
			int tileY2 = (int)(gore.position.Y + 14f) / 16;
			val = ((Tilemap)(ref Main.tile))[tileX2, tileY2];
			if (((Tile)(ref val)).LiquidAmount > 0)
			{
				gore.velocity *= 0f;
				ref Vector2 position = ref gore.position;
				int num = tileY2 * 16;
				val = ((Tilemap)(ref Main.tile))[tileX2, tileY2];
				position.Y = num - ((Tile)(ref val)).LiquidAmount / 16;
			}
		}
		gore.position += gore.velocity;
		return false;
	}
}
