using System.Diagnostics;
using Microsoft.Build.Framework;
using Newtonsoft.Json;
using Solaestas.tModLoader.ModBuilder.ModLoader;
using Task = Microsoft.Build.Utilities.Task;

namespace Solaestas.tModLoader.ModBuilder;

public class GenerateConfig : Task
{
	/// <summary>
	/// Config文件保存的路径
	/// </summary>
	[Required]
	public string ConfigPath { get; set; } = default!;

	/// <summary>
	/// tModLoader游戏本体dll文件的路径
	/// </summary>
	[Required]
	public string DllPath { get; set; } = default!;

	public string? OutputDirectory { get; set; }

	public override bool Execute()
	{
		var identifier = FileVersionInfo.GetVersionInfo(DllPath).ProductVersion!;
		var version = new BuildInfo(identifier, TmlVersoin.Legacy).Channel;
		Log.LogMessage(MessageImportance.High, LogText.DetectVersion, version.ToString());

		var modDirectory = string.IsNullOrEmpty(OutputDirectory) ? Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
			"My Games",
			"Terraria",
			version switch
			{
				TmlVersoin.Legacy => "tModLoader-1.4.3",
				TmlVersoin.Stable => "tModLoader",
				TmlVersoin.Preview => "tModLoader-preview",
				TmlVersoin.Developer => "tModLoader-dev",
				_ => throw new Exception("How to get here?"),
			},
			"Mods") : Path.GetFullPath(OutputDirectory!);

		Directory.CreateDirectory(modDirectory);
		var json = JsonConvert.SerializeObject(new BuildConfig(modDirectory, version, identifier));
		if (!File.Exists(ConfigPath) || File.ReadAllText(ConfigPath) != json)
		{
			File.WriteAllText(ConfigPath, json);
		}

		return true;
	}
}
