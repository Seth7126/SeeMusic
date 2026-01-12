using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.SceneManagement
{
	// Token: 0x0200074D RID: 1869
	public static class SceneManagerAPIInternal : Object
	{
		// Token: 0x06002790 RID: 10128 RVA: 0x0007EDD4 File Offset: 0x0007CFD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 839987, XrefRangeEnd = 839989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sceneBuildIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parameters;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mustCompleteNextFrame;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManagerAPIInternal.NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Public_Static_AsyncOperation_String_Int32_LoadSceneParameters_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr3) : null;
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x0007EE6C File Offset: 0x0007D06C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 839989, XrefRangeEnd = 839991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncOperation LoadSceneAsyncNameIndexInternal_Injected(string sceneName, int sceneBuildIndex, ref LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sceneBuildIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &parameters;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mustCompleteNextFrame;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManagerAPIInternal.NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Injected_Private_Static_AsyncOperation_String_Int32_byref_LoadSceneParameters_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr3) : null;
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x0007EF04 File Offset: 0x0007D104
		// Note: this type is marked as 'beforefieldinit'.
		static SceneManagerAPIInternal()
		{
			Il2CppClassPointerStore<SceneManagerAPIInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.SceneManagement", "SceneManagerAPIInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneManagerAPIInternal>.NativeClassPtr);
			SceneManagerAPIInternal.NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Public_Static_AsyncOperation_String_Int32_LoadSceneParameters_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManagerAPIInternal>.NativeClassPtr, 100666239);
			SceneManagerAPIInternal.NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Injected_Private_Static_AsyncOperation_String_Int32_byref_LoadSceneParameters_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManagerAPIInternal>.NativeClassPtr, 100666240);
			SceneManagerAPIInternal.GetNumScenesInBuildSettingsDelegateField = IL2CPP.ResolveICall<SceneManagerAPIInternal.GetNumScenesInBuildSettingsDelegate>("UnityEngine.SceneManagement.SceneManagerAPIInternal::GetNumScenesInBuildSettings");
			SceneManagerAPIInternal.UnloadSceneNameIndexInternalDelegateField = IL2CPP.ResolveICall<SceneManagerAPIInternal.UnloadSceneNameIndexInternalDelegate>("UnityEngine.SceneManagement.SceneManagerAPIInternal::UnloadSceneNameIndexInternal");
			SceneManagerAPIInternal.GetSceneByBuildIndex_InjectedDelegateField = IL2CPP.ResolveICall<SceneManagerAPIInternal.GetSceneByBuildIndex_InjectedDelegate>("UnityEngine.SceneManagement.SceneManagerAPIInternal::GetSceneByBuildIndex_Injected");
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SceneManagerAPIInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x0007EF89 File Offset: 0x0007D189
		public static int GetNumScenesInBuildSettings()
		{
			return SceneManagerAPIInternal.GetNumScenesInBuildSettingsDelegateField();
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x0007EF98 File Offset: 0x0007D198
		public static Scene GetSceneByBuildIndex(int buildIndex)
		{
			Scene scene;
			SceneManagerAPIInternal.GetSceneByBuildIndex_Injected(buildIndex, out scene);
			return scene;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x0007EFB0 File Offset: 0x0007D1B0
		public static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
		{
			IntPtr intPtr = SceneManagerAPIInternal.UnloadSceneNameIndexInternalDelegateField(IL2CPP.ManagedStringToIl2Cpp(sceneName), sceneBuildIndex, immediately, options, out outSuccess);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr2) : null;
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x0007EFF8 File Offset: 0x0007D1F8
		public static void GetSceneByBuildIndex_Injected(int buildIndex, out Scene ret)
		{
			SceneManagerAPIInternal.GetSceneByBuildIndex_InjectedDelegateField(buildIndex, out ret);
		}

		// Token: 0x040017E8 RID: 6120
		private static readonly IntPtr NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Public_Static_AsyncOperation_String_Int32_LoadSceneParameters_Boolean_0;

		// Token: 0x040017E9 RID: 6121
		private static readonly IntPtr NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Injected_Private_Static_AsyncOperation_String_Int32_byref_LoadSceneParameters_Boolean_0;

		// Token: 0x040017EA RID: 6122
		private static readonly SceneManagerAPIInternal.GetNumScenesInBuildSettingsDelegate GetNumScenesInBuildSettingsDelegateField;

		// Token: 0x040017EB RID: 6123
		private static readonly SceneManagerAPIInternal.UnloadSceneNameIndexInternalDelegate UnloadSceneNameIndexInternalDelegateField;

		// Token: 0x040017EC RID: 6124
		private static readonly SceneManagerAPIInternal.GetSceneByBuildIndex_InjectedDelegate GetSceneByBuildIndex_InjectedDelegateField;

		// Token: 0x0200074E RID: 1870
		// (Invoke) Token: 0x06002799 RID: 10137
		private delegate int GetNumScenesInBuildSettingsDelegate();

		// Token: 0x0200074F RID: 1871
		// (Invoke) Token: 0x0600279B RID: 10139
		private delegate IntPtr UnloadSceneNameIndexInternalDelegate(IntPtr sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, [Out] IntPtr outSuccess);

		// Token: 0x02000750 RID: 1872
		// (Invoke) Token: 0x0600279D RID: 10141
		private delegate void GetSceneByBuildIndex_InjectedDelegate(int buildIndex, [Out] IntPtr ret);
	}
}
