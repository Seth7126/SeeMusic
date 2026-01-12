using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000395 RID: 917
	public class ICollectData : Il2CppObjectBase
	{
		// Token: 0x0600336A RID: 13162 RVA: 0x00105398 File Offset: 0x00103598
		[CallerCount(0)]
		public unsafe virtual void CloseData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICollectData.NativeMethodInfoPtr_CloseData_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x001053E8 File Offset: 0x001035E8
		[CallerCount(0)]
		public unsafe virtual void CollectData([In] int id, [In] IntPtr valueName, [In] IntPtr data, [In] int totalBytes, out IntPtr res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueName;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalBytes;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &res;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICollectData.NativeMethodInfoPtr_CollectData_Public_Abstract_Virtual_New_Void_Int32_IntPtr_IntPtr_Int32_byref_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x00105494 File Offset: 0x00103694
		// Note: this type is marked as 'beforefieldinit'.
		static ICollectData()
		{
			Il2CppClassPointerStore<ICollectData>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ICollectData");
			ICollectData.NativeMethodInfoPtr_CloseData_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICollectData>.NativeClassPtr, 100669648);
			ICollectData.NativeMethodInfoPtr_CollectData_Public_Abstract_Virtual_New_Void_Int32_IntPtr_IntPtr_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICollectData>.NativeClassPtr, 100669649);
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ICollectData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027DB RID: 10203
		private static readonly IntPtr NativeMethodInfoPtr_CloseData_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040027DC RID: 10204
		private static readonly IntPtr NativeMethodInfoPtr_CollectData_Public_Abstract_Virtual_New_Void_Int32_IntPtr_IntPtr_Int32_byref_IntPtr_0;
	}
}
