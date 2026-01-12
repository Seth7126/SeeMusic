using System;
using ForieroEngine.Collections.NonBlocking;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x0200013C RID: 316
	public static class MidiOUTPlugin : Object
	{
		// Token: 0x060013DC RID: 5084 RVA: 0x0005AAB0 File Offset: 0x00058CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958429, XrefRangeEnd = 958453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitPlayer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_InitPlayer_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0005AAE4 File Offset: 0x00058CE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 958513, RefRangeEnd = 958515, XrefRangeStart = 958453, XrefRangeEnd = 958513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x0005AB18 File Offset: 0x00058D18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958551, RefRangeEnd = 958552, XrefRangeStart = 958515, XrefRangeEnd = 958551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StoreConnections()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_StoreConnections_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x0005AB4C File Offset: 0x00058D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958552, XrefRangeEnd = 958578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RestoreConnections()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_RestoreConnections_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0005AB80 File Offset: 0x00058D80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 958654, RefRangeEnd = 958657, XrefRangeStart = 958578, XrefRangeEnd = 958654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Refresh()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_Refresh_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x0005ABB4 File Offset: 0x00058DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958657, XrefRangeEnd = 958661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Initialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_Initialized_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x0005ABF8 File Offset: 0x00058DF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958742, RefRangeEnd = 958743, XrefRangeStart = 958661, XrefRangeEnd = 958742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MidiDevice ConnectDevice(int deviceIndex, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_ConnectDevice_Public_Static_MidiDevice_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiDevice>(intPtr3) : null;
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x0005AC64 File Offset: 0x00058E64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 958771, RefRangeEnd = 958773, XrefRangeStart = 958743, XrefRangeEnd = 958771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisconnectDevices(bool editor = false)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_DisconnectDevices_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0005ACAC File Offset: 0x00058EAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 958825, RefRangeEnd = 958828, XrefRangeStart = 958773, XrefRangeEnd = 958825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MidiDevice ConnectDeviceByName(string deviceName, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(deviceName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_ConnectDeviceByName_Public_Static_MidiDevice_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiDevice>(intPtr3) : null;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x0005AD20 File Offset: 0x00058F20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958871, RefRangeEnd = 958872, XrefRangeStart = 958828, XrefRangeEnd = 958871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisconnectDevice(MidiDevice connectedDevice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(connectedDevice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_DisconnectDevice_Public_Static_Void_MidiDevice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0005AD6C File Offset: 0x00058F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958872, XrefRangeEnd = 958908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisconnectDeviceByName(string deviceName, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(deviceName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_DisconnectDeviceByName_Public_Static_Void_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0005ADCC File Offset: 0x00058FCC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 958915, RefRangeEnd = 958918, XrefRangeStart = 958908, XrefRangeEnd = 958915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceName(int deviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_GetDeviceName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0005AE1C File Offset: 0x0005901C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 958925, RefRangeEnd = 958927, XrefRangeStart = 958918, XrefRangeEnd = 958925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetDeviceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x0005AE60 File Offset: 0x00059060
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958934, RefRangeEnd = 958935, XrefRangeStart = 958927, XrefRangeEnd = 958934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OpenVirtualPort(string name, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_OpenVirtualPort_Public_Static_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x0005AECC File Offset: 0x000590CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958935, XrefRangeEnd = 958949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<int> OpenVirtualPortAsync(string name, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_OpenVirtualPortAsync_Public_Static_Task_1_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x0005AF40 File Offset: 0x00059140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958949, XrefRangeEnd = 958956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CloseVirtualPort(int deviceId, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_CloseVirtualPort_Public_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x0005AF98 File Offset: 0x00059198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958964, RefRangeEnd = 958965, XrefRangeStart = 958956, XrefRangeEnd = 958964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CloseVirtualPorts(bool editor = false)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_CloseVirtualPorts_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x0005AFE0 File Offset: 0x000591E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958965, XrefRangeEnd = 958973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetVirtualPortCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_GetVirtualPortCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0005B024 File Offset: 0x00059224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958973, XrefRangeEnd = 958981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetVirtualPortName(int portIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref portIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_GetVirtualPortName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0005B074 File Offset: 0x00059274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958981, XrefRangeEnd = 958985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendMidiMessage(MidiMessage m, int deviceId = -1, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(m));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_SendMidiMessage_Public_Static_Int32_MidiMessage_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0005B0F8 File Offset: 0x000592F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 959019, RefRangeEnd = 959022, XrefRangeStart = 958985, XrefRangeEnd = 959019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendShortMessage(byte command, byte data1, byte data2, int deviceId = -1, bool editor = false)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Byte_Byte_Byte_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0005B198 File Offset: 0x00059398
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 959045, RefRangeEnd = 959050, XrefRangeStart = 959022, XrefRangeEnd = 959045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendData(Il2CppStructArray<byte> data, int deviceId = -1, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_SendData_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0005B218 File Offset: 0x00059418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959050, XrefRangeEnd = 959057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetConnectedDeviceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x0005B25C File Offset: 0x0005945C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958381, RefRangeEnd = 958382, XrefRangeStart = 958381, XrefRangeEnd = 958382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Terminate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.NativeMethodInfoPtr_Terminate_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x0005B290 File Offset: 0x00059490
		// Note: this type is marked as 'beforefieldinit'.
		static MidiOUTPlugin()
		{
			Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "MidiOUTPlugin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr);
			MidiOUTPlugin.NativeFieldInfoPtr_iMidiOUTDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "iMidiOUTDevice");
			MidiOUTPlugin.NativeFieldInfoPtr_iMidiEditorDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "iMidiEditorDevice");
			MidiOUTPlugin.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "initialized");
			MidiOUTPlugin.NativeFieldInfoPtr_connectedDevices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "connectedDevices");
			MidiOUTPlugin.NativeFieldInfoPtr_deviceNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "deviceNames");
			MidiOUTPlugin.NativeFieldInfoPtr_iMidiDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "iMidiDevice");
			MidiOUTPlugin.NativeFieldInfoPtr_connectedEditorDevices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "connectedEditorDevices");
			MidiOUTPlugin.NativeFieldInfoPtr_OnDeviceConnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "OnDeviceConnected");
			MidiOUTPlugin.NativeFieldInfoPtr_OnEditorDeviceConnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "OnEditorDeviceConnected");
			MidiOUTPlugin.NativeFieldInfoPtr_OnDeviceDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "OnDeviceDisconnected");
			MidiOUTPlugin.NativeFieldInfoPtr_OnEditorDeviceDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "OnEditorDeviceDisconnected");
			MidiOUTPlugin.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "threaded");
			MidiOUTPlugin.NativeFieldInfoPtr_sleep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "sleep");
			MidiOUTPlugin.NativeFieldInfoPtr_Messages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "Messages");
			MidiOUTPlugin.NativeMethodInfoPtr_InitPlayer_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665449);
			MidiOUTPlugin.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665450);
			MidiOUTPlugin.NativeMethodInfoPtr_StoreConnections_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665451);
			MidiOUTPlugin.NativeMethodInfoPtr_RestoreConnections_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665452);
			MidiOUTPlugin.NativeMethodInfoPtr_Refresh_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665453);
			MidiOUTPlugin.NativeMethodInfoPtr_Initialized_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665454);
			MidiOUTPlugin.NativeMethodInfoPtr_ConnectDevice_Public_Static_MidiDevice_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665455);
			MidiOUTPlugin.NativeMethodInfoPtr_DisconnectDevices_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665456);
			MidiOUTPlugin.NativeMethodInfoPtr_ConnectDeviceByName_Public_Static_MidiDevice_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665457);
			MidiOUTPlugin.NativeMethodInfoPtr_DisconnectDevice_Public_Static_Void_MidiDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665458);
			MidiOUTPlugin.NativeMethodInfoPtr_DisconnectDeviceByName_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665459);
			MidiOUTPlugin.NativeMethodInfoPtr_GetDeviceName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665460);
			MidiOUTPlugin.NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665461);
			MidiOUTPlugin.NativeMethodInfoPtr_OpenVirtualPort_Public_Static_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665462);
			MidiOUTPlugin.NativeMethodInfoPtr_OpenVirtualPortAsync_Public_Static_Task_1_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665463);
			MidiOUTPlugin.NativeMethodInfoPtr_CloseVirtualPort_Public_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665464);
			MidiOUTPlugin.NativeMethodInfoPtr_CloseVirtualPorts_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665465);
			MidiOUTPlugin.NativeMethodInfoPtr_GetVirtualPortCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665466);
			MidiOUTPlugin.NativeMethodInfoPtr_GetVirtualPortName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665467);
			MidiOUTPlugin.NativeMethodInfoPtr_SendMidiMessage_Public_Static_Int32_MidiMessage_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665468);
			MidiOUTPlugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Byte_Byte_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665469);
			MidiOUTPlugin.NativeMethodInfoPtr_SendData_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665470);
			MidiOUTPlugin.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665471);
			MidiOUTPlugin.NativeMethodInfoPtr_Terminate_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, 100665472);
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiOUTPlugin(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x0005B5B8 File Offset: 0x000597B8
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x0005B5E3 File Offset: 0x000597E3
		public unsafe static IMidiOUTDevice iMidiOUTDevice
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_iMidiOUTDevice, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiOUTDevice>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_iMidiOUTDevice, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x0005B5F8 File Offset: 0x000597F8
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x0005B623 File Offset: 0x00059823
		public unsafe static IMidiEditorDevice iMidiEditorDevice
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_iMidiEditorDevice, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiEditorDevice>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_iMidiEditorDevice, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x0005B638 File Offset: 0x00059838
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x0005B656 File Offset: 0x00059856
		public unsafe static bool initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_initialized, (void*)(&value));
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x0005B668 File Offset: 0x00059868
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x0005B693 File Offset: 0x00059893
		public unsafe static List<MidiDevice> connectedDevices
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_connectedDevices, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_connectedDevices, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x0005B6A8 File Offset: 0x000598A8
		// (set) Token: 0x060013FF RID: 5119 RVA: 0x0005B6D3 File Offset: 0x000598D3
		public unsafe static List<string> deviceNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_deviceNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_deviceNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x0005B6E8 File Offset: 0x000598E8
		// (set) Token: 0x06001401 RID: 5121 RVA: 0x0005B713 File Offset: 0x00059913
		public unsafe static IMidiDevice iMidiDevice
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_iMidiDevice, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiDevice>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_iMidiDevice, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x0005B728 File Offset: 0x00059928
		// (set) Token: 0x06001403 RID: 5123 RVA: 0x0005B753 File Offset: 0x00059953
		public unsafe static List<MidiDevice> connectedEditorDevices
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_connectedEditorDevices, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_connectedEditorDevices, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x0005B768 File Offset: 0x00059968
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x0005B793 File Offset: 0x00059993
		public unsafe static Action<MidiDevice> OnDeviceConnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_OnDeviceConnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_OnDeviceConnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x0005B7A8 File Offset: 0x000599A8
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x0005B7D3 File Offset: 0x000599D3
		public unsafe static Action<MidiDevice> OnEditorDeviceConnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_OnEditorDeviceConnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_OnEditorDeviceConnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0005B7E8 File Offset: 0x000599E8
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x0005B813 File Offset: 0x00059A13
		public unsafe static Action<MidiDevice> OnDeviceDisconnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_OnDeviceDisconnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_OnDeviceDisconnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0005B828 File Offset: 0x00059A28
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x0005B853 File Offset: 0x00059A53
		public unsafe static Action<MidiDevice> OnEditorDeviceDisconnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_OnEditorDeviceDisconnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_OnEditorDeviceDisconnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x0005B868 File Offset: 0x00059A68
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x0005B886 File Offset: 0x00059A86
		public unsafe static bool threaded
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_threaded, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_threaded, (void*)(&value));
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x0005B898 File Offset: 0x00059A98
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x0005B8B6 File Offset: 0x00059AB6
		public unsafe static int sleep
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_sleep, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_sleep, (void*)(&value));
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x0005B8C8 File Offset: 0x00059AC8
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x0005B8F3 File Offset: 0x00059AF3
		public unsafe static NonBlockingQueue<MidiMessage> Messages
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.NativeFieldInfoPtr_Messages, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<MidiMessage>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.NativeFieldInfoPtr_Messages, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000FA5 RID: 4005
		private static readonly IntPtr NativeFieldInfoPtr_iMidiOUTDevice;

		// Token: 0x04000FA6 RID: 4006
		private static readonly IntPtr NativeFieldInfoPtr_iMidiEditorDevice;

		// Token: 0x04000FA7 RID: 4007
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x04000FA8 RID: 4008
		private static readonly IntPtr NativeFieldInfoPtr_connectedDevices;

		// Token: 0x04000FA9 RID: 4009
		private static readonly IntPtr NativeFieldInfoPtr_deviceNames;

		// Token: 0x04000FAA RID: 4010
		private static readonly IntPtr NativeFieldInfoPtr_iMidiDevice;

		// Token: 0x04000FAB RID: 4011
		private static readonly IntPtr NativeFieldInfoPtr_connectedEditorDevices;

		// Token: 0x04000FAC RID: 4012
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceConnected;

		// Token: 0x04000FAD RID: 4013
		private static readonly IntPtr NativeFieldInfoPtr_OnEditorDeviceConnected;

		// Token: 0x04000FAE RID: 4014
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceDisconnected;

		// Token: 0x04000FAF RID: 4015
		private static readonly IntPtr NativeFieldInfoPtr_OnEditorDeviceDisconnected;

		// Token: 0x04000FB0 RID: 4016
		private static readonly IntPtr NativeFieldInfoPtr_threaded;

		// Token: 0x04000FB1 RID: 4017
		private static readonly IntPtr NativeFieldInfoPtr_sleep;

		// Token: 0x04000FB2 RID: 4018
		private static readonly IntPtr NativeFieldInfoPtr_Messages;

		// Token: 0x04000FB3 RID: 4019
		private static readonly IntPtr NativeMethodInfoPtr_InitPlayer_Private_Static_Void_0;

		// Token: 0x04000FB4 RID: 4020
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x04000FB5 RID: 4021
		private static readonly IntPtr NativeMethodInfoPtr_StoreConnections_Public_Static_Void_0;

		// Token: 0x04000FB6 RID: 4022
		private static readonly IntPtr NativeMethodInfoPtr_RestoreConnections_Public_Static_Void_0;

		// Token: 0x04000FB7 RID: 4023
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Static_Void_0;

		// Token: 0x04000FB8 RID: 4024
		private static readonly IntPtr NativeMethodInfoPtr_Initialized_Public_Static_Boolean_0;

		// Token: 0x04000FB9 RID: 4025
		private static readonly IntPtr NativeMethodInfoPtr_ConnectDevice_Public_Static_MidiDevice_Int32_Boolean_0;

		// Token: 0x04000FBA RID: 4026
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevices_Public_Static_Void_Boolean_0;

		// Token: 0x04000FBB RID: 4027
		private static readonly IntPtr NativeMethodInfoPtr_ConnectDeviceByName_Public_Static_MidiDevice_String_Boolean_0;

		// Token: 0x04000FBC RID: 4028
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevice_Public_Static_Void_MidiDevice_0;

		// Token: 0x04000FBD RID: 4029
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDeviceByName_Public_Static_Void_String_Boolean_0;

		// Token: 0x04000FBE RID: 4030
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceName_Public_Static_String_Int32_0;

		// Token: 0x04000FBF RID: 4031
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_0;

		// Token: 0x04000FC0 RID: 4032
		private static readonly IntPtr NativeMethodInfoPtr_OpenVirtualPort_Public_Static_Int32_String_Boolean_0;

		// Token: 0x04000FC1 RID: 4033
		private static readonly IntPtr NativeMethodInfoPtr_OpenVirtualPortAsync_Public_Static_Task_1_Int32_String_Boolean_0;

		// Token: 0x04000FC2 RID: 4034
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPort_Public_Static_Void_Int32_Boolean_0;

		// Token: 0x04000FC3 RID: 4035
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPorts_Public_Static_Void_Boolean_0;

		// Token: 0x04000FC4 RID: 4036
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortCount_Public_Static_Int32_0;

		// Token: 0x04000FC5 RID: 4037
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortName_Public_Static_String_Int32_0;

		// Token: 0x04000FC6 RID: 4038
		private static readonly IntPtr NativeMethodInfoPtr_SendMidiMessage_Public_Static_Int32_MidiMessage_Int32_Boolean_0;

		// Token: 0x04000FC7 RID: 4039
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Byte_Byte_Byte_Int32_Boolean_0;

		// Token: 0x04000FC8 RID: 4040
		private static readonly IntPtr NativeMethodInfoPtr_SendData_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0;

		// Token: 0x04000FC9 RID: 4041
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Static_Int32_0;

		// Token: 0x04000FCA RID: 4042
		private static readonly IntPtr NativeMethodInfoPtr_Terminate_Public_Static_Void_0;

		// Token: 0x0200013D RID: 317
		public static class MidiThread : Object
		{
			// Token: 0x06001412 RID: 5138 RVA: 0x0005B908 File Offset: 0x00059B08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958294, XrefRangeEnd = 958320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Initialise()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.MidiThread.NativeMethodInfoPtr_Initialise_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001413 RID: 5139 RVA: 0x0005B93C File Offset: 0x00059B3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958320, XrefRangeEnd = 958351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void MidiOutThread()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.MidiThread.NativeMethodInfoPtr_MidiOutThread_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001414 RID: 5140 RVA: 0x0005B970 File Offset: 0x00059B70
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 958381, RefRangeEnd = 958382, XrefRangeStart = 958351, XrefRangeEnd = 958381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void TerminateInternal()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.MidiThread.NativeMethodInfoPtr_TerminateInternal_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001415 RID: 5141 RVA: 0x0005B9A4 File Offset: 0x00059BA4
			// Note: this type is marked as 'beforefieldinit'.
			static MidiThread()
			{
				Il2CppClassPointerStore<MidiOUTPlugin.MidiThread>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "MidiThread");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOUTPlugin.MidiThread>.NativeClassPtr);
				MidiOUTPlugin.MidiThread.NativeFieldInfoPtr__thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin.MidiThread>.NativeClassPtr, "_thread");
				MidiOUTPlugin.MidiThread.NativeFieldInfoPtr__terminating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin.MidiThread>.NativeClassPtr, "_terminating");
				MidiOUTPlugin.MidiThread.NativeMethodInfoPtr_Initialise_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin.MidiThread>.NativeClassPtr, 100665474);
				MidiOUTPlugin.MidiThread.NativeMethodInfoPtr_MidiOutThread_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin.MidiThread>.NativeClassPtr, 100665475);
				MidiOUTPlugin.MidiThread.NativeMethodInfoPtr_TerminateInternal_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin.MidiThread>.NativeClassPtr, 100665476);
			}

			// Token: 0x06001416 RID: 5142 RVA: 0x000024BB File Offset: 0x000006BB
			public MidiThread(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005FB RID: 1531
			// (get) Token: 0x06001417 RID: 5143 RVA: 0x0005BA34 File Offset: 0x00059C34
			// (set) Token: 0x06001418 RID: 5144 RVA: 0x0005BA5F File Offset: 0x00059C5F
			public unsafe static Thread _thread
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.MidiThread.NativeFieldInfoPtr__thread, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.MidiThread.NativeFieldInfoPtr__thread, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005FC RID: 1532
			// (get) Token: 0x06001419 RID: 5145 RVA: 0x0005BA74 File Offset: 0x00059C74
			// (set) Token: 0x0600141A RID: 5146 RVA: 0x0005BA92 File Offset: 0x00059C92
			public unsafe static bool _terminating
			{
				get
				{
					bool flag;
					IL2CPP.il2cpp_field_static_get_value(MidiOUTPlugin.MidiThread.NativeFieldInfoPtr__terminating, (void*)(&flag));
					return flag;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiOUTPlugin.MidiThread.NativeFieldInfoPtr__terminating, (void*)(&value));
				}
			}

			// Token: 0x04000FCB RID: 4043
			private static readonly IntPtr NativeFieldInfoPtr__thread;

			// Token: 0x04000FCC RID: 4044
			private static readonly IntPtr NativeFieldInfoPtr__terminating;

			// Token: 0x04000FCD RID: 4045
			private static readonly IntPtr NativeMethodInfoPtr_Initialise_Public_Static_Void_0;

			// Token: 0x04000FCE RID: 4046
			private static readonly IntPtr NativeMethodInfoPtr_MidiOutThread_Private_Static_Void_0;

			// Token: 0x04000FCF RID: 4047
			private static readonly IntPtr NativeMethodInfoPtr_TerminateInternal_Public_Static_Void_0;
		}

		// Token: 0x0200013E RID: 318
		[ObfuscatedName("ForieroEngine.MIDIUnified.Plugins.MidiOUTPlugin/<>c__DisplayClass25_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique : Object
		{
			// Token: 0x0600141B RID: 5147 RVA: 0x0005BAA4 File Offset: 0x00059CA4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600141C RID: 5148 RVA: 0x0005BAF0 File Offset: 0x00059CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958382, XrefRangeEnd = 958389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _OpenVirtualPortAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__OpenVirtualPortAsync_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600141D RID: 5149 RVA: 0x0005BB40 File Offset: 0x00059D40
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique()
			{
				Il2CppClassPointerStore<MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "<>c__DisplayClass25_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr);
				MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, "name");
				MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_editor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, "editor");
				MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, 100665477);
				MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__OpenVirtualPortAsync_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, 100665478);
			}

			// Token: 0x0600141E RID: 5150 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005FD RID: 1533
			// (get) Token: 0x0600141F RID: 5151 RVA: 0x0005BBBC File Offset: 0x00059DBC
			// (set) Token: 0x06001420 RID: 5152 RVA: 0x0005BBE5 File Offset: 0x00059DE5
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170005FE RID: 1534
			// (get) Token: 0x06001421 RID: 5153 RVA: 0x0005BC0C File Offset: 0x00059E0C
			// (set) Token: 0x06001422 RID: 5154 RVA: 0x0005BC34 File Offset: 0x00059E34
			public unsafe bool editor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_editor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_editor)) = value;
				}
			}

			// Token: 0x04000FD0 RID: 4048
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000FD1 RID: 4049
			private static readonly IntPtr NativeFieldInfoPtr_editor;

			// Token: 0x04000FD2 RID: 4050
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000FD3 RID: 4051
			private static readonly IntPtr NativeMethodInfoPtr__OpenVirtualPortAsync_b__0_Internal_Int32_0;
		}

		// Token: 0x0200013F RID: 319
		[ObfuscatedName("ForieroEngine.MIDIUnified.Plugins.MidiOUTPlugin/<OpenVirtualPortAsync>d__25")]
		public sealed class _OpenVirtualPortAsync_d__25 : ValueType
		{
			// Token: 0x06001423 RID: 5155 RVA: 0x0005BC58 File Offset: 0x00059E58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958389, XrefRangeEnd = 958423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001424 RID: 5156 RVA: 0x0005BCA0 File Offset: 0x00059EA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958423, XrefRangeEnd = 958429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001425 RID: 5157 RVA: 0x0005BD00 File Offset: 0x00059F00
			// Note: this type is marked as 'beforefieldinit'.
			static _OpenVirtualPortAsync_d__25()
			{
				Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiOUTPlugin>.NativeClassPtr, "<OpenVirtualPortAsync>d__25");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr);
				MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "<>1__state");
				MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "<>t__builder");
				MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "name");
				MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_editor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "editor");
				MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "<>u__1");
				MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, 100665479);
				MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, 100665480);
			}

			// Token: 0x06001426 RID: 5158 RVA: 0x00043E87 File Offset: 0x00042087
			public _OpenVirtualPortAsync_d__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001427 RID: 5159 RVA: 0x0005BDB7 File Offset: 0x00059FB7
			public _OpenVirtualPortAsync_d__25()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiOUTPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr))
			{
			}

			// Token: 0x170005FF RID: 1535
			// (get) Token: 0x06001428 RID: 5160 RVA: 0x0005BDCC File Offset: 0x00059FCC
			// (set) Token: 0x06001429 RID: 5161 RVA: 0x0005BDF4 File Offset: 0x00059FF4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000600 RID: 1536
			// (get) Token: 0x0600142A RID: 5162 RVA: 0x0005BE18 File Offset: 0x0005A018
			// (set) Token: 0x0600142B RID: 5163 RVA: 0x0005BE4C File Offset: 0x0005A04C
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000601 RID: 1537
			// (get) Token: 0x0600142C RID: 5164 RVA: 0x0005BE74 File Offset: 0x0005A074
			// (set) Token: 0x0600142D RID: 5165 RVA: 0x0005BE9D File Offset: 0x0005A09D
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000602 RID: 1538
			// (get) Token: 0x0600142E RID: 5166 RVA: 0x0005BEC4 File Offset: 0x0005A0C4
			// (set) Token: 0x0600142F RID: 5167 RVA: 0x0005BEEC File Offset: 0x0005A0EC
			public unsafe bool editor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_editor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_editor)) = value;
				}
			}

			// Token: 0x17000603 RID: 1539
			// (get) Token: 0x06001430 RID: 5168 RVA: 0x0005BF10 File Offset: 0x0005A110
			// (set) Token: 0x06001431 RID: 5169 RVA: 0x0005BF44 File Offset: 0x0005A144
			public unsafe TaskAwaiter<int> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOUTPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000FD4 RID: 4052
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000FD5 RID: 4053
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000FD6 RID: 4054
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000FD7 RID: 4055
			private static readonly IntPtr NativeFieldInfoPtr_editor;

			// Token: 0x04000FD8 RID: 4056
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000FD9 RID: 4057
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000FDA RID: 4058
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
