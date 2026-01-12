using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000024 RID: 36
	public class Modulator : Object
	{
		// Token: 0x06000154 RID: 340 RVA: 0x000077F8 File Offset: 0x000059F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124645, RefRangeEnd = 1124647, XrefRangeStart = 1124635, XrefRangeEnd = 1124645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Modulator(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Modulator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Modulator.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000785C File Offset: 0x00005A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124647, XrefRangeEnd = 1124653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Modulator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000078B4 File Offset: 0x00005AB4
		// Note: this type is marked as 'beforefieldinit'.
		static Modulator()
		{
			Il2CppClassPointerStore<Modulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "Modulator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Modulator>.NativeClassPtr);
			Modulator.NativeFieldInfoPtr_sourceModulationData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modulator>.NativeClassPtr, "sourceModulationData");
			Modulator.NativeFieldInfoPtr_destinationGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modulator>.NativeClassPtr, "destinationGenerator");
			Modulator.NativeFieldInfoPtr_amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modulator>.NativeClassPtr, "amount");
			Modulator.NativeFieldInfoPtr_sourceModulationAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modulator>.NativeClassPtr, "sourceModulationAmount");
			Modulator.NativeFieldInfoPtr_sourceTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Modulator>.NativeClassPtr, "sourceTransform");
			Modulator.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Modulator>.NativeClassPtr, 100663408);
			Modulator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Modulator>.NativeClassPtr, 100663409);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000245C File Offset: 0x0000065C
		public Modulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00007970 File Offset: 0x00005B70
		// (set) Token: 0x06000159 RID: 345 RVA: 0x000079A4 File Offset: 0x00005BA4
		public unsafe ModulatorType sourceModulationData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_sourceModulationData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModulatorType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_sourceModulationData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600015A RID: 346 RVA: 0x000079CC File Offset: 0x00005BCC
		// (set) Token: 0x0600015B RID: 347 RVA: 0x000079F4 File Offset: 0x00005BF4
		public unsafe GeneratorEnum destinationGenerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_destinationGenerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_destinationGenerator)) = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00007A18 File Offset: 0x00005C18
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00007A40 File Offset: 0x00005C40
		public unsafe short amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_amount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_amount)) = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00007A64 File Offset: 0x00005C64
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00007A98 File Offset: 0x00005C98
		public unsafe ModulatorType sourceModulationAmount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_sourceModulationAmount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModulatorType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_sourceModulationAmount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00007AC0 File Offset: 0x00005CC0
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00007AE8 File Offset: 0x00005CE8
		public unsafe TransformEnum sourceTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_sourceTransform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Modulator.NativeFieldInfoPtr_sourceTransform)) = value;
			}
		}

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeFieldInfoPtr_sourceModulationData;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr_destinationGenerator;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_amount;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_sourceModulationAmount;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeFieldInfoPtr_sourceTransform;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
