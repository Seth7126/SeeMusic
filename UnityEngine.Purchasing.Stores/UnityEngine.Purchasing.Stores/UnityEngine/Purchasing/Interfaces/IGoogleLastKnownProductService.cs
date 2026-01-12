using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000D5 RID: 213
	public class IGoogleLastKnownProductService : Il2CppObjectBase
	{
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00025EB0 File Offset: 0x000240B0
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00025F08 File Offset: 0x00024108
		public unsafe virtual string LastKnownOldProductId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownOldProductId_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownOldProductId_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00025F6C File Offset: 0x0002416C
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00025FC4 File Offset: 0x000241C4
		public unsafe virtual string LastKnownProductId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProductId_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProductId_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x00026028 File Offset: 0x00024228
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x00026080 File Offset: 0x00024280
		public unsafe virtual Nullable<GooglePlayProrationMode> LastKnownProrationMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProrationMode_Public_Abstract_Virtual_New_get_Nullable_1_GooglePlayProrationMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<GooglePlayProrationMode>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProrationMode_Public_Abstract_Virtual_New_set_Void_Nullable_1_GooglePlayProrationMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x000260EC File Offset: 0x000242EC
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleLastKnownProductService()
		{
			Il2CppClassPointerStore<IGoogleLastKnownProductService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGoogleLastKnownProductService");
			IGoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownOldProductId_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleLastKnownProductService>.NativeClassPtr, 100664069);
			IGoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownOldProductId_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleLastKnownProductService>.NativeClassPtr, 100664070);
			IGoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProductId_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleLastKnownProductService>.NativeClassPtr, 100664071);
			IGoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProductId_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleLastKnownProductService>.NativeClassPtr, 100664072);
			IGoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProrationMode_Public_Abstract_Virtual_New_get_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleLastKnownProductService>.NativeClassPtr, 100664073);
			IGoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProrationMode_Public_Abstract_Virtual_New_set_Void_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleLastKnownProductService>.NativeClassPtr, 100664074);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleLastKnownProductService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeMethodInfoPtr_get_LastKnownOldProductId_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeMethodInfoPtr_set_LastKnownOldProductId_Public_Abstract_Virtual_New_set_Void_String_0;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeMethodInfoPtr_get_LastKnownProductId_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_set_LastKnownProductId_Public_Abstract_Virtual_New_set_Void_String_0;

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr_get_LastKnownProrationMode_Public_Abstract_Virtual_New_get_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeMethodInfoPtr_set_LastKnownProrationMode_Public_Abstract_Virtual_New_set_Void_Nullable_1_GooglePlayProrationMode_0;
	}
}
