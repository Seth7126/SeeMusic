using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000409 RID: 1033
	public sealed class DiscretionaryAcl : CommonAcl
	{
		// Token: 0x06003263 RID: 12899 RVA: 0x0011ACE0 File Offset: 0x00118EE0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1317356, RefRangeEnd = 1317364, XrefRangeStart = 1317356, XrefRangeEnd = 1317364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscretionaryAcl(bool isContainer, bool isDS, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x0011AD64 File Offset: 0x00118F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317922, XrefRangeEnd = 1317923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscretionaryAcl(bool isContainer, bool isDS, RawAcl rawAcl)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_RawAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x0011ADEC File Offset: 0x00118FEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1317926, RefRangeEnd = 1317927, XrefRangeStart = 1317923, XrefRangeEnd = 1317926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAccess(AccessControlType accessType, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref accessType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_AddAccess_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003266 RID: 12902 RVA: 0x0011AE94 File Offset: 0x00119094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317927, XrefRangeEnd = 1317933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveAccess(AccessControlType accessType, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref accessType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_RemoveAccess_Public_Boolean_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003267 RID: 12903 RVA: 0x0011AF48 File Offset: 0x00119148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317933, XrefRangeEnd = 1317957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAccessSpecific(AccessControlType accessType, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref accessType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_RemoveAccessSpecific_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x0011AFF0 File Offset: 0x001191F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317957, XrefRangeEnd = 1317983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAccess(AccessControlType accessType, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref accessType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_SetAccess_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x0011B098 File Offset: 0x00119298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317983, XrefRangeEnd = 1317987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyCanonicalSortToExplicitAces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x0011B0DC File Offset: 0x001192DC
		[CallerCount(0)]
		public unsafe override int GetAceInsertPosition(AceQualifier aceQualifier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceQualifier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_GetAceInsertPosition_Internal_Virtual_Int32_AceQualifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x0011B140 File Offset: 0x00119340
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1317987, RefRangeEnd = 1317997, XrefRangeStart = 1317987, XrefRangeEnd = 1317987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AceQualifier GetAceQualifier(AccessControlType accessType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref accessType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_GetAceQualifier_Private_Static_AceQualifier_AccessControlType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x0011B194 File Offset: 0x00119394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317997, XrefRangeEnd = 1318004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsAceMeaningless(GenericAce ace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscretionaryAcl.NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_Boolean_GenericAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x0011B1FC File Offset: 0x001193FC
		// Note: this type is marked as 'beforefieldinit'.
		static DiscretionaryAcl()
		{
			Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "DiscretionaryAcl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr);
			DiscretionaryAcl.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670383);
			DiscretionaryAcl.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_RawAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670384);
			DiscretionaryAcl.NativeMethodInfoPtr_AddAccess_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670385);
			DiscretionaryAcl.NativeMethodInfoPtr_RemoveAccess_Public_Boolean_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670386);
			DiscretionaryAcl.NativeMethodInfoPtr_RemoveAccessSpecific_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670387);
			DiscretionaryAcl.NativeMethodInfoPtr_SetAccess_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670388);
			DiscretionaryAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670389);
			DiscretionaryAcl.NativeMethodInfoPtr_GetAceInsertPosition_Internal_Virtual_Int32_AceQualifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670390);
			DiscretionaryAcl.NativeMethodInfoPtr_GetAceQualifier_Private_Static_AceQualifier_AccessControlType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670391);
			DiscretionaryAcl.NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_Boolean_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscretionaryAcl>.NativeClassPtr, 100670392);
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x0011B2F4 File Offset: 0x001194F4
		public DiscretionaryAcl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002C46 RID: 11334
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_0;

		// Token: 0x04002C47 RID: 11335
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_RawAcl_0;

		// Token: 0x04002C48 RID: 11336
		private static readonly IntPtr NativeMethodInfoPtr_AddAccess_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0;

		// Token: 0x04002C49 RID: 11337
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAccess_Public_Boolean_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0;

		// Token: 0x04002C4A RID: 11338
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAccessSpecific_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0;

		// Token: 0x04002C4B RID: 11339
		private static readonly IntPtr NativeMethodInfoPtr_SetAccess_Public_Void_AccessControlType_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_0;

		// Token: 0x04002C4C RID: 11340
		private static readonly IntPtr NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Virtual_Void_0;

		// Token: 0x04002C4D RID: 11341
		private static readonly IntPtr NativeMethodInfoPtr_GetAceInsertPosition_Internal_Virtual_Int32_AceQualifier_0;

		// Token: 0x04002C4E RID: 11342
		private static readonly IntPtr NativeMethodInfoPtr_GetAceQualifier_Private_Static_AceQualifier_AccessControlType_0;

		// Token: 0x04002C4F RID: 11343
		private static readonly IntPtr NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_Boolean_GenericAce_0;
	}
}
