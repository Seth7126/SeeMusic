using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Permissions;

namespace Il2CppSystem.Security
{
	// Token: 0x02000377 RID: 887
	[Serializable]
	public class CodeAccessPermission : Object
	{
		// Token: 0x06002AE7 RID: 10983 RVA: 0x000F68A8 File Offset: 0x000F4AA8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodeAccessPermission()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeAccessPermission.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x000F68F4 File Offset: 0x000F4AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310180, XrefRangeEnd = 1310186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Demand()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeAccessPermission.NativeMethodInfoPtr_Demand_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x000F6938 File Offset: 0x000F4B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310186, XrefRangeEnd = 1310195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodeAccessPermission.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000F69AC File Offset: 0x000F4BAC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 520955, RefRangeEnd = 520966, XrefRangeStart = 520955, XrefRangeEnd = 520966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodeAccessPermission.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x000F6A08 File Offset: 0x000F4C08
		[CallerCount(0)]
		public unsafe virtual bool IsSubsetOf(IPermission target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodeAccessPermission.NativeMethodInfoPtr_IsSubsetOf_Public_Abstract_Virtual_New_Boolean_IPermission_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000F6A7C File Offset: 0x000F4C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310195, XrefRangeEnd = 1310196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodeAccessPermission.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x000F6AD4 File Offset: 0x000F4CD4
		[CallerCount(0)]
		public unsafe virtual SecurityElement ToXml()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodeAccessPermission.NativeMethodInfoPtr_ToXml_Public_Abstract_Virtual_New_SecurityElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000F6B38 File Offset: 0x000F4D38
		[CallerCount(0)]
		public unsafe static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowUnrestricted;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeAccessPermission.NativeMethodInfoPtr_CheckPermissionState_Internal_Static_PermissionState_PermissionState_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x000F6BA0 File Offset: 0x000F4DA0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Security_IPermission_Demand()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeAccessPermission.NativeMethodInfoPtr_System_Security_IPermission_Demand_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x000F6BE4 File Offset: 0x000F4DE4
		// Note: this type is marked as 'beforefieldinit'.
		static CodeAccessPermission()
		{
			Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "CodeAccessPermission");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr);
			CodeAccessPermission.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669508);
			CodeAccessPermission.NativeMethodInfoPtr_Demand_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669509);
			CodeAccessPermission.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669510);
			CodeAccessPermission.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669511);
			CodeAccessPermission.NativeMethodInfoPtr_IsSubsetOf_Public_Abstract_Virtual_New_Boolean_IPermission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669512);
			CodeAccessPermission.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669513);
			CodeAccessPermission.NativeMethodInfoPtr_ToXml_Public_Abstract_Virtual_New_SecurityElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669514);
			CodeAccessPermission.NativeMethodInfoPtr_CheckPermissionState_Internal_Static_PermissionState_PermissionState_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669515);
			CodeAccessPermission.NativeMethodInfoPtr_System_Security_IPermission_Demand_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeAccessPermission>.NativeClassPtr, 100669516);
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x0000215C File Offset: 0x0000035C
		public CodeAccessPermission(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002661 RID: 9825
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002662 RID: 9826
		private static readonly IntPtr NativeMethodInfoPtr_Demand_Public_Virtual_Final_New_Void_0;

		// Token: 0x04002663 RID: 9827
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002664 RID: 9828
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002665 RID: 9829
		private static readonly IntPtr NativeMethodInfoPtr_IsSubsetOf_Public_Abstract_Virtual_New_Boolean_IPermission_0;

		// Token: 0x04002666 RID: 9830
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04002667 RID: 9831
		private static readonly IntPtr NativeMethodInfoPtr_ToXml_Public_Abstract_Virtual_New_SecurityElement_0;

		// Token: 0x04002668 RID: 9832
		private static readonly IntPtr NativeMethodInfoPtr_CheckPermissionState_Internal_Static_PermissionState_PermissionState_Boolean_0;

		// Token: 0x04002669 RID: 9833
		private static readonly IntPtr NativeMethodInfoPtr_System_Security_IPermission_Demand_Private_Virtual_Final_New_Void_0;
	}
}
