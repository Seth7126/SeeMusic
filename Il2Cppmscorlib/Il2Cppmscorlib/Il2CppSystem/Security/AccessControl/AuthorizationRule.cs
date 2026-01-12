using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003FE RID: 1022
	public class AuthorizationRule : Object
	{
		// Token: 0x060031CD RID: 12749 RVA: 0x00117990 File Offset: 0x00115B90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1317247, RefRangeEnd = 1317248, XrefRangeStart = 1317243, XrefRangeEnd = 1317247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AuthorizationRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInherited;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthorizationRule.NativeMethodInfoPtr__ctor_FamOrAssem_Void_IdentityReference_Int32_Boolean_InheritanceFlags_PropagationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x00117A40 File Offset: 0x00115C40
		public unsafe IdentityReference IdentityReference
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthorizationRule.NativeMethodInfoPtr_get_IdentityReference_Public_get_IdentityReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentityReference>(intPtr3) : null;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060031CF RID: 12751 RVA: 0x00117A98 File Offset: 0x00115C98
		public unsafe InheritanceFlags InheritanceFlags
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthorizationRule.NativeMethodInfoPtr_get_InheritanceFlags_Public_get_InheritanceFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x00117AE8 File Offset: 0x00115CE8
		public unsafe PropagationFlags PropagationFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthorizationRule.NativeMethodInfoPtr_get_PropagationFlags_Public_get_PropagationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x00117B38 File Offset: 0x00115D38
		public unsafe int AccessMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthorizationRule.NativeMethodInfoPtr_get_AccessMask_FamOrAssem_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x00117B88 File Offset: 0x00115D88
		// Note: this type is marked as 'beforefieldinit'.
		static AuthorizationRule()
		{
			Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "AuthorizationRule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr);
			AuthorizationRule.NativeFieldInfoPtr_identity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, "identity");
			AuthorizationRule.NativeFieldInfoPtr_accessMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, "accessMask");
			AuthorizationRule.NativeFieldInfoPtr_isInherited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, "isInherited");
			AuthorizationRule.NativeFieldInfoPtr_inheritanceFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, "inheritanceFlags");
			AuthorizationRule.NativeFieldInfoPtr_propagationFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, "propagationFlags");
			AuthorizationRule.NativeMethodInfoPtr__ctor_FamOrAssem_Void_IdentityReference_Int32_Boolean_InheritanceFlags_PropagationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, 100670305);
			AuthorizationRule.NativeMethodInfoPtr_get_IdentityReference_Public_get_IdentityReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, 100670306);
			AuthorizationRule.NativeMethodInfoPtr_get_InheritanceFlags_Public_get_InheritanceFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, 100670307);
			AuthorizationRule.NativeMethodInfoPtr_get_PropagationFlags_Public_get_PropagationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, 100670308);
			AuthorizationRule.NativeMethodInfoPtr_get_AccessMask_FamOrAssem_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthorizationRule>.NativeClassPtr, 100670309);
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x0000215C File Offset: 0x0000035C
		public AuthorizationRule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x00117C80 File Offset: 0x00115E80
		// (set) Token: 0x060031D5 RID: 12757 RVA: 0x00117CB4 File Offset: 0x00115EB4
		public unsafe IdentityReference identity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_identity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentityReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_identity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060031D6 RID: 12758 RVA: 0x00117CDC File Offset: 0x00115EDC
		// (set) Token: 0x060031D7 RID: 12759 RVA: 0x00117D04 File Offset: 0x00115F04
		public unsafe int accessMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_accessMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_accessMask)) = value;
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060031D8 RID: 12760 RVA: 0x00117D28 File Offset: 0x00115F28
		// (set) Token: 0x060031D9 RID: 12761 RVA: 0x00117D50 File Offset: 0x00115F50
		public unsafe bool isInherited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_isInherited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_isInherited)) = value;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060031DA RID: 12762 RVA: 0x00117D74 File Offset: 0x00115F74
		// (set) Token: 0x060031DB RID: 12763 RVA: 0x00117D9C File Offset: 0x00115F9C
		public unsafe InheritanceFlags inheritanceFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_inheritanceFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_inheritanceFlags)) = value;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x00117DC0 File Offset: 0x00115FC0
		// (set) Token: 0x060031DD RID: 12765 RVA: 0x00117DE8 File Offset: 0x00115FE8
		public unsafe PropagationFlags propagationFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_propagationFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthorizationRule.NativeFieldInfoPtr_propagationFlags)) = value;
			}
		}

		// Token: 0x04002BCC RID: 11212
		private static readonly IntPtr NativeFieldInfoPtr_identity;

		// Token: 0x04002BCD RID: 11213
		private static readonly IntPtr NativeFieldInfoPtr_accessMask;

		// Token: 0x04002BCE RID: 11214
		private static readonly IntPtr NativeFieldInfoPtr_isInherited;

		// Token: 0x04002BCF RID: 11215
		private static readonly IntPtr NativeFieldInfoPtr_inheritanceFlags;

		// Token: 0x04002BD0 RID: 11216
		private static readonly IntPtr NativeFieldInfoPtr_propagationFlags;

		// Token: 0x04002BD1 RID: 11217
		private static readonly IntPtr NativeMethodInfoPtr__ctor_FamOrAssem_Void_IdentityReference_Int32_Boolean_InheritanceFlags_PropagationFlags_0;

		// Token: 0x04002BD2 RID: 11218
		private static readonly IntPtr NativeMethodInfoPtr_get_IdentityReference_Public_get_IdentityReference_0;

		// Token: 0x04002BD3 RID: 11219
		private static readonly IntPtr NativeMethodInfoPtr_get_InheritanceFlags_Public_get_InheritanceFlags_0;

		// Token: 0x04002BD4 RID: 11220
		private static readonly IntPtr NativeMethodInfoPtr_get_PropagationFlags_Public_get_PropagationFlags_0;

		// Token: 0x04002BD5 RID: 11221
		private static readonly IntPtr NativeMethodInfoPtr_get_AccessMask_FamOrAssem_get_Int32_0;
	}
}
