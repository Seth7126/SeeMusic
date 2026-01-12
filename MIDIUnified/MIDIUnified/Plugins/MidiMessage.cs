using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x0200012D RID: 301
	public sealed class MidiMessage : ValueType
	{
		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x000575EC File Offset: 0x000557EC
		public unsafe byte Command
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957180, XrefRangeEnd = 957181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_get_Command_Public_get_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x00057644 File Offset: 0x00055844
		public unsafe byte Channel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957181, XrefRangeEnd = 957182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_get_Channel_Public_get_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0005769C File Offset: 0x0005589C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957182, XrefRangeEnd = 957183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiMessage(MidiMessage m)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(m));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_MidiMessage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00057708 File Offset: 0x00055908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957183, XrefRangeEnd = 957187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiMessage(int aCommand, int aChannel, int aData1, int aData2, int aDeviceId = -1, bool anEditor = false, bool through = false, bool synth = false, double time = -1.0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anEditor;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref through;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref synth;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Boolean_Boolean_Boolean_Double_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00057804 File Offset: 0x00055A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957187, XrefRangeEnd = 957191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiMessage(int aCommand, int aData1, int aData2, int aDeviceId = -1, bool anEditor = false, bool through = false, bool synth = false, double time = -1.0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anEditor;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref through;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref synth;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Boolean_Boolean_Boolean_Double_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x000578EC File Offset: 0x00055AEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 957203, RefRangeEnd = 957204, XrefRangeStart = 957191, XrefRangeEnd = 957203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyData(NativeMidiMessage m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref m;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_CopyData_Public_Void_NativeMidiMessage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00057948 File Offset: 0x00055B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957204, XrefRangeEnd = 957211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetShortMessageBytes(Il2CppStructArray<byte> bytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_SetShortMessageBytes_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x000579A8 File Offset: 0x00055BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957211, XrefRangeEnd = 957216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSystemMessageBytes(Il2CppStructArray<byte> bytes, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_SetSystemMessageBytes_Public_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00057A1C File Offset: 0x00055C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957216, XrefRangeEnd = 957219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetShortMessageBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_GetShortMessageBytes_Public_Il2CppStructArray_1_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00057A78 File Offset: 0x00055C78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957219, XrefRangeEnd = 957229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00057AC8 File Offset: 0x00055CC8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 957269, RefRangeEnd = 957273, XrefRangeStart = 957229, XrefRangeEnd = 957269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Log(string prefix = "", string format = "X")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_Log_Public_Void_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00057B40 File Offset: 0x00055D40
		// Note: this type is marked as 'beforefieldinit'.
		static MidiMessage()
		{
			Il2CppClassPointerStore<MidiMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "MidiMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr);
			MidiMessage.NativeFieldInfoPtr_CommandAndChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "CommandAndChannel");
			MidiMessage.NativeFieldInfoPtr_Data1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "Data1");
			MidiMessage.NativeFieldInfoPtr_Data2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "Data2");
			MidiMessage.NativeFieldInfoPtr_DataSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "DataSize");
			MidiMessage.NativeFieldInfoPtr_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "Data");
			MidiMessage.NativeFieldInfoPtr_DeviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "DeviceId");
			MidiMessage.NativeFieldInfoPtr_Editor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "Editor");
			MidiMessage.NativeFieldInfoPtr_Through = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "Through");
			MidiMessage.NativeFieldInfoPtr_Synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "Synth");
			MidiMessage.NativeFieldInfoPtr_Time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "Time");
			MidiMessage.NativeMethodInfoPtr_get_Command_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665371);
			MidiMessage.NativeMethodInfoPtr_get_Channel_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665372);
			MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_MidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665373);
			MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Boolean_Boolean_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665374);
			MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Boolean_Boolean_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665375);
			MidiMessage.NativeMethodInfoPtr_CopyData_Public_Void_NativeMidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665376);
			MidiMessage.NativeMethodInfoPtr_SetShortMessageBytes_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665377);
			MidiMessage.NativeMethodInfoPtr_SetSystemMessageBytes_Public_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665378);
			MidiMessage.NativeMethodInfoPtr_GetShortMessageBytes_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665379);
			MidiMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665380);
			MidiMessage.NativeMethodInfoPtr_Log_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100665381);
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00043E87 File Offset: 0x00042087
		public MidiMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00057D14 File Offset: 0x00055F14
		public MidiMessage()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr))
		{
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x00057D28 File Offset: 0x00055F28
		// (set) Token: 0x06001320 RID: 4896 RVA: 0x00057D50 File Offset: 0x00055F50
		public unsafe byte CommandAndChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_CommandAndChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_CommandAndChannel)) = value;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x00057D74 File Offset: 0x00055F74
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x00057D9C File Offset: 0x00055F9C
		public unsafe byte Data1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Data1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Data1)) = value;
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x00057DC0 File Offset: 0x00055FC0
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x00057DE8 File Offset: 0x00055FE8
		public unsafe byte Data2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Data2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Data2)) = value;
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00057E0C File Offset: 0x0005600C
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x00057E34 File Offset: 0x00056034
		public unsafe int DataSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_DataSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_DataSize)) = value;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x00057E58 File Offset: 0x00056058
		// (set) Token: 0x06001328 RID: 4904 RVA: 0x00057E8C File Offset: 0x0005608C
		public unsafe Il2CppStructArray<byte> Data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x00057EB4 File Offset: 0x000560B4
		// (set) Token: 0x0600132A RID: 4906 RVA: 0x00057EDC File Offset: 0x000560DC
		public unsafe int DeviceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_DeviceId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_DeviceId)) = value;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x00057F00 File Offset: 0x00056100
		// (set) Token: 0x0600132C RID: 4908 RVA: 0x00057F28 File Offset: 0x00056128
		public unsafe bool Editor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Editor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Editor)) = value;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x00057F4C File Offset: 0x0005614C
		// (set) Token: 0x0600132E RID: 4910 RVA: 0x00057F74 File Offset: 0x00056174
		public unsafe bool Through
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Through);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Through)) = value;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x00057F98 File Offset: 0x00056198
		// (set) Token: 0x06001330 RID: 4912 RVA: 0x00057FC0 File Offset: 0x000561C0
		public unsafe bool Synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Synth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Synth)) = value;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x00057FE4 File Offset: 0x000561E4
		// (set) Token: 0x06001332 RID: 4914 RVA: 0x0005800C File Offset: 0x0005620C
		public unsafe double Time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiMessage.NativeFieldInfoPtr_Time)) = value;
			}
		}

		// Token: 0x04000F2A RID: 3882
		private static readonly IntPtr NativeFieldInfoPtr_CommandAndChannel;

		// Token: 0x04000F2B RID: 3883
		private static readonly IntPtr NativeFieldInfoPtr_Data1;

		// Token: 0x04000F2C RID: 3884
		private static readonly IntPtr NativeFieldInfoPtr_Data2;

		// Token: 0x04000F2D RID: 3885
		private static readonly IntPtr NativeFieldInfoPtr_DataSize;

		// Token: 0x04000F2E RID: 3886
		private static readonly IntPtr NativeFieldInfoPtr_Data;

		// Token: 0x04000F2F RID: 3887
		private static readonly IntPtr NativeFieldInfoPtr_DeviceId;

		// Token: 0x04000F30 RID: 3888
		private static readonly IntPtr NativeFieldInfoPtr_Editor;

		// Token: 0x04000F31 RID: 3889
		private static readonly IntPtr NativeFieldInfoPtr_Through;

		// Token: 0x04000F32 RID: 3890
		private static readonly IntPtr NativeFieldInfoPtr_Synth;

		// Token: 0x04000F33 RID: 3891
		private static readonly IntPtr NativeFieldInfoPtr_Time;

		// Token: 0x04000F34 RID: 3892
		private static readonly IntPtr NativeMethodInfoPtr_get_Command_Public_get_Byte_0;

		// Token: 0x04000F35 RID: 3893
		private static readonly IntPtr NativeMethodInfoPtr_get_Channel_Public_get_Byte_0;

		// Token: 0x04000F36 RID: 3894
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MidiMessage_0;

		// Token: 0x04000F37 RID: 3895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Boolean_Boolean_Boolean_Double_0;

		// Token: 0x04000F38 RID: 3896
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Boolean_Boolean_Boolean_Double_0;

		// Token: 0x04000F39 RID: 3897
		private static readonly IntPtr NativeMethodInfoPtr_CopyData_Public_Void_NativeMidiMessage_0;

		// Token: 0x04000F3A RID: 3898
		private static readonly IntPtr NativeMethodInfoPtr_SetShortMessageBytes_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F3B RID: 3899
		private static readonly IntPtr NativeMethodInfoPtr_SetSystemMessageBytes_Public_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04000F3C RID: 3900
		private static readonly IntPtr NativeMethodInfoPtr_GetShortMessageBytes_Public_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F3D RID: 3901
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000F3E RID: 3902
		private static readonly IntPtr NativeMethodInfoPtr_Log_Public_Void_String_String_0;
	}
}
