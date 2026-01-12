using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000121 RID: 289
	public class ProcessModuleCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060010C3 RID: 4291 RVA: 0x00056CF0 File Offset: 0x00054EF0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessModuleCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModuleCollection.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00056D3C File Offset: 0x00054F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583043, XrefRangeEnd = 583046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessModuleCollection(Il2CppReferenceArray<ProcessModule> processModules)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processModules);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModuleCollection.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_ProcessModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004A1 RID: 1185
		public unsafe ProcessModule this[int index]
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 583049, RefRangeEnd = 583051, XrefRangeStart = 583046, XrefRangeEnd = 583049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModuleCollection.NativeMethodInfoPtr_get_Item_Public_get_ProcessModule_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProcessModule>(intPtr3) : null;
				}
			}
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x00056E08 File Offset: 0x00055008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583051, XrefRangeEnd = 583053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(ProcessModule module)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(module);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModuleCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_ProcessModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x00056E70 File Offset: 0x00055070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583053, XrefRangeEnd = 583055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(ProcessModule module)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(module);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModuleCollection.NativeMethodInfoPtr_Contains_Public_Boolean_ProcessModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00056ED8 File Offset: 0x000550D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583055, XrefRangeEnd = 583057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<ProcessModule> array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModuleCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_ProcessModule_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x00056F44 File Offset: 0x00055144
		// Note: this type is marked as 'beforefieldinit'.
		static ProcessModuleCollection()
		{
			Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ProcessModuleCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr);
			ProcessModuleCollection.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr, 100665416);
			ProcessModuleCollection.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_ProcessModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr, 100665417);
			ProcessModuleCollection.NativeMethodInfoPtr_get_Item_Public_get_ProcessModule_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr, 100665418);
			ProcessModuleCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_ProcessModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr, 100665419);
			ProcessModuleCollection.NativeMethodInfoPtr_Contains_Public_Boolean_ProcessModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr, 100665420);
			ProcessModuleCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_ProcessModule_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModuleCollection>.NativeClassPtr, 100665421);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x00056FEC File Offset: 0x000551EC
		public ProcessModuleCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D26 RID: 3366
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000D27 RID: 3367
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_ProcessModule_0;

		// Token: 0x04000D28 RID: 3368
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_ProcessModule_Int32_0;

		// Token: 0x04000D29 RID: 3369
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_ProcessModule_0;

		// Token: 0x04000D2A RID: 3370
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_ProcessModule_0;

		// Token: 0x04000D2B RID: 3371
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_ProcessModule_Int32_0;
	}
}
