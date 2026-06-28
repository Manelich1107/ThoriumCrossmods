using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

internal class BardTimer : InterfaceResource
{
	public float Mouse_Fade = 1.2f;

	public int Mouse_FrameCounter;

	public int Mouse_Frame;

	private Asset<Texture2D> sheetAsset;

	private Asset<Texture2D> pointerAsset;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/BardTimer_Sheet", (AssetRequestMode)1));

	public Asset<Texture2D> PointerAsset => pointerAsset ?? (pointerAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/BardTimer_Sheet2", (AssetRequestMode)1));

	public BardTimer()
		: base("ThoriumMod: Bard Timer", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
		if (thoriumPlayer.bardBigInstrument != thoriumPlayer.bardBigInstrumentOld && !ThoriumConfigClient.Instance.HideInstrumentTimerMouse)
		{
			Mouse_Fade = 2f;
		}
		else if (Mouse_Fade > 0f)
		{
			Mouse_Fade -= 0.01f;
		}
		if (!BigInstrumentItemBase.BigInstruments.TryGetValue(Main.LocalPlayer.HeldItem.type, out var instrumentType))
		{
			return;
		}
		switch (instrumentType)
		{
		case BardInstrumentType.String:
			if (thoriumPlayer.bardBigInstrumentRotation > 0.2875f && thoriumPlayer.bardBigInstrumentRotation < 0.8875f)
			{
				Mouse_Frame = 3;
			}
			else if (thoriumPlayer.bardBigInstrumentRotation > 1.375f && thoriumPlayer.bardBigInstrumentRotation < 1.775f)
			{
				Mouse_Frame = 3;
			}
			else if (thoriumPlayer.bardBigInstrumentRotation > 2.2625f && thoriumPlayer.bardBigInstrumentRotation < 2.8625f)
			{
				Mouse_Frame = 3;
			}
			else
			{
				Mouse_Frame = 1;
			}
			break;
		case BardInstrumentType.Percussion:
			if (thoriumPlayer.bardBigInstrumentRotation > 1.07f && thoriumPlayer.bardBigInstrumentRotation < 2.07f)
			{
				Mouse_Frame = 3;
			}
			else
			{
				Mouse_Frame = 1;
			}
			break;
		case BardInstrumentType.Wind:
			if ((double)thoriumPlayer.bardBigInstrumentRotation > 1.575)
			{
				Mouse_Frame = 3;
			}
			if ((double)thoriumPlayer.bardBigInstrumentRotation < 1.575)
			{
				Mouse_Frame = 5;
			}
			break;
		case BardInstrumentType.Brass:
			if ((double)thoriumPlayer.bardBigInstrumentRotation > 1.575)
			{
				Mouse_Frame = 3;
				break;
			}
			Mouse_FrameCounter++;
			if (Mouse_FrameCounter > 8)
			{
				Mouse_Frame--;
				if (Mouse_Frame <= 1)
				{
					Mouse_Frame = 1;
				}
			}
			break;
		}
	}

	protected override bool DrawSelf()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (player.dead || player.ghost || !BigInstrumentItemBase.BigInstruments.TryGetValue(Main.LocalPlayer.HeldItem.type, out var instrumentType))
			{
				return true;
			}
			Texture2D sheetTexture = SheetAsset.Value;
			Texture2D pointerTexture = PointerAsset.Value;
			Rectangle frame = Utils.Frame(sheetTexture, 5, 6, 0, 0, 0, 0);
			Vector2 origin = Utils.Size(frame) / 2f;
			Vector2 position = Utils.Floor(((Entity)player).Bottom + new Vector2(0f, 30f + player.gfxOffY));
			Color color = Color.White;
			bool moveInstrumentTimerToMouse = ThoriumConfigClient.Instance.MoveInstrumentTimerToMouse;
			if (moveInstrumentTimerToMouse)
			{
				position.X = Main.MouseWorld.X + 10f;
				position.Y = Main.MouseWorld.Y + 40f + player.gfxOffY;
				color *= 0.75f;
			}
			else if (Main.playerInventory && Main.screenHeight < 1000 && (player.breath < player.breathMax || player.lavaTime < player.lavaMax))
			{
				position.Y += 20 + 20 * ((player.breathMax - 1) / 200 + 1);
			}
			position = ((!moveInstrumentTimerToMouse) ? (Vector2.Transform(position - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.UIScale) : (position - Main.screenPosition));
			bool toggleMetronome = Main.hasFocus && !Main.gamePaused && ThoriumConfigClient.Instance.toggleBigInstrumentMetronome;
			SoundStyle val;
			switch (instrumentType)
			{
			case BardInstrumentType.String:
			{
				frame.Y = frame.Height;
				frame.X = 0;
				Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				bool timerGood = false;
				if (thoriumPlayer.bardBigInstrumentRotation > 0.2875f && thoriumPlayer.bardBigInstrumentRotation < 0.8875f)
				{
					timerGood = true;
					frame.Y = frame.Height * 3;
				}
				if (thoriumPlayer.bardBigInstrumentRotation > 1.375f && thoriumPlayer.bardBigInstrumentRotation < 1.775f)
				{
					timerGood = true;
					frame.Y = frame.Height * 2;
				}
				if (thoriumPlayer.bardBigInstrumentRotation > 2.2625f && thoriumPlayer.bardBigInstrumentRotation < 2.8625f)
				{
					timerGood = true;
					frame.Y = frame.Height;
				}
				if (toggleMetronome)
				{
					if (thoriumPlayer.bardBigInstrumentRotation == 0.5875f)
					{
						SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
					if (thoriumPlayer.bardBigInstrumentRotation == 1.575f)
					{
						SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
					if (thoriumPlayer.bardBigInstrumentRotation == 2.5625f)
					{
						SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
				}
				if (timerGood)
				{
					frame.X = frame.Width * 3;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				if (thoriumPlayer.bardBigInstrumentMissTimer > 0)
				{
					frame.Y = frame.Height;
					frame.X = frame.Width * 2;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				break;
			}
			case BardInstrumentType.Percussion:
				frame.Y = frame.Height * 2;
				frame.X = 0;
				Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				if (thoriumPlayer.bardBigInstrumentRotation > 1.07f && thoriumPlayer.bardBigInstrumentRotation < 2.07f)
				{
					frame.X = frame.Width;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
					if (toggleMetronome && thoriumPlayer.bardBigInstrumentRotation == 1.575f)
					{
						SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
				}
				if (thoriumPlayer.bardBigInstrumentMissTimer > 0)
				{
					frame.X = frame.Width * 2;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				break;
			case BardInstrumentType.Wind:
				frame.X = 0;
				if ((double)thoriumPlayer.bardBigInstrumentRotation > 1.575)
				{
					frame.Y = frame.Height * 3;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
					frame.X = frame.Width;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				if ((double)thoriumPlayer.bardBigInstrumentRotation < 1.575)
				{
					frame.Y = frame.Height * 4;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
					frame.X = frame.Width;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				if (thoriumPlayer.bardBigInstrumentMissTimer > 0)
				{
					frame.X = frame.Width * 2;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				if (toggleMetronome)
				{
					if (thoriumPlayer.bardBigInstrumentRotation == 0f)
					{
						val = SoundID.Mech;
						val = ((SoundStyle)(ref val)).WithPitchOffset(-0.75f);
						SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
					if (thoriumPlayer.bardBigInstrumentRotation == 3.15f)
					{
						SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
				}
				break;
			case BardInstrumentType.Brass:
				frame.Y = frame.Height * 5;
				frame.X = 0;
				Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				if ((double)thoriumPlayer.bardBigInstrumentRotation > 1.575)
				{
					frame.X = frame.Width;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				if (toggleMetronome)
				{
					if (thoriumPlayer.bardBigInstrumentRotation == 1.575f && thoriumPlayer.bardBigInstrumentRotationShift)
					{
						val = SoundID.Mech;
						val = ((SoundStyle)(ref val)).WithPitchOffset(-0.75f);
						SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
					if (thoriumPlayer.bardBigInstrumentRotation == 1.575f && !thoriumPlayer.bardBigInstrumentRotationShift)
					{
						SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
				}
				if (thoriumPlayer.bardBigInstrumentMissTimer > 0)
				{
					frame.X = frame.Width * 2;
					Main.spriteBatch.Draw(sheetTexture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				break;
			}
			frame.Y = 0;
			frame.X = 0;
			Main.spriteBatch.Draw(pointerTexture, new Vector2(position.X - 1f, position.Y - 8f), (Rectangle?)null, Color.White, -0.785f + thoriumPlayer.bardBigInstrumentRotation, new Vector2(28f, 28f), 1f, (SpriteEffects)0, 0f);
			frame.Y = frame.Height * Mouse_Frame;
			frame.X = frame.Width * 4;
			Main.spriteBatch.Draw(sheetTexture, new Vector2(position.X, position.Y + 40f), (Rectangle?)frame, Color.White * Mouse_Fade, 0f, origin, 1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
