using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000261 RID: 609
	[StructLayout(2)]
	public struct SpinWait
	{
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001D92 RID: 7570 RVA: 0x000B0998 File Offset: 0x000AEB98
		public unsafe int Count
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinWait.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x000B09DC File Offset: 0x000AEBDC
		public unsafe bool NextSpinWillYield
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289677, XrefRangeEnd = 1289678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinWait.NativeMethodInfoPtr_get_NextSpinWillYield_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x000B0A20 File Offset: 0x000AEC20
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1289682, RefRangeEnd = 1289699, XrefRangeStart = 1289678, XrefRangeEnd = 1289682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpinOnce()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinWait.NativeMethodInfoPtr_SpinOnce_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x000B0A54 File Offset: 0x000AEC54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1289719, RefRangeEnd = 1289721, XrefRangeStart = 1289699, XrefRangeEnd = 1289719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpinOnce(int sleep1Threshold)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sleep1Threshold;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinWait.NativeMethodInfoPtr_SpinOnce_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x000B0A9C File Offset: 0x000AEC9C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1289741, RefRangeEnd = 1289749, XrefRangeStart = 1289721, XrefRangeEnd = 1289741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpinOnceCore(int sleep1Threshold)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sleep1Threshold;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpinWait.NativeMethodInfoPtr_SpinOnceCore_Private_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x000B0AE4 File Offset: 0x000AECE4
		// Note: this type is marked as 'beforefieldinit'.
		static SpinWait()
		{
			Il2CppClassPointerStore<SpinWait>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SpinWait");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpinWait>.NativeClassPtr);
			SpinWait.NativeFieldInfoPtr_SpinCountforSpinBeforeWait = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, "SpinCountforSpinBeforeWait");
			SpinWait.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, "_count");
			SpinWait.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, 100667859);
			SpinWait.NativeMethodInfoPtr_get_NextSpinWillYield_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, 100667860);
			SpinWait.NativeMethodInfoPtr_SpinOnce_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, 100667861);
			SpinWait.NativeMethodInfoPtr_SpinOnce_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, 100667862);
			SpinWait.NativeMethodInfoPtr_SpinOnceCore_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, 100667863);
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x000B0BA0 File Offset: 0x000AEDA0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SpinWait>.NativeClassPtr, ref this));
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x000B0BB4 File Offset: 0x000AEDB4
		// (set) Token: 0x06001D9A RID: 7578 RVA: 0x000B0BD2 File Offset: 0x000AEDD2
		public unsafe static int SpinCountforSpinBeforeWait
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpinWait.NativeFieldInfoPtr_SpinCountforSpinBeforeWait, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpinWait.NativeFieldInfoPtr_SpinCountforSpinBeforeWait, (void*)(&value));
			}
		}

		// Token: 0x04001CFF RID: 7423
		private static readonly IntPtr NativeFieldInfoPtr_SpinCountforSpinBeforeWait;

		// Token: 0x04001D00 RID: 7424
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x04001D01 RID: 7425
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04001D02 RID: 7426
		private static readonly IntPtr NativeMethodInfoPtr_get_NextSpinWillYield_Public_get_Boolean_0;

		// Token: 0x04001D03 RID: 7427
		private static readonly IntPtr NativeMethodInfoPtr_SpinOnce_Public_Void_0;

		// Token: 0x04001D04 RID: 7428
		private static readonly IntPtr NativeMethodInfoPtr_SpinOnce_Public_Void_Int32_0;

		// Token: 0x04001D05 RID: 7429
		private static readonly IntPtr NativeMethodInfoPtr_SpinOnceCore_Private_Void_Int32_0;

		// Token: 0x04001D06 RID: 7430
		[FieldOffset(0)]
		public int _count;
	}
}
