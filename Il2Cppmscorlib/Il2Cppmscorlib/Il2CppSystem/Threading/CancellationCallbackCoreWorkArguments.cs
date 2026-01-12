using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200026A RID: 618
	public sealed class CancellationCallbackCoreWorkArguments : ValueType
	{
		// Token: 0x06001E07 RID: 7687 RVA: 0x000B27F0 File Offset: 0x000B09F0
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 560081, RefRangeEnd = 560105, XrefRangeStart = 560081, XrefRangeEnd = 560105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationCallbackCoreWorkArguments(SparselyPopulatedArrayFragment<CancellationCallbackInfo> currArrayFragment, int currArrayIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationCallbackCoreWorkArguments>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currArrayFragment);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currArrayIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationCallbackCoreWorkArguments.NativeMethodInfoPtr__ctor_Public_Void_SparselyPopulatedArrayFragment_1_CancellationCallbackInfo_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x000B286C File Offset: 0x000B0A6C
		// Note: this type is marked as 'beforefieldinit'.
		static CancellationCallbackCoreWorkArguments()
		{
			Il2CppClassPointerStore<CancellationCallbackCoreWorkArguments>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "CancellationCallbackCoreWorkArguments");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationCallbackCoreWorkArguments>.NativeClassPtr);
			CancellationCallbackCoreWorkArguments.NativeFieldInfoPtr__currArrayFragment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackCoreWorkArguments>.NativeClassPtr, "_currArrayFragment");
			CancellationCallbackCoreWorkArguments.NativeFieldInfoPtr__currArrayIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackCoreWorkArguments>.NativeClassPtr, "_currArrayIndex");
			CancellationCallbackCoreWorkArguments.NativeMethodInfoPtr__ctor_Public_Void_SparselyPopulatedArrayFragment_1_CancellationCallbackInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationCallbackCoreWorkArguments>.NativeClassPtr, 100667910);
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x00007B0B File Offset: 0x00005D0B
		public CancellationCallbackCoreWorkArguments(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x000B28D8 File Offset: 0x000B0AD8
		public CancellationCallbackCoreWorkArguments()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationCallbackCoreWorkArguments>.NativeClassPtr))
		{
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x000B28EC File Offset: 0x000B0AEC
		// (set) Token: 0x06001E0C RID: 7692 RVA: 0x000B2920 File Offset: 0x000B0B20
		public unsafe SparselyPopulatedArrayFragment<CancellationCallbackInfo> _currArrayFragment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackCoreWorkArguments.NativeFieldInfoPtr__currArrayFragment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<CancellationCallbackInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackCoreWorkArguments.NativeFieldInfoPtr__currArrayFragment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x000B2948 File Offset: 0x000B0B48
		// (set) Token: 0x06001E0E RID: 7694 RVA: 0x000B2970 File Offset: 0x000B0B70
		public unsafe int _currArrayIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackCoreWorkArguments.NativeFieldInfoPtr__currArrayIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackCoreWorkArguments.NativeFieldInfoPtr__currArrayIndex)) = value;
			}
		}

		// Token: 0x04001D49 RID: 7497
		private static readonly IntPtr NativeFieldInfoPtr__currArrayFragment;

		// Token: 0x04001D4A RID: 7498
		private static readonly IntPtr NativeFieldInfoPtr__currArrayIndex;

		// Token: 0x04001D4B RID: 7499
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SparselyPopulatedArrayFragment_1_CancellationCallbackInfo_Int32_0;
	}
}
