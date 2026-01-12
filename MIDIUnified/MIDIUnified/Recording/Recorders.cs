using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Sanford.Multimedia.Midi;
using UnityEngine;

namespace ForieroEngine.MIDIUnified.Recording
{
	// Token: 0x020000BA RID: 186
	public static class Recorders : global::Il2CppSystem.Object
	{
		// Token: 0x06000F1C RID: 3868 RVA: 0x000446D0 File Offset: 0x000428D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 953441, RefRangeEnd = 953443, XrefRangeStart = 953420, XrefRangeEnd = 953441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MicrophoneExistsOrDefault(this string microphoneName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(microphoneName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.NativeMethodInfoPtr_MicrophoneExistsOrDefault_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00044723 File Offset: 0x00042923
		// Note: this type is marked as 'beforefieldinit'.
		static Recorders()
		{
			Il2CppClassPointerStore<Recorders>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Recording", "Recorders");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders>.NativeClassPtr);
			Recorders.NativeMethodInfoPtr_MicrophoneExistsOrDefault_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders>.NativeClassPtr, 100664850);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x000024BB File Offset: 0x000006BB
		public Recorders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000BFE RID: 3070
		private static readonly IntPtr NativeMethodInfoPtr_MicrophoneExistsOrDefault_Public_Static_String_String_0;

		// Token: 0x020000BB RID: 187
		public static class AudioListenerR : global::Il2CppSystem.Object
		{
			// Token: 0x06000F1F RID: 3871 RVA: 0x0004475C File Offset: 0x0004295C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Start(AudioListener audioListener)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioListener);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.AudioListenerR.NativeMethodInfoPtr_Start_Public_Static_Void_AudioListener_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F20 RID: 3872 RVA: 0x000447A8 File Offset: 0x000429A8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Stop(AudioListener audioListener)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioListener);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.AudioListenerR.NativeMethodInfoPtr_Stop_Public_Static_Void_AudioListener_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F21 RID: 3873 RVA: 0x000447F4 File Offset: 0x000429F4
			// Note: this type is marked as 'beforefieldinit'.
			static AudioListenerR()
			{
				Il2CppClassPointerStore<Recorders.AudioListenerR>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders>.NativeClassPtr, "AudioListenerR");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.AudioListenerR>.NativeClassPtr);
				Recorders.AudioListenerR.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.AudioListenerR>.NativeClassPtr, "fileName");
				Recorders.AudioListenerR.NativeMethodInfoPtr_Start_Public_Static_Void_AudioListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.AudioListenerR>.NativeClassPtr, 100664851);
				Recorders.AudioListenerR.NativeMethodInfoPtr_Stop_Public_Static_Void_AudioListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.AudioListenerR>.NativeClassPtr, 100664852);
			}

			// Token: 0x06000F22 RID: 3874 RVA: 0x000024BB File Offset: 0x000006BB
			public AudioListenerR(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004AA RID: 1194
			// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0004485C File Offset: 0x00042A5C
			// (set) Token: 0x06000F24 RID: 3876 RVA: 0x0004487C File Offset: 0x00042A7C
			public unsafe static string fileName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Recorders.AudioListenerR.NativeFieldInfoPtr_fileName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Recorders.AudioListenerR.NativeFieldInfoPtr_fileName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000BFF RID: 3071
			private static readonly IntPtr NativeFieldInfoPtr_fileName;

			// Token: 0x04000C00 RID: 3072
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Void_AudioListener_0;

			// Token: 0x04000C01 RID: 3073
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_AudioListener_0;
		}

		// Token: 0x020000BC RID: 188
		public static class AudioSource : global::Il2CppSystem.Object
		{
			// Token: 0x06000F25 RID: 3877 RVA: 0x00044894 File Offset: 0x00042A94
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Start(global::UnityEngine.AudioSource audioSource)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioSource);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.AudioSource.NativeMethodInfoPtr_Start_Public_Static_Void_AudioSource_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F26 RID: 3878 RVA: 0x000448E0 File Offset: 0x00042AE0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Stop(global::UnityEngine.AudioSource audioSource)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioSource);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.AudioSource.NativeMethodInfoPtr_Stop_Public_Static_Void_AudioSource_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F27 RID: 3879 RVA: 0x0004492C File Offset: 0x00042B2C
			// Note: this type is marked as 'beforefieldinit'.
			static AudioSource()
			{
				Il2CppClassPointerStore<Recorders.AudioSource>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders>.NativeClassPtr, "AudioSource");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.AudioSource>.NativeClassPtr);
				Recorders.AudioSource.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.AudioSource>.NativeClassPtr, "fileName");
				Recorders.AudioSource.NativeMethodInfoPtr_Start_Public_Static_Void_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.AudioSource>.NativeClassPtr, 100664854);
				Recorders.AudioSource.NativeMethodInfoPtr_Stop_Public_Static_Void_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.AudioSource>.NativeClassPtr, 100664855);
			}

			// Token: 0x06000F28 RID: 3880 RVA: 0x000024BB File Offset: 0x000006BB
			public AudioSource(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004AB RID: 1195
			// (get) Token: 0x06000F29 RID: 3881 RVA: 0x00044994 File Offset: 0x00042B94
			// (set) Token: 0x06000F2A RID: 3882 RVA: 0x000449B4 File Offset: 0x00042BB4
			public unsafe static string fileName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Recorders.AudioSource.NativeFieldInfoPtr_fileName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Recorders.AudioSource.NativeFieldInfoPtr_fileName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000C02 RID: 3074
			private static readonly IntPtr NativeFieldInfoPtr_fileName;

			// Token: 0x04000C03 RID: 3075
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Void_AudioSource_0;

			// Token: 0x04000C04 RID: 3076
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_AudioSource_0;
		}

		// Token: 0x020000BD RID: 189
		public static class Microphone : global::Il2CppSystem.Object
		{
			// Token: 0x06000F2B RID: 3883 RVA: 0x000449CC File Offset: 0x00042BCC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Start(string microphoneName = null)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(microphoneName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.Microphone.NativeMethodInfoPtr_Start_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F2C RID: 3884 RVA: 0x00044A18 File Offset: 0x00042C18
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Stop(string microphoneName = null)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(microphoneName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.Microphone.NativeMethodInfoPtr_Stop_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F2D RID: 3885 RVA: 0x00044A64 File Offset: 0x00042C64
			// Note: this type is marked as 'beforefieldinit'.
			static Microphone()
			{
				Il2CppClassPointerStore<Recorders.Microphone>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders>.NativeClassPtr, "Microphone");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.Microphone>.NativeClassPtr);
				Recorders.Microphone.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.Microphone>.NativeClassPtr, "fileName");
				Recorders.Microphone.NativeMethodInfoPtr_Start_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.Microphone>.NativeClassPtr, 100664857);
				Recorders.Microphone.NativeMethodInfoPtr_Stop_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.Microphone>.NativeClassPtr, 100664858);
			}

			// Token: 0x06000F2E RID: 3886 RVA: 0x000024BB File Offset: 0x000006BB
			public Microphone(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004AC RID: 1196
			// (get) Token: 0x06000F2F RID: 3887 RVA: 0x00044ACC File Offset: 0x00042CCC
			// (set) Token: 0x06000F30 RID: 3888 RVA: 0x00044AEC File Offset: 0x00042CEC
			public unsafe static string fileName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Recorders.Microphone.NativeFieldInfoPtr_fileName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Recorders.Microphone.NativeFieldInfoPtr_fileName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000C05 RID: 3077
			private static readonly IntPtr NativeFieldInfoPtr_fileName;

			// Token: 0x04000C06 RID: 3078
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Void_String_0;

			// Token: 0x04000C07 RID: 3079
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_String_0;
		}

		// Token: 0x020000BE RID: 190
		public static class MidiEvents : global::Il2CppSystem.Object
		{
			// Token: 0x06000F31 RID: 3889 RVA: 0x00044B04 File Offset: 0x00042D04
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 953323, RefRangeEnd = 953324, XrefRangeStart = 953255, XrefRangeEnd = 953323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Start(IMidiSender sender, string fileName = null)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.NativeMethodInfoPtr_Start_Public_Static_Void_IMidiSender_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F32 RID: 3890 RVA: 0x00044B68 File Offset: 0x00042D68
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 953355, RefRangeEnd = 953357, XrefRangeStart = 953324, XrefRangeEnd = 953355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Stop(string fileName = null)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.NativeMethodInfoPtr_Stop_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F33 RID: 3891 RVA: 0x00044BB4 File Offset: 0x00042DB4
			// Note: this type is marked as 'beforefieldinit'.
			static MidiEvents()
			{
				Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders>.NativeClassPtr, "MidiEvents");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr);
				Recorders.MidiEvents.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr, "fileName");
				Recorders.MidiEvents.NativeFieldInfoPtr_recorders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr, "recorders");
				Recorders.MidiEvents.NativeMethodInfoPtr_Start_Public_Static_Void_IMidiSender_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr, 100664860);
				Recorders.MidiEvents.NativeMethodInfoPtr_Stop_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr, 100664861);
			}

			// Token: 0x06000F34 RID: 3892 RVA: 0x000024BB File Offset: 0x000006BB
			public MidiEvents(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004AD RID: 1197
			// (get) Token: 0x06000F35 RID: 3893 RVA: 0x00044C30 File Offset: 0x00042E30
			// (set) Token: 0x06000F36 RID: 3894 RVA: 0x00044C50 File Offset: 0x00042E50
			public unsafe static string fileName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Recorders.MidiEvents.NativeFieldInfoPtr_fileName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Recorders.MidiEvents.NativeFieldInfoPtr_fileName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004AE RID: 1198
			// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00044C68 File Offset: 0x00042E68
			// (set) Token: 0x06000F38 RID: 3896 RVA: 0x00044C93 File Offset: 0x00042E93
			public unsafe static List<Recorders.MidiEvents.MidiEventsRecorder> recorders
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Recorders.MidiEvents.NativeFieldInfoPtr_recorders, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Recorders.MidiEvents.MidiEventsRecorder>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Recorders.MidiEvents.NativeFieldInfoPtr_recorders, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C08 RID: 3080
			private static readonly IntPtr NativeFieldInfoPtr_fileName;

			// Token: 0x04000C09 RID: 3081
			private static readonly IntPtr NativeFieldInfoPtr_recorders;

			// Token: 0x04000C0A RID: 3082
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Void_IMidiSender_String_0;

			// Token: 0x04000C0B RID: 3083
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_String_0;

			// Token: 0x020000BF RID: 191
			public class MidiEventsRecorder : global::Il2CppSystem.Object
			{
				// Token: 0x06000F39 RID: 3897 RVA: 0x00044CA8 File Offset: 0x00042EA8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953139, XrefRangeEnd = 953140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void OnDisable()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000F3A RID: 3898 RVA: 0x00044CEC File Offset: 0x00042EEC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void OnDestroy()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000F3B RID: 3899 RVA: 0x00044D30 File Offset: 0x00042F30
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953140, XrefRangeEnd = 953161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void StartRecording(IMidiSender sender)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_StartRecording_Public_Void_IMidiSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000F3C RID: 3900 RVA: 0x00044D8C File Offset: 0x00042F8C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953161, XrefRangeEnd = 953178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe MidiEventsRecorder(string fileName)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000F3D RID: 3901 RVA: 0x00044DF0 File Offset: 0x00042FF0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual void Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000F3E RID: 3902 RVA: 0x00044E34 File Offset: 0x00043034
				[CallerCount(5)]
				[CachedScanResults(RefRangeStart = 953243, RefRangeEnd = 953248, XrefRangeStart = 953178, XrefRangeEnd = 953243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void StopRecording()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_StopRecording_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000F3F RID: 3903 RVA: 0x00044E78 File Offset: 0x00043078
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953248, XrefRangeEnd = 953255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _StartRecording_b__6_0(int aCommand, int aData1, int aData2, int aDeviceId)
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr__StartRecording_b__6_0_Private_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000F40 RID: 3904 RVA: 0x00044F08 File Offset: 0x00043108
				// Note: this type is marked as 'beforefieldinit'.
				static MidiEventsRecorder()
				{
					Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr, "MidiEventsRecorder");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr);
					Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, "fileName");
					Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, "clock");
					Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_session = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, "session");
					Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_midiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, "midiEvents");
					Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, 100664863);
					Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, 100664864);
					Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_StartRecording_Public_Void_IMidiSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, 100664865);
					Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, 100664866);
					Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, 100664867);
					Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr_StopRecording_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, 100664868);
					Recorders.MidiEvents.MidiEventsRecorder.NativeMethodInfoPtr__StartRecording_b__6_0_Private_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.MidiEventsRecorder>.NativeClassPtr, 100664869);
				}

				// Token: 0x06000F41 RID: 3905 RVA: 0x000024BB File Offset: 0x000006BB
				public MidiEventsRecorder(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170004AF RID: 1199
				// (get) Token: 0x06000F42 RID: 3906 RVA: 0x00045010 File Offset: 0x00043210
				// (set) Token: 0x06000F43 RID: 3907 RVA: 0x00045039 File Offset: 0x00043239
				public unsafe string fileName
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_fileName);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x170004B0 RID: 1200
				// (get) Token: 0x06000F44 RID: 3908 RVA: 0x00045060 File Offset: 0x00043260
				// (set) Token: 0x06000F45 RID: 3909 RVA: 0x00045094 File Offset: 0x00043294
				public unsafe MidiInternalClock clock
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_clock);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiInternalClock>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170004B1 RID: 1201
				// (get) Token: 0x06000F46 RID: 3910 RVA: 0x000450BC File Offset: 0x000432BC
				// (set) Token: 0x06000F47 RID: 3911 RVA: 0x000450F0 File Offset: 0x000432F0
				public unsafe RecordingSession session
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_session);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RecordingSession>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_session), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170004B2 RID: 1202
				// (get) Token: 0x06000F48 RID: 3912 RVA: 0x00045118 File Offset: 0x00043318
				// (set) Token: 0x06000F49 RID: 3913 RVA: 0x0004514C File Offset: 0x0004334C
				public unsafe ForieroEngine.MIDIUnified.MidiEvents midiEvents
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_midiEvents);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForieroEngine.MIDIUnified.MidiEvents>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.MidiEventsRecorder.NativeFieldInfoPtr_midiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000C0C RID: 3084
				private static readonly IntPtr NativeFieldInfoPtr_fileName;

				// Token: 0x04000C0D RID: 3085
				private static readonly IntPtr NativeFieldInfoPtr_clock;

				// Token: 0x04000C0E RID: 3086
				private static readonly IntPtr NativeFieldInfoPtr_session;

				// Token: 0x04000C0F RID: 3087
				private static readonly IntPtr NativeFieldInfoPtr_midiEvents;

				// Token: 0x04000C10 RID: 3088
				private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

				// Token: 0x04000C11 RID: 3089
				private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

				// Token: 0x04000C12 RID: 3090
				private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Void_IMidiSender_0;

				// Token: 0x04000C13 RID: 3091
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

				// Token: 0x04000C14 RID: 3092
				private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

				// Token: 0x04000C15 RID: 3093
				private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Void_0;

				// Token: 0x04000C16 RID: 3094
				private static readonly IntPtr NativeMethodInfoPtr__StartRecording_b__6_0_Private_Void_Int32_Int32_Int32_Int32_0;
			}

			// Token: 0x020000C0 RID: 192
			[ObfuscatedName("ForieroEngine.MIDIUnified.Recording.Recorders/MidiEvents/<>c__DisplayClass3_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0 : global::Il2CppSystem.Object
			{
				// Token: 0x06000F4A RID: 3914 RVA: 0x00045174 File Offset: 0x00043374
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000F4B RID: 3915 RVA: 0x000451C0 File Offset: 0x000433C0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool _Start_b__0(Recorders.MidiEvents.MidiEventsRecorder r)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0.NativeMethodInfoPtr__Start_b__0_Internal_Boolean_MidiEventsRecorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000F4C RID: 3916 RVA: 0x00045228 File Offset: 0x00043428
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0()
				{
					Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr, "<>c__DisplayClass3_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0>.NativeClassPtr);
					Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0>.NativeClassPtr, "fileName");
					Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0>.NativeClassPtr, 100664870);
					Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0.NativeMethodInfoPtr__Start_b__0_Internal_Boolean_MidiEventsRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0>.NativeClassPtr, 100664871);
				}

				// Token: 0x06000F4D RID: 3917 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170004B3 RID: 1203
				// (get) Token: 0x06000F4E RID: 3918 RVA: 0x00045290 File Offset: 0x00043490
				// (set) Token: 0x06000F4F RID: 3919 RVA: 0x000452B9 File Offset: 0x000434B9
				public unsafe string fileName
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0.NativeFieldInfoPtr_fileName);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi0.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x04000C17 RID: 3095
				private static readonly IntPtr NativeFieldInfoPtr_fileName;

				// Token: 0x04000C18 RID: 3096
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000C19 RID: 3097
				private static readonly IntPtr NativeMethodInfoPtr__Start_b__0_Internal_Boolean_MidiEventsRecorder_0;
			}

			// Token: 0x020000C1 RID: 193
			[ObfuscatedName("ForieroEngine.MIDIUnified.Recording.Recorders/MidiEvents/<>c__DisplayClass4_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1 : global::Il2CppSystem.Object
			{
				// Token: 0x06000F50 RID: 3920 RVA: 0x000452E0 File Offset: 0x000434E0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000F51 RID: 3921 RVA: 0x0004532C File Offset: 0x0004352C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool _Stop_b__0(Recorders.MidiEvents.MidiEventsRecorder r)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1.NativeMethodInfoPtr__Stop_b__0_Internal_Boolean_MidiEventsRecorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000F52 RID: 3922 RVA: 0x00045394 File Offset: 0x00043594
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1()
				{
					Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders.MidiEvents>.NativeClassPtr, "<>c__DisplayClass4_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1>.NativeClassPtr);
					Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1>.NativeClassPtr, "fileName");
					Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1>.NativeClassPtr, 100664872);
					Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1.NativeMethodInfoPtr__Stop_b__0_Internal_Boolean_MidiEventsRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1>.NativeClassPtr, 100664873);
				}

				// Token: 0x06000F53 RID: 3923 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170004B4 RID: 1204
				// (get) Token: 0x06000F54 RID: 3924 RVA: 0x000453FC File Offset: 0x000435FC
				// (set) Token: 0x06000F55 RID: 3925 RVA: 0x00045425 File Offset: 0x00043625
				public unsafe string fileName
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1.NativeFieldInfoPtr_fileName);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.MidiEvents.ObjectCompilerGeneratedNPrivateSealedStfiVoBorMi1.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x04000C1A RID: 3098
				private static readonly IntPtr NativeFieldInfoPtr_fileName;

				// Token: 0x04000C1B RID: 3099
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000C1C RID: 3100
				private static readonly IntPtr NativeMethodInfoPtr__Stop_b__0_Internal_Boolean_MidiEventsRecorder_0;
			}
		}

		// Token: 0x020000C2 RID: 194
		public static class Synth : global::Il2CppSystem.Object
		{
			// Token: 0x06000F56 RID: 3926 RVA: 0x0004544C File Offset: 0x0004364C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 953367, RefRangeEnd = 953368, XrefRangeStart = 953357, XrefRangeEnd = 953367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Start(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bgClip);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref speed;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref semitone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.Synth.NativeMethodInfoPtr_Start_Public_Static_Void_AudioClip_Single_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F57 RID: 3927 RVA: 0x000454D0 File Offset: 0x000436D0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 953418, RefRangeEnd = 953420, XrefRangeStart = 953368, XrefRangeEnd = 953418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Stop()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.Synth.NativeMethodInfoPtr_Stop_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F58 RID: 3928 RVA: 0x00045504 File Offset: 0x00043704
			// Note: this type is marked as 'beforefieldinit'.
			static Synth()
			{
				Il2CppClassPointerStore<Recorders.Synth>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders>.NativeClassPtr, "Synth");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.Synth>.NativeClassPtr);
				Recorders.Synth.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.Synth>.NativeClassPtr, "fileName");
				Recorders.Synth.NativeMethodInfoPtr_Start_Public_Static_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.Synth>.NativeClassPtr, 100664874);
				Recorders.Synth.NativeMethodInfoPtr_Stop_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.Synth>.NativeClassPtr, 100664875);
			}

			// Token: 0x06000F59 RID: 3929 RVA: 0x000024BB File Offset: 0x000006BB
			public Synth(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004B5 RID: 1205
			// (get) Token: 0x06000F5A RID: 3930 RVA: 0x0004556C File Offset: 0x0004376C
			// (set) Token: 0x06000F5B RID: 3931 RVA: 0x0004558C File Offset: 0x0004378C
			public unsafe static string fileName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Recorders.Synth.NativeFieldInfoPtr_fileName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Recorders.Synth.NativeFieldInfoPtr_fileName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000C1D RID: 3101
			private static readonly IntPtr NativeFieldInfoPtr_fileName;

			// Token: 0x04000C1E RID: 3102
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Void_AudioClip_Single_Single_Int32_0;

			// Token: 0x04000C1F RID: 3103
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_0;
		}

		// Token: 0x020000C3 RID: 195
		[ObfuscatedName("ForieroEngine.MIDIUnified.Recording.Recorders/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStmiUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000F5C RID: 3932 RVA: 0x000455A4 File Offset: 0x000437A4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStmiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F5D RID: 3933 RVA: 0x000455F0 File Offset: 0x000437F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MicrophoneExistsOrDefault_b__0(string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique.NativeMethodInfoPtr__MicrophoneExistsOrDefault_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F5E RID: 3934 RVA: 0x00045658 File Offset: 0x00043858
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStmiUnique()
			{
				Il2CppClassPointerStore<Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Recorders>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique>.NativeClassPtr);
				Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique.NativeFieldInfoPtr_microphoneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique>.NativeClassPtr, "microphoneName");
				Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique>.NativeClassPtr, 100664877);
				Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique.NativeMethodInfoPtr__MicrophoneExistsOrDefault_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique>.NativeClassPtr, 100664878);
			}

			// Token: 0x06000F5F RID: 3935 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedStmiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004B6 RID: 1206
			// (get) Token: 0x06000F60 RID: 3936 RVA: 0x000456C0 File Offset: 0x000438C0
			// (set) Token: 0x06000F61 RID: 3937 RVA: 0x000456E9 File Offset: 0x000438E9
			public unsafe string microphoneName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique.NativeFieldInfoPtr_microphoneName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorders.ObjectCompilerGeneratedNPrivateSealedStmiUnique.NativeFieldInfoPtr_microphoneName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000C20 RID: 3104
			private static readonly IntPtr NativeFieldInfoPtr_microphoneName;

			// Token: 0x04000C21 RID: 3105
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000C22 RID: 3106
			private static readonly IntPtr NativeMethodInfoPtr__MicrophoneExistsOrDefault_b__0_Internal_Boolean_String_0;
		}
	}
}
