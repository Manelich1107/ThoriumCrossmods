using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Shaders;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public class BloodDroplet : ModGore
{
	public override void SetStaticDefaults()
	{
		Sets.DrawBehind[((ModGore)this).Type] = true;
	}

	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		gore.numFrames = 15;
		gore.timeLeft = Gore.goreTime * 3;
	}

	public override bool Update(Gore gore)
	{
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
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
		if (gore.frame <= 4)
		{
			gore.velocity.Y = 0f;
			gore.velocity.X = 0f;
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
				SoundStyle val = drip;
				SoundEngine.PlaySound(ref val, (Vector2?)(gore.position + new Vector2(8f)), (SoundUpdateCallback)null);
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
				SoundStyle val = drip;
				SoundEngine.PlaySound(ref val, (Vector2?)(gore.position + new Vector2(8f)), (SoundUpdateCallback)null);
				((WaterShaderData)((EffectManager<Filter>)(object)Filters.Scene)["WaterDistortion"].GetShader()).QueueRipple(gore.position + new Vector2(8f, 8f), 1f, (RippleShape)1, 0f);
			}
			int tileX = (int)(gore.position.X + 8f) / 16;
			int tileY = (int)(gore.position.Y + 14f) / 16;
			Tile val2 = ((Tilemap)(ref Main.tile))[tileX, tileY];
			if (((Tile)(ref val2)).LiquidAmount > 0)
			{
				gore.velocity *= 0f;
				ref Vector2 position = ref gore.position;
				int num = tileY * 16;
				val2 = ((Tilemap)(ref Main.tile))[tileX, tileY];
				position.Y = num - ((Tile)(ref val2)).LiquidAmount / 16;
			}
		}
		gore.position += gore.velocity;
		return false;
	}
}
