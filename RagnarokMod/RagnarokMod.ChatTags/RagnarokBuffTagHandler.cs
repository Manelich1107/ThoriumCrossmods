using System.Collections.Generic;
using CalamityMod;
using CalamityMod.ChatTags;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Buffs;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace RagnarokMod.ChatTags;

public sealed class RagnarokBuffTagHandler : AbstractTagHandler<RagnarokBuffTagHandler>
{
	public sealed class Snippet(int buffId) : TextSnippet("")
	{
		private const float IconSize = 26f;

		private static Dictionary<int, Color> _buffColorOverrides;

		public int BuffId => buffId;

		public bool DrawIcon => true;

		private static Dictionary<int, Color> BuffColorOverrides => _buffColorOverrides ?? (_buffColorOverrides = BuildColorOverrides());

		private static Dictionary<int, Color> BuildColorOverrides()
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			Dictionary<int, Color> d = new Dictionary<int, Color>
			{
				[ModContent.BuffType<AuricSurge>()] = new Color(159, 230, 252),
				[ModContent.BuffType<LeviathanHeartBubble>()] = new Color(46, 139, 87),
				[ModContent.BuffType<LeviathanHeartBubbleCorrupted>()] = new Color(255, 105, 237),
				[ModContent.BuffType<ScytheAirBuff>()] = new Color(180, 230, 255),
				[ModContent.BuffType<ScytheBrimstoneBuff>()] = new Color(255, 80, 30),
				[ModContent.BuffType<ScytheEarthBuff>()] = new Color(79, 55, 39),
				[ModContent.BuffType<ScytheOasisBuff>()] = new Color(80, 210, 150),
				[ModContent.BuffType<ScytheSandBuff>()] = new Color(230, 190, 90),
				[ModContent.BuffType<ScytheWaterBuff>()] = new Color(90, 160, 255),
				[ModContent.BuffType<AntarcticCreativityBuff>()] = new Color(151, 193, 230),
				[ModContent.BuffType<AntarcticReinforcementBuff>()] = new Color(151, 193, 230),
				[ModContent.BuffType<GuardianHealerBeamBuff>()] = new Color(46, 139, 87)
			};
			Mod calamity = default(Mod);
			if (ModLoader.TryGetMod("CalamityMod", ref calamity))
			{
				ModBuff gsInferno = default(ModBuff);
				if (calamity.TryFind<ModBuff>("GodSlayerInferno", ref gsInferno))
				{
					d[gsInferno.Type] = Color.MediumPurple;
				}
				ModBuff daybroken = default(ModBuff);
				if (calamity.TryFind<ModBuff>("Daybroken", ref daybroken))
				{
					d[daybroken.Type] = Color.Gold;
				}
			}
			return d;
		}

		public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default(Vector2), Color color = default(Color), float scale = 1f)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			size = new Vector2(((TextSnippet)this).GetStringLength(FontAssets.MouseText.Value), 26f);
			if (!justCheckingString && (((Color)(ref color)).R != 0 || ((Color)(ref color)).G != 0 || ((Color)(ref color)).B != 0))
			{
				if (DrawIcon)
				{
					if (Main.netMode != 2 && !Main.dedServ)
					{
						Asset<Texture2D> texture = TextureAssets.Buff[BuffId];
						spriteBatch.Draw(texture.Value, new Rectangle((int)position.X, (int)position.Y - 2, 26, 26), (Rectangle?)null, Color.White);
					}
					position.X += 26f;
				}
				Color overrideColor;
				Color buffColor = ((!BuffColorOverrides.TryGetValue(buffId, out overrideColor)) ? CalamityUtils.GetDebuffTooltipNameColor(buffId) : overrideColor);
				string name = (DrawIcon ? " " : "") + Lang.GetBuffName(buffId);
				ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, name, position, buffColor, 0f, Vector2.Zero, new Vector2(scale), -1f, 2f);
			}
			return true;
		}

		public override float GetStringLength(DynamicSpriteFont font)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			float iconSize = ((!DrawIcon) ? 0f : (26f + font.MeasureString(" ").X));
			float size = iconSize + font.MeasureString(Lang.GetBuffName(buffId)).X;
			return size * base.Scale;
		}
	}

	protected override string[] TagNames { get; } = new string[1] { "rbuff" };

	public override TextSnippet Parse(string text, Color baseColor = default(Color), string options = null)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (int.TryParse(text, out var buffId) && buffId >= 0 && buffId < BuffLoader.BuffCount)
		{
			return (TextSnippet)(object)new Snippet(buffId);
		}
		if (BuffID.Search.TryGetId(text, ref buffId))
		{
			return (TextSnippet)(object)new Snippet(buffId);
		}
		return new TextSnippet(text);
	}
}
