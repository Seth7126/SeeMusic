using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x020000FD RID: 253
	public class ControlChangeEvent : MidiEvent
	{
		// Token: 0x060010FD RID: 4349 RVA: 0x0004CB58 File Offset: 0x0004AD58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 954789, RefRangeEnd = 954790, XrefRangeStart = 954788, XrefRangeEnd = 954789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ControlChangeEvent(BinaryReader br)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0004CBBC File Offset: 0x0004ADBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954790, XrefRangeEnd = 954791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ControlChangeEvent(long absoluteTime, int channel, MidiController controller, int controllerValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controller;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controllerValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiController_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0004CC54 File Offset: 0x0004AE54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954791, XrefRangeEnd = 954801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlChangeEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0004CCAC File Offset: 0x0004AEAC
		[CallerCount(0)]
		public unsafe override int GetAsShortMessage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlChangeEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0004CD08 File Offset: 0x0004AF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954801, XrefRangeEnd = 954803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Export(ref long absoluteTime, BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlChangeEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0004CD80 File Offset: 0x0004AF80
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x0004CDD0 File Offset: 0x0004AFD0
		public unsafe MidiController Controller
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlChangeEvent.NativeMethodInfoPtr_get_Controller_Public_get_MidiController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlChangeEvent.NativeMethodInfoPtr_set_Controller_Public_set_Void_MidiController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0004CE24 File Offset: 0x0004B024
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x0004CE74 File Offset: 0x0004B074
		public unsafe int ControllerValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlChangeEvent.NativeMethodInfoPtr_get_ControllerValue_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlChangeEvent.NativeMethodInfoPtr_set_ControllerValue_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0004CEC8 File Offset: 0x0004B0C8
		// Note: this type is marked as 'beforefieldinit'.
		static ControlChangeEvent()
		{
			Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "ControlChangeEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr);
			ControlChangeEvent.NativeFieldInfoPtr_controller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, "controller");
			ControlChangeEvent.NativeFieldInfoPtr_controllerValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, "controllerValue");
			ControlChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665075);
			ControlChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiController_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665076);
			ControlChangeEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665077);
			ControlChangeEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665078);
			ControlChangeEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665079);
			ControlChangeEvent.NativeMethodInfoPtr_get_Controller_Public_get_MidiController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665080);
			ControlChangeEvent.NativeMethodInfoPtr_set_Controller_Public_set_Void_MidiController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665081);
			ControlChangeEvent.NativeMethodInfoPtr_get_ControllerValue_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665082);
			ControlChangeEvent.NativeMethodInfoPtr_set_ControllerValue_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlChangeEvent>.NativeClassPtr, 100665083);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0004CB00 File Offset: 0x0004AD00
		public ControlChangeEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0004CFD4 File Offset: 0x0004B1D4
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x0004CFFC File Offset: 0x0004B1FC
		public unsafe MidiController controller
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlChangeEvent.NativeFieldInfoPtr_controller);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlChangeEvent.NativeFieldInfoPtr_controller)) = value;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0004D020 File Offset: 0x0004B220
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x0004D048 File Offset: 0x0004B248
		public unsafe byte controllerValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlChangeEvent.NativeFieldInfoPtr_controllerValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlChangeEvent.NativeFieldInfoPtr_controllerValue)) = value;
			}
		}

		// Token: 0x04000D77 RID: 3447
		private static readonly IntPtr NativeFieldInfoPtr_controller;

		// Token: 0x04000D78 RID: 3448
		private static readonly IntPtr NativeFieldInfoPtr_controllerValue;

		// Token: 0x04000D79 RID: 3449
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000D7A RID: 3450
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiController_Int32_0;

		// Token: 0x04000D7B RID: 3451
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D7C RID: 3452
		private static readonly IntPtr NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0;

		// Token: 0x04000D7D RID: 3453
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;

		// Token: 0x04000D7E RID: 3454
		private static readonly IntPtr NativeMethodInfoPtr_get_Controller_Public_get_MidiController_0;

		// Token: 0x04000D7F RID: 3455
		private static readonly IntPtr NativeMethodInfoPtr_set_Controller_Public_set_Void_MidiController_0;

		// Token: 0x04000D80 RID: 3456
		private static readonly IntPtr NativeMethodInfoPtr_get_ControllerValue_Public_get_Int32_0;

		// Token: 0x04000D81 RID: 3457
		private static readonly IntPtr NativeMethodInfoPtr_set_ControllerValue_Public_set_Void_Int32_0;
	}
}
