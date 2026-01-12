using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200004B RID: 75
	public sealed class CandidateFunctionMember : Object
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0001B6AC File Offset: 0x000198AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 969766, RefRangeEnd = 969769, XrefRangeStart = 969763, XrefRangeEnd = 969766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CandidateFunctionMember(MethPropWithInst mpwi, TypeArray @params, byte ctypeLift, bool fExpanded)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@params);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctypeLift;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fExpanded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CandidateFunctionMember.NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_TypeArray_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001B74C File Offset: 0x0001994C
		// Note: this type is marked as 'beforefieldinit'.
		static CandidateFunctionMember()
		{
			Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "CandidateFunctionMember");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr);
			CandidateFunctionMember.NativeFieldInfoPtr_mpwi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr, "mpwi");
			CandidateFunctionMember.NativeFieldInfoPtr_params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr, "params");
			CandidateFunctionMember.NativeFieldInfoPtr_ctypeLift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr, "ctypeLift");
			CandidateFunctionMember.NativeFieldInfoPtr_fExpanded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr, "fExpanded");
			CandidateFunctionMember.NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_TypeArray_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CandidateFunctionMember>.NativeClassPtr, 100663889);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000020F4 File Offset: 0x000002F4
		public CandidateFunctionMember(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0001B7E0 File Offset: 0x000199E0
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x0001B814 File Offset: 0x00019A14
		public unsafe MethPropWithInst mpwi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_mpwi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_mpwi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0001B83C File Offset: 0x00019A3C
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0001B870 File Offset: 0x00019A70
		public unsafe TypeArray @params
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_params);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_params), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0001B898 File Offset: 0x00019A98
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0001B8C0 File Offset: 0x00019AC0
		public unsafe byte ctypeLift
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_ctypeLift);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_ctypeLift)) = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0001B8E4 File Offset: 0x00019AE4
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0001B90C File Offset: 0x00019B0C
		public unsafe bool fExpanded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_fExpanded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CandidateFunctionMember.NativeFieldInfoPtr_fExpanded)) = value;
			}
		}

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeFieldInfoPtr_mpwi;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeFieldInfoPtr_params;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeFieldInfoPtr_ctypeLift;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeFieldInfoPtr_fExpanded;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_TypeArray_Byte_Boolean_0;
	}
}
