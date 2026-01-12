using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003F8 RID: 1016
	public class AccessRule : AuthorizationRule
	{
		// Token: 0x060031BC RID: 12732 RVA: 0x001174AC File Offset: 0x001156AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1317240, RefRangeEnd = 1317243, XrefRangeStart = 1317239, XrefRangeEnd = 1317240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AccessRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AccessRule>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInherited;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessRule.NativeMethodInfoPtr__ctor_Protected_Void_IdentityReference_Int32_Boolean_InheritanceFlags_PropagationFlags_AccessControlType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x00117570 File Offset: 0x00115770
		public unsafe AccessControlType AccessControlType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessRule.NativeMethodInfoPtr_get_AccessControlType_Public_get_AccessControlType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x001175C0 File Offset: 0x001157C0
		// Note: this type is marked as 'beforefieldinit'.
		static AccessRule()
		{
			Il2CppClassPointerStore<AccessRule>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "AccessRule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AccessRule>.NativeClassPtr);
			AccessRule.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessRule>.NativeClassPtr, "type");
			AccessRule.NativeMethodInfoPtr__ctor_Protected_Void_IdentityReference_Int32_Boolean_InheritanceFlags_PropagationFlags_AccessControlType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessRule>.NativeClassPtr, 100670298);
			AccessRule.NativeMethodInfoPtr_get_AccessControlType_Public_get_AccessControlType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessRule>.NativeClassPtr, 100670299);
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x0011762C File Offset: 0x0011582C
		public AccessRule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060031C0 RID: 12736 RVA: 0x00117638 File Offset: 0x00115838
		// (set) Token: 0x060031C1 RID: 12737 RVA: 0x00117660 File Offset: 0x00115860
		public unsafe AccessControlType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessRule.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessRule.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x04002B9B RID: 11163
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04002B9C RID: 11164
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IdentityReference_Int32_Boolean_InheritanceFlags_PropagationFlags_AccessControlType_0;

		// Token: 0x04002B9D RID: 11165
		private static readonly IntPtr NativeMethodInfoPtr_get_AccessControlType_Public_get_AccessControlType_0;
	}
}
