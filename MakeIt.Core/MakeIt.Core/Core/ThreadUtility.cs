using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MakeIt.Core
{
	// Token: 0x0200001E RID: 30
	public static class ThreadUtility : Object
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x000054C4 File Offset: 0x000036C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180508, XrefRangeEnd = 1180513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnLoad()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadUtility.NativeMethodInfoPtr_OnLoad_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000054F8 File Offset: 0x000036F8
		public unsafe static bool isMainThread
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180513, XrefRangeEnd = 1180515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadUtility.NativeMethodInfoPtr_get_isMainThread_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000553C File Offset: 0x0000373C
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadUtility()
		{
			Il2CppClassPointerStore<ThreadUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Core.dll", "MakeIt.Core", "ThreadUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadUtility>.NativeClassPtr);
			ThreadUtility.NativeFieldInfoPtr__mainThreadIdentified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadUtility>.NativeClassPtr, "_mainThreadIdentified");
			ThreadUtility.NativeFieldInfoPtr__mainThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadUtility>.NativeClassPtr, "_mainThreadId");
			ThreadUtility.NativeMethodInfoPtr_OnLoad_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadUtility>.NativeClassPtr, 100663373);
			ThreadUtility.NativeMethodInfoPtr_get_isMainThread_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadUtility>.NativeClassPtr, 100663374);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000020DC File Offset: 0x000002DC
		public ThreadUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000055BC File Offset: 0x000037BC
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000055DA File Offset: 0x000037DA
		public unsafe static bool _mainThreadIdentified
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ThreadUtility.NativeFieldInfoPtr__mainThreadIdentified, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadUtility.NativeFieldInfoPtr__mainThreadIdentified, (void*)(&value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000055EC File Offset: 0x000037EC
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x0000560A File Offset: 0x0000380A
		public unsafe static int _mainThreadId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ThreadUtility.NativeFieldInfoPtr__mainThreadId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadUtility.NativeFieldInfoPtr__mainThreadId, (void*)(&value));
			}
		}

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr__mainThreadIdentified;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr__mainThreadId;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_OnLoad_Private_Static_Void_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_get_isMainThread_Public_Static_get_Boolean_0;
	}
}
