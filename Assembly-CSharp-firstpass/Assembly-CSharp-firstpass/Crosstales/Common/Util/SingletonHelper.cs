using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.SceneManagement;

namespace Crosstales.Common.Util
{
	// Token: 0x02000092 RID: 146
	public class SingletonHelper : Object
	{
		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000309E0 File Offset: 0x0002EBE0
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x00030A24 File Offset: 0x0002EC24
		public unsafe static bool isQuitting
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039679, XrefRangeEnd = 1039683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SingletonHelper.NativeMethodInfoPtr_get_isQuitting_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039683, XrefRangeEnd = 1039687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SingletonHelper.NativeMethodInfoPtr_set_isQuitting_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00030A6C File Offset: 0x0002EC6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1039746, RefRangeEnd = 1039747, XrefRangeStart = 1039687, XrefRangeEnd = 1039746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SingletonHelper.NativeMethodInfoPtr_initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00030AA0 File Offset: 0x0002ECA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039747, XrefRangeEnd = 1039773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void onSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SingletonHelper.NativeMethodInfoPtr_onSceneLoaded_Private_Static_Void_Scene_LoadSceneMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00030AF8 File Offset: 0x0002ECF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039773, XrefRangeEnd = 1039796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void onQuitting()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SingletonHelper.NativeMethodInfoPtr_onQuitting_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00030B2C File Offset: 0x0002ED2C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SingletonHelper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SingletonHelper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00030B78 File Offset: 0x0002ED78
		// Note: this type is marked as 'beforefieldinit'.
		static SingletonHelper()
		{
			Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "SingletonHelper");
			SingletonHelper.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, "<isQuitting>k__BackingField");
			SingletonHelper.NativeFieldInfoPtr_isInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, "isInitialized");
			SingletonHelper.NativeMethodInfoPtr_get_isQuitting_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, 100664395);
			SingletonHelper.NativeMethodInfoPtr_set_isQuitting_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, 100664396);
			SingletonHelper.NativeMethodInfoPtr_initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, 100664398);
			SingletonHelper.NativeMethodInfoPtr_onSceneLoaded_Private_Static_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, 100664399);
			SingletonHelper.NativeMethodInfoPtr_onQuitting_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, 100664400);
			SingletonHelper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SingletonHelper>.NativeClassPtr, 100664401);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x000027A0 File Offset: 0x000009A0
		public SingletonHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00030C40 File Offset: 0x0002EE40
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00030C5E File Offset: 0x0002EE5E
		public unsafe static bool field_Private_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SingletonHelper.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SingletonHelper.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00030C70 File Offset: 0x0002EE70
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00030C8E File Offset: 0x0002EE8E
		public unsafe static bool isInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SingletonHelper.NativeFieldInfoPtr_isInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SingletonHelper.NativeFieldInfoPtr_isInitialized, (void*)(&value));
			}
		}

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeFieldInfoPtr_isInitialized;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeMethodInfoPtr_get_isQuitting_Public_Static_get_Boolean_0;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeMethodInfoPtr_set_isQuitting_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr_initialize_Private_Static_Void_0;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr_onSceneLoaded_Private_Static_Void_Scene_LoadSceneMode_0;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr_onQuitting_Private_Static_Void_0;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
