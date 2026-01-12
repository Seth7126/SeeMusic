using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004ED RID: 1261
	public sealed class BinaryCrossAppDomainAssembly : Object
	{
		// Token: 0x06003C83 RID: 15491 RVA: 0x0014D444 File Offset: 0x0014B644
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryCrossAppDomainAssembly()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainAssembly.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x0014D490 File Offset: 0x0014B690
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1329597, RefRangeEnd = 1329600, XrefRangeStart = 1329595, XrefRangeEnd = 1329597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Read(__BinaryParser input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainAssembly.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x0014D4EC File Offset: 0x0014B6EC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainAssembly.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x0014D530 File Offset: 0x0014B730
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryCrossAppDomainAssembly()
		{
			Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryCrossAppDomainAssembly");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr);
			BinaryCrossAppDomainAssembly.NativeFieldInfoPtr_assemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr, "assemId");
			BinaryCrossAppDomainAssembly.NativeFieldInfoPtr_assemblyIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr, "assemblyIndex");
			BinaryCrossAppDomainAssembly.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr, 100671633);
			BinaryCrossAppDomainAssembly.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr, 100671634);
			BinaryCrossAppDomainAssembly.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainAssembly>.NativeClassPtr, 100671635);
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryCrossAppDomainAssembly(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06003C88 RID: 15496 RVA: 0x0014D5C4 File Offset: 0x0014B7C4
		// (set) Token: 0x06003C89 RID: 15497 RVA: 0x0014D5EC File Offset: 0x0014B7EC
		public unsafe int assemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainAssembly.NativeFieldInfoPtr_assemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainAssembly.NativeFieldInfoPtr_assemId)) = value;
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06003C8A RID: 15498 RVA: 0x0014D610 File Offset: 0x0014B810
		// (set) Token: 0x06003C8B RID: 15499 RVA: 0x0014D638 File Offset: 0x0014B838
		public unsafe int assemblyIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainAssembly.NativeFieldInfoPtr_assemblyIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainAssembly.NativeFieldInfoPtr_assemblyIndex)) = value;
			}
		}

		// Token: 0x04003399 RID: 13209
		private static readonly IntPtr NativeFieldInfoPtr_assemId;

		// Token: 0x0400339A RID: 13210
		private static readonly IntPtr NativeFieldInfoPtr_assemblyIndex;

		// Token: 0x0400339B RID: 13211
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400339C RID: 13212
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0;

		// Token: 0x0400339D RID: 13213
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
