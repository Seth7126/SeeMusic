using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000023 RID: 35
	public class Instrument : Object
	{
		// Token: 0x1700006F RID: 111
		// (set) Token: 0x06000149 RID: 329 RVA: 0x000074DC File Offset: 0x000056DC
		public unsafe string Name
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Instrument.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00007538 File Offset: 0x00005738
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00007590 File Offset: 0x00005790
		public unsafe Il2CppReferenceArray<Zone> Zones
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Instrument.NativeMethodInfoPtr_get_Zones_Public_get_Il2CppReferenceArray_1_Zone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Zone>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Instrument.NativeMethodInfoPtr_set_Zones_Public_set_Void_Il2CppReferenceArray_1_Zone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000075EC File Offset: 0x000057EC
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Instrument.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00007644 File Offset: 0x00005844
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Instrument()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Instrument>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Instrument.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00007690 File Offset: 0x00005890
		// Note: this type is marked as 'beforefieldinit'.
		static Instrument()
		{
			Il2CppClassPointerStore<Instrument>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "Instrument");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Instrument>.NativeClassPtr);
			Instrument.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Instrument>.NativeClassPtr, "name");
			Instrument.NativeFieldInfoPtr_zones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Instrument>.NativeClassPtr, "zones");
			Instrument.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Instrument>.NativeClassPtr, 100663403);
			Instrument.NativeMethodInfoPtr_get_Zones_Public_get_Il2CppReferenceArray_1_Zone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Instrument>.NativeClassPtr, 100663404);
			Instrument.NativeMethodInfoPtr_set_Zones_Public_set_Void_Il2CppReferenceArray_1_Zone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Instrument>.NativeClassPtr, 100663405);
			Instrument.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Instrument>.NativeClassPtr, 100663406);
			Instrument.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Instrument>.NativeClassPtr, 100663407);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000245C File Offset: 0x0000065C
		public Instrument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000774C File Offset: 0x0000594C
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00007775 File Offset: 0x00005975
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Instrument.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Instrument.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000779C File Offset: 0x0000599C
		// (set) Token: 0x06000153 RID: 339 RVA: 0x000077D0 File Offset: 0x000059D0
		public unsafe Il2CppReferenceArray<Zone> zones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Instrument.NativeFieldInfoPtr_zones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Zone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Instrument.NativeFieldInfoPtr_zones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeFieldInfoPtr_zones;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_get_Zones_Public_get_Il2CppReferenceArray_1_Zone_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_set_Zones_Public_set_Void_Il2CppReferenceArray_1_Zone_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
