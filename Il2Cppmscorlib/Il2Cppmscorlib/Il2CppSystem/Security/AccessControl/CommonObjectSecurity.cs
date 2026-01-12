using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000406 RID: 1030
	public class CommonObjectSecurity : ObjectSecurity
	{
		// Token: 0x0600323A RID: 12858 RVA: 0x00119E10 File Offset: 0x00118010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317670, XrefRangeEnd = 1317692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonObjectSecurity(bool isContainer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonObjectSecurity>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x00119E70 File Offset: 0x00118070
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1317692, RefRangeEnd = 1317694, XrefRangeStart = 1317692, XrefRangeEnd = 1317692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAccessRule(AccessRule rule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rule);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonObjectSecurity.NativeMethodInfoPtr_AddAccessRule_Protected_Void_AccessRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x00119ECC File Offset: 0x001180CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317694, XrefRangeEnd = 1317741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ModifyAccess(AccessControlModification modification, AccessRule rule, out bool modified)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref modification;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &modified;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommonObjectSecurity.NativeMethodInfoPtr_ModifyAccess_Protected_Virtual_Boolean_AccessControlModification_AccessRule_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x00119F68 File Offset: 0x00118168
		// Note: this type is marked as 'beforefieldinit'.
		static CommonObjectSecurity()
		{
			Il2CppClassPointerStore<CommonObjectSecurity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "CommonObjectSecurity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommonObjectSecurity>.NativeClassPtr);
			CommonObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonObjectSecurity>.NativeClassPtr, 100670360);
			CommonObjectSecurity.NativeMethodInfoPtr_AddAccessRule_Protected_Void_AccessRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonObjectSecurity>.NativeClassPtr, 100670361);
			CommonObjectSecurity.NativeMethodInfoPtr_ModifyAccess_Protected_Virtual_Boolean_AccessControlModification_AccessRule_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonObjectSecurity>.NativeClassPtr, 100670362);
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x00119FD4 File Offset: 0x001181D4
		public CommonObjectSecurity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002C16 RID: 11286
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Boolean_0;

		// Token: 0x04002C17 RID: 11287
		private static readonly IntPtr NativeMethodInfoPtr_AddAccessRule_Protected_Void_AccessRule_0;

		// Token: 0x04002C18 RID: 11288
		private static readonly IntPtr NativeMethodInfoPtr_ModifyAccess_Protected_Virtual_Boolean_AccessControlModification_AccessRule_byref_Boolean_0;
	}
}
