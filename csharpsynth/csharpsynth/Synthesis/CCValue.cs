using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000013 RID: 19
	[StructLayout(2)]
	public struct CCValue
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004A4C File Offset: 0x00002C4C
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00004A90 File Offset: 0x00002C90
		public unsafe byte Coarse
		{
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 576869, RefRangeEnd = 576901, XrefRangeStart = 576869, XrefRangeEnd = 576901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_get_Coarse_Public_get_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124269, XrefRangeEnd = 1124270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_set_Coarse_Public_set_Void_Byte_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00004AD8 File Offset: 0x00002CD8
		public unsafe byte Fine
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124270, XrefRangeEnd = 1124271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_set_Fine_Public_set_Void_Byte_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004B20 File Offset: 0x00002D20
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004B64 File Offset: 0x00002D64
		public unsafe short Combined
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_get_Combined_Public_get_Int16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124271, XrefRangeEnd = 1124272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_set_Combined_Public_set_Void_Int16_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004BAC File Offset: 0x00002DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124272, XrefRangeEnd = 1124281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004BE8 File Offset: 0x00002DE8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1124285, RefRangeEnd = 1124292, XrefRangeStart = 1124281, XrefRangeEnd = 1124285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCombined()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_UpdateCombined_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004C1C File Offset: 0x00002E1C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1124296, RefRangeEnd = 1124307, XrefRangeStart = 1124292, XrefRangeEnd = 1124296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCoarseFinePair()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CCValue.NativeMethodInfoPtr_UpdateCoarseFinePair_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004C50 File Offset: 0x00002E50
		// Note: this type is marked as 'beforefieldinit'.
		static CCValue()
		{
			Il2CppClassPointerStore<CCValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "CCValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CCValue>.NativeClassPtr);
			CCValue.NativeFieldInfoPtr_coarseValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CCValue>.NativeClassPtr, "coarseValue");
			CCValue.NativeFieldInfoPtr_fineValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CCValue>.NativeClassPtr, "fineValue");
			CCValue.NativeFieldInfoPtr_combined = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CCValue>.NativeClassPtr, "combined");
			CCValue.NativeMethodInfoPtr_get_Coarse_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663353);
			CCValue.NativeMethodInfoPtr_set_Coarse_Public_set_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663354);
			CCValue.NativeMethodInfoPtr_set_Fine_Public_set_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663355);
			CCValue.NativeMethodInfoPtr_get_Combined_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663356);
			CCValue.NativeMethodInfoPtr_set_Combined_Public_set_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663357);
			CCValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663358);
			CCValue.NativeMethodInfoPtr_UpdateCombined_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663359);
			CCValue.NativeMethodInfoPtr_UpdateCoarseFinePair_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CCValue>.NativeClassPtr, 100663360);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004D5C File Offset: 0x00002F5C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CCValue>.NativeClassPtr, ref this));
		}

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_coarseValue;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_fineValue;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_combined;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_get_Coarse_Public_get_Byte_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_set_Coarse_Public_set_Void_Byte_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_set_Fine_Public_set_Void_Byte_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_get_Combined_Public_get_Int16_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_set_Combined_Public_set_Void_Int16_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCombined_Private_Void_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCoarseFinePair_Private_Void_0;

		// Token: 0x04000084 RID: 132
		[FieldOffset(0)]
		public byte coarseValue;

		// Token: 0x04000085 RID: 133
		[FieldOffset(1)]
		public byte fineValue;

		// Token: 0x04000086 RID: 134
		[FieldOffset(2)]
		public short combined;
	}
}
