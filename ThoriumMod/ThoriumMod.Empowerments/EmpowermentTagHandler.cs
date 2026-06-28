using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using ThoriumMod.Utilities;

namespace ThoriumMod.Empowerments;

public class EmpowermentTagHandler : ITagHandler, ILoadable, IAutoload<AutoloadImpl>
{
	public class EmpowermentSnippet : TextSnippet
	{
		private readonly int width;

		private readonly int height;

		private Empowerment emp;

		private readonly int level;

		private readonly Asset<Texture2D> asset;

		private byte EmpType => emp.EmpowermentType;

		public EmpowermentSnippet(string name, Empowerment emp, int level = 0)
			: base("")
		{
			this.emp = emp;
			this.level = level;
			asset = EmpowermentLoader.OrbTextures[EmpType];
			Texture2D texture = asset.Value;
			width = texture.Width;
			height = texture.Height;
		}

		public override void OnHover()
		{
			string text = ((object)EmpowermentLoader.GetDisplayName(EmpType)).ToString();
			if (level > 0)
			{
				text = EmpowermentLoader.EmpowermentNameLevelText.Format(new object[2]
				{
					text,
					MiscHelper.TenToRoman(level)
				});
			}
			Main.instance.MouseText(text, 0, (byte)0, -1, -1, -1, -1, 0);
		}

		public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default(Vector2), Color color = default(Color), float scale = 1f)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			float num1 = 24f * scale;
			Rectangle r = default(Rectangle);
			if (Main.dedServ)
			{
				size = Utils.Size(r) * scale;
				return true;
			}
			position.Y -= 2f;
			((Rectangle)(ref r))._002Ector(0, 0, width, height);
			if ((float)r.Width * scale > num1 || (float)r.Height * scale > num1)
			{
				scale = ((r.Width <= r.Height) ? (num1 / (float)r.Height) : (num1 / (float)r.Width));
			}
			Vector2 half = default(Vector2);
			((Vector2)(ref half))._002Ector((float)r.Width / 2f * scale);
			if (!justCheckingString && ((Color)(ref color)).R != 0 && ((Color)(ref color)).G != 0 && ((Color)(ref color)).B != 0)
			{
				Color iconColor = Color.White;
				Main.spriteBatch.Draw(asset.Value, position + half + new Vector2(0f, 0f), (Rectangle?)r, iconColor, 0f, Utils.Center(r), scale, (SpriteEffects)0, 0f);
				float textScale = scale * 0.8f;
				string text = MiscHelper.TenToRoman(level);
				float textLength = FontAssets.ItemStack.Value.MeasureString(text).X;
				ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.ItemStack.Value, MiscHelper.TenToRoman(level), position + new Vector2(28f - textLength, 16f) * textScale, color, 0f, Vector2.Zero, new Vector2(textScale), -1f, textScale);
			}
			size = Utils.Size(r) * scale;
			return true;
		}

		public override float GetStringLength(DynamicSpriteFont font)
		{
			return (float)width * base.Scale;
		}
	}

	public static readonly string[] names = new string[2] { "emp", "empowerment" };

	public Mod Mod { get; private set; }

	public void Load(Mod mod)
	{
		Mod = mod;
		ChatManager.Register<EmpowermentTagHandler>(names);
	}

	public void Unload()
	{
		ConcurrentDictionary<string, ITagHandler> _handlers = typeof(ChatManager).GetField("_handlers", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).GetValue(null) as ConcurrentDictionary<string, ITagHandler>;
		string[] array = names;
		foreach (string name in array)
		{
			_handlers.TryRemove(name, out var _);
		}
	}

	public TextSnippet Parse(string text, Color baseColor = default(Color), string options = null)
	{
		int level = 0;
		if (options != null)
		{
			string[] array = options.Split(',');
			foreach (string option in array)
			{
				if (option.StartsWith("l"))
				{
					string text2 = option;
					int.TryParse(text2.Substring(1, text2.Length - 1), out level);
				}
			}
		}
		Empowerment emp = EmpowermentLoader.GetEmpowerment(text);
		if (emp == null)
		{
			emp = EmpowermentLoader.GetEmpowerment<NotImplemented>();
		}
		return (TextSnippet)(object)new EmpowermentSnippet(text, emp, level)
		{
			Text = GenerateTag(text),
			CheckForHover = true,
			DeleteWhole = true
		};
	}

	public static string GenerateTag(byte type, int level)
	{
		return $"[{names[0]}/l{level}:{((ModType)EmpowermentLoader.GetEmpowerment(type)).Name}]";
	}

	public static string GenerateTag(byte type)
	{
		return GenerateTag(((ModType)EmpowermentLoader.GetEmpowerment(type)).Name);
	}

	public static string GenerateTag(string name)
	{
		return $"[{names[0]}:{name}]";
	}
}
