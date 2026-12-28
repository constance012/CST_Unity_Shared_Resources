#if UNITY_STANDALONE_WIN
using System;
using CSTGames.SharedResources.Editor.Dashboard.Interfaces;
using CSTGames.SharedResources.Editor.Dashboard.Tabs.ProjectInfo;
using CSTGames.SharedResources.Editor.Dashboard.Utilities;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CSTGames.SharedResources.Editor.Dashboard.Tabs.BuildHandler
{
	public class WindowsPlatformDrawer : IBuildPlatformDrawable
	{
		public BuildTarget BuildTarget => _projectInfoData.TargetPlatform;
		public string BuildTargetDisplayName => "Windows";

		private ProjectInfoDataObject _projectInfoData;
		private WindowsBuildArchitecture _buildArchitecture;
		private bool _shouldCopyPDBFiles;
		private bool _shouldCreatVisualStudioSolution;

		public void Initialize(ProjectInfoDataObject projectInfoData)
		{
			_projectInfoData = projectInfoData;
		}

		public void Draw()
		{
			// Always show the live settings, since they can also be changed from the Player Settings or by switching build profiles.
			LoadCurrentSettings();

			EditorGUI.BeginChangeCheck();

			GUIDrawHelper.EnumPopupWithLabel("Build Architecture: ", ref _buildArchitecture, IsSupportedByTargetPlatform, GUILayout.MinWidth(300f));

			GUILayout.Space(10f);
			GUIDrawHelper.ToggleWithLabel("Copy PDB Files: ", ref _shouldCopyPDBFiles, GUILayout.MinWidth(300f));
			GUIDrawHelper.ToggleWithLabel("Create Visual Studio Solution: ", ref _shouldCreatVisualStudioSolution, GUILayout.MinWidth(300f));

			if (EditorGUI.EndChangeCheck())
			{
				ApplySettings();
			}
		}

		public void SetupBuildParameters(string buildPath)
		{
			// The settings are already applied whenever they're changed in the tab.
		}

		public string GetFileExtension()
		{
			return ".exe";
		}

		/// <summary>
		/// Unity only builds 32-bit players for the StandaloneWindows target, and 64-bit players for the StandaloneWindows64 target.
		/// </summary>
		private bool IsSupportedByTargetPlatform(Enum architecture)
		{
			bool is32BitArchitecture = (WindowsBuildArchitecture)architecture == WindowsBuildArchitecture.Intel32Bit;
			bool is32BitTarget = _projectInfoData.TargetPlatform == BuildTarget.StandaloneWindows;

			return is32BitArchitecture == is32BitTarget;
		}

		private void LoadCurrentSettings()
		{
			_buildArchitecture = UnityEditor.WindowsStandalone.UserBuildSettings.architecture switch
			{
				OSArchitecture.x86 => WindowsBuildArchitecture.Intel32Bit,
				OSArchitecture.ARM64 => WindowsBuildArchitecture.Arm64Bit,
				_ => WindowsBuildArchitecture.Intel64Bit
			};

			_shouldCopyPDBFiles = UnityEditor.WindowsStandalone.UserBuildSettings.copyPDBFiles;
			_shouldCreatVisualStudioSolution = UnityEditor.WindowsStandalone.UserBuildSettings.createSolution;
		}

		private void ApplySettings()
		{
			UnityEditor.WindowsStandalone.UserBuildSettings.architecture = GetOsArchitecture();
			UnityEditor.WindowsStandalone.UserBuildSettings.copyPDBFiles = _shouldCopyPDBFiles;
			UnityEditor.WindowsStandalone.UserBuildSettings.createSolution = _shouldCreatVisualStudioSolution;
		}

		private OSArchitecture GetOsArchitecture()
		{
			return _buildArchitecture switch
			{
				WindowsBuildArchitecture.Intel64Bit => OSArchitecture.x64,
				WindowsBuildArchitecture.Intel32Bit => OSArchitecture.x86,
				WindowsBuildArchitecture.Arm64Bit => OSArchitecture.ARM64,
				_ => OSArchitecture.x64
			};
		}
	}

	public enum WindowsBuildArchitecture
	{
		Intel64Bit = 0,
		Intel32Bit = 1,
		Arm64Bit = 2
	}
}
#endif