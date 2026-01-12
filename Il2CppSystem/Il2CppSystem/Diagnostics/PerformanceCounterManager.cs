using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200039C RID: 924
	public sealed class PerformanceCounterManager : Object
	{
		// Token: 0x060033C7 RID: 13255 RVA: 0x00107964 File Offset: 0x00105B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620294, XrefRangeEnd = 620297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x001079B0 File Offset: 0x00105BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620297, XrefRangeEnd = 620300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Diagnostics_ICollectData_CloseData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterManager.NativeMethodInfoPtr_System_Diagnostics_ICollectData_CloseData_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x001079F4 File Offset: 0x00105BF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620300, XrefRangeEnd = 620303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Diagnostics_ICollectData_CollectData(int callIdx, IntPtr valueNamePtr, IntPtr dataPtr, int totalBytes, out IntPtr res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref callIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueNamePtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalBytes;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &res;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterManager.NativeMethodInfoPtr_System_Diagnostics_ICollectData_CollectData_Private_Virtual_Final_New_Void_Int32_IntPtr_IntPtr_Int32_byref_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x00107A98 File Offset: 0x00105C98
		// Note: this type is marked as 'beforefieldinit'.
		static PerformanceCounterManager()
		{
			Il2CppClassPointerStore<PerformanceCounterManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "PerformanceCounterManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerformanceCounterManager>.NativeClassPtr);
			PerformanceCounterManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterManager>.NativeClassPtr, 100669727);
			PerformanceCounterManager.NativeMethodInfoPtr_System_Diagnostics_ICollectData_CloseData_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterManager>.NativeClassPtr, 100669728);
			PerformanceCounterManager.NativeMethodInfoPtr_System_Diagnostics_ICollectData_CollectData_Private_Virtual_Final_New_Void_Int32_IntPtr_IntPtr_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterManager>.NativeClassPtr, 100669729);
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x0000257C File Offset: 0x0000077C
		public PerformanceCounterManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400282E RID: 10286
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400282F RID: 10287
		private static readonly IntPtr NativeMethodInfoPtr_System_Diagnostics_ICollectData_CloseData_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002830 RID: 10288
		private static readonly IntPtr NativeMethodInfoPtr_System_Diagnostics_ICollectData_CollectData_Private_Virtual_Final_New_Void_Int32_IntPtr_IntPtr_Int32_byref_IntPtr_0;
	}
}
