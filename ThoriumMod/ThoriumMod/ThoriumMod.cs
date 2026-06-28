using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.ModSupport;
using ThoriumMod.Utilities;

namespace ThoriumMod;

public class ThoriumMod : Mod
{
	internal static ThoriumMod mod;

	public ThoriumMod()
	{
		mod = this;
	}

	public override void Load()
	{
		TrackerCustomCurrency.Register();
		ThoriumNetHandler.Load();
		ThoriumCacheHandler.Load();
	}

	public override void Unload()
	{
		PlayerHelper.Unload();
		ThoriumNetHandler.Unload();
		ThoriumCacheHandler.Unload();
		mod = null;
	}

	public override object Call(params object[] args)
	{
		return ModCallHandler.HandleCall(args);
	}

	public override void PostSetupContent()
	{
		ThoriumCacheHandler.SetupCache();
		ScytheItem.PostSetupContent();
	}

	public override void HandlePacket(BinaryReader reader, int whoAmI)
	{
		ThoriumNetHandler.HandlePacket(reader, whoAmI);
	}

	private void LogEmptyProjectileTextures()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (Main.dedServ)
		{
			return;
		}
		List<ModProjectile> emptytex = new List<ModProjectile>();
		List<ModProjectile> emptytexbuthasfile = new List<ModProjectile>();
		Texture2D empty = ModContent.Request<Texture2D>("ThoriumMod/Empty", (AssetRequestMode)2).Value;
		for (int i = ProjectileID.Count; i < ProjectileLoader.ProjectileCount; i++)
		{
			Main.instance.LoadProjectile(i);
			Texture2D tex = TextureAssets.Projectile[i].Value;
			ModProjectile modProj = ProjectileLoader.GetProjectile(i);
			if (tex != empty)
			{
				Color[] buffer = (Color[])(object)new Color[tex.Width * tex.Height];
				tex.GetData<Color>(buffer);
				bool notEmpty = false;
				for (int j = 0; j < buffer.Length; j++)
				{
					if (buffer[j] != Color.Transparent)
					{
						notEmpty = true;
						break;
					}
				}
				if (!notEmpty)
				{
					emptytex.Add(modProj);
				}
			}
			else if (ModContent.HasAsset((((object)modProj).GetType().Namespace + "." + ((ModType)modProj).Name).Replace('.', '/')))
			{
				emptytexbuthasfile.Add(modProj);
			}
		}
		if (emptytex.Count > 0)
		{
			((Mod)this).Logger.Info((object)"Has separate file which is empty: Replace with Texture override:");
			foreach (ModProjectile item in emptytex)
			{
				((Mod)this).Logger.Info((object)item);
			}
			((Mod)this).Logger.Info((object)"#######");
		}
		if (emptytexbuthasfile.Count <= 0)
		{
			return;
		}
		((Mod)this).Logger.Info((object)"Has separate file, but has empty Texture override: Delete file or override:");
		foreach (ModProjectile item2 in emptytexbuthasfile)
		{
			((Mod)this).Logger.Info((object)item2);
		}
		((Mod)this).Logger.Info((object)"#######");
	}
}
