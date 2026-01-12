using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Events;

namespace UnityEngine.Device
{
	// Token: 0x02000C34 RID: 3124
	public static class Application
	{
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06003BFF RID: 15359 RVA: 0x000B4AD8 File Offset: 0x000B2CD8
		public static string absoluteURL
		{
			get
			{
				return Application.absoluteURL;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06003C00 RID: 15360 RVA: 0x000B4ADF File Offset: 0x000B2CDF
		// (set) Token: 0x06003C01 RID: 15361 RVA: 0x000B4AE6 File Offset: 0x000B2CE6
		public static ThreadPriority backgroundLoadingPriority
		{
			get
			{
				return Application.backgroundLoadingPriority;
			}
			set
			{
				Application.backgroundLoadingPriority = value;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06003C02 RID: 15362 RVA: 0x000B4AEF File Offset: 0x000B2CEF
		public static string buildGUID
		{
			get
			{
				return Application.buildGUID;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06003C03 RID: 15363 RVA: 0x000B4AF6 File Offset: 0x000B2CF6
		public static string cloudProjectId
		{
			get
			{
				return Application.cloudProjectId;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06003C04 RID: 15364 RVA: 0x000B4AFD File Offset: 0x000B2CFD
		public static string companyName
		{
			get
			{
				return Application.companyName;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06003C05 RID: 15365 RVA: 0x000B4B04 File Offset: 0x000B2D04
		public static string consoleLogPath
		{
			get
			{
				return Application.consoleLogPath;
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06003C06 RID: 15366 RVA: 0x000B4B0B File Offset: 0x000B2D0B
		public static string dataPath
		{
			get
			{
				return Application.dataPath;
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06003C07 RID: 15367 RVA: 0x000B4B12 File Offset: 0x000B2D12
		public static bool genuine
		{
			get
			{
				return Application.genuine;
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06003C08 RID: 15368 RVA: 0x000B4B19 File Offset: 0x000B2D19
		public static bool genuineCheckAvailable
		{
			get
			{
				return Application.genuineCheckAvailable;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06003C09 RID: 15369 RVA: 0x000B4B20 File Offset: 0x000B2D20
		public static string identifier
		{
			get
			{
				return Application.identifier;
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06003C0A RID: 15370 RVA: 0x000B4B27 File Offset: 0x000B2D27
		public static string installerName
		{
			get
			{
				return Application.installerName;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06003C0B RID: 15371 RVA: 0x000B4B2E File Offset: 0x000B2D2E
		public static ApplicationInstallMode installMode
		{
			get
			{
				return Application.installMode;
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06003C0C RID: 15372 RVA: 0x000B4B35 File Offset: 0x000B2D35
		public static NetworkReachability internetReachability
		{
			get
			{
				return Application.internetReachability;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x000B4B3C File Offset: 0x000B2D3C
		public static bool isBatchMode
		{
			get
			{
				return Application.isBatchMode;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06003C0E RID: 15374 RVA: 0x000B4B43 File Offset: 0x000B2D43
		public static bool isConsolePlatform
		{
			get
			{
				return Application.isConsolePlatform;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06003C0F RID: 15375 RVA: 0x000B4B4A File Offset: 0x000B2D4A
		public static bool isEditor
		{
			get
			{
				return Application.isEditor;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06003C10 RID: 15376 RVA: 0x000B4B51 File Offset: 0x000B2D51
		public static bool isFocused
		{
			get
			{
				return Application.isFocused;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06003C11 RID: 15377 RVA: 0x000B4B58 File Offset: 0x000B2D58
		public static bool isMobilePlatform
		{
			get
			{
				return Application.isMobilePlatform;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06003C12 RID: 15378 RVA: 0x000B4B5F File Offset: 0x000B2D5F
		public static bool isPlaying
		{
			get
			{
				return Application.isPlaying;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06003C13 RID: 15379 RVA: 0x000B4B66 File Offset: 0x000B2D66
		public static string persistentDataPath
		{
			get
			{
				return Application.persistentDataPath;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06003C14 RID: 15380 RVA: 0x000B4B6D File Offset: 0x000B2D6D
		public static RuntimePlatform platform
		{
			get
			{
				return Application.platform;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06003C15 RID: 15381 RVA: 0x000B4B74 File Offset: 0x000B2D74
		public static string productName
		{
			get
			{
				return Application.productName;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06003C16 RID: 15382 RVA: 0x000B4B7B File Offset: 0x000B2D7B
		// (set) Token: 0x06003C17 RID: 15383 RVA: 0x000B4B82 File Offset: 0x000B2D82
		public static bool runInBackground
		{
			get
			{
				return Application.runInBackground;
			}
			set
			{
				Application.runInBackground = value;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06003C18 RID: 15384 RVA: 0x000B4B8B File Offset: 0x000B2D8B
		public static ApplicationSandboxType sandboxType
		{
			get
			{
				return Application.sandboxType;
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06003C19 RID: 15385 RVA: 0x000B4B92 File Offset: 0x000B2D92
		public static string streamingAssetsPath
		{
			get
			{
				return Application.streamingAssetsPath;
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06003C1A RID: 15386 RVA: 0x000B4B99 File Offset: 0x000B2D99
		public static SystemLanguage systemLanguage
		{
			get
			{
				return Application.systemLanguage;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06003C1B RID: 15387 RVA: 0x000B4BA0 File Offset: 0x000B2DA0
		// (set) Token: 0x06003C1C RID: 15388 RVA: 0x000B4BA7 File Offset: 0x000B2DA7
		public static int targetFrameRate
		{
			get
			{
				return Application.targetFrameRate;
			}
			set
			{
				Application.targetFrameRate = value;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06003C1D RID: 15389 RVA: 0x000B4BB0 File Offset: 0x000B2DB0
		public static string temporaryCachePath
		{
			get
			{
				return Application.temporaryCachePath;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06003C1E RID: 15390 RVA: 0x000B4BB7 File Offset: 0x000B2DB7
		public static string unityVersion
		{
			get
			{
				return Application.unityVersion;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06003C1F RID: 15391 RVA: 0x000B4BBE File Offset: 0x000B2DBE
		public static string version
		{
			get
			{
				return Application.version;
			}
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x000B4BC5 File Offset: 0x000B2DC5
		public static void add_deepLinkActivated(Action<string> value)
		{
			Application.add_deepLinkActivated(value);
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x000B4BCE File Offset: 0x000B2DCE
		public static void remove_deepLinkActivated(Action<string> value)
		{
			Application.remove_deepLinkActivated(value);
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x000B4BD7 File Offset: 0x000B2DD7
		public static void add_focusChanged(Action<bool> value)
		{
			Application.add_focusChanged(value);
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x000B4BE0 File Offset: 0x000B2DE0
		public static void remove_focusChanged(Action<bool> value)
		{
			Application.remove_focusChanged(value);
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x000B4BE9 File Offset: 0x000B2DE9
		public static void add_logMessageReceived(Application.LogCallback value)
		{
			Application.add_logMessageReceived(value);
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x000B4BF2 File Offset: 0x000B2DF2
		public static void remove_logMessageReceived(Application.LogCallback value)
		{
			Application.remove_logMessageReceived(value);
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x000B4BFB File Offset: 0x000B2DFB
		public static void add_logMessageReceivedThreaded(Application.LogCallback value)
		{
			Application.add_logMessageReceivedThreaded(value);
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x000B4C04 File Offset: 0x000B2E04
		public static void remove_logMessageReceivedThreaded(Application.LogCallback value)
		{
			Application.remove_logMessageReceivedThreaded(value);
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x000B4C0D File Offset: 0x000B2E0D
		public static void add_lowMemory(Application.LowMemoryCallback value)
		{
			Application.add_lowMemory(value);
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x000B4C16 File Offset: 0x000B2E16
		public static void remove_lowMemory(Application.LowMemoryCallback value)
		{
			Application.remove_lowMemory(value);
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x000B4C1F File Offset: 0x000B2E1F
		public static void add_onBeforeRender(UnityEngine.Events.UnityAction value)
		{
			Application.add_onBeforeRender(value);
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x000B4C28 File Offset: 0x000B2E28
		public static void remove_onBeforeRender(UnityEngine.Events.UnityAction value)
		{
			Application.remove_onBeforeRender(value);
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x000B4C34 File Offset: 0x000B2E34
		public static bool CanStreamedLevelBeLoaded(int levelIndex)
		{
			return Application.CanStreamedLevelBeLoaded(levelIndex);
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x000B4C4C File Offset: 0x000B2E4C
		public static bool CanStreamedLevelBeLoaded(string levelName)
		{
			return Application.CanStreamedLevelBeLoaded(levelName);
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x000B4C64 File Offset: 0x000B2E64
		public static Il2CppStringArray GetBuildTags()
		{
			return Application.GetBuildTags();
		}

		// Token: 0x06003C2F RID: 15407 RVA: 0x000B4C7C File Offset: 0x000B2E7C
		public static StackTraceLogType GetStackTraceLogType(LogType logType)
		{
			return Application.GetStackTraceLogType(logType);
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x000B4C94 File Offset: 0x000B2E94
		public static bool HasProLicense()
		{
			return Application.HasProLicense();
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x000B4CAC File Offset: 0x000B2EAC
		public static bool HasUserAuthorization(UserAuthorization mode)
		{
			return Application.HasUserAuthorization(mode);
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x000B4CC4 File Offset: 0x000B2EC4
		public static bool IsPlaying(Object obj)
		{
			return Application.IsPlaying(obj);
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x000B4CDC File Offset: 0x000B2EDC
		public static void OpenURL(string url)
		{
			Application.OpenURL(url);
		}

		// Token: 0x06003C34 RID: 15412 RVA: 0x000B4CE6 File Offset: 0x000B2EE6
		public static void Quit()
		{
			Application.Quit();
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x000B4CEF File Offset: 0x000B2EEF
		public static void Quit(int exitCode)
		{
			Application.Quit(exitCode);
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x000B4CFC File Offset: 0x000B2EFC
		public static AsyncOperation RequestUserAuthorization(UserAuthorization mode)
		{
			return Application.RequestUserAuthorization(mode);
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x000B4D14 File Offset: 0x000B2F14
		public static void SetBuildTags(Il2CppStringArray buildTags)
		{
			Application.SetBuildTags(buildTags);
		}

		// Token: 0x06003C38 RID: 15416 RVA: 0x000B4D1E File Offset: 0x000B2F1E
		public static void SetStackTraceLogType(LogType logType, StackTraceLogType stackTraceType)
		{
			Application.SetStackTraceLogType(logType, stackTraceType);
		}

		// Token: 0x06003C39 RID: 15417 RVA: 0x000B4D29 File Offset: 0x000B2F29
		public static void Unload()
		{
			Application.Unload();
		}
	}
}
