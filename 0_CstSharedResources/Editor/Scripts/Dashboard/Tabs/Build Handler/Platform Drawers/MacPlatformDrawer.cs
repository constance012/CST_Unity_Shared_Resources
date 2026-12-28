#if UNITY_STANDALONE_OSX
using CSTGames.SharedResources.Editor.Dashboard.Interfaces;
using CSTGames.SharedResources.Editor.Dashboard.Tabs.ProjectInfo;
using CSTGames.SharedResources.Editor.Dashboard.Utilities;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CSTGames.SharedResources.Editor.Dashboard.Tabs.BuildHandler
{
	public class MacPlatformDrawer : IBuildPlatformDrawable
	{
		public BuildTarget BuildTarget => BuildTarget.StandaloneOSX;
		public string BuildTargetDisplayName => "MacOS";

		private ProjectInfoDataObject _projectInfoData;
		private MacBuildArchitecture _buildArchitecture;
		private bool _shouldCreateXcodeProject;

		public void Initialize(ProjectInfoDataObject projectInfoData)
		{
			_projectInfoData = projectInfoData;
		}

		public void Draw()
		{
			// Always show the live settings, since they can also be changed from the Player Settings or by switching build profiles.
			LoadCurrentSettings();

			EditorGUI.BeginChangeCheck();

			GUIDrawHelper.EnumPopupWithLabel("Build Architecture: ", ref _buildArchitecture, GUILayout.MinWidth(300f));

			GUILayout.Space(10f);
			GUIDrawHelper.ToggleWithLabel("Create Xcode Project: ", ref _shouldCreateXcodeProject, GUILayout.MinWidth(300f));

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
			return ".app";
		}

		private void LoadCurrentSettings()
		{
			_buildArchitecture = UnityEditor.OSXStandalone.UserBuildSettings.architecture switch
			{
				OSArchitecture.x64 => MacBuildArchitecture.Intel64Bit,
				OSArchitecture.ARM64 => MacBuildArchitecture.AppleSilicon,
				_ => MacBuildArchitecture.BothIntelAndApple
			};

			_shouldCreateXcodeProject = UnityEditor.OSXStandalone.UserBuildSettings.createXcodeProject;
		}

		private void ApplySettings()
		{
			UnityEditor.OSXStandalone.UserBuildSettings.architecture = GetOsArchitecture();
			UnityEditor.OSXStandalone.UserBuildSettings.createXcodeProject = _shouldCreateXcodeProject;
		}

		private OSArchitecture GetOsArchitecture()
		{
			return _buildArchitecture switch
			{
				MacBuildArchitecture.Intel64Bit => OSArchitecture.x64,
				MacBuildArchitecture.AppleSilicon => OSArchitecture.ARM64,
				MacBuildArchitecture.BothIntelAndApple => OSArchitecture.x64ARM64,
				_ => OSArchitecture.x64ARM64
			};
		}
	}

	public enum MacBuildArchitecture
	{
		Intel64Bit = 0,
		AppleSilicon = 1,
		BothIntelAndApple = 2
	}
}
#endif