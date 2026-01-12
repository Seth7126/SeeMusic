using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200002D RID: 45
	public class Zone : Object
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00009FEC File Offset: 0x000081EC
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000A044 File Offset: 0x00008244
		public unsafe Il2CppReferenceArray<Modulator> Modulators
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zone.NativeMethodInfoPtr_get_Modulators_Public_get_Il2CppReferenceArray_1_Modulator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Modulator>>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zone.NativeMethodInfoPtr_set_Modulators_Public_set_Void_Il2CppReferenceArray_1_Modulator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000A0A0 File Offset: 0x000082A0
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000A0F8 File Offset: 0x000082F8
		public unsafe Il2CppReferenceArray<Generator> Generators
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zone.NativeMethodInfoPtr_get_Generators_Public_get_Il2CppReferenceArray_1_Generator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Generator>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zone.NativeMethodInfoPtr_set_Generators_Public_set_Void_Il2CppReferenceArray_1_Generator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000A154 File Offset: 0x00008354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125068, XrefRangeEnd = 1125077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Zone.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000A1AC File Offset: 0x000083AC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Zone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Zone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000A1F8 File Offset: 0x000083F8
		// Note: this type is marked as 'beforefieldinit'.
		static Zone()
		{
			Il2CppClassPointerStore<Zone>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "Zone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Zone>.NativeClassPtr);
			Zone.NativeFieldInfoPtr_modulators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zone>.NativeClassPtr, "modulators");
			Zone.NativeFieldInfoPtr_generators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zone>.NativeClassPtr, "generators");
			Zone.NativeMethodInfoPtr_get_Modulators_Public_get_Il2CppReferenceArray_1_Modulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zone>.NativeClassPtr, 100663454);
			Zone.NativeMethodInfoPtr_set_Modulators_Public_set_Void_Il2CppReferenceArray_1_Modulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zone>.NativeClassPtr, 100663455);
			Zone.NativeMethodInfoPtr_get_Generators_Public_get_Il2CppReferenceArray_1_Generator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zone>.NativeClassPtr, 100663456);
			Zone.NativeMethodInfoPtr_set_Generators_Public_set_Void_Il2CppReferenceArray_1_Generator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zone>.NativeClassPtr, 100663457);
			Zone.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zone>.NativeClassPtr, 100663458);
			Zone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zone>.NativeClassPtr, 100663459);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000245C File Offset: 0x0000065C
		public Zone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000A2C8 File Offset: 0x000084C8
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000A2FC File Offset: 0x000084FC
		public unsafe Il2CppReferenceArray<Modulator> modulators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zone.NativeFieldInfoPtr_modulators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Modulator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zone.NativeFieldInfoPtr_modulators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000A324 File Offset: 0x00008524
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000A358 File Offset: 0x00008558
		public unsafe Il2CppReferenceArray<Generator> generators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zone.NativeFieldInfoPtr_generators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Generator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zone.NativeFieldInfoPtr_generators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeFieldInfoPtr_modulators;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeFieldInfoPtr_generators;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_get_Modulators_Public_get_Il2CppReferenceArray_1_Modulator_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_set_Modulators_Public_set_Void_Il2CppReferenceArray_1_Modulator_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_get_Generators_Public_get_Il2CppReferenceArray_1_Generator_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_set_Generators_Public_set_Void_Il2CppReferenceArray_1_Generator_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
