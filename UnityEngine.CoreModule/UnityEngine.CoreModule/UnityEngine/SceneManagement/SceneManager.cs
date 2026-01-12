using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Events;

namespace UnityEngine.SceneManagement
{
	// Token: 0x02000752 RID: 1874
	public class SceneManager : Object
	{
		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x0007F36C File Offset: 0x0007D56C
		public unsafe static int sceneCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840011, XrefRangeEnd = 840013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_get_sceneCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x0007F3B0 File Offset: 0x0007D5B0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 840018, RefRangeEnd = 840027, XrefRangeStart = 840013, XrefRangeEnd = 840018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scene GetActiveScene()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_GetActiveScene_Public_Static_Scene_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x0007F3F4 File Offset: 0x0007D5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840027, XrefRangeEnd = 840032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scene GetSceneAt(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_GetSceneAt_Public_Static_Scene_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x0007F448 File Offset: 0x0007D648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840032, XrefRangeEnd = 840041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Private_Static_AsyncOperation_String_Int32_LoadSceneParameters_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr3) : null;
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x0007F4E0 File Offset: 0x0007D6E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840041, XrefRangeEnd = 840046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncOperation LoadFirstScene_Internal(bool async)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref async;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_LoadFirstScene_Internal_Internal_Static_AsyncOperation_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr3) : null;
			}
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x0007F53C File Offset: 0x0007D73C
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 840059, RefRangeEnd = 840076, XrefRangeStart = 840046, XrefRangeEnd = 840059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_sceneLoaded(UnityEngine.Events.UnityAction<Scene, LoadSceneMode> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_add_sceneLoaded_Public_Static_add_Void_UnityAction_2_Scene_LoadSceneMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x0007F588 File Offset: 0x0007D788
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 840089, RefRangeEnd = 840096, XrefRangeStart = 840076, XrefRangeEnd = 840089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_sceneLoaded(UnityEngine.Events.UnityAction<Scene, LoadSceneMode> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_remove_sceneLoaded_Public_Static_rem_Void_UnityAction_2_Scene_LoadSceneMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x0007F5D4 File Offset: 0x0007D7D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840117, RefRangeEnd = 840118, XrefRangeStart = 840096, XrefRangeEnd = 840117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadScene(string sceneName, LoadSceneMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_LoadScene_Public_Static_Void_String_LoadSceneMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x0007F634 File Offset: 0x0007D834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840118, XrefRangeEnd = 840136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scene LoadScene(string sceneName, LoadSceneParameters parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sceneName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parameters;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_LoadScene_Public_Static_Scene_String_LoadSceneParameters_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x0007F6A0 File Offset: 0x0007D8A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840136, XrefRangeEnd = 840142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_Internal_SceneLoaded_Private_Static_Void_Scene_LoadSceneMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x0007F6F8 File Offset: 0x0007D8F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840142, XrefRangeEnd = 840148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SceneUnloaded(Scene scene)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_Internal_SceneUnloaded_Private_Static_Void_Scene_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x0007F740 File Offset: 0x0007D940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840148, XrefRangeEnd = 840154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref previousActiveScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newActiveScene;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_Internal_ActiveSceneChanged_Private_Static_Void_Scene_Scene_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x0007F798 File Offset: 0x0007D998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840154, XrefRangeEnd = 840156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetActiveScene_Injected(out Scene ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_GetActiveScene_Injected_Private_Static_Void_byref_Scene_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x0007F7E0 File Offset: 0x0007D9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840156, XrefRangeEnd = 840158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSceneAt_Injected(int index, out Scene ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneManager.NativeMethodInfoPtr_GetSceneAt_Injected_Private_Static_Void_Int32_byref_Scene_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027BB RID: 10171 RVA: 0x0007F83C File Offset: 0x0007DA3C
		// Note: this type is marked as 'beforefieldinit'.
		static SceneManager()
		{
			Il2CppClassPointerStore<SceneManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.SceneManagement", "SceneManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneManager>.NativeClassPtr);
			SceneManager.NativeFieldInfoPtr_s_AllowLoadScene = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, "s_AllowLoadScene");
			SceneManager.NativeFieldInfoPtr_sceneLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, "sceneLoaded");
			SceneManager.NativeFieldInfoPtr_sceneUnloaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, "sceneUnloaded");
			SceneManager.NativeFieldInfoPtr_activeSceneChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, "activeSceneChanged");
			SceneManager.NativeMethodInfoPtr_get_sceneCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666247);
			SceneManager.NativeMethodInfoPtr_GetActiveScene_Public_Static_Scene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666248);
			SceneManager.NativeMethodInfoPtr_GetSceneAt_Public_Static_Scene_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666249);
			SceneManager.NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Private_Static_AsyncOperation_String_Int32_LoadSceneParameters_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666250);
			SceneManager.NativeMethodInfoPtr_LoadFirstScene_Internal_Internal_Static_AsyncOperation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666251);
			SceneManager.NativeMethodInfoPtr_add_sceneLoaded_Public_Static_add_Void_UnityAction_2_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666252);
			SceneManager.NativeMethodInfoPtr_remove_sceneLoaded_Public_Static_rem_Void_UnityAction_2_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666253);
			SceneManager.NativeMethodInfoPtr_LoadScene_Public_Static_Void_String_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666254);
			SceneManager.NativeMethodInfoPtr_LoadScene_Public_Static_Scene_String_LoadSceneParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666255);
			SceneManager.NativeMethodInfoPtr_Internal_SceneLoaded_Private_Static_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666256);
			SceneManager.NativeMethodInfoPtr_Internal_SceneUnloaded_Private_Static_Void_Scene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666257);
			SceneManager.NativeMethodInfoPtr_Internal_ActiveSceneChanged_Private_Static_Void_Scene_Scene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666258);
			SceneManager.NativeMethodInfoPtr_GetActiveScene_Injected_Private_Static_Void_byref_Scene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666260);
			SceneManager.NativeMethodInfoPtr_GetSceneAt_Injected_Private_Static_Void_Int32_byref_Scene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneManager>.NativeClassPtr, 100666261);
			SceneManager.SetActiveScene_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.SetActiveScene_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::SetActiveScene_Injected");
			SceneManager.GetSceneByPath_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.GetSceneByPath_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::GetSceneByPath_Injected");
			SceneManager.GetSceneByName_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.GetSceneByName_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::GetSceneByName_Injected");
			SceneManager.CreateScene_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.CreateScene_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::CreateScene_Injected");
			SceneManager.UnloadSceneInternal_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.UnloadSceneInternal_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::UnloadSceneInternal_Injected");
			SceneManager.UnloadSceneAsyncInternal_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.UnloadSceneAsyncInternal_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::UnloadSceneAsyncInternal_Injected");
			SceneManager.MergeScenes_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.MergeScenes_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::MergeScenes_Injected");
			SceneManager.MoveGameObjectToScene_InjectedDelegateField = IL2CPP.ResolveICall<SceneManager.MoveGameObjectToScene_InjectedDelegate>("UnityEngine.SceneManagement.SceneManager::MoveGameObjectToScene_Injected");
		}

		// Token: 0x060027BC RID: 10172 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SceneManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x0007FA4C File Offset: 0x0007DC4C
		// (set) Token: 0x060027BE RID: 10174 RVA: 0x0007FA6A File Offset: 0x0007DC6A
		public unsafe static bool s_AllowLoadScene
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SceneManager.NativeFieldInfoPtr_s_AllowLoadScene, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneManager.NativeFieldInfoPtr_s_AllowLoadScene, (void*)(&value));
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x0007FA7C File Offset: 0x0007DC7C
		// (set) Token: 0x060027C0 RID: 10176 RVA: 0x0007FAA7 File Offset: 0x0007DCA7
		public unsafe static UnityEngine.Events.UnityAction<Scene, LoadSceneMode> sceneLoaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneManager.NativeFieldInfoPtr_sceneLoaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.Events.UnityAction<Scene, LoadSceneMode>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneManager.NativeFieldInfoPtr_sceneLoaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060027C1 RID: 10177 RVA: 0x0007FABC File Offset: 0x0007DCBC
		// (set) Token: 0x060027C2 RID: 10178 RVA: 0x0007FAE7 File Offset: 0x0007DCE7
		public unsafe static UnityEngine.Events.UnityAction<Scene> sceneUnloaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneManager.NativeFieldInfoPtr_sceneUnloaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.Events.UnityAction<Scene>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneManager.NativeFieldInfoPtr_sceneUnloaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060027C3 RID: 10179 RVA: 0x0007FAFC File Offset: 0x0007DCFC
		// (set) Token: 0x060027C4 RID: 10180 RVA: 0x0007FB27 File Offset: 0x0007DD27
		public unsafe static UnityEngine.Events.UnityAction<Scene, Scene> activeSceneChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneManager.NativeFieldInfoPtr_activeSceneChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.Events.UnityAction<Scene, Scene>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneManager.NativeFieldInfoPtr_activeSceneChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_sceneUnloaded(UnityEngine.Events.UnityAction<Scene> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_sceneUnloaded(UnityEngine.Events.UnityAction<Scene> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_activeSceneChanged(UnityEngine.Events.UnityAction<Scene, Scene> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_activeSceneChanged(UnityEngine.Events.UnityAction<Scene, Scene> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x0007FB3C File Offset: 0x0007DD3C
		public static Il2CppStructArray<Scene> GetAllScenes()
		{
			Il2CppStructArray<Scene> il2CppStructArray = new Scene[SceneManager.sceneCount];
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				il2CppStructArray[i] = SceneManager.GetSceneAt(i);
			}
			return il2CppStructArray;
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x0007FB80 File Offset: 0x0007DD80
		public static Scene CreateScene(string sceneName)
		{
			CreateSceneParameters createSceneParameters = new CreateSceneParameters(LocalPhysicsMode.None);
			return SceneManager.CreateScene(sceneName, createSceneParameters);
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x0007FBA4 File Offset: 0x0007DDA4
		public static void LoadScene(string sceneName)
		{
			LoadSceneParameters loadSceneParameters = new LoadSceneParameters(LoadSceneMode.Single);
			SceneManager.LoadScene(sceneName, loadSceneParameters);
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x0007FBC4 File Offset: 0x0007DDC4
		public static void LoadScene(int sceneBuildIndex, LoadSceneMode mode)
		{
			LoadSceneParameters loadSceneParameters = new LoadSceneParameters(mode);
			SceneManager.LoadScene(sceneBuildIndex, loadSceneParameters);
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x0007FBE4 File Offset: 0x0007DDE4
		public static void LoadScene(int sceneBuildIndex)
		{
			LoadSceneParameters loadSceneParameters = new LoadSceneParameters(LoadSceneMode.Single);
			SceneManager.LoadScene(sceneBuildIndex, loadSceneParameters);
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x0007FC04 File Offset: 0x0007DE04
		public static Scene LoadScene(int sceneBuildIndex, LoadSceneParameters parameters)
		{
			SceneManager.LoadSceneAsyncNameIndexInternal(null, sceneBuildIndex, parameters, true);
			return SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x0007FC2C File Offset: 0x0007DE2C
		public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneMode mode)
		{
			LoadSceneParameters loadSceneParameters = new LoadSceneParameters(mode);
			return SceneManager.LoadSceneAsync(sceneBuildIndex, loadSceneParameters);
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x0007FC50 File Offset: 0x0007DE50
		public static AsyncOperation LoadSceneAsync(int sceneBuildIndex)
		{
			LoadSceneParameters loadSceneParameters = new LoadSceneParameters(LoadSceneMode.Single);
			return SceneManager.LoadSceneAsync(sceneBuildIndex, loadSceneParameters);
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x0007FC74 File Offset: 0x0007DE74
		public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneParameters parameters)
		{
			return SceneManager.LoadSceneAsyncNameIndexInternal(null, sceneBuildIndex, parameters, false);
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x0007FC90 File Offset: 0x0007DE90
		public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode mode)
		{
			LoadSceneParameters loadSceneParameters = new LoadSceneParameters(mode);
			return SceneManager.LoadSceneAsync(sceneName, loadSceneParameters);
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x0007FCB4 File Offset: 0x0007DEB4
		public static AsyncOperation LoadSceneAsync(string sceneName)
		{
			LoadSceneParameters loadSceneParameters = new LoadSceneParameters(LoadSceneMode.Single);
			return SceneManager.LoadSceneAsync(sceneName, loadSceneParameters);
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x0007FCD8 File Offset: 0x0007DED8
		public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters)
		{
			return SceneManager.LoadSceneAsyncNameIndexInternal(sceneName, -1, parameters, false);
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x0007FCF4 File Offset: 0x0007DEF4
		public static bool UnloadScene(Scene scene)
		{
			return SceneManager.UnloadSceneInternal(scene, UnloadSceneOptions.None);
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x0007FD10 File Offset: 0x0007DF10
		public static bool UnloadScene(int sceneBuildIndex)
		{
			bool flag;
			SceneManager.UnloadSceneNameIndexInternal("", sceneBuildIndex, true, UnloadSceneOptions.None, out flag);
			return flag;
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x0007FD34 File Offset: 0x0007DF34
		public static bool UnloadScene(string sceneName)
		{
			bool flag;
			SceneManager.UnloadSceneNameIndexInternal(sceneName, -1, true, UnloadSceneOptions.None, out flag);
			return flag;
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x0007FD54 File Offset: 0x0007DF54
		public static AsyncOperation UnloadSceneAsync(int sceneBuildIndex)
		{
			bool flag;
			return SceneManager.UnloadSceneNameIndexInternal("", sceneBuildIndex, false, UnloadSceneOptions.None, out flag);
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x0007FD78 File Offset: 0x0007DF78
		public static AsyncOperation UnloadSceneAsync(string sceneName)
		{
			bool flag;
			return SceneManager.UnloadSceneNameIndexInternal(sceneName, -1, false, UnloadSceneOptions.None, out flag);
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x0007FD98 File Offset: 0x0007DF98
		public static AsyncOperation UnloadSceneAsync(Scene scene)
		{
			return SceneManager.UnloadSceneAsyncInternal(scene, UnloadSceneOptions.None);
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x0007FDB4 File Offset: 0x0007DFB4
		public static AsyncOperation UnloadSceneAsync(int sceneBuildIndex, UnloadSceneOptions options)
		{
			bool flag;
			return SceneManager.UnloadSceneNameIndexInternal("", sceneBuildIndex, false, options, out flag);
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x0007FDD8 File Offset: 0x0007DFD8
		public static AsyncOperation UnloadSceneAsync(string sceneName, UnloadSceneOptions options)
		{
			bool flag;
			return SceneManager.UnloadSceneNameIndexInternal(sceneName, -1, false, options, out flag);
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x0007FDF8 File Offset: 0x0007DFF8
		public static AsyncOperation UnloadSceneAsync(Scene scene, UnloadSceneOptions options)
		{
			return SceneManager.UnloadSceneAsyncInternal(scene, options);
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060027DE RID: 10206 RVA: 0x0007FE14 File Offset: 0x0007E014
		public static int sceneCountInBuildSettings
		{
			get
			{
				return SceneManagerAPI.ActiveAPI.GetNumScenesInBuildSettings();
			}
		}

		// Token: 0x060027DF RID: 10207 RVA: 0x0007FE30 File Offset: 0x0007E030
		public static bool SetActiveScene(Scene scene)
		{
			return SceneManager.SetActiveScene_Injected(ref scene);
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x0007FE3C File Offset: 0x0007E03C
		public static Scene GetSceneByPath(string scenePath)
		{
			Scene scene;
			SceneManager.GetSceneByPath_Injected(scenePath, out scene);
			return scene;
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x0007FE54 File Offset: 0x0007E054
		public static Scene GetSceneByName(string name)
		{
			Scene scene;
			SceneManager.GetSceneByName_Injected(name, out scene);
			return scene;
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x0007FE6C File Offset: 0x0007E06C
		public static Scene GetSceneByBuildIndex(int buildIndex)
		{
			return SceneManagerAPI.ActiveAPI.GetSceneByBuildIndex(buildIndex);
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x0007FE8C File Offset: 0x0007E08C
		public static Scene CreateScene(string sceneName, CreateSceneParameters parameters)
		{
			Scene scene;
			SceneManager.CreateScene_Injected(sceneName, ref parameters, out scene);
			return scene;
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x0007FEA4 File Offset: 0x0007E0A4
		public static bool UnloadSceneInternal(Scene scene, UnloadSceneOptions options)
		{
			return SceneManager.UnloadSceneInternal_Injected(ref scene, options);
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x0007FEAE File Offset: 0x0007E0AE
		public static AsyncOperation UnloadSceneAsyncInternal(Scene scene, UnloadSceneOptions options)
		{
			return SceneManager.UnloadSceneAsyncInternal_Injected(ref scene, options);
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x0007FEB8 File Offset: 0x0007E0B8
		public static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
		{
			bool flag = !SceneManager.s_AllowLoadScene;
			AsyncOperation asyncOperation;
			if (flag)
			{
				outSuccess = false;
				asyncOperation = null;
			}
			else
			{
				asyncOperation = SceneManagerAPI.ActiveAPI.UnloadSceneAsyncByNameOrIndex(sceneName, sceneBuildIndex, immediately, options, out outSuccess);
			}
			return asyncOperation;
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x0007FEEF File Offset: 0x0007E0EF
		public static void MergeScenes(Scene sourceScene, Scene destinationScene)
		{
			SceneManager.MergeScenes_Injected(ref sourceScene, ref destinationScene);
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x0007FEFA File Offset: 0x0007E0FA
		public static void MoveGameObjectToScene(GameObject go, Scene scene)
		{
			SceneManager.MoveGameObjectToScene_Injected(go, ref scene);
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x0007FF04 File Offset: 0x0007E104
		public static bool SetActiveScene_Injected(ref Scene scene)
		{
			return SceneManager.SetActiveScene_InjectedDelegateField(ref scene);
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x0007FF14 File Offset: 0x0007E114
		public static void GetSceneByPath_Injected(string scenePath, out Scene ret)
		{
			SceneManager.GetSceneByPath_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(scenePath), out ret);
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x0007FF2D File Offset: 0x0007E12D
		public static void GetSceneByName_Injected(string name, out Scene ret)
		{
			SceneManager.GetSceneByName_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(name), out ret);
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x0007FF46 File Offset: 0x0007E146
		public static void CreateScene_Injected(string sceneName, ref CreateSceneParameters parameters, out Scene ret)
		{
			SceneManager.CreateScene_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(sceneName), ref parameters, out ret);
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x0007FF63 File Offset: 0x0007E163
		public static bool UnloadSceneInternal_Injected(ref Scene scene, UnloadSceneOptions options)
		{
			return SceneManager.UnloadSceneInternal_InjectedDelegateField(ref scene, options);
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x0007FF78 File Offset: 0x0007E178
		public static AsyncOperation UnloadSceneAsyncInternal_Injected(ref Scene scene, UnloadSceneOptions options)
		{
			IntPtr intPtr = SceneManager.UnloadSceneAsyncInternal_InjectedDelegateField(ref scene, options);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr2) : null;
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x0007FFAF File Offset: 0x0007E1AF
		public static void MergeScenes_Injected(ref Scene sourceScene, ref Scene destinationScene)
		{
			SceneManager.MergeScenes_InjectedDelegateField(ref sourceScene, ref destinationScene);
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x0007FFC3 File Offset: 0x0007E1C3
		public static void MoveGameObjectToScene_Injected(GameObject go, ref Scene scene)
		{
			SceneManager.MoveGameObjectToScene_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(go), ref scene);
		}

		// Token: 0x040017F4 RID: 6132
		private static readonly IntPtr NativeFieldInfoPtr_s_AllowLoadScene;

		// Token: 0x040017F5 RID: 6133
		private static readonly IntPtr NativeFieldInfoPtr_sceneLoaded;

		// Token: 0x040017F6 RID: 6134
		private static readonly IntPtr NativeFieldInfoPtr_sceneUnloaded;

		// Token: 0x040017F7 RID: 6135
		private static readonly IntPtr NativeFieldInfoPtr_activeSceneChanged;

		// Token: 0x040017F8 RID: 6136
		private static readonly IntPtr NativeMethodInfoPtr_get_sceneCount_Public_Static_get_Int32_0;

		// Token: 0x040017F9 RID: 6137
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveScene_Public_Static_Scene_0;

		// Token: 0x040017FA RID: 6138
		private static readonly IntPtr NativeMethodInfoPtr_GetSceneAt_Public_Static_Scene_Int32_0;

		// Token: 0x040017FB RID: 6139
		private static readonly IntPtr NativeMethodInfoPtr_LoadSceneAsyncNameIndexInternal_Private_Static_AsyncOperation_String_Int32_LoadSceneParameters_Boolean_0;

		// Token: 0x040017FC RID: 6140
		private static readonly IntPtr NativeMethodInfoPtr_LoadFirstScene_Internal_Internal_Static_AsyncOperation_Boolean_0;

		// Token: 0x040017FD RID: 6141
		private static readonly IntPtr NativeMethodInfoPtr_add_sceneLoaded_Public_Static_add_Void_UnityAction_2_Scene_LoadSceneMode_0;

		// Token: 0x040017FE RID: 6142
		private static readonly IntPtr NativeMethodInfoPtr_remove_sceneLoaded_Public_Static_rem_Void_UnityAction_2_Scene_LoadSceneMode_0;

		// Token: 0x040017FF RID: 6143
		private static readonly IntPtr NativeMethodInfoPtr_LoadScene_Public_Static_Void_String_LoadSceneMode_0;

		// Token: 0x04001800 RID: 6144
		private static readonly IntPtr NativeMethodInfoPtr_LoadScene_Public_Static_Scene_String_LoadSceneParameters_0;

		// Token: 0x04001801 RID: 6145
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SceneLoaded_Private_Static_Void_Scene_LoadSceneMode_0;

		// Token: 0x04001802 RID: 6146
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SceneUnloaded_Private_Static_Void_Scene_0;

		// Token: 0x04001803 RID: 6147
		private static readonly IntPtr NativeMethodInfoPtr_Internal_ActiveSceneChanged_Private_Static_Void_Scene_Scene_0;

		// Token: 0x04001804 RID: 6148
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveScene_Injected_Private_Static_Void_byref_Scene_0;

		// Token: 0x04001805 RID: 6149
		private static readonly IntPtr NativeMethodInfoPtr_GetSceneAt_Injected_Private_Static_Void_Int32_byref_Scene_0;

		// Token: 0x04001806 RID: 6150
		private static readonly SceneManager.SetActiveScene_InjectedDelegate SetActiveScene_InjectedDelegateField;

		// Token: 0x04001807 RID: 6151
		private static readonly SceneManager.GetSceneByPath_InjectedDelegate GetSceneByPath_InjectedDelegateField;

		// Token: 0x04001808 RID: 6152
		private static readonly SceneManager.GetSceneByName_InjectedDelegate GetSceneByName_InjectedDelegateField;

		// Token: 0x04001809 RID: 6153
		private static readonly SceneManager.CreateScene_InjectedDelegate CreateScene_InjectedDelegateField;

		// Token: 0x0400180A RID: 6154
		private static readonly SceneManager.UnloadSceneInternal_InjectedDelegate UnloadSceneInternal_InjectedDelegateField;

		// Token: 0x0400180B RID: 6155
		private static readonly SceneManager.UnloadSceneAsyncInternal_InjectedDelegate UnloadSceneAsyncInternal_InjectedDelegateField;

		// Token: 0x0400180C RID: 6156
		private static readonly SceneManager.MergeScenes_InjectedDelegate MergeScenes_InjectedDelegateField;

		// Token: 0x0400180D RID: 6157
		private static readonly SceneManager.MoveGameObjectToScene_InjectedDelegate MoveGameObjectToScene_InjectedDelegateField;

		// Token: 0x02000753 RID: 1875
		// (Invoke) Token: 0x060027F2 RID: 10226
		private delegate bool SetActiveScene_InjectedDelegate(IntPtr scene);

		// Token: 0x02000754 RID: 1876
		// (Invoke) Token: 0x060027F4 RID: 10228
		private delegate void GetSceneByPath_InjectedDelegate(IntPtr scenePath, [Out] IntPtr ret);

		// Token: 0x02000755 RID: 1877
		// (Invoke) Token: 0x060027F6 RID: 10230
		private delegate void GetSceneByName_InjectedDelegate(IntPtr name, [Out] IntPtr ret);

		// Token: 0x02000756 RID: 1878
		// (Invoke) Token: 0x060027F8 RID: 10232
		private delegate void CreateScene_InjectedDelegate(IntPtr sceneName, IntPtr parameters, [Out] IntPtr ret);

		// Token: 0x02000757 RID: 1879
		// (Invoke) Token: 0x060027FA RID: 10234
		private delegate bool UnloadSceneInternal_InjectedDelegate(IntPtr scene, UnloadSceneOptions options);

		// Token: 0x02000758 RID: 1880
		// (Invoke) Token: 0x060027FC RID: 10236
		private delegate IntPtr UnloadSceneAsyncInternal_InjectedDelegate(IntPtr scene, UnloadSceneOptions options);

		// Token: 0x02000759 RID: 1881
		// (Invoke) Token: 0x060027FE RID: 10238
		private delegate void MergeScenes_InjectedDelegate(IntPtr sourceScene, IntPtr destinationScene);

		// Token: 0x0200075A RID: 1882
		// (Invoke) Token: 0x06002800 RID: 10240
		private delegate void MoveGameObjectToScene_InjectedDelegate(IntPtr go, IntPtr scene);
	}
}
