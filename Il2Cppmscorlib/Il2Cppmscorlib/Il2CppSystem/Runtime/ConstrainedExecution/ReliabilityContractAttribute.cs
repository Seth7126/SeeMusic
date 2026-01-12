using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.ConstrainedExecution
{
	// Token: 0x0200055C RID: 1372
	public sealed class ReliabilityContractAttribute : Attribute
	{
		// Token: 0x060042B7 RID: 17079 RVA: 0x00169758 File Offset: 0x00167958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReliabilityContractAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref consistencyGuarantee;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReliabilityContractAttribute.NativeMethodInfoPtr__ctor_Public_Void_Consistency_Cer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042B8 RID: 17080 RVA: 0x001697C8 File Offset: 0x001679C8
		// Note: this type is marked as 'beforefieldinit'.
		static ReliabilityContractAttribute()
		{
			Il2CppClassPointerStore<ReliabilityContractAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.ConstrainedExecution", "ReliabilityContractAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReliabilityContractAttribute>.NativeClassPtr);
			ReliabilityContractAttribute.NativeFieldInfoPtr_field_Private_Consistency_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReliabilityContractAttribute>.NativeClassPtr, "<ConsistencyGuarantee>k__BackingField");
			ReliabilityContractAttribute.NativeFieldInfoPtr_field_Private_Cer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReliabilityContractAttribute>.NativeClassPtr, "<Cer>k__BackingField");
			ReliabilityContractAttribute.NativeMethodInfoPtr__ctor_Public_Void_Consistency_Cer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReliabilityContractAttribute>.NativeClassPtr, 100672187);
		}

		// Token: 0x060042B9 RID: 17081 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ReliabilityContractAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x060042BA RID: 17082 RVA: 0x00169834 File Offset: 0x00167A34
		// (set) Token: 0x060042BB RID: 17083 RVA: 0x0016985C File Offset: 0x00167A5C
		public unsafe Consistency field_Private_Consistency_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReliabilityContractAttribute.NativeFieldInfoPtr_field_Private_Consistency_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReliabilityContractAttribute.NativeFieldInfoPtr_field_Private_Consistency_0)) = value;
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x060042BC RID: 17084 RVA: 0x00169880 File Offset: 0x00167A80
		// (set) Token: 0x060042BD RID: 17085 RVA: 0x001698A8 File Offset: 0x00167AA8
		public unsafe Cer field_Private_Cer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReliabilityContractAttribute.NativeFieldInfoPtr_field_Private_Cer_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReliabilityContractAttribute.NativeFieldInfoPtr_field_Private_Cer_0)) = value;
			}
		}

		// Token: 0x04003809 RID: 14345
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Consistency_0;

		// Token: 0x0400380A RID: 14346
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Cer_0;

		// Token: 0x0400380B RID: 14347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Consistency_Cer_0;
	}
}
