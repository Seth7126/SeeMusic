using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200006C RID: 108
	public sealed class Microphone : Object
	{
		// Token: 0x060001BB RID: 443 RVA: 0x000062E4 File Offset: 0x000044E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171955, XrefRangeEnd = 1171957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMicrophoneDeviceIDFromName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_GetMicrophoneDeviceIDFromName_Private_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000633C File Offset: 0x0000453C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171957, XrefRangeEnd = 1171959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip StartRecord(int deviceID, bool loop, float lengthSec, int frequency)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lengthSec;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frequency;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_StartRecord_Private_Static_AudioClip_Int32_Boolean_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000063D0 File Offset: 0x000045D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171959, XrefRangeEnd = 1171961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndRecord(int deviceID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_EndRecord_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00006418 File Offset: 0x00004618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171961, XrefRangeEnd = 1171963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetRecordPosition(int deviceID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_GetRecordPosition_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000646C File Offset: 0x0000466C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171963, XrefRangeEnd = 1171965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDeviceCaps(int deviceID, out int minFreq, out int maxFreq)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minFreq;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxFreq;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_GetDeviceCaps_Private_Static_Void_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000064DC File Offset: 0x000046DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171969, RefRangeEnd = 1171970, XrefRangeStart = 1171965, XrefRangeEnd = 1171969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip Start(string deviceName, bool loop, int lengthSec, int frequency)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(deviceName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lengthSec;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frequency;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_Start_Public_Static_AudioClip_String_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00006574 File Offset: 0x00004774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171974, RefRangeEnd = 1171975, XrefRangeStart = 1171970, XrefRangeEnd = 1171974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void End(string deviceName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(deviceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_End_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000065C0 File Offset: 0x000047C0
		public unsafe static Il2CppStringArray devices
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1171977, RefRangeEnd = 1171980, XrefRangeStart = 1171975, XrefRangeEnd = 1171977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_get_devices_Public_Static_get_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00006608 File Offset: 0x00004808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171984, RefRangeEnd = 1171985, XrefRangeStart = 1171980, XrefRangeEnd = 1171984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPosition(string deviceName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(deviceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_GetPosition_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00006660 File Offset: 0x00004860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171985, XrefRangeEnd = 1171989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDeviceCaps(string deviceName, out int minFreq, out int maxFreq)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(deviceName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minFreq;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxFreq;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Microphone.NativeMethodInfoPtr_GetDeviceCaps_Public_Static_Void_String_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000066D4 File Offset: 0x000048D4
		// Note: this type is marked as 'beforefieldinit'.
		static Microphone()
		{
			Il2CppClassPointerStore<Microphone>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "Microphone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Microphone>.NativeClassPtr);
			Microphone.NativeMethodInfoPtr_GetMicrophoneDeviceIDFromName_Private_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663402);
			Microphone.NativeMethodInfoPtr_StartRecord_Private_Static_AudioClip_Int32_Boolean_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663403);
			Microphone.NativeMethodInfoPtr_EndRecord_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663404);
			Microphone.NativeMethodInfoPtr_GetRecordPosition_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663405);
			Microphone.NativeMethodInfoPtr_GetDeviceCaps_Private_Static_Void_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663406);
			Microphone.NativeMethodInfoPtr_Start_Public_Static_AudioClip_String_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663407);
			Microphone.NativeMethodInfoPtr_End_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663408);
			Microphone.NativeMethodInfoPtr_get_devices_Public_Static_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663409);
			Microphone.NativeMethodInfoPtr_GetPosition_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663410);
			Microphone.NativeMethodInfoPtr_GetDeviceCaps_Public_Static_Void_String_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Microphone>.NativeClassPtr, 100663411);
			Microphone.IsRecordingDelegateField = IL2CPP.ResolveICall<Microphone.IsRecordingDelegate>("UnityEngine.Microphone::IsRecording");
			Microphone.get_isAnyDeviceRecordingDelegateField = IL2CPP.ResolveICall<Microphone.get_isAnyDeviceRecordingDelegate>("UnityEngine.Microphone::get_isAnyDeviceRecording");
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000027B8 File Offset: 0x000009B8
		public Microphone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000067EA File Offset: 0x000049EA
		public static bool IsRecording(int deviceID)
		{
			return Microphone.IsRecordingDelegateField(deviceID);
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000067FA File Offset: 0x000049FA
		public static bool isAnyDeviceRecording
		{
			get
			{
				return Microphone.get_isAnyDeviceRecordingDelegateField();
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00006808 File Offset: 0x00004A08
		public static bool IsRecording(string deviceName)
		{
			int microphoneDeviceIDFromName = Microphone.GetMicrophoneDeviceIDFromName(deviceName);
			bool flag = microphoneDeviceIDFromName == -1;
			return !flag && Microphone.IsRecording(microphoneDeviceIDFromName);
		}

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_GetMicrophoneDeviceIDFromName_Private_Static_Int32_String_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_StartRecord_Private_Static_AudioClip_Int32_Boolean_Single_Int32_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_EndRecord_Private_Static_Void_Int32_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_GetRecordPosition_Private_Static_Int32_Int32_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceCaps_Private_Static_Void_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_AudioClip_String_Boolean_Int32_Int32_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_End_Public_Static_Void_String_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_get_devices_Public_Static_get_Il2CppStringArray_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_GetPosition_Public_Static_Int32_String_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceCaps_Public_Static_Void_String_byref_Int32_byref_Int32_0;

		// Token: 0x04000111 RID: 273
		private static readonly Microphone.IsRecordingDelegate IsRecordingDelegateField;

		// Token: 0x04000112 RID: 274
		private static readonly Microphone.get_isAnyDeviceRecordingDelegate get_isAnyDeviceRecordingDelegateField;

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x060001CB RID: 459
		private delegate bool IsRecordingDelegate(int deviceID);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x060001CD RID: 461
		private delegate bool get_isAnyDeviceRecordingDelegate();
	}
}
