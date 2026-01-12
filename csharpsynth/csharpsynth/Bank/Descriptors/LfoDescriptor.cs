using System;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Components.Generators;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x0200004B RID: 75
	public class LfoDescriptor : Object
	{
		// Token: 0x060003CE RID: 974 RVA: 0x00011938 File Offset: 0x0000FB38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1126540, RefRangeEnd = 1126543, XrefRangeStart = 1126534, XrefRangeEnd = 1126540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LfoDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LfoDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00011984 File Offset: 0x0000FB84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126562, RefRangeEnd = 1126563, XrefRangeStart = 1126543, XrefRangeEnd = 1126562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LfoDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000119EC File Offset: 0x0000FBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126563, XrefRangeEnd = 1126567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Generator GetGenerator(WaveformEnum waveform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref waveform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LfoDescriptor.NativeMethodInfoPtr_GetGenerator_Private_Static_Generator_WaveformEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr3) : null;
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00011A48 File Offset: 0x0000FC48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126567, XrefRangeEnd = 1126572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LfoDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00011A8C File Offset: 0x0000FC8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126572, XrefRangeEnd = 1126577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckValidParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LfoDescriptor.NativeMethodInfoPtr_CheckValidParameters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00011AD0 File Offset: 0x0000FCD0
		// Note: this type is marked as 'beforefieldinit'.
		static LfoDescriptor()
		{
			Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Descriptors", "LfoDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr);
			LfoDescriptor.NativeFieldInfoPtr_DelayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, "DelayTime");
			LfoDescriptor.NativeFieldInfoPtr_Frequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, "Frequency");
			LfoDescriptor.NativeFieldInfoPtr_Depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, "Depth");
			LfoDescriptor.NativeFieldInfoPtr_Generator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, "Generator");
			LfoDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, 100663573);
			LfoDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, 100663574);
			LfoDescriptor.NativeMethodInfoPtr_GetGenerator_Private_Static_Generator_WaveformEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, 100663575);
			LfoDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, 100663576);
			LfoDescriptor.NativeMethodInfoPtr_CheckValidParameters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LfoDescriptor>.NativeClassPtr, 100663577);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000245C File Offset: 0x0000065C
		public LfoDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00011BB4 File Offset: 0x0000FDB4
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x00011BDC File Offset: 0x0000FDDC
		public unsafe float DelayTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_DelayTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_DelayTime)) = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00011C00 File Offset: 0x0000FE00
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x00011C28 File Offset: 0x0000FE28
		public unsafe float Frequency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_Frequency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_Frequency)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00011C4C File Offset: 0x0000FE4C
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00011C74 File Offset: 0x0000FE74
		public unsafe float Depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_Depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_Depth)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00011C98 File Offset: 0x0000FE98
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00011CCC File Offset: 0x0000FECC
		public unsafe Generator Generator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_Generator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LfoDescriptor.NativeFieldInfoPtr_Generator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeFieldInfoPtr_DelayTime;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeFieldInfoPtr_Frequency;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeFieldInfoPtr_Depth;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeFieldInfoPtr_Generator;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_GetGenerator_Private_Static_Generator_WaveformEnum_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDefault_Private_Void_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_CheckValidParameters_Private_Void_0;
	}
}
