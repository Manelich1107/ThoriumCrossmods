using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Empowerments;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

public class BardEmpowermentBar : InterfaceResource
{
	private class BarSection
	{
		public float fadePercent;

		public float levelPercent;

		public byte type;

		public bool fade;

		public BarSection(byte type)
		{
			this.type = type;
		}
	}

	public const int MAX_BARD_BAR_FADE_TIME = 20;

	private RenderTarget2D BarRenderTarget;

	private List<BarSection> BarSections = new List<BarSection>();

	private float MouseOverFade = 0.6f;

	private Asset<Texture2D> sheetAsset;

	private string MouseOverText;

	private Vector2 BarPosition;

	internal static int BardBarFadeTime { get; private set; }

	internal static bool ShowEmpowermentBar => ThoriumConfigClient.Instance.ShowEmpowermentBar;

	private Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/BardEmpowermentBarSheet", (AssetRequestMode)1));

	public BardEmpowermentBar()
		: base("ThoriumMod: Bard Empowerment Bar", (InterfaceScaleType)1)
	{
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		if (!ShowEmpowermentBar)
		{
			return -1;
		}
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Resource Bars"));
	}

	public override void Update(GameTime gameTime)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		ThoriumPlayer bard = player.GetThoriumPlayer();
		BarPosition = GetStartCoordinates(player);
		Rectangle targetRect = default(Rectangle);
		((Rectangle)(ref targetRect))._002Ector((int)BarPosition.X, (int)BarPosition.Y, Utils.Width(SheetAsset) * 2, Utils.Height(SheetAsset) / 5);
		MouseOverText = "";
		if (((ModPlayer)bard).Player.dead)
		{
			BardBarFadeTime = 0;
			BarSections.Clear();
			MouseOverFade = 0.6f;
		}
		else if (bard.Empowerments.ActiveEmpowerments.Count > 0 || BarSections.Count > 0)
		{
			if (BardBarFadeTime < 20)
			{
				BardBarFadeTime++;
			}
			List<byte> empowerments = new List<byte>(bard.Empowerments.ActiveEmpowerments);
			for (int i = 0; i < BarSections.Count; i++)
			{
				BarSection sect = BarSections[i];
				if (sect.fade)
				{
					sect.fadePercent -= 0.05f;
					if (sect.fadePercent <= 0f)
					{
						BarSections.RemoveAt(i--);
						continue;
					}
				}
				else
				{
					int index = empowerments.IndexOf(sect.type);
					if (index != -1)
					{
						empowerments.RemoveAt(index);
						EmpowermentTimer timer = bard.Empowerments.Timers[sect.type];
						if (sect.fadePercent < 1f)
						{
							sect.fadePercent += 0.05f;
						}
						else
						{
							float level = (float)(int)timer.level / (float)(int)EmpowermentLoader.GetEmpowerment(sect.type).MaxLevel;
							if (level != sect.levelPercent)
							{
								sect.levelPercent = ((level > sect.levelPercent) ? Math.Min(sect.levelPercent + 0.015f, level) : Math.Max(sect.levelPercent - 0.015f, 0f));
							}
						}
					}
					else
					{
						sect.fade = true;
						sect.fadePercent -= 0.05f;
					}
				}
				targetRect.Width += (int)(sect.fadePercent * (float)Utils.Width(SheetAsset));
			}
			empowerments.ForEach(delegate(byte t)
			{
				BarSections.Add(new BarSection(t));
			});
			MouseOverFade = (((Rectangle)(ref targetRect)).Contains(Main.mouseX, Main.mouseY) ? Math.Min(MouseOverFade + 0.05f, 1f) : Math.Max(MouseOverFade - 0.05f, 0.6f));
		}
		else if (BardBarFadeTime > 0)
		{
			BardBarFadeTime--;
		}
		if (ShowEmpowermentBar)
		{
			UpdateRenderTarget(bard);
		}
	}

	public override void OnResolutionChanged(Vector2 newSize)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (ShowEmpowermentBar && !Main.gameMenu)
		{
			InitRenderTarget(newSize);
		}
	}

	private void InitRenderTarget(Vector2 newSize)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		RenderTarget2D barRenderTarget = BarRenderTarget;
		if (barRenderTarget != null)
		{
			((GraphicsResource)barRenderTarget).Dispose();
		}
		BarRenderTarget = new RenderTarget2D(((Game)Main.instance).GraphicsDevice, (int)newSize.X, (int)newSize.Y);
	}

	protected override bool DrawSelf()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (Main.ingameOptionsWindow || Main.inFancyUI || BarRenderTarget == null)
		{
			return true;
		}
		Player player = Main.LocalPlayer;
		float alphaMult = Math.Min((float)BardBarFadeTime / 20f, 1f) * MouseOverFade;
		Main.spriteBatch.Draw((Texture2D)(object)BarRenderTarget, BarPosition, (Rectangle?)null, Color.White * alphaMult, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		if (!Main.mouseText && !player.mouseInterface && MouseOverText != "")
		{
			player.cursorItemIconEnabled = false;
			Main.instance.MouseTextHackZoom(MouseOverText, (string)null);
			Main.mouseText = true;
		}
		return true;
	}

	private void UpdateRenderTarget(ThoriumPlayer bard)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		GraphicsDevice graphicsDevice = ((Game)Main.instance).GraphicsDevice;
		if (BardBarFadeTime == 0 || graphicsDevice == null)
		{
			return;
		}
		if (BarRenderTarget == null)
		{
			InitRenderTarget(new Vector2((float)Main.screenWidth, (float)Main.screenHeight));
		}
		RenderTargetBinding[] bindings = graphicsDevice.GetRenderTargets();
		graphicsDevice.SetRenderTarget(BarRenderTarget);
		graphicsDevice.Clear(Color.Transparent);
		Main.spriteBatch.Begin();
		Texture2D texture = SheetAsset.Value;
		Vector2 position = Vector2.Zero;
		Rectangle frame = Utils.Frame(texture, 1, 5, 0, 0, 0, 0);
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, Color.White);
		position.X += frame.Width;
		for (int i = 0; i < BarSections.Count; i++)
		{
			BarSection sect = BarSections[i];
			EmpowermentTimer timer = bard.Empowerments.Timers[sect.type];
			frame.Width = (int)((float)texture.Width * sect.fadePercent);
			frame.Y = frame.Height * 2;
			frame.X = texture.Width - frame.Width;
			if (timer.percent < 1f || sect.levelPercent < 0.75f || sect.fadePercent < 1f)
			{
				Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, Color.White);
			}
			if (!sect.fade)
			{
				Color color = Color.Gray;
				string text = "not implemented";
				EmpowermentLoader.GetEmpowerment(sect.type).GetCombatText(bard, timer.level, ref text, ref color);
				color *= timer.percent;
				_ = sect.fadePercent;
				_ = 1f;
				if (sect.levelPercent < 0.75f)
				{
					int totalHeight = (int)((float)(frame.Height - 2) * sect.levelPercent / 0.75f);
					int halfHeight = totalHeight - totalHeight / 2;
					if (totalHeight - halfHeight == halfHeight && halfHeight % 2 != 0)
					{
						halfHeight++;
					}
					int height = frame.Height;
					position.Y += height - (totalHeight + 2);
					frame.Y += height;
					totalHeight -= halfHeight;
					if (totalHeight > 0)
					{
						frame.Height = totalHeight;
						Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color);
					}
					position.Y += totalHeight;
					frame.Y += height - halfHeight - 2;
					frame.Height = halfHeight + 2;
					Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color);
					position.Y = 0f;
					frame.Height = height;
				}
				else
				{
					frame.Y += frame.Height;
					Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color);
					float curPercent = (sect.levelPercent - 0.75f) * 4f;
					if (curPercent > 0f)
					{
						frame.Y += frame.Height;
						Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, Color.White * timer.percent * curPercent);
					}
				}
				if (MouseOverText == "")
				{
					Rectangle val = new Rectangle((int)(BarPosition.X + position.X), (int)(BarPosition.Y + position.Y), frame.Width, frame.Height);
					if (((Rectangle)(ref val)).Contains(Main.mouseX, Main.mouseY))
					{
						MouseOverText = EmpowermentLoader.EmpowermentNameLevelText.Format(new object[2]
						{
							EmpowermentLoader.GetDisplayName(sect.type),
							MiscHelper.TenToRoman(timer.level)
						}) + "\n" + text;
						if (timer.oldFade)
						{
							MouseOverText = MouseOverText + "\n" + Lang.LocalizedDuration(new TimeSpan(0, 0, timer.timer / 60), false, false);
						}
					}
				}
			}
			position.X += frame.Width;
		}
		frame = Utils.Frame(texture, 1, 5, 0, 1, 0, 0);
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, Color.White, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		Main.spriteBatch.End();
		graphicsDevice.SetRenderTargets(bindings);
	}

	private Vector2 GetStartCoordinates(Player player)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 start = default(Vector2);
		if (Main.playerInventory)
		{
			if (Main.InReforgeMenu)
			{
				((Vector2)(ref start))._002Ector(32f, 340f);
			}
			else if (((player.chest > -1 && player.chest < 1000) || Main.npcShop > 0) && !Main.recBigList)
			{
				((Vector2)(ref start))._002Ector(128f, 430f);
			}
			else
			{
				((Vector2)(ref start))._002Ector(64f, 268f);
			}
		}
		else
		{
			((Vector2)(ref start))._002Ector(32f, (float)(76 + 50 * ((player.CountBuffs() + 10) / 11)));
		}
		return start;
	}
}
