using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x0200013B RID: 315
	public class IMidiOUTDevice : Il2CppObjectBase
	{
		// Token: 0x060013D8 RID: 5080 RVA: 0x0005A90C File Offset: 0x00058B0C
		[CallerCount(0)]
		public unsafe virtual int SendMessage(byte command, byte data1, byte data2, int deviceId = -1, bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref command;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiOUTDevice.NativeMethodInfoPtr_SendMessage_Public_Abstract_Virtual_New_Int32_Byte_Byte_Byte_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x0005A9C8 File Offset: 0x00058BC8
		[CallerCount(0)]
		public unsafe virtual int SendData(Il2CppStructArray<byte> data, int deviceId = -1, bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiOUTDevice.NativeMethodInfoPtr_SendData_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x0005AA60 File Offset: 0x00058C60
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiOUTDevice()
		{
			Il2CppClassPointerStore<IMidiOUTDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "IMidiOUTDevice");
			IMidiOUTDevice.NativeMethodInfoPtr_SendMessage_Public_Abstract_Virtual_New_Int32_Byte_Byte_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiOUTDevice>.NativeClassPtr, 100665447);
			IMidiOUTDevice.NativeMethodInfoPtr_SendData_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiOUTDevice>.NativeClassPtr, 100665448);
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiOUTDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000FA3 RID: 4003
		private static readonly IntPtr NativeMethodInfoPtr_SendMessage_Public_Abstract_Virtual_New_Int32_Byte_Byte_Byte_Int32_Boolean_0;

		// Token: 0x04000FA4 RID: 4004
		private static readonly IntPtr NativeMethodInfoPtr_SendData_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0;
	}
}
