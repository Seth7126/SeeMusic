using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000026 RID: 38
	public class PresetHeader : Object
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00007E00 File Offset: 0x00006000
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00007E4C File Offset: 0x0000604C
		public unsafe string Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00007EA8 File Offset: 0x000060A8
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00007EF8 File Offset: 0x000060F8
		public unsafe int PatchNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_get_PatchNumber_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_set_PatchNumber_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00007F4C File Offset: 0x0000614C
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00007F9C File Offset: 0x0000619C
		public unsafe int BankNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_get_BankNumber_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_set_BankNumber_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00007FF0 File Offset: 0x000061F0
		public unsafe int Library
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_set_Library_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000086 RID: 134
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00008044 File Offset: 0x00006244
		public unsafe int Genre
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_set_Genre_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000087 RID: 135
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00008098 File Offset: 0x00006298
		public unsafe int Morphology
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_set_Morphology_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000179 RID: 377 RVA: 0x000080EC File Offset: 0x000062EC
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00008144 File Offset: 0x00006344
		public unsafe Il2CppReferenceArray<Zone> Zones
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_get_Zones_Public_get_Il2CppReferenceArray_1_Zone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr_set_Zones_Public_set_Void_Il2CppReferenceArray_1_Zone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000081A0 File Offset: 0x000063A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124682, XrefRangeEnd = 1124690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetHeader.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000081F8 File Offset: 0x000063F8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PresetHeader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008244 File Offset: 0x00006444
		// Note: this type is marked as 'beforefieldinit'.
		static PresetHeader()
		{
			Il2CppClassPointerStore<PresetHeader>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "PresetHeader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr);
			PresetHeader.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, "name");
			PresetHeader.NativeFieldInfoPtr_patchNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, "patchNumber");
			PresetHeader.NativeFieldInfoPtr_bankNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, "bankNumber");
			PresetHeader.NativeFieldInfoPtr_library = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, "library");
			PresetHeader.NativeFieldInfoPtr_genre = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, "genre");
			PresetHeader.NativeFieldInfoPtr_morphology = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, "morphology");
			PresetHeader.NativeFieldInfoPtr_zones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, "zones");
			PresetHeader.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663412);
			PresetHeader.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663413);
			PresetHeader.NativeMethodInfoPtr_get_PatchNumber_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663414);
			PresetHeader.NativeMethodInfoPtr_set_PatchNumber_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663415);
			PresetHeader.NativeMethodInfoPtr_get_BankNumber_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663416);
			PresetHeader.NativeMethodInfoPtr_set_BankNumber_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663417);
			PresetHeader.NativeMethodInfoPtr_set_Library_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663418);
			PresetHeader.NativeMethodInfoPtr_set_Genre_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663419);
			PresetHeader.NativeMethodInfoPtr_set_Morphology_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663420);
			PresetHeader.NativeMethodInfoPtr_get_Zones_Public_get_Il2CppReferenceArray_1_Zone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663421);
			PresetHeader.NativeMethodInfoPtr_set_Zones_Public_set_Void_Il2CppReferenceArray_1_Zone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663422);
			PresetHeader.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663423);
			PresetHeader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeader>.NativeClassPtr, 100663424);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000245C File Offset: 0x0000065C
		public PresetHeader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00008404 File Offset: 0x00006604
		// (set) Token: 0x06000180 RID: 384 RVA: 0x0000842D File Offset: 0x0000662D
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00008454 File Offset: 0x00006654
		// (set) Token: 0x06000182 RID: 386 RVA: 0x0000847C File Offset: 0x0000667C
		public unsafe ushort patchNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_patchNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_patchNumber)) = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000084A0 File Offset: 0x000066A0
		// (set) Token: 0x06000184 RID: 388 RVA: 0x000084C8 File Offset: 0x000066C8
		public unsafe ushort bankNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_bankNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_bankNumber)) = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000084EC File Offset: 0x000066EC
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00008514 File Offset: 0x00006714
		public unsafe int library
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_library);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_library)) = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00008538 File Offset: 0x00006738
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00008560 File Offset: 0x00006760
		public unsafe int genre
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_genre);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_genre)) = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00008584 File Offset: 0x00006784
		// (set) Token: 0x0600018A RID: 394 RVA: 0x000085AC File Offset: 0x000067AC
		public unsafe int morphology
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_morphology);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_morphology)) = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600018B RID: 395 RVA: 0x000085D0 File Offset: 0x000067D0
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00008604 File Offset: 0x00006804
		public unsafe Il2CppReferenceArray<Zone> zones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_zones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Zone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeader.NativeFieldInfoPtr_zones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_patchNumber;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeFieldInfoPtr_bankNumber;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeFieldInfoPtr_library;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeFieldInfoPtr_genre;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeFieldInfoPtr_morphology;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeFieldInfoPtr_zones;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_get_PatchNumber_Public_get_Int32_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_set_PatchNumber_Public_set_Void_Int32_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_get_BankNumber_Public_get_Int32_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_set_BankNumber_Public_set_Void_Int32_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_set_Library_Public_set_Void_Int32_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_set_Genre_Public_set_Void_Int32_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_set_Morphology_Public_set_Void_Int32_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_get_Zones_Public_get_Il2CppReferenceArray_1_Zone_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_set_Zones_Public_set_Void_Il2CppReferenceArray_1_Zone_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
