using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x0200043E RID: 1086
	public class MovingAverage : Object
	{
		// Token: 0x170025C6 RID: 9670
		// (get) Token: 0x0600C4F4 RID: 50420 RVA: 0x004122F0 File Offset: 0x004104F0
		public unsafe int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466692, XrefRangeEnd = 466693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingAverage.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170025C7 RID: 9671
		// (get) Token: 0x0600C4F5 RID: 50421 RVA: 0x00412340 File Offset: 0x00410540
		public unsafe int Average
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466693, XrefRangeEnd = 466694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingAverage.NativeMethodInfoPtr_get_Average_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600C4F6 RID: 50422 RVA: 0x00412390 File Offset: 0x00410590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466694, XrefRangeEnd = 466703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MovingAverage()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingAverage.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4F7 RID: 50423 RVA: 0x004123DC File Offset: 0x004105DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466703, XrefRangeEnd = 466711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MovingAverage(int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingAverage.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600C4F8 RID: 50424 RVA: 0x0041243C File Offset: 0x0041063C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466711, XrefRangeEnd = 466718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(int newSample)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newSample;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingAverage.NativeMethodInfoPtr_Add_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600C4F9 RID: 50425 RVA: 0x00412490 File Offset: 0x00410690
		// Note: this type is marked as 'beforefieldinit'.
		static MovingAverage()
		{
			Il2CppClassPointerStore<MovingAverage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MovingAverage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr);
			MovingAverage.NativeFieldInfoPtr_samples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, "samples");
			MovingAverage.NativeFieldInfoPtr_windowSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, "windowSize");
			MovingAverage.NativeFieldInfoPtr_sampleAccumulator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, "sampleAccumulator");
			MovingAverage.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, 100694594);
			MovingAverage.NativeMethodInfoPtr_get_Average_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, 100694595);
			MovingAverage.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, 100694596);
			MovingAverage.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, 100694597);
			MovingAverage.NativeMethodInfoPtr_Add_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingAverage>.NativeClassPtr, 100694598);
		}

		// Token: 0x0600C4FA RID: 50426 RVA: 0x00003C40 File Offset: 0x00001E40
		public MovingAverage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170025C3 RID: 9667
		// (get) Token: 0x0600C4FB RID: 50427 RVA: 0x00412560 File Offset: 0x00410760
		// (set) Token: 0x0600C4FC RID: 50428 RVA: 0x00412594 File Offset: 0x00410794
		public unsafe Queue<int> samples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingAverage.NativeFieldInfoPtr_samples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingAverage.NativeFieldInfoPtr_samples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170025C4 RID: 9668
		// (get) Token: 0x0600C4FD RID: 50429 RVA: 0x004125BC File Offset: 0x004107BC
		// (set) Token: 0x0600C4FE RID: 50430 RVA: 0x004125E4 File Offset: 0x004107E4
		public unsafe int windowSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingAverage.NativeFieldInfoPtr_windowSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingAverage.NativeFieldInfoPtr_windowSize)) = value;
			}
		}

		// Token: 0x170025C5 RID: 9669
		// (get) Token: 0x0600C4FF RID: 50431 RVA: 0x00412608 File Offset: 0x00410808
		// (set) Token: 0x0600C500 RID: 50432 RVA: 0x00412630 File Offset: 0x00410830
		public unsafe int sampleAccumulator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingAverage.NativeFieldInfoPtr_sampleAccumulator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingAverage.NativeFieldInfoPtr_sampleAccumulator)) = value;
			}
		}

		// Token: 0x04009FE5 RID: 40933
		private static readonly IntPtr NativeFieldInfoPtr_samples;

		// Token: 0x04009FE6 RID: 40934
		private static readonly IntPtr NativeFieldInfoPtr_windowSize;

		// Token: 0x04009FE7 RID: 40935
		private static readonly IntPtr NativeFieldInfoPtr_sampleAccumulator;

		// Token: 0x04009FE8 RID: 40936
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04009FE9 RID: 40937
		private static readonly IntPtr NativeMethodInfoPtr_get_Average_Public_get_Int32_0;

		// Token: 0x04009FEA RID: 40938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009FEB RID: 40939
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04009FEC RID: 40940
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_Int32_0;
	}
}
