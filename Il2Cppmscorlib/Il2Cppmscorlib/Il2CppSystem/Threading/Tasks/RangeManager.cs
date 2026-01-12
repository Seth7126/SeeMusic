using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002DA RID: 730
	public class RangeManager : Object
	{
		// Token: 0x06002387 RID: 9095 RVA: 0x000CC000 File Offset: 0x000CA200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297977, RefRangeEnd = 1297978, XrefRangeStart = 1297968, XrefRangeEnd = 1297977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RangeManager(long nFromInclusive, long nToExclusive, long nStep, int nNumExpectedWorkers)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RangeManager>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nFromInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nToExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nStep;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nNumExpectedWorkers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RangeManager.NativeMethodInfoPtr__ctor_Internal_Void_Int64_Int64_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x000CC098 File Offset: 0x000CA298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297980, RefRangeEnd = 1297981, XrefRangeStart = 1297978, XrefRangeEnd = 1297980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RangeWorker RegisterNewWorker()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RangeManager.NativeMethodInfoPtr_RegisterNewWorker_Internal_RangeWorker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new RangeWorker(intPtr);
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x000CC0E4 File Offset: 0x000CA2E4
		// Note: this type is marked as 'beforefieldinit'.
		static RangeManager()
		{
			Il2CppClassPointerStore<RangeManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "RangeManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RangeManager>.NativeClassPtr);
			RangeManager.NativeFieldInfoPtr__indexRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeManager>.NativeClassPtr, "_indexRanges");
			RangeManager.NativeFieldInfoPtr__use32BitCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeManager>.NativeClassPtr, "_use32BitCurrentIndex");
			RangeManager.NativeFieldInfoPtr__nCurrentIndexRangeToAssign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeManager>.NativeClassPtr, "_nCurrentIndexRangeToAssign");
			RangeManager.NativeFieldInfoPtr__nStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeManager>.NativeClassPtr, "_nStep");
			RangeManager.NativeMethodInfoPtr__ctor_Internal_Void_Int64_Int64_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RangeManager>.NativeClassPtr, 100668494);
			RangeManager.NativeMethodInfoPtr_RegisterNewWorker_Internal_RangeWorker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RangeManager>.NativeClassPtr, 100668495);
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x0000215C File Offset: 0x0000035C
		public RangeManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600238B RID: 9099 RVA: 0x000CC18C File Offset: 0x000CA38C
		// (set) Token: 0x0600238C RID: 9100 RVA: 0x000CC1C0 File Offset: 0x000CA3C0
		public unsafe Il2CppReferenceArray<IndexRange> _indexRanges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__indexRanges);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IndexRange>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__indexRanges), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600238D RID: 9101 RVA: 0x000CC1E8 File Offset: 0x000CA3E8
		// (set) Token: 0x0600238E RID: 9102 RVA: 0x000CC210 File Offset: 0x000CA410
		public unsafe bool _use32BitCurrentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__use32BitCurrentIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__use32BitCurrentIndex)) = value;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600238F RID: 9103 RVA: 0x000CC234 File Offset: 0x000CA434
		// (set) Token: 0x06002390 RID: 9104 RVA: 0x000CC25C File Offset: 0x000CA45C
		public unsafe int _nCurrentIndexRangeToAssign
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__nCurrentIndexRangeToAssign);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__nCurrentIndexRangeToAssign)) = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x000CC280 File Offset: 0x000CA480
		// (set) Token: 0x06002392 RID: 9106 RVA: 0x000CC2A8 File Offset: 0x000CA4A8
		public unsafe long _nStep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__nStep);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeManager.NativeFieldInfoPtr__nStep)) = value;
			}
		}

		// Token: 0x040020D5 RID: 8405
		private static readonly IntPtr NativeFieldInfoPtr__indexRanges;

		// Token: 0x040020D6 RID: 8406
		private static readonly IntPtr NativeFieldInfoPtr__use32BitCurrentIndex;

		// Token: 0x040020D7 RID: 8407
		private static readonly IntPtr NativeFieldInfoPtr__nCurrentIndexRangeToAssign;

		// Token: 0x040020D8 RID: 8408
		private static readonly IntPtr NativeFieldInfoPtr__nStep;

		// Token: 0x040020D9 RID: 8409
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int64_Int64_Int64_Int32_0;

		// Token: 0x040020DA RID: 8410
		private static readonly IntPtr NativeMethodInfoPtr_RegisterNewWorker_Internal_RangeWorker_0;
	}
}
