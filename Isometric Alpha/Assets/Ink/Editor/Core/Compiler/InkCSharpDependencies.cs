using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ink.Runtime;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Ink.UnityIntegration {
	[Serializable]
	public class InkCSharpReference {
		public string path;
		public string signature;
	}

	/// <summary>
	/// Remembers which C# variables each ink file used when it was last compiled, and recompiles the file when one of them
	/// changes or disappears. Constants are written into the compiled story, so it would otherwise go out of date silently.
	/// </summary>
	public static class InkCSharpDependencies {
		const string savePath = "Library/InkCSharpDependencies.json";

		[Serializable]
		class InkFileReferences {
			public string inkFilePath;
			public List<InkCSharpReference> references = new List<InkCSharpReference>();
		}

		[Serializable]
		class SaveData {
			public List<InkFileReferences> files = new List<InkFileReferences>();
		}

		static SaveData _data;
		static SaveData data {
			get {
				if(_data == null) _data = Load();
				return _data;
			}
		}

		static SaveData Load () {
			if(!File.Exists(savePath)) return new SaveData();
			try {
				return JsonUtility.FromJson<SaveData>(File.ReadAllText(savePath)) ?? new SaveData();
			} catch (Exception e) {
				Debug.LogWarning("Couldn't read "+savePath+", so ink won't be rechecked against C# until it's next compiled. Use Assets > Recompile Ink to fix this. "+e.Message);
				return new SaveData();
			}
		}

		public static void Save () {
			File.WriteAllText(savePath, JsonUtility.ToJson(data, true));
		}

		public static void SetReferences (string inkFilePath, List<InkCSharpReference> references) {
			data.files.RemoveAll(file => file.inkFilePath == inkFilePath);
			if(references.Count > 0)
				data.files.Add(new InkFileReferences { inkFilePath = inkFilePath, references = references });
		}

		// Assets can't be safely compiled until the editor has finished reloading, hence the delay.
		[DidReloadScripts]
		static void OnScriptsReloaded () {
			EditorApplication.delayCall += () => RecompileChangedFiles(Application.isBatchMode);
		}

		public static void RecompileChangedFiles (bool immediate) {
			var filesToCompile = new List<InkFile>();
			foreach(var file in data.files) {
				if(!file.references.Any(NeedsRecompile)) continue;

				// Null if the ink file has since been moved or deleted
				var inkFile = InkLibrary.GetInkFileWithPath(file.inkFilePath);
				if(inkFile == null || inkFile.inkAsset == null || !inkFile.isMaster) continue;
				if(!InkSettings.instance.ShouldCompileInkFileAutomatically(inkFile)) continue;

				if(EditorApplication.isPlaying && InkSettings.instance.delayInPlayMode)
					InkCompiler.AddToPendingCompilationStack(file.inkFilePath);
				else
					filesToCompile.Add(inkFile);
			}
			InkCompiler.CompileInk(filesToCompile.ToArray(), immediate);
		}

		// Missing variables always count, so that their errors are logged again after each reload until they're fixed.
		static bool NeedsRecompile (InkCSharpReference reference) {
			var current = CSharpVariables.Resolve(reference.path);
			return current.kind == CSharpVariables.Kind.Missing || current.signature != reference.signature;
		}

		public static List<string> GetMissingReferences () {
			var missing = new List<string>();
			foreach(var file in data.files) {
				if(!File.Exists(file.inkFilePath)) continue;
				foreach(var reference in file.references) {
					var current = CSharpVariables.Resolve(reference.path);
					if(current.kind == CSharpVariables.Kind.Missing)
						missing.Add(file.inkFilePath+": "+current.error);
				}
			}
			return missing;
		}
	}
}
