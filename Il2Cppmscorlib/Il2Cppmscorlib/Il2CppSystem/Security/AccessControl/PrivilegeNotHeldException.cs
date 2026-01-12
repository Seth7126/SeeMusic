using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003F4 RID: 1012
	[Serializable]
	public sealed class PrivilegeNotHeldException : UnauthorizedAccessException
	{
		// Token: 0x060031B5 RID: 12725 RVA: 0x0011728C File Offset: 0x0011548C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317220, XrefRangeEnd = 1317223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrivilegeNotHeldException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrivilegeNotHeldException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x001172D8 File Offset: 0x001154D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317223, XrefRangeEnd = 1317229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrivilegeNotHeldException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrivilegeNotHeldException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x00117358 File Offset: 0x00115558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317229, XrefRangeEnd = 1317239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrivilegeNotHeldException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x001173D0 File Offset: 0x001155D0
		// Note: this type is marked as 'beforefieldinit'.
		static PrivilegeNotHeldException()
		{
			Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "PrivilegeNotHeldException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr);
			PrivilegeNotHeldException.NativeFieldInfoPtr__privilegeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr, "_privilegeName");
			PrivilegeNotHeldException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr, 100670295);
			PrivilegeNotHeldException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr, 100670296);
			PrivilegeNotHeldException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrivilegeNotHeldException>.NativeClassPtr, 100670297);
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x00117450 File Offset: 0x00115650
		public PrivilegeNotHeldException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x060031BA RID: 12730 RVA: 0x0011745C File Offset: 0x0011565C
		// (set) Token: 0x060031BB RID: 12731 RVA: 0x00117485 File Offset: 0x00115685
		public unsafe string _privilegeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrivilegeNotHeldException.NativeFieldInfoPtr__privilegeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrivilegeNotHeldException.NativeFieldInfoPtr__privilegeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002B86 RID: 11142
		private static readonly IntPtr NativeFieldInfoPtr__privilegeName;

		// Token: 0x04002B87 RID: 11143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002B88 RID: 11144
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002B89 RID: 11145
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;
	}
}
