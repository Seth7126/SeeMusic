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
	// Token: 0x02000132 RID: 306
	public static class MidiINPlugin : Object
	{
		// Token: 0x06001355 RID: 4949 RVA: 0x000588CC File Offset: 0x00056ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957696, XrefRangeEnd = 957720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitPlayer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_InitPlayer_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x00058900 File Offset: 0x00056B00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 957800, RefRangeEnd = 957802, XrefRangeStart = 957720, XrefRangeEnd = 957800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00058934 File Offset: 0x00056B34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 957838, RefRangeEnd = 957839, XrefRangeStart = 957802, XrefRangeEnd = 957838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StoreConnections()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_StoreConnections_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00058968 File Offset: 0x00056B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957839, XrefRangeEnd = 957866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RestoreConnections()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_RestoreConnections_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x0005899C File Offset: 0x00056B9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 957942, RefRangeEnd = 957946, XrefRangeStart = 957866, XrefRangeEnd = 957942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Refresh()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_Refresh_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x000589D0 File Offset: 0x00056BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957946, XrefRangeEnd = 957950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Initialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_Initialized_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00058A14 File Offset: 0x00056C14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 958031, RefRangeEnd = 958033, XrefRangeStart = 957950, XrefRangeEnd = 958031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_ConnectDevice_Public_Static_MidiDevice_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiDevice>(intPtr3) : null;
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00058A80 File Offset: 0x00056C80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 958085, RefRangeEnd = 958087, XrefRangeStart = 958033, XrefRangeEnd = 958085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_ConnectDeviceByName_Public_Static_MidiDevice_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiDevice>(intPtr3) : null;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00058AF4 File Offset: 0x00056CF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958130, RefRangeEnd = 958131, XrefRangeStart = 958087, XrefRangeEnd = 958130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisconnectDevice(MidiDevice connectedDevice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(connectedDevice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_DisconnectDevice_Public_Static_Void_MidiDevice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x00058B40 File Offset: 0x00056D40
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 958159, RefRangeEnd = 958163, XrefRangeStart = 958131, XrefRangeEnd = 958159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisconnectDevices(bool editor = false)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_DisconnectDevices_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x00058B88 File Offset: 0x00056D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958163, XrefRangeEnd = 958199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_DisconnectDeviceByName_Public_Static_Void_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x00058BE8 File Offset: 0x00056DE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 958208, RefRangeEnd = 958210, XrefRangeStart = 958199, XrefRangeEnd = 958208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceName(int deviceIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_GetDeviceName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00058C38 File Offset: 0x00056E38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 958217, RefRangeEnd = 958219, XrefRangeStart = 958210, XrefRangeEnd = 958217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetDeviceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x00058C7C File Offset: 0x00056E7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958226, RefRangeEnd = 958227, XrefRangeStart = 958219, XrefRangeEnd = 958226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_OpenVirtualPort_Public_Static_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00058CE8 File Offset: 0x00056EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958227, XrefRangeEnd = 958241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_OpenVirtualPortAsync_Public_Static_Task_1_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x00058D5C File Offset: 0x00056F5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958241, XrefRangeEnd = 958248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_CloseVirtualPort_Public_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x00058DB4 File Offset: 0x00056FB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958255, RefRangeEnd = 958256, XrefRangeStart = 958248, XrefRangeEnd = 958255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CloseVirtualPorts(bool editor = false)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref editor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_CloseVirtualPorts_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x00058DFC File Offset: 0x00056FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958256, XrefRangeEnd = 958263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetVirtualPortCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_GetVirtualPortCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x00058E40 File Offset: 0x00057040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958263, XrefRangeEnd = 958272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetVirtualPortName(int portIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref portIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_GetVirtualPortName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00058E90 File Offset: 0x00057090
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 958286, RefRangeEnd = 958287, XrefRangeStart = 958272, XrefRangeEnd = 958286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PopMessage(out MidiMessage midiMessage, bool editor = false)
		{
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_PopMessage_Public_Static_Int32_byref_MidiMessage_Boolean_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			midiMessage = ((intPtr4 == 0) ? null : new MidiMessage(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x00058F14 File Offset: 0x00057114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 958287, XrefRangeEnd = 958294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetConnectedDeviceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00058F58 File Offset: 0x00057158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 957648, RefRangeEnd = 957649, XrefRangeStart = 957648, XrefRangeEnd = 957649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Terminate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.NativeMethodInfoPtr_Terminate_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00058F8C File Offset: 0x0005718C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiINPlugin()
		{
			Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "MidiINPlugin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr);
			MidiINPlugin.NativeFieldInfoPtr_iMidiInDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "iMidiInDevice");
			MidiINPlugin.NativeFieldInfoPtr_iMidiEditorDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "iMidiEditorDevice");
			MidiINPlugin.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "initialized");
			MidiINPlugin.NativeFieldInfoPtr_connectedDevices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "connectedDevices");
			MidiINPlugin.NativeFieldInfoPtr_deviceNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "deviceNames");
			MidiINPlugin.NativeFieldInfoPtr_iMidiDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "iMidiDevice");
			MidiINPlugin.NativeFieldInfoPtr_connectedEditorDevices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "connectedEditorDevices");
			MidiINPlugin.NativeFieldInfoPtr_OnDeviceConnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "OnDeviceConnected");
			MidiINPlugin.NativeFieldInfoPtr_OnEditorDeviceConnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "OnEditorDeviceConnected");
			MidiINPlugin.NativeFieldInfoPtr_OnDeviceDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "OnDeviceDisconnected");
			MidiINPlugin.NativeFieldInfoPtr_OnEditorDeviceDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "OnEditorDeviceDisconnected");
			MidiINPlugin.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "threaded");
			MidiINPlugin.NativeFieldInfoPtr_sleep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "sleep");
			MidiINPlugin.NativeFieldInfoPtr_through = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "through");
			MidiINPlugin.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "synth");
			MidiINPlugin.NativeFieldInfoPtr_Messages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "Messages");
			MidiINPlugin.NativeFieldInfoPtr_MessagesEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "MessagesEditor");
			MidiINPlugin.NativeMethodInfoPtr_InitPlayer_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665397);
			MidiINPlugin.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665398);
			MidiINPlugin.NativeMethodInfoPtr_StoreConnections_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665399);
			MidiINPlugin.NativeMethodInfoPtr_RestoreConnections_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665400);
			MidiINPlugin.NativeMethodInfoPtr_Refresh_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665401);
			MidiINPlugin.NativeMethodInfoPtr_Initialized_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665402);
			MidiINPlugin.NativeMethodInfoPtr_ConnectDevice_Public_Static_MidiDevice_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665403);
			MidiINPlugin.NativeMethodInfoPtr_ConnectDeviceByName_Public_Static_MidiDevice_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665404);
			MidiINPlugin.NativeMethodInfoPtr_DisconnectDevice_Public_Static_Void_MidiDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665405);
			MidiINPlugin.NativeMethodInfoPtr_DisconnectDevices_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665406);
			MidiINPlugin.NativeMethodInfoPtr_DisconnectDeviceByName_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665407);
			MidiINPlugin.NativeMethodInfoPtr_GetDeviceName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665408);
			MidiINPlugin.NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665409);
			MidiINPlugin.NativeMethodInfoPtr_OpenVirtualPort_Public_Static_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665410);
			MidiINPlugin.NativeMethodInfoPtr_OpenVirtualPortAsync_Public_Static_Task_1_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665411);
			MidiINPlugin.NativeMethodInfoPtr_CloseVirtualPort_Public_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665412);
			MidiINPlugin.NativeMethodInfoPtr_CloseVirtualPorts_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665413);
			MidiINPlugin.NativeMethodInfoPtr_GetVirtualPortCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665414);
			MidiINPlugin.NativeMethodInfoPtr_GetVirtualPortName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665415);
			MidiINPlugin.NativeMethodInfoPtr_PopMessage_Public_Static_Int32_byref_MidiMessage_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665416);
			MidiINPlugin.NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665417);
			MidiINPlugin.NativeMethodInfoPtr_Terminate_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, 100665418);
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiINPlugin(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x000592C8 File Offset: 0x000574C8
		// (set) Token: 0x0600136E RID: 4974 RVA: 0x000592F3 File Offset: 0x000574F3
		public unsafe static IMidiINDevice iMidiInDevice
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_iMidiInDevice, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiINDevice>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_iMidiInDevice, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600136F RID: 4975 RVA: 0x00059308 File Offset: 0x00057508
		// (set) Token: 0x06001370 RID: 4976 RVA: 0x00059333 File Offset: 0x00057533
		public unsafe static IMidiEditorDevice iMidiEditorDevice
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_iMidiEditorDevice, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiEditorDevice>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_iMidiEditorDevice, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001371 RID: 4977 RVA: 0x00059348 File Offset: 0x00057548
		// (set) Token: 0x06001372 RID: 4978 RVA: 0x00059366 File Offset: 0x00057566
		public unsafe static bool initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_initialized, (void*)(&value));
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001373 RID: 4979 RVA: 0x00059378 File Offset: 0x00057578
		// (set) Token: 0x06001374 RID: 4980 RVA: 0x000593A3 File Offset: 0x000575A3
		public unsafe static List<MidiDevice> connectedDevices
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_connectedDevices, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_connectedDevices, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x000593B8 File Offset: 0x000575B8
		// (set) Token: 0x06001376 RID: 4982 RVA: 0x000593E3 File Offset: 0x000575E3
		public unsafe static List<string> deviceNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_deviceNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_deviceNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x000593F8 File Offset: 0x000575F8
		// (set) Token: 0x06001378 RID: 4984 RVA: 0x00059423 File Offset: 0x00057623
		public unsafe static IMidiDevice iMidiDevice
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_iMidiDevice, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiDevice>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_iMidiDevice, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x00059438 File Offset: 0x00057638
		// (set) Token: 0x0600137A RID: 4986 RVA: 0x00059463 File Offset: 0x00057663
		public unsafe static List<MidiDevice> connectedEditorDevices
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_connectedEditorDevices, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_connectedEditorDevices, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x00059478 File Offset: 0x00057678
		// (set) Token: 0x0600137C RID: 4988 RVA: 0x000594A3 File Offset: 0x000576A3
		public unsafe static Action<MidiDevice> OnDeviceConnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_OnDeviceConnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_OnDeviceConnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x000594B8 File Offset: 0x000576B8
		// (set) Token: 0x0600137E RID: 4990 RVA: 0x000594E3 File Offset: 0x000576E3
		public unsafe static Action<MidiDevice> OnEditorDeviceConnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_OnEditorDeviceConnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_OnEditorDeviceConnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x000594F8 File Offset: 0x000576F8
		// (set) Token: 0x06001380 RID: 4992 RVA: 0x00059523 File Offset: 0x00057723
		public unsafe static Action<MidiDevice> OnDeviceDisconnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_OnDeviceDisconnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_OnDeviceDisconnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x00059538 File Offset: 0x00057738
		// (set) Token: 0x06001382 RID: 4994 RVA: 0x00059563 File Offset: 0x00057763
		public unsafe static Action<MidiDevice> OnEditorDeviceDisconnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_OnEditorDeviceDisconnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_OnEditorDeviceDisconnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00059578 File Offset: 0x00057778
		// (set) Token: 0x06001384 RID: 4996 RVA: 0x00059596 File Offset: 0x00057796
		public unsafe static bool threaded
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_threaded, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_threaded, (void*)(&value));
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x000595A8 File Offset: 0x000577A8
		// (set) Token: 0x06001386 RID: 4998 RVA: 0x000595C6 File Offset: 0x000577C6
		public unsafe static int sleep
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_sleep, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_sleep, (void*)(&value));
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x000595D8 File Offset: 0x000577D8
		// (set) Token: 0x06001388 RID: 5000 RVA: 0x000595F6 File Offset: 0x000577F6
		public unsafe static bool through
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_through, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_through, (void*)(&value));
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x00059608 File Offset: 0x00057808
		// (set) Token: 0x0600138A RID: 5002 RVA: 0x00059626 File Offset: 0x00057826
		public unsafe static bool synth
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_synth, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_synth, (void*)(&value));
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x00059638 File Offset: 0x00057838
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x00059663 File Offset: 0x00057863
		public unsafe static NonBlockingQueue<MidiMessage> Messages
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_Messages, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<MidiMessage>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_Messages, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00059678 File Offset: 0x00057878
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x000596A3 File Offset: 0x000578A3
		public unsafe static NonBlockingQueue<MidiMessage> MessagesEditor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.NativeFieldInfoPtr_MessagesEditor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<MidiMessage>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.NativeFieldInfoPtr_MessagesEditor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F53 RID: 3923
		private static readonly IntPtr NativeFieldInfoPtr_iMidiInDevice;

		// Token: 0x04000F54 RID: 3924
		private static readonly IntPtr NativeFieldInfoPtr_iMidiEditorDevice;

		// Token: 0x04000F55 RID: 3925
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x04000F56 RID: 3926
		private static readonly IntPtr NativeFieldInfoPtr_connectedDevices;

		// Token: 0x04000F57 RID: 3927
		private static readonly IntPtr NativeFieldInfoPtr_deviceNames;

		// Token: 0x04000F58 RID: 3928
		private static readonly IntPtr NativeFieldInfoPtr_iMidiDevice;

		// Token: 0x04000F59 RID: 3929
		private static readonly IntPtr NativeFieldInfoPtr_connectedEditorDevices;

		// Token: 0x04000F5A RID: 3930
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceConnected;

		// Token: 0x04000F5B RID: 3931
		private static readonly IntPtr NativeFieldInfoPtr_OnEditorDeviceConnected;

		// Token: 0x04000F5C RID: 3932
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceDisconnected;

		// Token: 0x04000F5D RID: 3933
		private static readonly IntPtr NativeFieldInfoPtr_OnEditorDeviceDisconnected;

		// Token: 0x04000F5E RID: 3934
		private static readonly IntPtr NativeFieldInfoPtr_threaded;

		// Token: 0x04000F5F RID: 3935
		private static readonly IntPtr NativeFieldInfoPtr_sleep;

		// Token: 0x04000F60 RID: 3936
		private static readonly IntPtr NativeFieldInfoPtr_through;

		// Token: 0x04000F61 RID: 3937
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x04000F62 RID: 3938
		private static readonly IntPtr NativeFieldInfoPtr_Messages;

		// Token: 0x04000F63 RID: 3939
		private static readonly IntPtr NativeFieldInfoPtr_MessagesEditor;

		// Token: 0x04000F64 RID: 3940
		private static readonly IntPtr NativeMethodInfoPtr_InitPlayer_Private_Static_Void_0;

		// Token: 0x04000F65 RID: 3941
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x04000F66 RID: 3942
		private static readonly IntPtr NativeMethodInfoPtr_StoreConnections_Public_Static_Void_0;

		// Token: 0x04000F67 RID: 3943
		private static readonly IntPtr NativeMethodInfoPtr_RestoreConnections_Public_Static_Void_0;

		// Token: 0x04000F68 RID: 3944
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Static_Void_0;

		// Token: 0x04000F69 RID: 3945
		private static readonly IntPtr NativeMethodInfoPtr_Initialized_Public_Static_Boolean_0;

		// Token: 0x04000F6A RID: 3946
		private static readonly IntPtr NativeMethodInfoPtr_ConnectDevice_Public_Static_MidiDevice_Int32_Boolean_0;

		// Token: 0x04000F6B RID: 3947
		private static readonly IntPtr NativeMethodInfoPtr_ConnectDeviceByName_Public_Static_MidiDevice_String_Boolean_0;

		// Token: 0x04000F6C RID: 3948
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevice_Public_Static_Void_MidiDevice_0;

		// Token: 0x04000F6D RID: 3949
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDevices_Public_Static_Void_Boolean_0;

		// Token: 0x04000F6E RID: 3950
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectDeviceByName_Public_Static_Void_String_Boolean_0;

		// Token: 0x04000F6F RID: 3951
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceName_Public_Static_String_Int32_0;

		// Token: 0x04000F70 RID: 3952
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_0;

		// Token: 0x04000F71 RID: 3953
		private static readonly IntPtr NativeMethodInfoPtr_OpenVirtualPort_Public_Static_Int32_String_Boolean_0;

		// Token: 0x04000F72 RID: 3954
		private static readonly IntPtr NativeMethodInfoPtr_OpenVirtualPortAsync_Public_Static_Task_1_Int32_String_Boolean_0;

		// Token: 0x04000F73 RID: 3955
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPort_Public_Static_Void_Int32_Boolean_0;

		// Token: 0x04000F74 RID: 3956
		private static readonly IntPtr NativeMethodInfoPtr_CloseVirtualPorts_Public_Static_Void_Boolean_0;

		// Token: 0x04000F75 RID: 3957
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortCount_Public_Static_Int32_0;

		// Token: 0x04000F76 RID: 3958
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualPortName_Public_Static_String_Int32_0;

		// Token: 0x04000F77 RID: 3959
		private static readonly IntPtr NativeMethodInfoPtr_PopMessage_Public_Static_Int32_byref_MidiMessage_Boolean_0;

		// Token: 0x04000F78 RID: 3960
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectedDeviceCount_Public_Static_Int32_0;

		// Token: 0x04000F79 RID: 3961
		private static readonly IntPtr NativeMethodInfoPtr_Terminate_Public_Static_Void_0;

		// Token: 0x02000133 RID: 307
		[ObfuscatedName("ForieroEngine.MIDIUnified.Plugins.MidiINPlugin/DSP")]
		public static class ObjectNPublicAbstractSealedBo_iDaToCoDaUnique : Object
		{
			// Token: 0x0600138F RID: 5007 RVA: 0x000596B8 File Offset: 0x000578B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957419, XrefRangeEnd = 957440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Init()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeMethodInfoPtr_Init_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001390 RID: 5008 RVA: 0x000596EC File Offset: 0x000578EC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPublicAbstractSealedBo_iDaToCoDaUnique()
			{
				Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "DSP");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique>.NativeClassPtr);
				MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique>.NativeClassPtr, "_initialized");
				MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr_Tone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique>.NativeClassPtr, "Tone");
				MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr_ControlChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique>.NativeClassPtr, "ControlChange");
				MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeMethodInfoPtr_Init_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique>.NativeClassPtr, 100665420);
			}

			// Token: 0x06001391 RID: 5009 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectNPublicAbstractSealedBo_iDaToCoDaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005DD RID: 1501
			// (get) Token: 0x06001392 RID: 5010 RVA: 0x00059768 File Offset: 0x00057968
			// (set) Token: 0x06001393 RID: 5011 RVA: 0x00059786 File Offset: 0x00057986
			public unsafe static bool _initialized
			{
				get
				{
					bool flag;
					IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr__initialized, (void*)(&flag));
					return flag;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr__initialized, (void*)(&value));
				}
			}

			// Token: 0x170005DE RID: 1502
			// (get) Token: 0x06001394 RID: 5012 RVA: 0x00059798 File Offset: 0x00057998
			// (set) Token: 0x06001395 RID: 5013 RVA: 0x000597C3 File Offset: 0x000579C3
			public unsafe static Il2CppReferenceArray<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data> Tone
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr_Tone, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr_Tone, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005DF RID: 1503
			// (get) Token: 0x06001396 RID: 5014 RVA: 0x000597D8 File Offset: 0x000579D8
			// (set) Token: 0x06001397 RID: 5015 RVA: 0x00059803 File Offset: 0x00057A03
			public unsafe static Il2CppReferenceArray<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data> ControlChange
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr_ControlChange, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.NativeFieldInfoPtr_ControlChange, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F7A RID: 3962
			private static readonly IntPtr NativeFieldInfoPtr__initialized;

			// Token: 0x04000F7B RID: 3963
			private static readonly IntPtr NativeFieldInfoPtr_Tone;

			// Token: 0x04000F7C RID: 3964
			private static readonly IntPtr NativeFieldInfoPtr_ControlChange;

			// Token: 0x04000F7D RID: 3965
			private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Static_Void_0;

			// Token: 0x02000134 RID: 308
			public class Data : Object
			{
				// Token: 0x170005E3 RID: 1507
				// (get) Token: 0x06001398 RID: 5016 RVA: 0x00059818 File Offset: 0x00057A18
				public unsafe float HoldOnTime
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957417, XrefRangeEnd = 957419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeMethodInfoPtr_get_HoldOnTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06001399 RID: 5017 RVA: 0x00059868 File Offset: 0x00057A68
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Data()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600139A RID: 5018 RVA: 0x000598B4 File Offset: 0x00057AB4
				// Note: this type is marked as 'beforefieldinit'.
				static Data()
				{
					Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique>.NativeClassPtr, "Data");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr);
					MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_On = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr, "On");
					MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_PressedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr, "PressedTime");
					MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_ReleasedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr, "ReleasedTime");
					MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeMethodInfoPtr_get_HoldOnTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr, 100665422);
					MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data>.NativeClassPtr, 100665423);
				}

				// Token: 0x0600139B RID: 5019 RVA: 0x000024BB File Offset: 0x000006BB
				public Data(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170005E0 RID: 1504
				// (get) Token: 0x0600139C RID: 5020 RVA: 0x00059944 File Offset: 0x00057B44
				// (set) Token: 0x0600139D RID: 5021 RVA: 0x0005996C File Offset: 0x00057B6C
				public unsafe bool On
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_On);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_On)) = value;
					}
				}

				// Token: 0x170005E1 RID: 1505
				// (get) Token: 0x0600139E RID: 5022 RVA: 0x00059990 File Offset: 0x00057B90
				// (set) Token: 0x0600139F RID: 5023 RVA: 0x000599B8 File Offset: 0x00057BB8
				public unsafe float PressedTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_PressedTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_PressedTime)) = value;
					}
				}

				// Token: 0x170005E2 RID: 1506
				// (get) Token: 0x060013A0 RID: 5024 RVA: 0x000599DC File Offset: 0x00057BDC
				// (set) Token: 0x060013A1 RID: 5025 RVA: 0x00059A04 File Offset: 0x00057C04
				public unsafe float ReleasedTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_ReleasedTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectNPublicAbstractSealedBo_iDaToCoDaUnique.Data.NativeFieldInfoPtr_ReleasedTime)) = value;
					}
				}

				// Token: 0x04000F7E RID: 3966
				private static readonly IntPtr NativeFieldInfoPtr_On;

				// Token: 0x04000F7F RID: 3967
				private static readonly IntPtr NativeFieldInfoPtr_PressedTime;

				// Token: 0x04000F80 RID: 3968
				private static readonly IntPtr NativeFieldInfoPtr_ReleasedTime;

				// Token: 0x04000F81 RID: 3969
				private static readonly IntPtr NativeMethodInfoPtr_get_HoldOnTime_Public_get_Single_0;

				// Token: 0x04000F82 RID: 3970
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}
		}

		// Token: 0x02000135 RID: 309
		public static class MidiThread : Object
		{
			// Token: 0x060013A2 RID: 5026 RVA: 0x00059A28 File Offset: 0x00057C28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957440, XrefRangeEnd = 957466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Initialise()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.MidiThread.NativeMethodInfoPtr_Initialise_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013A3 RID: 5027 RVA: 0x00059A5C File Offset: 0x00057C5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957466, XrefRangeEnd = 957618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void MidiInThread()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.MidiThread.NativeMethodInfoPtr_MidiInThread_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013A4 RID: 5028 RVA: 0x00059A90 File Offset: 0x00057C90
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 957648, RefRangeEnd = 957649, XrefRangeStart = 957618, XrefRangeEnd = 957648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void TerminateInternal()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.MidiThread.NativeMethodInfoPtr_TerminateInternal_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013A5 RID: 5029 RVA: 0x00059AC4 File Offset: 0x00057CC4
			// Note: this type is marked as 'beforefieldinit'.
			static MidiThread()
			{
				Il2CppClassPointerStore<MidiINPlugin.MidiThread>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "MidiThread");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiINPlugin.MidiThread>.NativeClassPtr);
				MidiINPlugin.MidiThread.NativeFieldInfoPtr__terminating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.MidiThread>.NativeClassPtr, "_terminating");
				MidiINPlugin.MidiThread.NativeFieldInfoPtr__thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.MidiThread>.NativeClassPtr, "_thread");
				MidiINPlugin.MidiThread.NativeMethodInfoPtr_Initialise_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.MidiThread>.NativeClassPtr, 100665424);
				MidiINPlugin.MidiThread.NativeMethodInfoPtr_MidiInThread_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.MidiThread>.NativeClassPtr, 100665425);
				MidiINPlugin.MidiThread.NativeMethodInfoPtr_TerminateInternal_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.MidiThread>.NativeClassPtr, 100665426);
			}

			// Token: 0x060013A6 RID: 5030 RVA: 0x000024BB File Offset: 0x000006BB
			public MidiThread(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005E4 RID: 1508
			// (get) Token: 0x060013A7 RID: 5031 RVA: 0x00059B54 File Offset: 0x00057D54
			// (set) Token: 0x060013A8 RID: 5032 RVA: 0x00059B72 File Offset: 0x00057D72
			public unsafe static bool _terminating
			{
				get
				{
					bool flag;
					IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.MidiThread.NativeFieldInfoPtr__terminating, (void*)(&flag));
					return flag;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.MidiThread.NativeFieldInfoPtr__terminating, (void*)(&value));
				}
			}

			// Token: 0x170005E5 RID: 1509
			// (get) Token: 0x060013A9 RID: 5033 RVA: 0x00059B84 File Offset: 0x00057D84
			// (set) Token: 0x060013AA RID: 5034 RVA: 0x00059BAF File Offset: 0x00057DAF
			public unsafe static Thread _thread
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiINPlugin.MidiThread.NativeFieldInfoPtr__thread, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiINPlugin.MidiThread.NativeFieldInfoPtr__thread, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F83 RID: 3971
			private static readonly IntPtr NativeFieldInfoPtr__terminating;

			// Token: 0x04000F84 RID: 3972
			private static readonly IntPtr NativeFieldInfoPtr__thread;

			// Token: 0x04000F85 RID: 3973
			private static readonly IntPtr NativeMethodInfoPtr_Initialise_Public_Static_Void_0;

			// Token: 0x04000F86 RID: 3974
			private static readonly IntPtr NativeMethodInfoPtr_MidiInThread_Private_Static_Void_0;

			// Token: 0x04000F87 RID: 3975
			private static readonly IntPtr NativeMethodInfoPtr_TerminateInternal_Public_Static_Void_0;
		}

		// Token: 0x02000136 RID: 310
		[ObfuscatedName("ForieroEngine.MIDIUnified.Plugins.MidiINPlugin/<>c__DisplayClass25_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique : Object
		{
			// Token: 0x060013AB RID: 5035 RVA: 0x00059BC4 File Offset: 0x00057DC4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013AC RID: 5036 RVA: 0x00059C10 File Offset: 0x00057E10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957649, XrefRangeEnd = 957656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _OpenVirtualPortAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__OpenVirtualPortAsync_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060013AD RID: 5037 RVA: 0x00059C60 File Offset: 0x00057E60
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique()
			{
				Il2CppClassPointerStore<MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "<>c__DisplayClass25_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr);
				MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, "name");
				MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_editor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, "editor");
				MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, 100665427);
				MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeMethodInfoPtr__OpenVirtualPortAsync_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique>.NativeClassPtr, 100665428);
			}

			// Token: 0x060013AE RID: 5038 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005E6 RID: 1510
			// (get) Token: 0x060013AF RID: 5039 RVA: 0x00059CDC File Offset: 0x00057EDC
			// (set) Token: 0x060013B0 RID: 5040 RVA: 0x00059D05 File Offset: 0x00057F05
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170005E7 RID: 1511
			// (get) Token: 0x060013B1 RID: 5041 RVA: 0x00059D2C File Offset: 0x00057F2C
			// (set) Token: 0x060013B2 RID: 5042 RVA: 0x00059D54 File Offset: 0x00057F54
			public unsafe bool editor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_editor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin.ObjectCompilerGeneratedNPrivateSealedStnaBoedUnique.NativeFieldInfoPtr_editor)) = value;
				}
			}

			// Token: 0x04000F88 RID: 3976
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000F89 RID: 3977
			private static readonly IntPtr NativeFieldInfoPtr_editor;

			// Token: 0x04000F8A RID: 3978
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000F8B RID: 3979
			private static readonly IntPtr NativeMethodInfoPtr__OpenVirtualPortAsync_b__0_Internal_Int32_0;
		}

		// Token: 0x02000137 RID: 311
		[ObfuscatedName("ForieroEngine.MIDIUnified.Plugins.MidiINPlugin/<OpenVirtualPortAsync>d__25")]
		public sealed class _OpenVirtualPortAsync_d__25 : ValueType
		{
			// Token: 0x060013B3 RID: 5043 RVA: 0x00059D78 File Offset: 0x00057F78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957656, XrefRangeEnd = 957690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013B4 RID: 5044 RVA: 0x00059DC0 File Offset: 0x00057FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957690, XrefRangeEnd = 957696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060013B5 RID: 5045 RVA: 0x00059E20 File Offset: 0x00058020
			// Note: this type is marked as 'beforefieldinit'.
			static _OpenVirtualPortAsync_d__25()
			{
				Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiINPlugin>.NativeClassPtr, "<OpenVirtualPortAsync>d__25");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr);
				MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "<>1__state");
				MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "<>t__builder");
				MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "name");
				MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_editor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "editor");
				MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, "<>u__1");
				MidiINPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, 100665429);
				MidiINPlugin._OpenVirtualPortAsync_d__25.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr, 100665430);
			}

			// Token: 0x060013B6 RID: 5046 RVA: 0x00043E87 File Offset: 0x00042087
			public _OpenVirtualPortAsync_d__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060013B7 RID: 5047 RVA: 0x00059ED7 File Offset: 0x000580D7
			public _OpenVirtualPortAsync_d__25()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiINPlugin._OpenVirtualPortAsync_d__25>.NativeClassPtr))
			{
			}

			// Token: 0x170005E8 RID: 1512
			// (get) Token: 0x060013B8 RID: 5048 RVA: 0x00059EEC File Offset: 0x000580EC
			// (set) Token: 0x060013B9 RID: 5049 RVA: 0x00059F14 File Offset: 0x00058114
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170005E9 RID: 1513
			// (get) Token: 0x060013BA RID: 5050 RVA: 0x00059F38 File Offset: 0x00058138
			// (set) Token: 0x060013BB RID: 5051 RVA: 0x00059F6C File Offset: 0x0005816C
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005EA RID: 1514
			// (get) Token: 0x060013BC RID: 5052 RVA: 0x00059F94 File Offset: 0x00058194
			// (set) Token: 0x060013BD RID: 5053 RVA: 0x00059FBD File Offset: 0x000581BD
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170005EB RID: 1515
			// (get) Token: 0x060013BE RID: 5054 RVA: 0x00059FE4 File Offset: 0x000581E4
			// (set) Token: 0x060013BF RID: 5055 RVA: 0x0005A00C File Offset: 0x0005820C
			public unsafe bool editor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_editor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr_editor)) = value;
				}
			}

			// Token: 0x170005EC RID: 1516
			// (get) Token: 0x060013C0 RID: 5056 RVA: 0x0005A030 File Offset: 0x00058230
			// (set) Token: 0x060013C1 RID: 5057 RVA: 0x0005A064 File Offset: 0x00058264
			public unsafe TaskAwaiter<int> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiINPlugin._OpenVirtualPortAsync_d__25.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F8C RID: 3980
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000F8D RID: 3981
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000F8E RID: 3982
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000F8F RID: 3983
			private static readonly IntPtr NativeFieldInfoPtr_editor;

			// Token: 0x04000F90 RID: 3984
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000F91 RID: 3985
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000F92 RID: 3986
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
