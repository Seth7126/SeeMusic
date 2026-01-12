using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000028 RID: 40
	public class Sf2Region : Object
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00008E20 File Offset: 0x00007020
		public unsafe Il2CppStructArray<short> Generators
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Region.NativeMethodInfoPtr_get_Generators_Public_get_Il2CppStructArray_1_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr3) : null;
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00008E78 File Offset: 0x00007078
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124700, RefRangeEnd = 1124702, XrefRangeStart = 1124695, XrefRangeEnd = 1124700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sf2Region()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Sf2Region>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Region.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00008EC4 File Offset: 0x000070C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124702, RefRangeEnd = 1124703, XrefRangeStart = 1124702, XrefRangeEnd = 1124702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyDefaultValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Region.NativeMethodInfoPtr_ApplyDefaultValues_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00008F08 File Offset: 0x00007108
		// Note: this type is marked as 'beforefieldinit'.
		static Sf2Region()
		{
			Il2CppClassPointerStore<Sf2Region>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "Sf2Region");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Sf2Region>.NativeClassPtr);
			Sf2Region.NativeFieldInfoPtr_generators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Region>.NativeClassPtr, "generators");
			Sf2Region.NativeMethodInfoPtr_get_Generators_Public_get_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Region>.NativeClassPtr, 100663435);
			Sf2Region.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Region>.NativeClassPtr, 100663436);
			Sf2Region.NativeMethodInfoPtr_ApplyDefaultValues_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Region>.NativeClassPtr, 100663437);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000245C File Offset: 0x0000065C
		public Sf2Region(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00008F88 File Offset: 0x00007188
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00008FBC File Offset: 0x000071BC
		public unsafe Il2CppStructArray<short> generators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Region.NativeFieldInfoPtr_generators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Region.NativeFieldInfoPtr_generators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeFieldInfoPtr_generators;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_get_Generators_Public_get_Il2CppStructArray_1_Int16_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDefaultValues_Public_Void_0;
	}
}
