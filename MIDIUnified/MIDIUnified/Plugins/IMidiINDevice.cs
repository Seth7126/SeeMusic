using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x0200013A RID: 314
	public class IMidiINDevice : Il2CppObjectBase
	{
		// Token: 0x060013D5 RID: 5077 RVA: 0x0005A840 File Offset: 0x00058A40
		[CallerCount(0)]
		public unsafe virtual int PopMessage(out MidiMessage midiMessage, bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiINDevice.NativeMethodInfoPtr_PopMessage_Public_Abstract_Virtual_New_Int32_byref_MidiMessage_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			midiMessage = ((intPtr4 == 0) ? null : new MidiMessage(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x0005A8DC File Offset: 0x00058ADC
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiINDevice()
		{
			Il2CppClassPointerStore<IMidiINDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "IMidiINDevice");
			IMidiINDevice.NativeMethodInfoPtr_PopMessage_Public_Abstract_Virtual_New_Int32_byref_MidiMessage_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiINDevice>.NativeClassPtr, 100665446);
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiINDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000FA2 RID: 4002
		private static readonly IntPtr NativeMethodInfoPtr_PopMessage_Public_Abstract_Virtual_New_Int32_byref_MidiMessage_Boolean_0;
	}
}
