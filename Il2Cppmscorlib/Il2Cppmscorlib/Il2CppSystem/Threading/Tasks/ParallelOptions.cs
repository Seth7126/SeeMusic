using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002CA RID: 714
	public class ParallelOptions : Object
	{
		// Token: 0x060022E2 RID: 8930 RVA: 0x000C9490 File Offset: 0x000C7690
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297320, RefRangeEnd = 1297321, XrefRangeStart = 1297306, XrefRangeEnd = 1297320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParallelOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x000C94DC File Offset: 0x000C76DC
		public unsafe TaskScheduler TaskScheduler
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelOptions.NativeMethodInfoPtr_get_TaskScheduler_Public_get_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x000C9534 File Offset: 0x000C7734
		public unsafe TaskScheduler EffectiveTaskScheduler
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1297325, RefRangeEnd = 1297326, XrefRangeStart = 1297321, XrefRangeEnd = 1297325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelOptions.NativeMethodInfoPtr_get_EffectiveTaskScheduler_Internal_get_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x000C958C File Offset: 0x000C778C
		// (set) Token: 0x060022E6 RID: 8934 RVA: 0x000C95DC File Offset: 0x000C77DC
		public unsafe int MaxDegreeOfParallelism
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelOptions.NativeMethodInfoPtr_get_MaxDegreeOfParallelism_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1297326, RefRangeEnd = 1297327, XrefRangeStart = 1297326, XrefRangeEnd = 1297326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelOptions.NativeMethodInfoPtr_set_MaxDegreeOfParallelism_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x000C9630 File Offset: 0x000C7830
		public unsafe CancellationToken CancellationToken
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelOptions.NativeMethodInfoPtr_get_CancellationToken_Public_get_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CancellationToken(intPtr);
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x000C967C File Offset: 0x000C787C
		public unsafe int EffectiveMaxConcurrencyLevel
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1297332, RefRangeEnd = 1297336, XrefRangeStart = 1297327, XrefRangeEnd = 1297332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelOptions.NativeMethodInfoPtr_get_EffectiveMaxConcurrencyLevel_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000C96CC File Offset: 0x000C78CC
		// Note: this type is marked as 'beforefieldinit'.
		static ParallelOptions()
		{
			Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ParallelOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr);
			ParallelOptions.NativeFieldInfoPtr__scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, "_scheduler");
			ParallelOptions.NativeFieldInfoPtr__maxDegreeOfParallelism = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, "_maxDegreeOfParallelism");
			ParallelOptions.NativeFieldInfoPtr__cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, "_cancellationToken");
			ParallelOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, 100668444);
			ParallelOptions.NativeMethodInfoPtr_get_TaskScheduler_Public_get_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, 100668445);
			ParallelOptions.NativeMethodInfoPtr_get_EffectiveTaskScheduler_Internal_get_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, 100668446);
			ParallelOptions.NativeMethodInfoPtr_get_MaxDegreeOfParallelism_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, 100668447);
			ParallelOptions.NativeMethodInfoPtr_set_MaxDegreeOfParallelism_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, 100668448);
			ParallelOptions.NativeMethodInfoPtr_get_CancellationToken_Public_get_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, 100668449);
			ParallelOptions.NativeMethodInfoPtr_get_EffectiveMaxConcurrencyLevel_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelOptions>.NativeClassPtr, 100668450);
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x0000215C File Offset: 0x0000035C
		public ParallelOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x000C97C4 File Offset: 0x000C79C4
		// (set) Token: 0x060022EC RID: 8940 RVA: 0x000C97F8 File Offset: 0x000C79F8
		public unsafe TaskScheduler _scheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelOptions.NativeFieldInfoPtr__scheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelOptions.NativeFieldInfoPtr__scheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060022ED RID: 8941 RVA: 0x000C9820 File Offset: 0x000C7A20
		// (set) Token: 0x060022EE RID: 8942 RVA: 0x000C9848 File Offset: 0x000C7A48
		public unsafe int _maxDegreeOfParallelism
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelOptions.NativeFieldInfoPtr__maxDegreeOfParallelism);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelOptions.NativeFieldInfoPtr__maxDegreeOfParallelism)) = value;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060022EF RID: 8943 RVA: 0x000C986C File Offset: 0x000C7A6C
		// (set) Token: 0x060022F0 RID: 8944 RVA: 0x000C989E File Offset: 0x000C7A9E
		public CancellationToken _cancellationToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelOptions.NativeFieldInfoPtr__cancellationToken);
				return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelOptions.NativeFieldInfoPtr__cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04002076 RID: 8310
		private static readonly IntPtr NativeFieldInfoPtr__scheduler;

		// Token: 0x04002077 RID: 8311
		private static readonly IntPtr NativeFieldInfoPtr__maxDegreeOfParallelism;

		// Token: 0x04002078 RID: 8312
		private static readonly IntPtr NativeFieldInfoPtr__cancellationToken;

		// Token: 0x04002079 RID: 8313
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400207A RID: 8314
		private static readonly IntPtr NativeMethodInfoPtr_get_TaskScheduler_Public_get_TaskScheduler_0;

		// Token: 0x0400207B RID: 8315
		private static readonly IntPtr NativeMethodInfoPtr_get_EffectiveTaskScheduler_Internal_get_TaskScheduler_0;

		// Token: 0x0400207C RID: 8316
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxDegreeOfParallelism_Public_get_Int32_0;

		// Token: 0x0400207D RID: 8317
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxDegreeOfParallelism_Public_set_Void_Int32_0;

		// Token: 0x0400207E RID: 8318
		private static readonly IntPtr NativeMethodInfoPtr_get_CancellationToken_Public_get_CancellationToken_0;

		// Token: 0x0400207F RID: 8319
		private static readonly IntPtr NativeMethodInfoPtr_get_EffectiveMaxConcurrencyLevel_Internal_get_Int32_0;
	}
}
