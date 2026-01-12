using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.SceneManagement
{
	// Token: 0x0200073F RID: 1855
	[Serializable]
	[StructLayout(2)]
	public struct Scene
	{
		// Token: 0x06002754 RID: 10068 RVA: 0x0007E73C File Offset: 0x0007C93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 839947, XrefRangeEnd = 839949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNameInternal(int sceneHandle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sceneHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scene.NativeMethodInfoPtr_GetNameInternal_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x0007E78C File Offset: 0x0007C98C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 839949, XrefRangeEnd = 839951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetGUIDInternal(int sceneHandle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sceneHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scene.NativeMethodInfoPtr_GetGUIDInternal_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x0007E7DC File Offset: 0x0007C9DC
		public unsafe int handle
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scene.NativeMethodInfoPtr_get_handle_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x0007E820 File Offset: 0x0007CA20
		public unsafe string guid
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 839951, XrefRangeEnd = 839953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scene.NativeMethodInfoPtr_get_guid_Internal_get_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x0007E85C File Offset: 0x0007CA5C
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x0007EC19 File Offset: 0x0007CE19
		public unsafe string name
		{
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 839955, RefRangeEnd = 839984, XrefRangeStart = 839953, XrefRangeEnd = 839955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scene.NativeMethodInfoPtr_get_name_Public_get_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				Scene.SetNameInternal(this.handle, value);
			}
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x0007E898 File Offset: 0x0007CA98
		[CallerCount(217)]
		[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scene.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x0007E8DC File Offset: 0x0007CADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 839984, XrefRangeEnd = 839987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scene.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x0007E934 File Offset: 0x0007CB34
		// Note: this type is marked as 'beforefieldinit'.
		static Scene()
		{
			Il2CppClassPointerStore<Scene>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.SceneManagement", "Scene");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Scene>.NativeClassPtr);
			Scene.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scene>.NativeClassPtr, "m_Handle");
			Scene.NativeMethodInfoPtr_GetNameInternal_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scene>.NativeClassPtr, 100666232);
			Scene.NativeMethodInfoPtr_GetGUIDInternal_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scene>.NativeClassPtr, 100666233);
			Scene.NativeMethodInfoPtr_get_handle_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scene>.NativeClassPtr, 100666234);
			Scene.NativeMethodInfoPtr_get_guid_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scene>.NativeClassPtr, 100666235);
			Scene.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scene>.NativeClassPtr, 100666236);
			Scene.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scene>.NativeClassPtr, 100666237);
			Scene.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scene>.NativeClassPtr, 100666238);
			Scene.IsValidInternalDelegateField = IL2CPP.ResolveICall<Scene.IsValidInternalDelegate>("UnityEngine.SceneManagement.Scene::IsValidInternal");
			Scene.GetPathInternalDelegateField = IL2CPP.ResolveICall<Scene.GetPathInternalDelegate>("UnityEngine.SceneManagement.Scene::GetPathInternal");
			Scene.SetNameInternalDelegateField = IL2CPP.ResolveICall<Scene.SetNameInternalDelegate>("UnityEngine.SceneManagement.Scene::SetNameInternal");
			Scene.IsSubSceneDelegateField = IL2CPP.ResolveICall<Scene.IsSubSceneDelegate>("UnityEngine.SceneManagement.Scene::IsSubScene");
			Scene.SetIsSubSceneDelegateField = IL2CPP.ResolveICall<Scene.SetIsSubSceneDelegate>("UnityEngine.SceneManagement.Scene::SetIsSubScene");
			Scene.GetIsLoadedInternalDelegateField = IL2CPP.ResolveICall<Scene.GetIsLoadedInternalDelegate>("UnityEngine.SceneManagement.Scene::GetIsLoadedInternal");
			Scene.GetLoadingStateInternalDelegateField = IL2CPP.ResolveICall<Scene.GetLoadingStateInternalDelegate>("UnityEngine.SceneManagement.Scene::GetLoadingStateInternal");
			Scene.GetIsDirtyInternalDelegateField = IL2CPP.ResolveICall<Scene.GetIsDirtyInternalDelegate>("UnityEngine.SceneManagement.Scene::GetIsDirtyInternal");
			Scene.GetDirtyIDDelegateField = IL2CPP.ResolveICall<Scene.GetDirtyIDDelegate>("UnityEngine.SceneManagement.Scene::GetDirtyID");
			Scene.GetBuildIndexInternalDelegateField = IL2CPP.ResolveICall<Scene.GetBuildIndexInternalDelegate>("UnityEngine.SceneManagement.Scene::GetBuildIndexInternal");
			Scene.GetRootCountInternalDelegateField = IL2CPP.ResolveICall<Scene.GetRootCountInternalDelegate>("UnityEngine.SceneManagement.Scene::GetRootCountInternal");
			Scene.GetRootGameObjectsInternalDelegateField = IL2CPP.ResolveICall<Scene.GetRootGameObjectsInternalDelegate>("UnityEngine.SceneManagement.Scene::GetRootGameObjectsInternal");
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x0007EAB8 File Offset: 0x0007CCB8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Scene>.NativeClassPtr, ref this));
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x0007EACA File Offset: 0x0007CCCA
		public static bool IsValidInternal(int sceneHandle)
		{
			return Scene.IsValidInternalDelegateField(sceneHandle);
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x0007EADC File Offset: 0x0007CCDC
		public static string GetPathInternal(int sceneHandle)
		{
			IntPtr intPtr = Scene.GetPathInternalDelegateField(sceneHandle);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x0007EB04 File Offset: 0x0007CD04
		public static void SetNameInternal(int sceneHandle, string name)
		{
			Scene.SetNameInternalDelegateField(sceneHandle, IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x0007EB1D File Offset: 0x0007CD1D
		public static bool IsSubScene(int sceneHandle)
		{
			return Scene.IsSubSceneDelegateField(sceneHandle);
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x0007EB2D File Offset: 0x0007CD2D
		public static void SetIsSubScene(int sceneHandle, bool value)
		{
			Scene.SetIsSubSceneDelegateField(sceneHandle, value);
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x0007EB41 File Offset: 0x0007CD41
		public static bool GetIsLoadedInternal(int sceneHandle)
		{
			return Scene.GetIsLoadedInternalDelegateField(sceneHandle);
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x0007EB51 File Offset: 0x0007CD51
		public static Scene.LoadingState GetLoadingStateInternal(int sceneHandle)
		{
			return Scene.GetLoadingStateInternalDelegateField(sceneHandle);
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x0007EB61 File Offset: 0x0007CD61
		public static bool GetIsDirtyInternal(int sceneHandle)
		{
			return Scene.GetIsDirtyInternalDelegateField(sceneHandle);
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x0007EB71 File Offset: 0x0007CD71
		public static int GetDirtyID(int sceneHandle)
		{
			return Scene.GetDirtyIDDelegateField(sceneHandle);
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x0007EB81 File Offset: 0x0007CD81
		public static int GetBuildIndexInternal(int sceneHandle)
		{
			return Scene.GetBuildIndexInternalDelegateField(sceneHandle);
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x0007EB91 File Offset: 0x0007CD91
		public static int GetRootCountInternal(int sceneHandle)
		{
			return Scene.GetRootCountInternalDelegateField(sceneHandle);
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x0007EBA1 File Offset: 0x0007CDA1
		public static void GetRootGameObjectsInternal(int sceneHandle, Object resultRootList)
		{
			Scene.GetRootGameObjectsInternalDelegateField(sceneHandle, IL2CPP.Il2CppObjectBaseToPtr(resultRootList));
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x0007EBBC File Offset: 0x0007CDBC
		public Scene.LoadingState loadingState
		{
			get
			{
				return Scene.GetLoadingStateInternal(this.handle);
			}
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x0007EBDC File Offset: 0x0007CDDC
		public bool IsValid()
		{
			return Scene.IsValidInternal(this.handle);
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x0007EBFC File Offset: 0x0007CDFC
		public string path
		{
			get
			{
				return Scene.GetPathInternal(this.handle);
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x0007EC2C File Offset: 0x0007CE2C
		public bool isLoaded
		{
			get
			{
				return Scene.GetIsLoadedInternal(this.handle);
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600276E RID: 10094 RVA: 0x0007EC4C File Offset: 0x0007CE4C
		public int buildIndex
		{
			get
			{
				return Scene.GetBuildIndexInternal(this.handle);
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x0007EC6C File Offset: 0x0007CE6C
		public bool isDirty
		{
			get
			{
				return Scene.GetIsDirtyInternal(this.handle);
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06002770 RID: 10096 RVA: 0x0007EC8C File Offset: 0x0007CE8C
		public int dirtyID
		{
			get
			{
				return Scene.GetDirtyID(this.handle);
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x0007ECAC File Offset: 0x0007CEAC
		public int rootCount
		{
			get
			{
				return Scene.GetRootCountInternal(this.handle);
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06002772 RID: 10098 RVA: 0x0007ECCC File Offset: 0x0007CECC
		// (set) Token: 0x06002773 RID: 10099 RVA: 0x0007ECE9 File Offset: 0x0007CEE9
		public bool isSubScene
		{
			get
			{
				return Scene.IsSubScene(this.handle);
			}
			set
			{
				Scene.SetIsSubScene(this.handle, value);
			}
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppReferenceArray<GameObject> GetRootGameObjects()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x0007ECFC File Offset: 0x0007CEFC
		public void GetRootGameObjects(List<GameObject> rootGameObjects)
		{
			bool flag = rootGameObjects.Capacity < this.rootCount;
			if (flag)
			{
				rootGameObjects.Capacity = this.rootCount;
			}
			rootGameObjects.Clear();
			bool flag2 = !this.IsValid();
			if (flag2)
			{
				throw new ArgumentException("The scene is invalid.");
			}
			bool flag3 = !Application.isPlaying && !this.isLoaded;
			if (flag3)
			{
				throw new ArgumentException("The scene is not loaded.");
			}
			bool flag4 = this.rootCount == 0;
			if (!flag4)
			{
				Scene.GetRootGameObjectsInternal(this.handle, rootGameObjects);
			}
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x0007ED88 File Offset: 0x0007CF88
		public static bool operator ==(Scene lhs, Scene rhs)
		{
			return lhs.handle == rhs.handle;
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x0007EDAC File Offset: 0x0007CFAC
		public static bool operator !=(Scene lhs, Scene rhs)
		{
			return lhs.handle != rhs.handle;
		}

		// Token: 0x040017CE RID: 6094
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040017CF RID: 6095
		private static readonly IntPtr NativeMethodInfoPtr_GetNameInternal_Private_Static_String_Int32_0;

		// Token: 0x040017D0 RID: 6096
		private static readonly IntPtr NativeMethodInfoPtr_GetGUIDInternal_Private_Static_String_Int32_0;

		// Token: 0x040017D1 RID: 6097
		private static readonly IntPtr NativeMethodInfoPtr_get_handle_Public_get_Int32_0;

		// Token: 0x040017D2 RID: 6098
		private static readonly IntPtr NativeMethodInfoPtr_get_guid_Internal_get_String_0;

		// Token: 0x040017D3 RID: 6099
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x040017D4 RID: 6100
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040017D5 RID: 6101
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040017D6 RID: 6102
		[FieldOffset(0)]
		public int m_Handle;

		// Token: 0x040017D7 RID: 6103
		private static readonly Scene.IsValidInternalDelegate IsValidInternalDelegateField;

		// Token: 0x040017D8 RID: 6104
		private static readonly Scene.GetPathInternalDelegate GetPathInternalDelegateField;

		// Token: 0x040017D9 RID: 6105
		private static readonly Scene.SetNameInternalDelegate SetNameInternalDelegateField;

		// Token: 0x040017DA RID: 6106
		private static readonly Scene.IsSubSceneDelegate IsSubSceneDelegateField;

		// Token: 0x040017DB RID: 6107
		private static readonly Scene.SetIsSubSceneDelegate SetIsSubSceneDelegateField;

		// Token: 0x040017DC RID: 6108
		private static readonly Scene.GetIsLoadedInternalDelegate GetIsLoadedInternalDelegateField;

		// Token: 0x040017DD RID: 6109
		private static readonly Scene.GetLoadingStateInternalDelegate GetLoadingStateInternalDelegateField;

		// Token: 0x040017DE RID: 6110
		private static readonly Scene.GetIsDirtyInternalDelegate GetIsDirtyInternalDelegateField;

		// Token: 0x040017DF RID: 6111
		private static readonly Scene.GetDirtyIDDelegate GetDirtyIDDelegateField;

		// Token: 0x040017E0 RID: 6112
		private static readonly Scene.GetBuildIndexInternalDelegate GetBuildIndexInternalDelegateField;

		// Token: 0x040017E1 RID: 6113
		private static readonly Scene.GetRootCountInternalDelegate GetRootCountInternalDelegateField;

		// Token: 0x040017E2 RID: 6114
		private static readonly Scene.GetRootGameObjectsInternalDelegate GetRootGameObjectsInternalDelegateField;

		// Token: 0x02000740 RID: 1856
		public enum LoadingState
		{
			// Token: 0x040017E4 RID: 6116
			NotLoaded,
			// Token: 0x040017E5 RID: 6117
			Loading,
			// Token: 0x040017E6 RID: 6118
			Loaded,
			// Token: 0x040017E7 RID: 6119
			Unloading
		}

		// Token: 0x02000741 RID: 1857
		// (Invoke) Token: 0x06002779 RID: 10105
		private delegate bool IsValidInternalDelegate(int sceneHandle);

		// Token: 0x02000742 RID: 1858
		// (Invoke) Token: 0x0600277B RID: 10107
		private delegate IntPtr GetPathInternalDelegate(int sceneHandle);

		// Token: 0x02000743 RID: 1859
		// (Invoke) Token: 0x0600277D RID: 10109
		private delegate void SetNameInternalDelegate(int sceneHandle, IntPtr name);

		// Token: 0x02000744 RID: 1860
		// (Invoke) Token: 0x0600277F RID: 10111
		private delegate bool IsSubSceneDelegate(int sceneHandle);

		// Token: 0x02000745 RID: 1861
		// (Invoke) Token: 0x06002781 RID: 10113
		private delegate void SetIsSubSceneDelegate(int sceneHandle, bool value);

		// Token: 0x02000746 RID: 1862
		// (Invoke) Token: 0x06002783 RID: 10115
		private delegate bool GetIsLoadedInternalDelegate(int sceneHandle);

		// Token: 0x02000747 RID: 1863
		// (Invoke) Token: 0x06002785 RID: 10117
		private delegate Scene.LoadingState GetLoadingStateInternalDelegate(int sceneHandle);

		// Token: 0x02000748 RID: 1864
		// (Invoke) Token: 0x06002787 RID: 10119
		private delegate bool GetIsDirtyInternalDelegate(int sceneHandle);

		// Token: 0x02000749 RID: 1865
		// (Invoke) Token: 0x06002789 RID: 10121
		private delegate int GetDirtyIDDelegate(int sceneHandle);

		// Token: 0x0200074A RID: 1866
		// (Invoke) Token: 0x0600278B RID: 10123
		private delegate int GetBuildIndexInternalDelegate(int sceneHandle);

		// Token: 0x0200074B RID: 1867
		// (Invoke) Token: 0x0600278D RID: 10125
		private delegate int GetRootCountInternalDelegate(int sceneHandle);

		// Token: 0x0200074C RID: 1868
		// (Invoke) Token: 0x0600278F RID: 10127
		private delegate void GetRootGameObjectsInternalDelegate(int sceneHandle, IntPtr resultRootList);
	}
}
