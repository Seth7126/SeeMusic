using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x02000143 RID: 323
	public class MidiOUTDeviceSTANDALONE : Object
	{
		// Token: 0x06001478 RID: 5240 RVA: 0x0005DC00 File Offset: 0x0005BE00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959156, XrefRangeEnd = 959159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Init(string appId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(appId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_Init_Private_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0005DC58 File Offset: 0x0005BE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959159, XrefRangeEnd = 959161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_PortOpen(int deviceIndex, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortOpen_Private_Static_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0005DCC0 File Offset: 0x0005BEC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959161, XrefRangeEnd = 959163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiOut_PortClose(int deviceId, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortClose_Private_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x0005DD18 File Offset: 0x0005BF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959163, XrefRangeEnd = 959165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiOut_PortCloseAll(bool editor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCloseAll_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0005DD60 File Offset: 0x0005BF60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959165, XrefRangeEnd = 959169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MidiOut_PortName(int deviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortName_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0005DDB0 File Offset: 0x0005BFB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959169, XrefRangeEnd = 959171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_PortCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCount_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x0005DDF4 File Offset: 0x0005BFF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959171, XrefRangeEnd = 959174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_PortOpenVirtual(string name, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortOpenVirtual_Private_Static_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x0005DE60 File Offset: 0x0005C060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959174, XrefRangeEnd = 959176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiOut_PortCloseVirtual(int deviceId, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCloseVirtual_Private_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0005DEB8 File Offset: 0x0005C0B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959176, XrefRangeEnd = 959178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiOut_PortCloseAllVirtual(bool editor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCloseAllVirtual_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0005DF00 File Offset: 0x0005C100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959178, XrefRangeEnd = 959182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MidiOut_PortNameVirtual(int deviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortNameVirtual_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0005DF50 File Offset: 0x0005C150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959182, XrefRangeEnd = 959184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_PortCountVirtual()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCountVirtual_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0005DF94 File Offset: 0x0005C194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959184, XrefRangeEnd = 959186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_SendMessage(int command, int data1, int data2, int deviceId, bool editor)
		{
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_SendMessage_Private_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0005E034 File Offset: 0x0005C234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959186, XrefRangeEnd = 959188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_SendData(Il2CppStructArray<byte> Data, int dataSize, int deviceId, bool editor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(Data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_SendData_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0005E0C8 File Offset: 0x0005C2C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959188, XrefRangeEnd = 959190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_GetConnectedDeviceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0005E10C File Offset: 0x0005C30C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959190, XrefRangeEnd = 959192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiOut_GetConnectedDeviceId(int connectedDeviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceId_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0005E160 File Offset: 0x0005C360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959192, XrefRangeEnd = 959196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MidiOut_GetConnectedDeviceName(int connectedDeviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0005E1B0 File Offset: 0x0005C3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959196, XrefRangeEnd = 959198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MidiOut_GetConnectedDeviceIsEditor(int connectedDeviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceIsEditor_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x0005E204 File Offset: 0x0005C404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959198, XrefRangeEnd = 959204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0005E254 File Offset: 0x0005C454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959204, XrefRangeEnd = 959206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_ConnectDevice_Public_Virtual_Final_New_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0005E2CC File Offset: 0x0005C4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959206, XrefRangeEnd = 959208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevice_Public_Virtual_Final_New_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x0005E334 File Offset: 0x0005C534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959208, XrefRangeEnd = 959210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DisconnectDevices(bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevices_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x0005E388 File Offset: 0x0005C588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959210, XrefRangeEnd = 959214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetDeviceName(int deviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceName_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x0005E3E8 File Offset: 0x0005C5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetDeviceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x0005E438 File Offset: 0x0005C638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959214, XrefRangeEnd = 959217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_OpenVirtualPort_Public_Virtual_Final_New_Int32_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x0005E4B4 File Offset: 0x0005C6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959217, XrefRangeEnd = 959219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPort_Public_Virtual_Final_New_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x0005E51C File Offset: 0x0005C71C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959219, XrefRangeEnd = 959221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CloseVirtualPorts(bool editor = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPorts_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x0005E570 File Offset: 0x0005C770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetVirtualPortCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x0005E5C0 File Offset: 0x0005C7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959221, XrefRangeEnd = 959225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetVirtualPortName(int portIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref portIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortName_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0005E620 File Offset: 0x0005C820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959225, XrefRangeEnd = 959227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_SendMessage_Public_Virtual_Final_New_Int32_Byte_Byte_Byte_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x0005E6D0 File Offset: 0x0005C8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959227, XrefRangeEnd = 959229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_SendData_Public_Virtual_Final_New_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x0005E760 File Offset: 0x0005C960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetConnectedDeviceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x0005E7B0 File Offset: 0x0005C9B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959229, XrefRangeEnd = 959231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetConnectedDeviceId(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceId_Public_Virtual_Final_New_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0005E814 File Offset: 0x0005CA14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959231, XrefRangeEnd = 959235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetConnectedDeviceName(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceName_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x0005E874 File Offset: 0x0005CA74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959235, XrefRangeEnd = 959237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetConnectedDeviceIsEditor(int connectedDeviceIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref connectedDeviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Virtual_Final_New_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0005E8D8 File Offset: 0x0005CAD8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiOUTDeviceSTANDALONE()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x0005E924 File Offset: 0x0005CB24
		// Note: this type is marked as 'beforefieldinit'.
		static MidiOUTDeviceSTANDALONE()
		{
			Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "MidiOUTDeviceSTANDALONE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr);
			MidiOUTDeviceSTANDALONE.NativeFieldInfoPtr_DllName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, "DllName");
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_Init_Private_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665543);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortOpen_Private_Static_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665544);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortClose_Private_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665545);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCloseAll_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665546);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortName_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665547);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCount_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665548);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortOpenVirtual_Private_Static_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665549);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCloseVirtual_Private_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665550);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCloseAllVirtual_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665551);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortNameVirtual_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665552);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_PortCountVirtual_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665553);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_SendMessage_Private_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665554);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_SendData_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665555);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665556);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceId_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665557);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665558);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_MidiOut_GetConnectedDeviceIsEditor_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665559);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665560);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_ConnectDevice_Public_Virtual_Final_New_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665561);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevice_Public_Virtual_Final_New_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665562);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_DisconnectDevices_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665563);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceName_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665564);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetDeviceCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665565);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_OpenVirtualPort_Public_Virtual_Final_New_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665566);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPort_Public_Virtual_Final_New_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665567);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_CloseVirtualPorts_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665568);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665569);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetVirtualPortName_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665570);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_SendMessage_Public_Virtual_Final_New_Int32_Byte_Byte_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665571);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_SendData_Public_Virtual_Final_New_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665572);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665573);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceId_Public_Virtual_Final_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665574);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceName_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665575);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Virtual_Final_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665576);
			MidiOUTDeviceSTANDALONE.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTDeviceSTANDALONE>.NativeClassPtr, 100665577);
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiOUTDeviceSTANDALONE(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x0005EC24 File Offset: 0x0005CE24
		// (set) Token: 0x0600149E RID: 5278 RVA: 0x0005EC44 File Offset: 0x0005CE44
		public unsafe static string DllName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTDeviceSTANDALONE.NativeFieldInfoPtr_DllName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTDeviceSTANDALONE.NativeFieldInfoPtr_DllName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400101A RID: 4122
		private static readonly IntPtr NativeFieldInfoPtr_DllName;

		// Token: 0x0400101B RID: 4123
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Int32_String_0;

		// Token: 0x0400101C RID: 4124
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortOpen_Private_Static_Int32_Int32_Boolean_0;

		// Token: 0x0400101D RID: 4125
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortClose_Private_Static_Void_Int32_Boolean_0;

		// Token: 0x0400101E RID: 4126
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortCloseAll_Private_Static_Void_Boolean_0;

		// Token: 0x0400101F RID: 4127
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortName_Private_Static_String_Int32_0;

		// Token: 0x04001020 RID: 4128
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortCount_Private_Static_Int32_0;

		// Token: 0x04001021 RID: 4129
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortOpenVirtual_Private_Static_Int32_String_Boolean_0;

		// Token: 0x04001022 RID: 4130
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortCloseVirtual_Private_Static_Void_Int32_Boolean_0;

		// Token: 0x04001023 RID: 4131
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortCloseAllVirtual_Private_Static_Void_Boolean_0;

		// Token: 0x04001024 RID: 4132
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortNameVirtual_Private_Static_String_Int32_0;

		// Token: 0x04001025 RID: 4133
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_PortCountVirtual_Private_Static_Int32_0;

		// Token: 0x04001026 RID: 4134
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_SendMessage_Private_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04001027 RID: 4135
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_SendData_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Boolean_0;

		// Token: 0x04001028 RID: 4136
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_GetConnectedDeviceCount_Public_Static_Int32_0;

		// Token: 0x04001029 RID: 4137
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_GetConnectedDeviceId_Public_Static_Int32_Int32_0;

		// Token: 0x0400102A RID: 4138
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_GetConnectedDeviceName_Public_Static_String_Int32_0;

		// Token: 0x0400102B RID: 4139
		private static readonly IntPtr NativeMethodInfoPtr_MidiOut_GetConnectedDeviceIsEditor_Public_Static_Boolean_Int32_0;

		// Token: 0x0400102C RID: 4140
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400102D RID: 4141
		private static readonly IntPtr NativeMethodInfoPtr_ConnectDevice_Public_Virtual_Final_New_Int32_Int32_Boolean_0;

		// Token: 0x0400102E RID: 4142
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevice_Public_Virtual_Final_New_Void_Int32_Boolean_0;

		// Token: 0x0400102F RID: 4143
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevices_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x04001030 RID: 4144
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceName_Public_Virtual_Final_New_String_Int32_0;

		// Token: 0x04001031 RID: 4145
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x04001032 RID: 4146
		private static readonly IntPtr NativeMethodInfoPtr_OpenVirtualPort_Public_Virtual_Final_New_Int32_String_Boolean_0;

		// Token: 0x04001033 RID: 4147
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPort_Public_Virtual_Final_New_Void_Int32_Boolean_0;

		// Token: 0x04001034 RID: 4148
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPorts_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x04001035 RID: 4149
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x04001036 RID: 4150
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortName_Public_Virtual_Final_New_String_Int32_0;

		// Token: 0x04001037 RID: 4151
		private static readonly IntPtr NativeMethodInfoPtr_SendMessage_Public_Virtual_Final_New_Int32_Byte_Byte_Byte_Int32_Boolean_0;

		// Token: 0x04001038 RID: 4152
		private static readonly IntPtr NativeMethodInfoPtr_SendData_Public_Virtual_Final_New_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0;

		// Token: 0x04001039 RID: 4153
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x0400103A RID: 4154
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceId_Public_Virtual_Final_New_Int32_Int32_0;

		// Token: 0x0400103B RID: 4155
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceName_Public_Virtual_Final_New_String_Int32_0;

		// Token: 0x0400103C RID: 4156
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceIsEditor_Public_Virtual_Final_New_Boolean_Int32_0;

		// Token: 0x0400103D RID: 4157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
