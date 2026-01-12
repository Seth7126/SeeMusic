using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x0200041C RID: 1052
	public sealed class SystemAcl : CommonAcl
	{
		// Token: 0x06003353 RID: 13139 RVA: 0x001205FC File Offset: 0x0011E7FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemAcl(bool isContainer, bool isDS, RawAcl rawAcl)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemAcl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawAcl);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemAcl.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_RawAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x00120684 File Offset: 0x0011E884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318622, XrefRangeEnd = 1318624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyCanonicalSortToExplicitAces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x001206C8 File Offset: 0x0011E8C8
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAceInsertPosition(AceQualifier aceQualifier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceQualifier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemAcl.NativeMethodInfoPtr_GetAceInsertPosition_Internal_Virtual_Int32_AceQualifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x0012072C File Offset: 0x0011E92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318624, XrefRangeEnd = 1318631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsAceMeaningless(GenericAce ace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemAcl.NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_Boolean_GenericAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x00120794 File Offset: 0x0011E994
		[CallerCount(0)]
		public unsafe static bool IsValidAuditFlags(AuditFlags auditFlags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref auditFlags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemAcl.NativeMethodInfoPtr_IsValidAuditFlags_Private_Static_Boolean_AuditFlags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x001207E8 File Offset: 0x0011E9E8
		// Note: this type is marked as 'beforefieldinit'.
		static SystemAcl()
		{
			Il2CppClassPointerStore<SystemAcl>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "SystemAcl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemAcl>.NativeClassPtr);
			SystemAcl.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_RawAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemAcl>.NativeClassPtr, 100670541);
			SystemAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemAcl>.NativeClassPtr, 100670542);
			SystemAcl.NativeMethodInfoPtr_GetAceInsertPosition_Internal_Virtual_Int32_AceQualifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemAcl>.NativeClassPtr, 100670543);
			SystemAcl.NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_Boolean_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemAcl>.NativeClassPtr, 100670544);
			SystemAcl.NativeMethodInfoPtr_IsValidAuditFlags_Private_Static_Boolean_AuditFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemAcl>.NativeClassPtr, 100670545);
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x0011B2F4 File Offset: 0x001194F4
		public SystemAcl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002D1C RID: 11548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_RawAcl_0;

		// Token: 0x04002D1D RID: 11549
		private static readonly IntPtr NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Virtual_Void_0;

		// Token: 0x04002D1E RID: 11550
		private static readonly IntPtr NativeMethodInfoPtr_GetAceInsertPosition_Internal_Virtual_Int32_AceQualifier_0;

		// Token: 0x04002D1F RID: 11551
		private static readonly IntPtr NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_Boolean_GenericAce_0;

		// Token: 0x04002D20 RID: 11552
		private static readonly IntPtr NativeMethodInfoPtr_IsValidAuditFlags_Private_Static_Boolean_AuditFlags_0;
	}
}
