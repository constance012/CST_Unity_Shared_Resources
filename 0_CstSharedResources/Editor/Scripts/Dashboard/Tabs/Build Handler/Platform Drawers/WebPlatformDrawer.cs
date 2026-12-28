#if UNITY_WEBGL
using CSTGames.SharedResources.Editor.Dashboard.Interfaces;
using CSTGames.SharedResources.Editor.Dashboard.Tabs.ProjectInfo;
using CSTGames.SharedResources.Editor.Dashboard.Utilities;
using UnityEditor;
using UnityEngine;

namespace CSTGames.SharedResources.Editor.Dashboard.Tabs.BuildHandler
{
	public class WebPlatformDrawer : IBuildPlatformDrawable
	{
		public BuildTarget BuildTarget => BuildTarget.WebGL;
		public string BuildTargetDisplayName => "WebGL";

		private ProjectInfoDataObject _projectInfoData;
		private WebGLCompressionFormat _resourcesCompressionFormat;
		private WebGLTextureSubtarget _textureCompressionFormat;
		private WebGLClientBrowserType _clientBrowserType;
		private UnityEditor.WebGL.WasmCodeOptimization _codeOptimizationType;

		public void Initialize(ProjectInfoDataObject projectInfoData)
		{
			_projectInfoData = projectInfoData;
		}

		public void Draw()
		{
			// Always show the live settings, since they can also be changed from the Player Settings or by switching build profiles.
			LoadCurrentSettings();

			EditorGUI.BeginChangeCheck();

			GUIDrawHelper.EnumPopupWithLabel("Resources Compression Format: ", ref _resourcesCompressionFormat, GUILayout.MinWidth(300f));
			GUIDrawHelper.EnumPopupWithLabel("Texture Compression Format: ", ref _textureCompressionFormat, GUILayout.MinWidth(300f));

			GUILayout.Space(10f);
			GUIDrawHelper.EnumPopupWithLabel("Client Browser Type: ", ref _clientBrowserType, GUILayout.MinWidth(300f));

			GUILayout.Space(10f);
			GUIDrawHelper.EnumPopupWithLabel("Code Optimization Type: ", ref _codeOptimizationType, GUILayout.MinWidth(300f));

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
			return string.Empty;
		}

		private void LoadCurrentSettings()
		{
			_resourcesCompressionFormat = PlayerSettings.WebGL.compressionFormat;

			_textureCompressionFormat = EditorUserBuildSettings.webGLBuildSubtarget;
			_clientBrowserType = EditorUserBuildSettings.webGLClientBrowserType;

			_codeOptimizationType = UnityEditor.WebGL.UserBuildSettings.codeOptimization;
		}

		private void ApplySettings()
		{
			PlayerSettings.WebGL.compressionFormat = _resourcesCompressionFormat;

			EditorUserBuildSettings.webGLBuildSubtarget = _textureCompressionFormat;
			EditorUserBuildSettings.webGLClientBrowserType = _clientBrowserType;

			UnityEditor.WebGL.UserBuildSettings.codeOptimization = _codeOptimizationType;
		}
	}
}
#endif