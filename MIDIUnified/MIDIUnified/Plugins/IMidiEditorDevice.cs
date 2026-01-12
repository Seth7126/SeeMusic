using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x02000139 RID: 313
	public class IMidiEditorDevice : Il2CppObjectBase
	{
		// Token: 0x060013CF RID: 5071 RVA: 0x0005A624 File Offset: 0x00058824
		[CallerCount(0)]
		public unsafe virtual int GetConnectedDeviceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x0005A680 File Offset: 0x00058880
		[CallerCount(0)]
		public unsafe virtual int GetConnectedDeviceId(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceId_Public_Abstract_Virtual_New_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x0005A6F0 File Offset: 0x000588F0
		[CallerCount(0)]
		public unsafe virtual string GetConnectedDeviceName(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceName_Public_Abstract_Virtual_New_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x0005A758 File Offset: 0x00058958
		[CallerCount(0)]
		public unsafe virtual bool GetConnectedDeviceIsEditor(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Abstract_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x0005A7C8 File Offset: 0x000589C8
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiEditorDevice()
		{
			Il2CppClassPointerStore<IMidiEditorDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "IMidiEditorDevice");
			IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiEditorDevice>.NativeClassPtr, 100665442);
			IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceId_Public_Abstract_Virtual_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiEditorDevice>.NativeClassPtr, 100665443);
			IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceName_Public_Abstract_Virtual_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiEditorDevice>.NativeClassPtr, 100665444);
			IMidiEditorDevice.NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Abstract_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiEditorDevice>.NativeClassPtr, 100665445);
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiEditorDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F9E RID: 3998
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x04000F9F RID: 3999
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceId_Public_Abstract_Virtual_New_Int32_Int32_0;

		// Token: 0x04000FA0 RID: 4000
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceName_Public_Abstract_Virtual_New_String_Int32_0;

		// Token: 0x04000FA1 RID: 4001
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Abstract_Virtual_New_Boolean_Int32_0;
	}
}
