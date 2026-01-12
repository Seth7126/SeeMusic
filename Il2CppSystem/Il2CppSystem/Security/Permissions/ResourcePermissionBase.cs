using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Permissions
{
	// Token: 0x0200036E RID: 878
	[Serializable]
	public class ResourcePermissionBase : CodeAccessPermission
	{
		// Token: 0x06003254 RID: 12884 RVA: 0x000FF3E8 File Offset: 0x000FD5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619437, XrefRangeEnd = 619440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourcePermissionBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourcePermissionBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourcePermissionBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003255 RID: 12885 RVA: 0x000FF434 File Offset: 0x000FD634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619440, XrefRangeEnd = 619443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSubsetOf(IPermission target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourcePermissionBase.NativeMethodInfoPtr_IsSubsetOf_Public_Virtual_Boolean_IPermission_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003256 RID: 12886 RVA: 0x000FF4A8 File Offset: 0x000FD6A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619443, XrefRangeEnd = 619446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override SecurityElement ToXml()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourcePermissionBase.NativeMethodInfoPtr_ToXml_Public_Virtual_SecurityElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000FF50C File Offset: 0x000FD70C
		// Note: this type is marked as 'beforefieldinit'.
		static ResourcePermissionBase()
		{
			Il2CppClassPointerStore<ResourcePermissionBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Permissions", "ResourcePermissionBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourcePermissionBase>.NativeClassPtr);
			ResourcePermissionBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourcePermissionBase>.NativeClassPtr, 100669449);
			ResourcePermissionBase.NativeMethodInfoPtr_IsSubsetOf_Public_Virtual_Boolean_IPermission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourcePermissionBase>.NativeClassPtr, 100669450);
			ResourcePermissionBase.NativeMethodInfoPtr_ToXml_Public_Virtual_SecurityElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourcePermissionBase>.NativeClassPtr, 100669451);
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x000FF578 File Offset: 0x000FD778
		public ResourcePermissionBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002701 RID: 9985
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002702 RID: 9986
		private static readonly IntPtr NativeMethodInfoPtr_IsSubsetOf_Public_Virtual_Boolean_IPermission_0;

		// Token: 0x04002703 RID: 9987
		private static readonly IntPtr NativeMethodInfoPtr_ToXml_Public_Virtual_SecurityElement_0;
	}
}
