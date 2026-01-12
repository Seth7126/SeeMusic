using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.Threading.Unity
{
	// Token: 0x020000AF RID: 175
	public static class ThreadManagement : Object
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x000184C0 File Offset: 0x000166C0
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x00018504 File Offset: 0x00016704
		public unsafe static int MainThreadId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116810, XrefRangeEnd = 1116812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadManagement.NativeMethodInfoPtr_get_MainThreadId_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116812, XrefRangeEnd = 1116814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadManagement.NativeMethodInfoPtr_set_MainThreadId_Private_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001854C File Offset: 0x0001674C
		[CallerCount(124)]
		[CachedScanResults(RefRangeStart = 579011, RefRangeEnd = 579135, XrefRangeStart = 579011, XrefRangeEnd = 579135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCurrentThreadId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadManagement.NativeMethodInfoPtr_GetCurrentThreadId_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00018590 File Offset: 0x00016790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116814, XrefRangeEnd = 1116818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadManagement.NativeMethodInfoPtr_Initialize_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x000185C4 File Offset: 0x000167C4
		public unsafe static bool IsMainThread
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116818, XrefRangeEnd = 1116822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadManagement.NativeMethodInfoPtr_get_IsMainThread_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00018608 File Offset: 0x00016808
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadManagement()
		{
			Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Threading.Unity", "ThreadManagement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr);
			ThreadManagement.NativeFieldInfoPtr_field_Private_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr, "<MainThreadId>k__BackingField");
			ThreadManagement.NativeMethodInfoPtr_get_MainThreadId_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr, 100663791);
			ThreadManagement.NativeMethodInfoPtr_set_MainThreadId_Private_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr, 100663792);
			ThreadManagement.NativeMethodInfoPtr_GetCurrentThreadId_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr, 100663793);
			ThreadManagement.NativeMethodInfoPtr_Initialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr, 100663794);
			ThreadManagement.NativeMethodInfoPtr_get_IsMainThread_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadManagement>.NativeClassPtr, 100663795);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00004557 File Offset: 0x00002757
		public ThreadManagement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x000186B0 File Offset: 0x000168B0
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x000186CE File Offset: 0x000168CE
		public unsafe static int field_Private_Static_Int32_0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ThreadManagement.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadManagement.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&value));
			}
		}

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_get_MainThreadId_Public_Static_get_Int32_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_set_MainThreadId_Private_Static_set_Void_Int32_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentThreadId_Public_Static_Int32_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_get_IsMainThread_Public_Static_get_Boolean_0;
	}
}
