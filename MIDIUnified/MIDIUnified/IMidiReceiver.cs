using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000083 RID: 131
	public class IMidiReceiver : Il2CppObjectBase
	{
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x000366C0 File Offset: 0x000348C0
		public unsafe virtual string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiReceiver.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00036718 File Offset: 0x00034918
		[CallerCount(0)]
		public unsafe virtual void OnMidiMessageReceived(int aCommand, int aData1, int aData2, int aDeviceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiReceiver.NativeMethodInfoPtr_OnMidiMessageReceived_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x000367B0 File Offset: 0x000349B0
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiReceiver()
		{
			Il2CppClassPointerStore<IMidiReceiver>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "IMidiReceiver");
			IMidiReceiver.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiReceiver>.NativeClassPtr, 100664492);
			IMidiReceiver.NativeMethodInfoPtr_OnMidiMessageReceived_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiReceiver>.NativeClassPtr, 100664493);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiReceiver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_OnMidiMessageReceived_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Int32_0;
	}
}
