using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200012C RID: 300
	public class ProcessModule : Component
	{
		// Token: 0x060011FA RID: 4602 RVA: 0x0005D004 File Offset: 0x0005B204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583799, XrefRangeEnd = 583806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessModule(IntPtr baseaddr, IntPtr entryaddr, string filename, FileVersionInfo version_info, int memory_size, string modulename)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseaddr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref entryaddr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(version_info);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memory_size;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(modulename);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_IntPtr_String_FileVersionInfo_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x0005D0D0 File Offset: 0x0005B2D0
		public unsafe IntPtr BaseAddress
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr_get_BaseAddress_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0005D120 File Offset: 0x0005B320
		public unsafe IntPtr EntryPointAddress
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr_get_EntryPointAddress_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x0005D170 File Offset: 0x0005B370
		public unsafe string FileName
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr_get_FileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0005D1BC File Offset: 0x0005B3BC
		public unsafe FileVersionInfo FileVersionInfo
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr_get_FileVersionInfo_Public_get_FileVersionInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileVersionInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x0005D214 File Offset: 0x0005B414
		public unsafe int ModuleMemorySize
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr_get_ModuleMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x0005D264 File Offset: 0x0005B464
		public unsafe string ModuleName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr_get_ModuleName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x0005D2B0 File Offset: 0x0005B4B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProcessModule.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x0005D308 File Offset: 0x0005B508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583806, XrefRangeEnd = 583816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessModule()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessModule.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x0005D354 File Offset: 0x0005B554
		// Note: this type is marked as 'beforefieldinit'.
		static ProcessModule()
		{
			Il2CppClassPointerStore<ProcessModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ProcessModule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr);
			ProcessModule.NativeFieldInfoPtr_baseaddr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, "baseaddr");
			ProcessModule.NativeFieldInfoPtr_entryaddr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, "entryaddr");
			ProcessModule.NativeFieldInfoPtr_filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, "filename");
			ProcessModule.NativeFieldInfoPtr_version_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, "version_info");
			ProcessModule.NativeFieldInfoPtr_memory_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, "memory_size");
			ProcessModule.NativeFieldInfoPtr_modulename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, "modulename");
			ProcessModule.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_IntPtr_String_FileVersionInfo_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665584);
			ProcessModule.NativeMethodInfoPtr_get_BaseAddress_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665585);
			ProcessModule.NativeMethodInfoPtr_get_EntryPointAddress_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665586);
			ProcessModule.NativeMethodInfoPtr_get_FileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665587);
			ProcessModule.NativeMethodInfoPtr_get_FileVersionInfo_Public_get_FileVersionInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665588);
			ProcessModule.NativeMethodInfoPtr_get_ModuleMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665589);
			ProcessModule.NativeMethodInfoPtr_get_ModuleName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665590);
			ProcessModule.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665591);
			ProcessModule.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessModule>.NativeClassPtr, 100665592);
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00030B70 File Offset: 0x0002ED70
		public ProcessModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x0005D4B0 File Offset: 0x0005B6B0
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x0005D4D8 File Offset: 0x0005B6D8
		public unsafe IntPtr baseaddr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_baseaddr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_baseaddr)) = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x0005D4FC File Offset: 0x0005B6FC
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x0005D524 File Offset: 0x0005B724
		public unsafe IntPtr entryaddr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_entryaddr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_entryaddr)) = value;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x0005D548 File Offset: 0x0005B748
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x0005D571 File Offset: 0x0005B771
		public unsafe string filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_filename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_filename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x0005D598 File Offset: 0x0005B798
		// (set) Token: 0x0600120C RID: 4620 RVA: 0x0005D5CC File Offset: 0x0005B7CC
		public unsafe FileVersionInfo version_info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_version_info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileVersionInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_version_info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x0005D5F4 File Offset: 0x0005B7F4
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x0005D61C File Offset: 0x0005B81C
		public unsafe int memory_size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_memory_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_memory_size)) = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x0005D640 File Offset: 0x0005B840
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x0005D669 File Offset: 0x0005B869
		public unsafe string modulename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_modulename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessModule.NativeFieldInfoPtr_modulename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000E09 RID: 3593
		private static readonly IntPtr NativeFieldInfoPtr_baseaddr;

		// Token: 0x04000E0A RID: 3594
		private static readonly IntPtr NativeFieldInfoPtr_entryaddr;

		// Token: 0x04000E0B RID: 3595
		private static readonly IntPtr NativeFieldInfoPtr_filename;

		// Token: 0x04000E0C RID: 3596
		private static readonly IntPtr NativeFieldInfoPtr_version_info;

		// Token: 0x04000E0D RID: 3597
		private static readonly IntPtr NativeFieldInfoPtr_memory_size;

		// Token: 0x04000E0E RID: 3598
		private static readonly IntPtr NativeFieldInfoPtr_modulename;

		// Token: 0x04000E0F RID: 3599
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_IntPtr_String_FileVersionInfo_Int32_String_0;

		// Token: 0x04000E10 RID: 3600
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseAddress_Public_get_IntPtr_0;

		// Token: 0x04000E11 RID: 3601
		private static readonly IntPtr NativeMethodInfoPtr_get_EntryPointAddress_Public_get_IntPtr_0;

		// Token: 0x04000E12 RID: 3602
		private static readonly IntPtr NativeMethodInfoPtr_get_FileName_Public_get_String_0;

		// Token: 0x04000E13 RID: 3603
		private static readonly IntPtr NativeMethodInfoPtr_get_FileVersionInfo_Public_get_FileVersionInfo_0;

		// Token: 0x04000E14 RID: 3604
		private static readonly IntPtr NativeMethodInfoPtr_get_ModuleMemorySize_Public_get_Int32_0;

		// Token: 0x04000E15 RID: 3605
		private static readonly IntPtr NativeMethodInfoPtr_get_ModuleName_Public_get_String_0;

		// Token: 0x04000E16 RID: 3606
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E17 RID: 3607
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
