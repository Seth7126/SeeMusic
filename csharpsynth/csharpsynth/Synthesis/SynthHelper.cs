using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000015 RID: 21
	public static class SynthHelper : Object
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00004E18 File Offset: 0x00003018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124307, RefRangeEnd = 1124308, XrefRangeStart = 1124307, XrefRangeEnd = 1124307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double Clamp(double value, double min, double max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004E94 File Offset: 0x00003094
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1124308, RefRangeEnd = 1124314, XrefRangeStart = 1124308, XrefRangeEnd = 1124308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Clamp(float value, float min, float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004F10 File Offset: 0x00003110
		[CallerCount(0)]
		public unsafe static int Clamp(int value, int min, int max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004F8C File Offset: 0x0000318C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1124314, RefRangeEnd = 1124318, XrefRangeStart = 1124314, XrefRangeEnd = 1124314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short Clamp(short value, short min, short max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Int16_Int16_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005008 File Offset: 0x00003208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124322, RefRangeEnd = 1124323, XrefRangeStart = 1124318, XrefRangeEnd = 1124322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double DBtoLinear(double dBvalue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dBvalue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthHelper.NativeMethodInfoPtr_DBtoLinear_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000505C File Offset: 0x0000325C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1124327, RefRangeEnd = 1124330, XrefRangeStart = 1124323, XrefRangeEnd = 1124327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double KeyToFrequency(double key, int rootkey)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rootkey;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthHelper.NativeMethodInfoPtr_KeyToFrequency_Public_Static_Double_Double_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000050C4 File Offset: 0x000032C4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1124335, RefRangeEnd = 1124346, XrefRangeStart = 1124330, XrefRangeEnd = 1124335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double CentsToPitch(int cents)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cents;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthHelper.NativeMethodInfoPtr_CentsToPitch_Public_Static_Double_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005118 File Offset: 0x00003318
		// Note: this type is marked as 'beforefieldinit'.
		static SynthHelper()
		{
			Il2CppClassPointerStore<SynthHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "SynthHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr);
			SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr, 100663361);
			SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr, 100663362);
			SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr, 100663363);
			SynthHelper.NativeMethodInfoPtr_Clamp_Public_Static_Int16_Int16_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr, 100663364);
			SynthHelper.NativeMethodInfoPtr_DBtoLinear_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr, 100663365);
			SynthHelper.NativeMethodInfoPtr_KeyToFrequency_Public_Static_Double_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr, 100663366);
			SynthHelper.NativeMethodInfoPtr_CentsToPitch_Public_Static_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthHelper>.NativeClassPtr, 100663367);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000245C File Offset: 0x0000065C
		public SynthHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_Clamp_Public_Static_Double_Double_Double_Double_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_Clamp_Public_Static_Single_Single_Single_Single_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_Clamp_Public_Static_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_Clamp_Public_Static_Int16_Int16_Int16_Int16_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_DBtoLinear_Public_Static_Double_Double_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_KeyToFrequency_Public_Static_Double_Double_Int32_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_CentsToPitch_Public_Static_Double_Int32_0;
	}
}
