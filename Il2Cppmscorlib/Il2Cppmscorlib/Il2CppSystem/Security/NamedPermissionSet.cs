using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Permissions;

namespace Il2CppSystem.Security
{
	// Token: 0x02000378 RID: 888
	[Serializable]
	public sealed class NamedPermissionSet : PermissionSet
	{
		// Token: 0x06002AF2 RID: 10994 RVA: 0x000F6CC8 File Offset: 0x000F4EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310196, XrefRangeEnd = 1310200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamedPermissionSet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000F6D14 File Offset: 0x000F4F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310200, XrefRangeEnd = 1310228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamedPermissionSet(string name, PermissionState state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr__ctor_Public_Void_String_PermissionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000F6D8C File Offset: 0x000F4F8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310244, RefRangeEnd = 1310245, XrefRangeStart = 1310228, XrefRangeEnd = 1310244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamedPermissionSet(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x000F6DF0 File Offset: 0x000F4FF0
		// (set) Token: 0x06002AF6 RID: 10998 RVA: 0x000F6E3C File Offset: 0x000F503C
		public unsafe string Name
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310245, XrefRangeEnd = 1310257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000F6E98 File Offset: 0x000F5098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310257, XrefRangeEnd = 1310264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override SecurityElement ToXml()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr_ToXml_Public_Virtual_SecurityElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000F6EF0 File Offset: 0x000F50F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310264, XrefRangeEnd = 1310268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000F6F58 File Offset: 0x000F5158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310268, XrefRangeEnd = 1310270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPermissionSet.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000F6FA8 File Offset: 0x000F51A8
		// Note: this type is marked as 'beforefieldinit'.
		static NamedPermissionSet()
		{
			Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "NamedPermissionSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr);
			NamedPermissionSet.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, "name");
			NamedPermissionSet.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, "description");
			NamedPermissionSet.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669517);
			NamedPermissionSet.NativeMethodInfoPtr__ctor_Public_Void_String_PermissionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669518);
			NamedPermissionSet.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669519);
			NamedPermissionSet.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669520);
			NamedPermissionSet.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669521);
			NamedPermissionSet.NativeMethodInfoPtr_ToXml_Public_Virtual_SecurityElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669522);
			NamedPermissionSet.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669523);
			NamedPermissionSet.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPermissionSet>.NativeClassPtr, 100669524);
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x000F70A0 File Offset: 0x000F52A0
		public NamedPermissionSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x000F70AC File Offset: 0x000F52AC
		// (set) Token: 0x06002AFD RID: 11005 RVA: 0x000F70D5 File Offset: 0x000F52D5
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPermissionSet.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPermissionSet.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x000F70FC File Offset: 0x000F52FC
		// (set) Token: 0x06002AFF RID: 11007 RVA: 0x000F7125 File Offset: 0x000F5325
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPermissionSet.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPermissionSet.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400266A RID: 9834
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400266B RID: 9835
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x0400266C RID: 9836
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400266D RID: 9837
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_PermissionState_0;

		// Token: 0x0400266E RID: 9838
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400266F RID: 9839
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04002670 RID: 9840
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x04002671 RID: 9841
		private static readonly IntPtr NativeMethodInfoPtr_ToXml_Public_Virtual_SecurityElement_0;

		// Token: 0x04002672 RID: 9842
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002673 RID: 9843
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
