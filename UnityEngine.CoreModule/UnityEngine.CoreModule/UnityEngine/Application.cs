using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Globalization;
using Il2CppSystem.Text;
using UnityEngine.Diagnostics;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace UnityEngine
{
	// Token: 0x020000D4 RID: 212
	public class Application : Object
	{
		// Token: 0x060003AB RID: 939 RVA: 0x0000DE34 File Offset: 0x0000C034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 752565, XrefRangeEnd = 752567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Quit(int exitCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exitCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_Quit_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000DE7C File Offset: 0x0000C07C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 752569, RefRangeEnd = 752582, XrefRangeStart = 752567, XrefRangeEnd = 752569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Quit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_Quit_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		public unsafe static bool isPlaying
		{
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 752584, RefRangeEnd = 752659, XrefRangeStart = 752582, XrefRangeEnd = 752584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_isPlaying_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000DEF4 File Offset: 0x0000C0F4
		public unsafe static bool isFocused
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 752661, RefRangeEnd = 752665, XrefRangeStart = 752659, XrefRangeEnd = 752661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_isFocused_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0000DF38 File Offset: 0x0000C138
		public unsafe static string buildGUID
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 752667, RefRangeEnd = 752683, XrefRangeStart = 752665, XrefRangeEnd = 752667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_buildGUID_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0000F300 File Offset: 0x0000D500
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x0000DF74 File Offset: 0x0000C174
		public unsafe static bool runInBackground
		{
			get
			{
				return Application.get_runInBackgroundDelegateField();
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 752685, RefRangeEnd = 752696, XrefRangeStart = 752683, XrefRangeEnd = 752685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_set_runInBackground_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000DFBC File Offset: 0x0000C1BC
		public unsafe static bool isBatchMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 752698, RefRangeEnd = 752699, XrefRangeStart = 752696, XrefRangeEnd = 752698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_isBatchMode_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000E000 File Offset: 0x0000C200
		public unsafe static string dataPath
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 752701, RefRangeEnd = 752717, XrefRangeStart = 752699, XrefRangeEnd = 752701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_dataPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000E03C File Offset: 0x0000C23C
		public unsafe static string streamingAssetsPath
		{
			[CallerCount(135)]
			[CachedScanResults(RefRangeStart = 752719, RefRangeEnd = 752854, XrefRangeStart = 752717, XrefRangeEnd = 752719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_streamingAssetsPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000E078 File Offset: 0x0000C278
		public unsafe static string persistentDataPath
		{
			[CallerCount(145)]
			[CachedScanResults(RefRangeStart = 752856, RefRangeEnd = 753001, XrefRangeStart = 752854, XrefRangeEnd = 752856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_persistentDataPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
		public unsafe static string temporaryCachePath
		{
			[CallerCount(146)]
			[CachedScanResults(RefRangeStart = 753003, RefRangeEnd = 753149, XrefRangeStart = 753001, XrefRangeEnd = 753003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_temporaryCachePath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		public unsafe static string unityVersion
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 753151, RefRangeEnd = 753169, XrefRangeStart = 753149, XrefRangeEnd = 753151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_unityVersion_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000E12C File Offset: 0x0000C32C
		public unsafe static string version
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 753171, RefRangeEnd = 753193, XrefRangeStart = 753169, XrefRangeEnd = 753171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_version_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000E168 File Offset: 0x0000C368
		public unsafe static string installerName
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 753195, RefRangeEnd = 753211, XrefRangeStart = 753193, XrefRangeEnd = 753195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_installerName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000E1A4 File Offset: 0x0000C3A4
		public unsafe static string identifier
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 753213, RefRangeEnd = 753215, XrefRangeStart = 753211, XrefRangeEnd = 753213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_identifier_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000E1E0 File Offset: 0x0000C3E0
		public unsafe static ApplicationInstallMode installMode
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 753217, RefRangeEnd = 753234, XrefRangeStart = 753215, XrefRangeEnd = 753217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_installMode_Public_Static_get_ApplicationInstallMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000E224 File Offset: 0x0000C424
		public unsafe static string productName
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 753236, RefRangeEnd = 753241, XrefRangeStart = 753234, XrefRangeEnd = 753236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_productName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000E260 File Offset: 0x0000C460
		public unsafe static string cloudProjectId
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 753243, RefRangeEnd = 753250, XrefRangeStart = 753241, XrefRangeEnd = 753243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_cloudProjectId_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000E29C File Offset: 0x0000C49C
		[CallerCount(111)]
		[CachedScanResults(RefRangeStart = 753252, RefRangeEnd = 753363, XrefRangeStart = 753250, XrefRangeEnd = 753252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OpenURL(string url)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_OpenURL_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000E2E8 File Offset: 0x0000C4E8
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0000E32C File Offset: 0x0000C52C
		public unsafe static int targetFrameRate
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 753365, RefRangeEnd = 753381, XrefRangeStart = 753363, XrefRangeEnd = 753365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_targetFrameRate_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 753383, RefRangeEnd = 753386, XrefRangeStart = 753381, XrefRangeEnd = 753383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_set_targetFrameRate_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000E374 File Offset: 0x0000C574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 753386, XrefRangeEnd = 753388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLogCallbackDefined(bool defined)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref defined;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_SetLogCallbackDefined_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0000E3BC File Offset: 0x0000C5BC
		public unsafe static bool genuine
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 753390, RefRangeEnd = 753391, XrefRangeStart = 753388, XrefRangeEnd = 753390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_genuine_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000E400 File Offset: 0x0000C600
		public unsafe static bool genuineCheckAvailable
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 753393, RefRangeEnd = 753394, XrefRangeStart = 753391, XrefRangeEnd = 753393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_genuineCheckAvailable_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000E444 File Offset: 0x0000C644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 753394, XrefRangeEnd = 753396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncOperation RequestUserAuthorization(UserAuthorization mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_RequestUserAuthorization_Public_Static_AsyncOperation_UserAuthorization_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr3) : null;
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000E4A0 File Offset: 0x0000C6A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 753398, RefRangeEnd = 753399, XrefRangeStart = 753396, XrefRangeEnd = 753398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasUserAuthorization(UserAuthorization mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_HasUserAuthorization_Public_Static_Boolean_UserAuthorization_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000E4F4 File Offset: 0x0000C6F4
		public unsafe static RuntimePlatform platform
		{
			[CallerCount(606)]
			[CachedScanResults(RefRangeStart = 753401, RefRangeEnd = 754007, XrefRangeStart = 753399, XrefRangeEnd = 753401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_platform_Public_Static_get_RuntimePlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000E538 File Offset: 0x0000C738
		public unsafe static bool isMobilePlatform
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 754010, RefRangeEnd = 754016, XrefRangeStart = 754007, XrefRangeEnd = 754010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_isMobilePlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000E57C File Offset: 0x0000C77C
		public unsafe static SystemLanguage systemLanguage
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 754018, RefRangeEnd = 754035, XrefRangeStart = 754016, XrefRangeEnd = 754018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_systemLanguage_Public_Static_get_SystemLanguage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000E5C0 File Offset: 0x0000C7C0
		public unsafe static NetworkReachability internetReachability
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 754037, RefRangeEnd = 754041, XrefRangeStart = 754035, XrefRangeEnd = 754037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_internetReachability_Public_Static_get_NetworkReachability_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000E604 File Offset: 0x0000C804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754041, XrefRangeEnd = 754043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CallLowMemory()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_CallLowMemory_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000E638 File Offset: 0x0000C838
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 754058, RefRangeEnd = 754077, XrefRangeStart = 754043, XrefRangeEnd = 754058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_logMessageReceivedThreaded(Application.LogCallback value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_add_logMessageReceivedThreaded_Public_Static_add_Void_LogCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000E684 File Offset: 0x0000C884
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 754090, RefRangeEnd = 754107, XrefRangeStart = 754077, XrefRangeEnd = 754090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_logMessageReceivedThreaded(Application.LogCallback value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_remove_logMessageReceivedThreaded_Public_Static_rem_Void_LogCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754107, XrefRangeEnd = 754110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(logString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(stackTrace);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invokedOnMainThread;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_CallLogCallback_Private_Static_Void_String_String_LogType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000E758 File Offset: 0x0000C958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 754117, RefRangeEnd = 754118, XrefRangeStart = 754110, XrefRangeEnd = 754117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_quitting(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_add_quitting_Public_Static_add_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000E7A4 File Offset: 0x0000C9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754118, XrefRangeEnd = 754125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_quitting(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_remove_quitting_Public_Static_rem_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754125, XrefRangeEnd = 754137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_ApplicationWantsToQuit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_Internal_ApplicationWantsToQuit_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000E834 File Offset: 0x0000CA34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754137, XrefRangeEnd = 754139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_ApplicationQuit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_Internal_ApplicationQuit_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000E868 File Offset: 0x0000CA68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754139, XrefRangeEnd = 754141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_ApplicationUnload()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_Internal_ApplicationUnload_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000E89C File Offset: 0x0000CA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754141, XrefRangeEnd = 754145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnBeforeRender()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_InvokeOnBeforeRender_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754145, XrefRangeEnd = 754147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeFocusChanged(bool focus)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref focus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_InvokeFocusChanged_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000E918 File Offset: 0x0000CB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754147, XrefRangeEnd = 754149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeDeepLinkActivated(string url)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_InvokeDeepLinkActivated_Internal_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000E964 File Offset: 0x0000CB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754149, XrefRangeEnd = 754153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadLevel(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_LoadLevel_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000E9B0 File Offset: 0x0000CBB0
		public unsafe static bool isEditor
		{
			[CallerCount(71)]
			[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.NativeMethodInfoPtr_get_isEditor_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000E9F4 File Offset: 0x0000CBF4
		// Note: this type is marked as 'beforefieldinit'.
		static Application()
		{
			Il2CppClassPointerStore<Application>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Application");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Application>.NativeClassPtr);
			Application.NativeFieldInfoPtr_lowMemory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "lowMemory");
			Application.NativeFieldInfoPtr_s_LogCallbackHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "s_LogCallbackHandler");
			Application.NativeFieldInfoPtr_s_LogCallbackHandlerThreaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "s_LogCallbackHandlerThreaded");
			Application.NativeFieldInfoPtr_focusChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "focusChanged");
			Application.NativeFieldInfoPtr_deepLinkActivated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "deepLinkActivated");
			Application.NativeFieldInfoPtr_wantsToQuit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "wantsToQuit");
			Application.NativeFieldInfoPtr_quitting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "quitting");
			Application.NativeFieldInfoPtr_unloading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Application>.NativeClassPtr, "unloading");
			Application.NativeMethodInfoPtr_Quit_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663549);
			Application.NativeMethodInfoPtr_Quit_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663550);
			Application.NativeMethodInfoPtr_get_isPlaying_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663551);
			Application.NativeMethodInfoPtr_get_isFocused_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663552);
			Application.NativeMethodInfoPtr_get_buildGUID_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663553);
			Application.NativeMethodInfoPtr_set_runInBackground_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663554);
			Application.NativeMethodInfoPtr_get_isBatchMode_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663555);
			Application.NativeMethodInfoPtr_get_dataPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663556);
			Application.NativeMethodInfoPtr_get_streamingAssetsPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663557);
			Application.NativeMethodInfoPtr_get_persistentDataPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663558);
			Application.NativeMethodInfoPtr_get_temporaryCachePath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663559);
			Application.NativeMethodInfoPtr_get_unityVersion_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663560);
			Application.NativeMethodInfoPtr_get_version_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663561);
			Application.NativeMethodInfoPtr_get_installerName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663562);
			Application.NativeMethodInfoPtr_get_identifier_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663563);
			Application.NativeMethodInfoPtr_get_installMode_Public_Static_get_ApplicationInstallMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663564);
			Application.NativeMethodInfoPtr_get_productName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663565);
			Application.NativeMethodInfoPtr_get_cloudProjectId_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663566);
			Application.NativeMethodInfoPtr_OpenURL_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663567);
			Application.NativeMethodInfoPtr_get_targetFrameRate_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663568);
			Application.NativeMethodInfoPtr_set_targetFrameRate_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663569);
			Application.NativeMethodInfoPtr_SetLogCallbackDefined_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663570);
			Application.NativeMethodInfoPtr_get_genuine_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663571);
			Application.NativeMethodInfoPtr_get_genuineCheckAvailable_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663572);
			Application.NativeMethodInfoPtr_RequestUserAuthorization_Public_Static_AsyncOperation_UserAuthorization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663573);
			Application.NativeMethodInfoPtr_HasUserAuthorization_Public_Static_Boolean_UserAuthorization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663574);
			Application.NativeMethodInfoPtr_get_platform_Public_Static_get_RuntimePlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663575);
			Application.NativeMethodInfoPtr_get_isMobilePlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663576);
			Application.NativeMethodInfoPtr_get_systemLanguage_Public_Static_get_SystemLanguage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663577);
			Application.NativeMethodInfoPtr_get_internetReachability_Public_Static_get_NetworkReachability_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663578);
			Application.NativeMethodInfoPtr_CallLowMemory_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663579);
			Application.NativeMethodInfoPtr_add_logMessageReceivedThreaded_Public_Static_add_Void_LogCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663580);
			Application.NativeMethodInfoPtr_remove_logMessageReceivedThreaded_Public_Static_rem_Void_LogCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663581);
			Application.NativeMethodInfoPtr_CallLogCallback_Private_Static_Void_String_String_LogType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663582);
			Application.NativeMethodInfoPtr_add_quitting_Public_Static_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663583);
			Application.NativeMethodInfoPtr_remove_quitting_Public_Static_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663584);
			Application.NativeMethodInfoPtr_Internal_ApplicationWantsToQuit_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663585);
			Application.NativeMethodInfoPtr_Internal_ApplicationQuit_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663586);
			Application.NativeMethodInfoPtr_Internal_ApplicationUnload_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663587);
			Application.NativeMethodInfoPtr_InvokeOnBeforeRender_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663588);
			Application.NativeMethodInfoPtr_InvokeFocusChanged_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663589);
			Application.NativeMethodInfoPtr_InvokeDeepLinkActivated_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663590);
			Application.NativeMethodInfoPtr_LoadLevel_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663591);
			Application.NativeMethodInfoPtr_get_isEditor_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application>.NativeClassPtr, 100663592);
			Application.CancelQuitDelegateField = IL2CPP.ResolveICall<Application.CancelQuitDelegate>("UnityEngine.Application::CancelQuit");
			Application.UnloadDelegateField = IL2CPP.ResolveICall<Application.UnloadDelegate>("UnityEngine.Application::Unload");
			Application.get_isLoadingLevelDelegateField = IL2CPP.ResolveICall<Application.get_isLoadingLevelDelegate>("UnityEngine.Application::get_isLoadingLevel");
			Application.CanStreamedLevelBeLoadedDelegateField = IL2CPP.ResolveICall<Application.CanStreamedLevelBeLoadedDelegate>("UnityEngine.Application::CanStreamedLevelBeLoaded");
			Application.IsPlayingDelegateField = IL2CPP.ResolveICall<Application.IsPlayingDelegate>("UnityEngine.Application::IsPlaying");
			Application.GetBuildTagsDelegateField = IL2CPP.ResolveICall<Application.GetBuildTagsDelegate>("UnityEngine.Application::GetBuildTags");
			Application.SetBuildTagsDelegateField = IL2CPP.ResolveICall<Application.SetBuildTagsDelegate>("UnityEngine.Application::SetBuildTags");
			Application.get_runInBackgroundDelegateField = IL2CPP.ResolveICall<Application.get_runInBackgroundDelegate>("UnityEngine.Application::get_runInBackground");
			Application.HasProLicenseDelegateField = IL2CPP.ResolveICall<Application.HasProLicenseDelegate>("UnityEngine.Application::HasProLicense");
			Application.get_isTestRunDelegateField = IL2CPP.ResolveICall<Application.get_isTestRunDelegate>("UnityEngine.Application::get_isTestRun");
			Application.get_isHumanControllingUsDelegateField = IL2CPP.ResolveICall<Application.get_isHumanControllingUsDelegate>("UnityEngine.Application::get_isHumanControllingUs");
			Application.HasARGVDelegateField = IL2CPP.ResolveICall<Application.HasARGVDelegate>("UnityEngine.Application::HasARGV");
			Application.GetValueForARGVDelegateField = IL2CPP.ResolveICall<Application.GetValueForARGVDelegate>("UnityEngine.Application::GetValueForARGV");
			Application.get_absoluteURLDelegateField = IL2CPP.ResolveICall<Application.get_absoluteURLDelegate>("UnityEngine.Application::get_absoluteURL");
			Application.Internal_ExternalCallDelegateField = IL2CPP.ResolveICall<Application.Internal_ExternalCallDelegate>("UnityEngine.Application::Internal_ExternalCall");
			Application.get_unityVersionVerDelegateField = IL2CPP.ResolveICall<Application.get_unityVersionVerDelegate>("UnityEngine.Application::get_unityVersionVer");
			Application.get_unityVersionMajDelegateField = IL2CPP.ResolveICall<Application.get_unityVersionMajDelegate>("UnityEngine.Application::get_unityVersionMaj");
			Application.get_unityVersionMinDelegateField = IL2CPP.ResolveICall<Application.get_unityVersionMinDelegate>("UnityEngine.Application::get_unityVersionMin");
			Application.get_sandboxTypeDelegateField = IL2CPP.ResolveICall<Application.get_sandboxTypeDelegate>("UnityEngine.Application::get_sandboxType");
			Application.get_companyNameDelegateField = IL2CPP.ResolveICall<Application.get_companyNameDelegate>("UnityEngine.Application::get_companyName");
			Application.get_stackTraceLogTypeDelegateField = IL2CPP.ResolveICall<Application.get_stackTraceLogTypeDelegate>("UnityEngine.Application::get_stackTraceLogType");
			Application.set_stackTraceLogTypeDelegateField = IL2CPP.ResolveICall<Application.set_stackTraceLogTypeDelegate>("UnityEngine.Application::set_stackTraceLogType");
			Application.GetStackTraceLogTypeDelegateField = IL2CPP.ResolveICall<Application.GetStackTraceLogTypeDelegate>("UnityEngine.Application::GetStackTraceLogType");
			Application.SetStackTraceLogTypeDelegateField = IL2CPP.ResolveICall<Application.SetStackTraceLogTypeDelegate>("UnityEngine.Application::SetStackTraceLogType");
			Application.get_consoleLogPathDelegateField = IL2CPP.ResolveICall<Application.get_consoleLogPathDelegate>("UnityEngine.Application::get_consoleLogPath");
			Application.get_backgroundLoadingPriorityDelegateField = IL2CPP.ResolveICall<Application.get_backgroundLoadingPriorityDelegate>("UnityEngine.Application::get_backgroundLoadingPriority");
			Application.set_backgroundLoadingPriorityDelegateField = IL2CPP.ResolveICall<Application.set_backgroundLoadingPriorityDelegate>("UnityEngine.Application::set_backgroundLoadingPriority");
			Application.get_submitAnalyticsDelegateField = IL2CPP.ResolveICall<Application.get_submitAnalyticsDelegate>("UnityEngine.Application::get_submitAnalytics");
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Application(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000EFD8 File Offset: 0x0000D1D8
		// (set) Token: 0x060003DA RID: 986 RVA: 0x0000F003 File Offset: 0x0000D203
		public unsafe static Application.LowMemoryCallback lowMemory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_lowMemory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Application.LowMemoryCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_lowMemory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000F018 File Offset: 0x0000D218
		// (set) Token: 0x060003DC RID: 988 RVA: 0x0000F043 File Offset: 0x0000D243
		public unsafe static Application.LogCallback s_LogCallbackHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_s_LogCallbackHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Application.LogCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_s_LogCallbackHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000F058 File Offset: 0x0000D258
		// (set) Token: 0x060003DE RID: 990 RVA: 0x0000F083 File Offset: 0x0000D283
		public unsafe static Application.LogCallback s_LogCallbackHandlerThreaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_s_LogCallbackHandlerThreaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Application.LogCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_s_LogCallbackHandlerThreaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0000F098 File Offset: 0x0000D298
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0000F0C3 File Offset: 0x0000D2C3
		public unsafe static Action<bool> focusChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_focusChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_focusChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x0000F103 File Offset: 0x0000D303
		public unsafe static Action<string> deepLinkActivated
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_deepLinkActivated, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_deepLinkActivated, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000F118 File Offset: 0x0000D318
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000F143 File Offset: 0x0000D343
		public unsafe static Func<bool> wantsToQuit
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_wantsToQuit, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_wantsToQuit, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000F158 File Offset: 0x0000D358
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0000F183 File Offset: 0x0000D383
		public unsafe static Action quitting
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_quitting, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_quitting, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000F198 File Offset: 0x0000D398
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x0000F1C3 File Offset: 0x0000D3C3
		public unsafe static Action unloading
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Application.NativeFieldInfoPtr_unloading, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Application.NativeFieldInfoPtr_unloading, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000F1D8 File Offset: 0x0000D3D8
		public static void CancelQuit()
		{
			Application.CancelQuitDelegateField();
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
		public static void Unload()
		{
			Application.UnloadDelegateField();
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
		public static bool isLoadingLevel
		{
			get
			{
				return Application.get_isLoadingLevelDelegateField();
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000F1FC File Offset: 0x0000D3FC
		public static float GetStreamProgressForLevel(int levelIndex)
		{
			bool flag = levelIndex >= 0 && levelIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000F230 File Offset: 0x0000D430
		public static float GetStreamProgressForLevel(string levelName)
		{
			return 1f;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000F248 File Offset: 0x0000D448
		public static int streamedBytes
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000F25C File Offset: 0x0000D45C
		public static bool webSecurityEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000F270 File Offset: 0x0000D470
		public static bool CanStreamedLevelBeLoaded(int levelIndex)
		{
			return levelIndex >= 0 && levelIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000F291 File Offset: 0x0000D491
		public static bool CanStreamedLevelBeLoaded(string levelName)
		{
			return Application.CanStreamedLevelBeLoadedDelegateField(IL2CPP.ManagedStringToIl2Cpp(levelName));
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000F2A6 File Offset: 0x0000D4A6
		public static bool IsPlaying(Object obj)
		{
			return Application.IsPlayingDelegateField(IL2CPP.Il2CppObjectBaseToPtr(obj));
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000F2BC File Offset: 0x0000D4BC
		public static Il2CppStringArray GetBuildTags()
		{
			IntPtr intPtr = Application.GetBuildTagsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000F2EB File Offset: 0x0000D4EB
		public static void SetBuildTags(Il2CppStringArray buildTags)
		{
			Application.SetBuildTagsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buildTags));
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000F30C File Offset: 0x0000D50C
		public static bool HasProLicense()
		{
			return Application.HasProLicenseDelegateField();
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0000F318 File Offset: 0x0000D518
		public static bool isTestRun
		{
			get
			{
				return Application.get_isTestRunDelegateField();
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0000F324 File Offset: 0x0000D524
		public static bool isHumanControllingUs
		{
			get
			{
				return Application.get_isHumanControllingUsDelegateField();
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000F330 File Offset: 0x0000D530
		public static bool HasARGV(string name)
		{
			return Application.HasARGVDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000F348 File Offset: 0x0000D548
		public static string GetValueForARGV(string name)
		{
			IntPtr intPtr = Application.GetValueForARGVDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000F378 File Offset: 0x0000D578
		public static string absoluteURL
		{
			get
			{
				IntPtr intPtr = Application.get_absoluteURLDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000F39C File Offset: 0x0000D59C
		public static void ExternalEval(string script)
		{
			bool flag = script.Length > 0 && script.get_Chars(script.Length - 1) != ';';
			if (flag)
			{
				script += ";";
			}
			Application.Internal_ExternalCall(script);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000F3E3 File Offset: 0x0000D5E3
		public static void Internal_ExternalCall(string script)
		{
			Application.Internal_ExternalCallDelegateField(IL2CPP.ManagedStringToIl2Cpp(script));
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000F3F8 File Offset: 0x0000D5F8
		public static int unityVersionVer
		{
			get
			{
				return Application.get_unityVersionVerDelegateField();
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000F404 File Offset: 0x0000D604
		public static int unityVersionMaj
		{
			get
			{
				return Application.get_unityVersionMajDelegateField();
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000F410 File Offset: 0x0000D610
		public static int unityVersionMin
		{
			get
			{
				return Application.get_unityVersionMinDelegateField();
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000F41C File Offset: 0x0000D61C
		public static ApplicationSandboxType sandboxType
		{
			get
			{
				return Application.get_sandboxTypeDelegateField();
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000F428 File Offset: 0x0000D628
		public static string companyName
		{
			get
			{
				IntPtr intPtr = Application.get_companyNameDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000F44C File Offset: 0x0000D64C
		public static void ForceCrash(int mode)
		{
			UnityEngine.Diagnostics.Utils.ForceCrash((UnityEngine.Diagnostics.ForcedCrashCategory)mode);
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000F456 File Offset: 0x0000D656
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x0000F462 File Offset: 0x0000D662
		public static StackTraceLogType stackTraceLogType
		{
			get
			{
				return Application.get_stackTraceLogTypeDelegateField();
			}
			set
			{
				Application.set_stackTraceLogTypeDelegateField(value);
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000F472 File Offset: 0x0000D672
		public static StackTraceLogType GetStackTraceLogType(LogType logType)
		{
			return Application.GetStackTraceLogTypeDelegateField(logType);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000F482 File Offset: 0x0000D682
		public static void SetStackTraceLogType(LogType logType, StackTraceLogType stackTraceType)
		{
			Application.SetStackTraceLogTypeDelegateField(logType, stackTraceType);
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000F498 File Offset: 0x0000D698
		public static string consoleLogPath
		{
			get
			{
				IntPtr intPtr = Application.get_consoleLogPathDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000F4BC File Offset: 0x0000D6BC
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000F4C8 File Offset: 0x0000D6C8
		public static ThreadPriority backgroundLoadingPriority
		{
			get
			{
				return Application.get_backgroundLoadingPriorityDelegateField();
			}
			set
			{
				Application.set_backgroundLoadingPriorityDelegateField(value);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000F4D8 File Offset: 0x0000D6D8
		public static bool submitAnalytics
		{
			get
			{
				return Application.get_submitAnalyticsDelegateField();
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		public static bool isShowingSplashScreen
		{
			get
			{
				return !UnityEngine.Rendering.SplashScreen.isFinished;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000F500 File Offset: 0x0000D700
		public static bool isConsolePlatform
		{
			get
			{
				RuntimePlatform platform = Application.platform;
				return platform == RuntimePlatform.GameCoreXboxOne || platform == RuntimePlatform.GameCoreXboxSeries || platform == RuntimePlatform.PS4 || platform == RuntimePlatform.PS5 || platform == RuntimePlatform.Switch || platform == RuntimePlatform.XboxOne;
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_lowMemory(Application.LowMemoryCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_lowMemory(Application.LowMemoryCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000F539 File Offset: 0x0000D739
		public static void add_logMessageReceived(Application.LogCallback value)
		{
			Application.s_LogCallbackHandler = Delegate.Combine(Application.s_LogCallbackHandler, value).Cast<Application.LogCallback>();
			Application.SetLogCallbackDefined(true);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000F558 File Offset: 0x0000D758
		public static void remove_logMessageReceived(Application.LogCallback value)
		{
			Application.s_LogCallbackHandler = Delegate.Remove(Application.s_LogCallbackHandler, value).Cast<Application.LogCallback>();
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void InvokeOnAdvertisingIdentifierCallback(string advertisingId, bool trackingEnabled)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000F570 File Offset: 0x0000D770
		public static string ObjectToJSString(Object o)
		{
			bool flag = o == null;
			string text;
			if (flag)
			{
				text = "null";
			}
			else
			{
				bool flag2 = o.TryCast<string>() != null;
				if (flag2)
				{
					string text2 = o.ToString().Replace("\\", "\\\\");
					text2 = text2.Replace("\"", "\\\"");
					text2 = text2.Replace("\n", "\\n");
					text2 = text2.Replace("\r", "\\r");
					text2 = text2.Replace("\0", "");
					text2 = text2.Replace("\u2028", "");
					text2 = text2.Replace("\u2029", "");
					text = "\"" + text2 + "\"";
				}
				else
				{
					bool flag3 = o is int || o is short || o is uint || o is ushort || o is byte;
					if (flag3)
					{
						text = o.ToString();
					}
					else
					{
						bool flag4 = o is float;
						if (flag4)
						{
							NumberFormatInfo numberFormat = CultureInfo.InvariantCulture.NumberFormat;
							text = ((float)o).ToString(numberFormat);
						}
						else
						{
							bool flag5 = o is double;
							if (flag5)
							{
								NumberFormatInfo numberFormat2 = CultureInfo.InvariantCulture.NumberFormat;
								text = ((double)o).ToString(numberFormat2);
							}
							else
							{
								bool flag6 = o is char;
								if (flag6)
								{
									bool flag7 = (char)o == '"';
									if (flag7)
									{
										text = "\"\\\"\"";
									}
									else
									{
										text = "\"" + o.ToString() + "\"";
									}
								}
								else
								{
									bool flag8 = o.TryCast<IList>() != null;
									if (flag8)
									{
										IList list = o.Cast<IList>();
										StringBuilder stringBuilder = new StringBuilder();
										stringBuilder.Append("new Array(");
										int count = list.Count;
										for (int i = 0; i < count; i++)
										{
											bool flag9 = i != 0;
											if (flag9)
											{
												stringBuilder.Append(", ");
											}
											stringBuilder.Append(Application.ObjectToJSString(list[i]));
										}
										stringBuilder.Append(")");
										text = stringBuilder.ToString();
									}
									else
									{
										text = Application.ObjectToJSString(o.ToString());
									}
								}
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000F7C6 File Offset: 0x0000D9C6
		public static void ExternalCall(string functionName, Il2CppReferenceArray<Object> args)
		{
			Application.Internal_ExternalCall(Application.BuildInvocationForArguments(functionName, args));
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000F7D6 File Offset: 0x0000D9D6
		public static void ExternalCall(string functionName, params Object[] args)
		{
			Application.ExternalCall(functionName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000F7EC File Offset: 0x0000D9EC
		public static string BuildInvocationForArguments(string functionName, Il2CppReferenceArray<Object> args)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(functionName);
			stringBuilder.Append('(');
			int num = args.Length;
			for (int i = 0; i < num; i++)
			{
				bool flag = i != 0;
				if (flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(Application.ObjectToJSString(args[i]));
			}
			stringBuilder.Append(')');
			stringBuilder.Append(';');
			return stringBuilder.ToString();
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000F86A File Offset: 0x0000DA6A
		public static string BuildInvocationForArguments(string functionName, params Object[] args)
		{
			return Application.BuildInvocationForArguments(functionName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000F880 File Offset: 0x0000DA80
		public static bool isPlayer
		{
			get
			{
				return !Application.isEditor;
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000F89C File Offset: 0x0000DA9C
		public static void DontDestroyOnLoad(Object o)
		{
			bool flag = o != null;
			if (flag)
			{
				Object.DontDestroyOnLoad(o);
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public static void CaptureScreenshot(string filename, int superSize)
		{
			throw new NotSupportedException("Application.CaptureScreenshot is obsolete. Use ScreenCapture.CaptureScreenshot instead.");
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public static void CaptureScreenshot(string filename)
		{
			throw new NotSupportedException("Application.CaptureScreenshot is obsolete. Use ScreenCapture.CaptureScreenshot instead.");
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000F8C9 File Offset: 0x0000DAC9
		public static void add_onBeforeRender(UnityEngine.Events.UnityAction value)
		{
			BeforeRenderHelper.RegisterCallback(value);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000F8D3 File Offset: 0x0000DAD3
		public static void remove_onBeforeRender(UnityEngine.Events.UnityAction value)
		{
			BeforeRenderHelper.UnregisterCallback(value);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_focusChanged(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_focusChanged(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_deepLinkActivated(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_deepLinkActivated(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000F8DD File Offset: 0x0000DADD
		public static void RegisterLogCallback(Application.LogCallback handler)
		{
			Application.RegisterLogCallback(handler, false);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000F8E8 File Offset: 0x0000DAE8
		public static void RegisterLogCallbackThreaded(Application.LogCallback handler)
		{
			Application.RegisterLogCallback(handler, true);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void RegisterLogCallback(Application.LogCallback handler, bool threaded)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000F8F4 File Offset: 0x0000DAF4
		public static int levelCount
		{
			get
			{
				return UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0000F90C File Offset: 0x0000DB0C
		public static int loadedLevel
		{
			get
			{
				return UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000F92C File Offset: 0x0000DB2C
		public static string loadedLevelName
		{
			get
			{
				return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000F94B File Offset: 0x0000DB4B
		public static void LoadLevel(int index)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(index, UnityEngine.SceneManagement.LoadSceneMode.Single);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000F956 File Offset: 0x0000DB56
		public static void LoadLevelAdditive(int index)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(index, UnityEngine.SceneManagement.LoadSceneMode.Additive);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000F961 File Offset: 0x0000DB61
		public static void LoadLevelAdditive(string name)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(name, UnityEngine.SceneManagement.LoadSceneMode.Additive);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000F96C File Offset: 0x0000DB6C
		public static AsyncOperation LoadLevelAsync(int index)
		{
			return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(index, UnityEngine.SceneManagement.LoadSceneMode.Single);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000F988 File Offset: 0x0000DB88
		public static AsyncOperation LoadLevelAsync(string levelName)
		{
			return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(levelName, UnityEngine.SceneManagement.LoadSceneMode.Single);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000F9A4 File Offset: 0x0000DBA4
		public static AsyncOperation LoadLevelAdditiveAsync(int index)
		{
			return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(index, UnityEngine.SceneManagement.LoadSceneMode.Additive);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000F9C0 File Offset: 0x0000DBC0
		public static AsyncOperation LoadLevelAdditiveAsync(string levelName)
		{
			return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(levelName, UnityEngine.SceneManagement.LoadSceneMode.Additive);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000F9DC File Offset: 0x0000DBDC
		public static bool UnloadLevel(int index)
		{
			return UnityEngine.SceneManagement.SceneManager.UnloadScene(index);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000F9F4 File Offset: 0x0000DBF4
		public static bool UnloadLevel(string scenePath)
		{
			return UnityEngine.SceneManagement.SceneManager.UnloadScene(scenePath);
		}

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeFieldInfoPtr_lowMemory;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeFieldInfoPtr_s_LogCallbackHandler;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeFieldInfoPtr_s_LogCallbackHandlerThreaded;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeFieldInfoPtr_focusChanged;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeFieldInfoPtr_deepLinkActivated;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeFieldInfoPtr_wantsToQuit;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeFieldInfoPtr_quitting;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeFieldInfoPtr_unloading;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_Quit_Public_Static_Void_Int32_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_Quit_Public_Static_Void_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlaying_Public_Static_get_Boolean_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_get_isFocused_Public_Static_get_Boolean_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_get_buildGUID_Public_Static_get_String_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_set_runInBackground_Public_Static_set_Void_Boolean_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_get_isBatchMode_Public_Static_get_Boolean_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_get_dataPath_Public_Static_get_String_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_get_streamingAssetsPath_Public_Static_get_String_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_get_persistentDataPath_Public_Static_get_String_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_get_temporaryCachePath_Public_Static_get_String_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_get_unityVersion_Public_Static_get_String_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Public_Static_get_String_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_get_installerName_Public_Static_get_String_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_get_identifier_Public_Static_get_String_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_get_installMode_Public_Static_get_ApplicationInstallMode_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_get_productName_Public_Static_get_String_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_get_cloudProjectId_Public_Static_get_String_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_OpenURL_Public_Static_Void_String_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_get_targetFrameRate_Public_Static_get_Int32_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_set_targetFrameRate_Public_Static_set_Void_Int32_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_SetLogCallbackDefined_Private_Static_Void_Boolean_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_get_genuine_Public_Static_get_Boolean_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_get_genuineCheckAvailable_Public_Static_get_Boolean_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_RequestUserAuthorization_Public_Static_AsyncOperation_UserAuthorization_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_HasUserAuthorization_Public_Static_Boolean_UserAuthorization_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_get_platform_Public_Static_get_RuntimePlatform_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_get_isMobilePlatform_Public_Static_get_Boolean_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr_get_systemLanguage_Public_Static_get_SystemLanguage_0;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeMethodInfoPtr_get_internetReachability_Public_Static_get_NetworkReachability_0;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr_CallLowMemory_Internal_Static_Void_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_add_logMessageReceivedThreaded_Public_Static_add_Void_LogCallback_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_remove_logMessageReceivedThreaded_Public_Static_rem_Void_LogCallback_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_CallLogCallback_Private_Static_Void_String_String_LogType_Boolean_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_add_quitting_Public_Static_add_Void_Action_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_remove_quitting_Public_Static_rem_Void_Action_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_Internal_ApplicationWantsToQuit_Private_Static_Boolean_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_Internal_ApplicationQuit_Private_Static_Void_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_Internal_ApplicationUnload_Private_Static_Void_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnBeforeRender_Internal_Static_Void_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_InvokeFocusChanged_Internal_Static_Void_Boolean_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_InvokeDeepLinkActivated_Internal_Static_Void_String_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_LoadLevel_Public_Static_Void_String_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_get_isEditor_Public_Static_get_Boolean_0;

		// Token: 0x040002F7 RID: 759
		private static readonly Application.CancelQuitDelegate CancelQuitDelegateField;

		// Token: 0x040002F8 RID: 760
		private static readonly Application.UnloadDelegate UnloadDelegateField;

		// Token: 0x040002F9 RID: 761
		private static readonly Application.get_isLoadingLevelDelegate get_isLoadingLevelDelegateField;

		// Token: 0x040002FA RID: 762
		private static readonly Application.CanStreamedLevelBeLoadedDelegate CanStreamedLevelBeLoadedDelegateField;

		// Token: 0x040002FB RID: 763
		private static readonly Application.IsPlayingDelegate IsPlayingDelegateField;

		// Token: 0x040002FC RID: 764
		private static readonly Application.GetBuildTagsDelegate GetBuildTagsDelegateField;

		// Token: 0x040002FD RID: 765
		private static readonly Application.SetBuildTagsDelegate SetBuildTagsDelegateField;

		// Token: 0x040002FE RID: 766
		private static readonly Application.get_runInBackgroundDelegate get_runInBackgroundDelegateField;

		// Token: 0x040002FF RID: 767
		private static readonly Application.HasProLicenseDelegate HasProLicenseDelegateField;

		// Token: 0x04000300 RID: 768
		private static readonly Application.get_isTestRunDelegate get_isTestRunDelegateField;

		// Token: 0x04000301 RID: 769
		private static readonly Application.get_isHumanControllingUsDelegate get_isHumanControllingUsDelegateField;

		// Token: 0x04000302 RID: 770
		private static readonly Application.HasARGVDelegate HasARGVDelegateField;

		// Token: 0x04000303 RID: 771
		private static readonly Application.GetValueForARGVDelegate GetValueForARGVDelegateField;

		// Token: 0x04000304 RID: 772
		private static readonly Application.get_absoluteURLDelegate get_absoluteURLDelegateField;

		// Token: 0x04000305 RID: 773
		private static readonly Application.Internal_ExternalCallDelegate Internal_ExternalCallDelegateField;

		// Token: 0x04000306 RID: 774
		private static readonly Application.get_unityVersionVerDelegate get_unityVersionVerDelegateField;

		// Token: 0x04000307 RID: 775
		private static readonly Application.get_unityVersionMajDelegate get_unityVersionMajDelegateField;

		// Token: 0x04000308 RID: 776
		private static readonly Application.get_unityVersionMinDelegate get_unityVersionMinDelegateField;

		// Token: 0x04000309 RID: 777
		private static readonly Application.get_sandboxTypeDelegate get_sandboxTypeDelegateField;

		// Token: 0x0400030A RID: 778
		private static readonly Application.get_companyNameDelegate get_companyNameDelegateField;

		// Token: 0x0400030B RID: 779
		private static readonly Application.get_stackTraceLogTypeDelegate get_stackTraceLogTypeDelegateField;

		// Token: 0x0400030C RID: 780
		private static readonly Application.set_stackTraceLogTypeDelegate set_stackTraceLogTypeDelegateField;

		// Token: 0x0400030D RID: 781
		private static readonly Application.GetStackTraceLogTypeDelegate GetStackTraceLogTypeDelegateField;

		// Token: 0x0400030E RID: 782
		private static readonly Application.SetStackTraceLogTypeDelegate SetStackTraceLogTypeDelegateField;

		// Token: 0x0400030F RID: 783
		private static readonly Application.get_consoleLogPathDelegate get_consoleLogPathDelegateField;

		// Token: 0x04000310 RID: 784
		private static readonly Application.get_backgroundLoadingPriorityDelegate get_backgroundLoadingPriorityDelegateField;

		// Token: 0x04000311 RID: 785
		private static readonly Application.set_backgroundLoadingPriorityDelegate set_backgroundLoadingPriorityDelegateField;

		// Token: 0x04000312 RID: 786
		private static readonly Application.get_submitAnalyticsDelegate get_submitAnalyticsDelegateField;

		// Token: 0x020000D5 RID: 213
		public sealed class LowMemoryCallback : MulticastDelegate
		{
			// Token: 0x06000431 RID: 1073 RVA: 0x0000FA0C File Offset: 0x0000DC0C
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LowMemoryCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Application.LowMemoryCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.LowMemoryCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000432 RID: 1074 RVA: 0x0000FA84 File Offset: 0x0000DC84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.LowMemoryCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000433 RID: 1075 RVA: 0x0000FAC6 File Offset: 0x0000DCC6
			// Note: this type is marked as 'beforefieldinit'.
			static LowMemoryCallback()
			{
				Il2CppClassPointerStore<Application.LowMemoryCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Application>.NativeClassPtr, "LowMemoryCallback");
				Application.LowMemoryCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application.LowMemoryCallback>.NativeClassPtr, 100663593);
				Application.LowMemoryCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application.LowMemoryCallback>.NativeClassPtr, 100663594);
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x00004D24 File Offset: 0x00002F24
			public LowMemoryCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000435 RID: 1077 RVA: 0x0000FB04 File Offset: 0x0000DD04
			public static implicit operator Application.LowMemoryCallback(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<Application.LowMemoryCallback>(A_0);
			}

			// Token: 0x06000436 RID: 1078 RVA: 0x0000FB0C File Offset: 0x0000DD0C
			public static Application.LowMemoryCallback operator +(Application.LowMemoryCallback A_0, Application.LowMemoryCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Application.LowMemoryCallback>();
			}

			// Token: 0x06000437 RID: 1079 RVA: 0x0000FB1A File Offset: 0x0000DD1A
			public static Application.LowMemoryCallback operator -(Application.LowMemoryCallback A_0, Application.LowMemoryCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Application.LowMemoryCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000313 RID: 787
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000314 RID: 788
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x020000D6 RID: 214
		public sealed class LogCallback : MulticastDelegate
		{
			// Token: 0x06000438 RID: 1080 RVA: 0x0000FB2C File Offset: 0x0000DD2C
			[CallerCount(36)]
			[CachedScanResults(RefRangeStart = 752529, RefRangeEnd = 752565, XrefRangeStart = 752522, XrefRangeEnd = 752529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LogCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Application.LogCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.LogCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000439 RID: 1081 RVA: 0x0000FBA4 File Offset: 0x0000DDA4
			[CallerCount(0)]
			public unsafe void Invoke(string condition, string stackTrace, LogType type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(condition);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(stackTrace);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Application.LogCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_String_LogType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600043A RID: 1082 RVA: 0x0000FC28 File Offset: 0x0000DE28
			// Note: this type is marked as 'beforefieldinit'.
			static LogCallback()
			{
				Il2CppClassPointerStore<Application.LogCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Application>.NativeClassPtr, "LogCallback");
				Application.LogCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application.LogCallback>.NativeClassPtr, 100663595);
				Application.LogCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_String_LogType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Application.LogCallback>.NativeClassPtr, 100663596);
			}

			// Token: 0x0600043B RID: 1083 RVA: 0x00004D24 File Offset: 0x00002F24
			public LogCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600043C RID: 1084 RVA: 0x0000FC66 File Offset: 0x0000DE66
			public static implicit operator Application.LogCallback(Action<string, string, LogType> A_0)
			{
				return DelegateSupport.ConvertDelegate<Application.LogCallback>(A_0);
			}

			// Token: 0x0600043D RID: 1085 RVA: 0x0000FC6E File Offset: 0x0000DE6E
			public static Application.LogCallback operator +(Application.LogCallback A_0, Application.LogCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Application.LogCallback>();
			}

			// Token: 0x0600043E RID: 1086 RVA: 0x0000FC7C File Offset: 0x0000DE7C
			public static Application.LogCallback operator -(Application.LogCallback A_0, Application.LogCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Application.LogCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000316 RID: 790
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_String_LogType_0;
		}

		// Token: 0x020000D7 RID: 215
		// (Invoke) Token: 0x06000440 RID: 1088
		private delegate void CancelQuitDelegate();

		// Token: 0x020000D8 RID: 216
		// (Invoke) Token: 0x06000442 RID: 1090
		private delegate void UnloadDelegate();

		// Token: 0x020000D9 RID: 217
		// (Invoke) Token: 0x06000444 RID: 1092
		private delegate bool get_isLoadingLevelDelegate();

		// Token: 0x020000DA RID: 218
		// (Invoke) Token: 0x06000446 RID: 1094
		private delegate bool CanStreamedLevelBeLoadedDelegate(IntPtr levelName);

		// Token: 0x020000DB RID: 219
		// (Invoke) Token: 0x06000448 RID: 1096
		private delegate bool IsPlayingDelegate(IntPtr obj);

		// Token: 0x020000DC RID: 220
		// (Invoke) Token: 0x0600044A RID: 1098
		private delegate IntPtr GetBuildTagsDelegate();

		// Token: 0x020000DD RID: 221
		// (Invoke) Token: 0x0600044C RID: 1100
		private delegate void SetBuildTagsDelegate(IntPtr buildTags);

		// Token: 0x020000DE RID: 222
		// (Invoke) Token: 0x0600044E RID: 1102
		private delegate bool get_runInBackgroundDelegate();

		// Token: 0x020000DF RID: 223
		// (Invoke) Token: 0x06000450 RID: 1104
		private delegate bool HasProLicenseDelegate();

		// Token: 0x020000E0 RID: 224
		// (Invoke) Token: 0x06000452 RID: 1106
		private delegate bool get_isTestRunDelegate();

		// Token: 0x020000E1 RID: 225
		// (Invoke) Token: 0x06000454 RID: 1108
		private delegate bool get_isHumanControllingUsDelegate();

		// Token: 0x020000E2 RID: 226
		// (Invoke) Token: 0x06000456 RID: 1110
		private delegate bool HasARGVDelegate(IntPtr name);

		// Token: 0x020000E3 RID: 227
		// (Invoke) Token: 0x06000458 RID: 1112
		private delegate IntPtr GetValueForARGVDelegate(IntPtr name);

		// Token: 0x020000E4 RID: 228
		// (Invoke) Token: 0x0600045A RID: 1114
		private delegate IntPtr get_absoluteURLDelegate();

		// Token: 0x020000E5 RID: 229
		// (Invoke) Token: 0x0600045C RID: 1116
		private delegate void Internal_ExternalCallDelegate(IntPtr script);

		// Token: 0x020000E6 RID: 230
		// (Invoke) Token: 0x0600045E RID: 1118
		private delegate int get_unityVersionVerDelegate();

		// Token: 0x020000E7 RID: 231
		// (Invoke) Token: 0x06000460 RID: 1120
		private delegate int get_unityVersionMajDelegate();

		// Token: 0x020000E8 RID: 232
		// (Invoke) Token: 0x06000462 RID: 1122
		private delegate int get_unityVersionMinDelegate();

		// Token: 0x020000E9 RID: 233
		// (Invoke) Token: 0x06000464 RID: 1124
		private delegate ApplicationSandboxType get_sandboxTypeDelegate();

		// Token: 0x020000EA RID: 234
		// (Invoke) Token: 0x06000466 RID: 1126
		private delegate IntPtr get_companyNameDelegate();

		// Token: 0x020000EB RID: 235
		// (Invoke) Token: 0x06000468 RID: 1128
		private delegate StackTraceLogType get_stackTraceLogTypeDelegate();

		// Token: 0x020000EC RID: 236
		// (Invoke) Token: 0x0600046A RID: 1130
		private delegate void set_stackTraceLogTypeDelegate(StackTraceLogType value);

		// Token: 0x020000ED RID: 237
		// (Invoke) Token: 0x0600046C RID: 1132
		private delegate StackTraceLogType GetStackTraceLogTypeDelegate(LogType logType);

		// Token: 0x020000EE RID: 238
		// (Invoke) Token: 0x0600046E RID: 1134
		private delegate void SetStackTraceLogTypeDelegate(LogType logType, StackTraceLogType stackTraceType);

		// Token: 0x020000EF RID: 239
		// (Invoke) Token: 0x06000470 RID: 1136
		private delegate IntPtr get_consoleLogPathDelegate();

		// Token: 0x020000F0 RID: 240
		// (Invoke) Token: 0x06000472 RID: 1138
		private delegate ThreadPriority get_backgroundLoadingPriorityDelegate();

		// Token: 0x020000F1 RID: 241
		// (Invoke) Token: 0x06000474 RID: 1140
		private delegate void set_backgroundLoadingPriorityDelegate(ThreadPriority value);

		// Token: 0x020000F2 RID: 242
		// (Invoke) Token: 0x06000476 RID: 1142
		private delegate bool get_submitAnalyticsDelegate();
	}
}
