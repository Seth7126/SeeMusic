using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x02000142 RID: 322
	public class MidiINDeviceSTANDALONE : Object
	{
		// Token: 0x06001451 RID: 5201 RVA: 0x0005CC8C File Offset: 0x0005AE8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959065, XrefRangeEnd = 959068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Init(string appId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(appId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_Init_Private_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0005CCE4 File Offset: 0x0005AEE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959068, XrefRangeEnd = 959070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiIn_PortOpen(int deviceIndex, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortOpen_Private_Static_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0005CD4C File Offset: 0x0005AF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959070, XrefRangeEnd = 959072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiIn_PortClose(int deviceId, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortClose_Private_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0005CDA4 File Offset: 0x0005AFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959072, XrefRangeEnd = 959074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiIn_PortCloseAll(bool editor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCloseAll_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x0005CDEC File Offset: 0x0005AFEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959074, XrefRangeEnd = 959078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MidiIn_PortName(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortName_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0005CE3C File Offset: 0x0005B03C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959078, XrefRangeEnd = 959080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiIn_PortCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCount_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0005CE80 File Offset: 0x0005B080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959080, XrefRangeEnd = 959083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiIn_PortOpenVirtual(string name, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortOpenVirtual_Private_Static_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0005CEEC File Offset: 0x0005B0EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959083, XrefRangeEnd = 959085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiIn_PortCloseVirtual(int deviceId, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCloseVirtual_Private_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x0005CF44 File Offset: 0x0005B144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959085, XrefRangeEnd = 959087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiIn_PortCloseAllVirtual(bool editor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCloseAllVirtual_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0005CF8C File Offset: 0x0005B18C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959087, XrefRangeEnd = 959091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MidiIn_PortNameVirtual(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortNameVirtual_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0005CFDC File Offset: 0x0005B1DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959091, XrefRangeEnd = 959093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiIn_PortCountVirtual()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCountVirtual_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0005D020 File Offset: 0x0005B220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959093, XrefRangeEnd = 959095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiIn_PopMessage(out NativeMidiMessage midiMessage, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &midiMessage;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PopMessage_Private_Static_Int32_byref_NativeMidiMessage_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0005D088 File Offset: 0x0005B288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959095, XrefRangeEnd = 959097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiIn_DeleteData(IntPtr midiMessage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiMessage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_DeleteData_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0005D0D0 File Offset: 0x0005B2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959097, XrefRangeEnd = 959099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiIn_GetConnectedDeviceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0005D114 File Offset: 0x0005B314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959099, XrefRangeEnd = 959101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiIn_GetConnectedDeviceId(int connectedDeviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceId_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x0005D168 File Offset: 0x0005B368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959101, XrefRangeEnd = 959105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MidiIn_GetConnectedDeviceName(int connectedDeviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0005D1B8 File Offset: 0x0005B3B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959105, XrefRangeEnd = 959107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MidiIn_GetConnectedDeviceIsEditor(int connectedDeviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceIsEditor_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0005D20C File Offset: 0x0005B40C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959107, XrefRangeEnd = 959113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0005D25C File Offset: 0x0005B45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959113, XrefRangeEnd = 959115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int ConnectDevice(int deviceIndex, bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_ConnectDevice_Public_Virtual_Final_New_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0005D2D4 File Offset: 0x0005B4D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959115, XrefRangeEnd = 959117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DisconnectDevice(int deviceId, bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevice_Public_Virtual_Final_New_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0005D33C File Offset: 0x0005B53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959117, XrefRangeEnd = 959119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DisconnectDevices(bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevices_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0005D390 File Offset: 0x0005B590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959119, XrefRangeEnd = 959123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetDeviceName(int deviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceName_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0005D3F0 File Offset: 0x0005B5F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetDeviceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0005D440 File Offset: 0x0005B640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959123, XrefRangeEnd = 959126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int OpenVirtualPort(string name, bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_OpenVirtualPort_Public_Virtual_Final_New_Int32_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0005D4BC File Offset: 0x0005B6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959126, XrefRangeEnd = 959128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CloseVirtualPort(int deviceId, bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPort_Public_Virtual_Final_New_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0005D524 File Offset: 0x0005B724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959128, XrefRangeEnd = 959130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CloseVirtualPorts(bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPorts_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x0005D578 File Offset: 0x0005B778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetVirtualPortCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0005D5C8 File Offset: 0x0005B7C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959130, XrefRangeEnd = 959134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetVirtualPortName(int portIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref portIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortName_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0005D628 File Offset: 0x0005B828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959134, XrefRangeEnd = 959143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_PopMessage_Public_Virtual_Final_New_Int32_byref_MidiMessage_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			midiMessage = ((intPtr4 == 0) ? null : new MidiMessage(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0005D6BC File Offset: 0x0005B8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959143, XrefRangeEnd = 959148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeleteData(IntPtr data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_DeleteData_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0005D704 File Offset: 0x0005B904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetConnectedDeviceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0005D754 File Offset: 0x0005B954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959148, XrefRangeEnd = 959150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetConnectedDeviceId(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceId_Public_Virtual_Final_New_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0005D7B8 File Offset: 0x0005B9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959150, XrefRangeEnd = 959154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetConnectedDeviceName(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceName_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0005D818 File Offset: 0x0005BA18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959154, XrefRangeEnd = 959156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetConnectedDeviceIsEditor(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Virtual_Final_New_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0005D87C File Offset: 0x0005BA7C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiINDeviceSTANDALONE()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINDeviceSTANDALONE.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x0005D8C8 File Offset: 0x0005BAC8
		// Note: this type is marked as 'beforefieldinit'.
		static MidiINDeviceSTANDALONE()
		{
			Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "MidiINDeviceSTANDALONE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr);
			MidiINDeviceSTANDALONE.NativeFieldInfoPtr_DllName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, "DllName");
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_Init_Private_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665508);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortOpen_Private_Static_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665509);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortClose_Private_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665510);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCloseAll_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665511);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortName_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665512);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCount_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665513);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortOpenVirtual_Private_Static_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665514);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCloseVirtual_Private_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665515);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCloseAllVirtual_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665516);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortNameVirtual_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665517);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PortCountVirtual_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665518);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_PopMessage_Private_Static_Int32_byref_NativeMidiMessage_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665519);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_DeleteData_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665520);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665521);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceId_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665522);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665523);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_MidiIn_GetConnectedDeviceIsEditor_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665524);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665525);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_ConnectDevice_Public_Virtual_Final_New_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665526);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevice_Public_Virtual_Final_New_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665527);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevices_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665528);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceName_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665529);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665530);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_OpenVirtualPort_Public_Virtual_Final_New_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665531);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPort_Public_Virtual_Final_New_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665532);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPorts_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665533);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665534);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortName_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665535);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_PopMessage_Public_Virtual_Final_New_Int32_byref_MidiMessage_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665536);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_DeleteData_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665537);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665538);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceId_Public_Virtual_Final_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665539);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceName_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665540);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Virtual_Final_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665541);
			MidiINDeviceSTANDALONE.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINDeviceSTANDALONE>.NativeClassPtr, 100665542);
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiINDeviceSTANDALONE(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x0005DBC8 File Offset: 0x0005BDC8
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x0005DBE8 File Offset: 0x0005BDE8
		public unsafe static string DllName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINDeviceSTANDALONE.NativeFieldInfoPtr_DllName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINDeviceSTANDALONE.NativeFieldInfoPtr_DllName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000FF6 RID: 4086
		private static readonly IntPtr NativeFieldInfoPtr_DllName;

		// Token: 0x04000FF7 RID: 4087
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Int32_String_0;

		// Token: 0x04000FF8 RID: 4088
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortOpen_Private_Static_Int32_Int32_Boolean_0;

		// Token: 0x04000FF9 RID: 4089
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortClose_Private_Static_Void_Int32_Boolean_0;

		// Token: 0x04000FFA RID: 4090
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortCloseAll_Private_Static_Void_Boolean_0;

		// Token: 0x04000FFB RID: 4091
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortName_Private_Static_String_Int32_0;

		// Token: 0x04000FFC RID: 4092
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortCount_Private_Static_Int32_0;

		// Token: 0x04000FFD RID: 4093
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortOpenVirtual_Private_Static_Int32_String_Boolean_0;

		// Token: 0x04000FFE RID: 4094
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortCloseVirtual_Private_Static_Void_Int32_Boolean_0;

		// Token: 0x04000FFF RID: 4095
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortCloseAllVirtual_Private_Static_Void_Boolean_0;

		// Token: 0x04001000 RID: 4096
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortNameVirtual_Private_Static_String_Int32_0;

		// Token: 0x04001001 RID: 4097
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PortCountVirtual_Private_Static_Int32_0;

		// Token: 0x04001002 RID: 4098
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_PopMessage_Private_Static_Int32_byref_NativeMidiMessage_Boolean_0;

		// Token: 0x04001003 RID: 4099
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_DeleteData_Private_Static_Void_IntPtr_0;

		// Token: 0x04001004 RID: 4100
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_GetConnectedDeviceCount_Public_Static_Int32_0;

		// Token: 0x04001005 RID: 4101
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_GetConnectedDeviceId_Public_Static_Int32_Int32_0;

		// Token: 0x04001006 RID: 4102
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_GetConnectedDeviceName_Public_Static_String_Int32_0;

		// Token: 0x04001007 RID: 4103
		private static readonly IntPtr NativeMethodInfoPtr_MidiIn_GetConnectedDeviceIsEditor_Public_Static_Boolean_Int32_0;

		// Token: 0x04001008 RID: 4104
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04001009 RID: 4105
		private static readonly IntPtr NativeMethodInfoPtr_ConnectDevice_Public_Virtual_Final_New_Int32_Int32_Boolean_0;

		// Token: 0x0400100A RID: 4106
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevice_Public_Virtual_Final_New_Void_Int32_Boolean_0;

		// Token: 0x0400100B RID: 4107
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevices_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x0400100C RID: 4108
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceName_Public_Virtual_Final_New_String_Int32_0;

		// Token: 0x0400100D RID: 4109
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x0400100E RID: 4110
		private static readonly IntPtr NativeMethodInfoPtr_OpenVirtualPort_Public_Virtual_Final_New_Int32_String_Boolean_0;

		// Token: 0x0400100F RID: 4111
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPort_Public_Virtual_Final_New_Void_Int32_Boolean_0;

		// Token: 0x04001010 RID: 4112
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPorts_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x04001011 RID: 4113
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x04001012 RID: 4114
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortName_Public_Virtual_Final_New_String_Int32_0;

		// Token: 0x04001013 RID: 4115
		private static readonly IntPtr NativeMethodInfoPtr_PopMessage_Public_Virtual_Final_New_Int32_byref_MidiMessage_Boolean_0;

		// Token: 0x04001014 RID: 4116
		private static readonly IntPtr NativeMethodInfoPtr_DeleteData_Private_Static_Void_IntPtr_0;

		// Token: 0x04001015 RID: 4117
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x04001016 RID: 4118
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceId_Public_Virtual_Final_New_Int32_Int32_0;

		// Token: 0x04001017 RID: 4119
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceName_Public_Virtual_Final_New_String_Int32_0;

		// Token: 0x04001018 RID: 4120
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Virtual_Final_New_Boolean_Int32_0;

		// Token: 0x04001019 RID: 4121
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
