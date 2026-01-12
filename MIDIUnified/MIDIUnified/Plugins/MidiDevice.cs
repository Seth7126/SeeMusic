using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x02000131 RID: 305
	public class MidiDevice : Object
	{
		// Token: 0x0600134C RID: 4940 RVA: 0x00058718 File Offset: 0x00056918
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 957415, RefRangeEnd = 957417, XrefRangeStart = 957410, XrefRangeEnd = 957415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiDevice()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiDevice>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDevice.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00058764 File Offset: 0x00056964
		// Note: this type is marked as 'beforefieldinit'.
		static MidiDevice()
		{
			Il2CppClassPointerStore<MidiDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "MidiDevice");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiDevice>.NativeClassPtr);
			MidiDevice.NativeFieldInfoPtr_deviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDevice>.NativeClassPtr, "deviceId");
			MidiDevice.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDevice>.NativeClassPtr, "name");
			MidiDevice.NativeFieldInfoPtr_isEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDevice>.NativeClassPtr, "isEditor");
			MidiDevice.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDevice>.NativeClassPtr, 100665396);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x000587E4 File Offset: 0x000569E4
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x0005880C File Offset: 0x00056A0C
		public unsafe int deviceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDevice.NativeFieldInfoPtr_deviceId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDevice.NativeFieldInfoPtr_deviceId)) = value;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x00058830 File Offset: 0x00056A30
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x00058859 File Offset: 0x00056A59
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDevice.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDevice.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x00058880 File Offset: 0x00056A80
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x000588A8 File Offset: 0x00056AA8
		public unsafe bool isEditor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDevice.NativeFieldInfoPtr_isEditor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDevice.NativeFieldInfoPtr_isEditor)) = value;
			}
		}

		// Token: 0x04000F4F RID: 3919
		private static readonly IntPtr NativeFieldInfoPtr_deviceId;

		// Token: 0x04000F50 RID: 3920
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000F51 RID: 3921
		private static readonly IntPtr NativeFieldInfoPtr_isEditor;

		// Token: 0x04000F52 RID: 3922
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
