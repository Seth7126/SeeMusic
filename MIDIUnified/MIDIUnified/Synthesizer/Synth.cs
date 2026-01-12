using System;
using System.Runtime.InteropServices;
using ForieroEngine.Collections.NonBlocking;
using ForieroEngine.MIDIUnified.Plugins;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading;
using UnityEngine;

namespace ForieroEngine.MIDIUnified.Synthesizer
{
	// Token: 0x020000CF RID: 207
	public static class Synth : global::Il2CppSystem.Object
	{
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00047414 File Offset: 0x00045614
		public unsafe static bool initialized
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953835, XrefRangeEnd = 953840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_get_initialized_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00047458 File Offset: 0x00045658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953840, XrefRangeEnd = 953906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0004748C File Offset: 0x0004568C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953906, XrefRangeEnd = 953907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearQueue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_ClearQueue_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x000474C0 File Offset: 0x000456C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953907, XrefRangeEnd = 953941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Start()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_Start_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x000474F4 File Offset: 0x000456F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 953966, RefRangeEnd = 953968, XrefRangeStart = 953941, XrefRangeEnd = 953966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PreInit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_PreInit_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00047528 File Offset: 0x00045728
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 953980, RefRangeEnd = 953981, XrefRangeStart = 953968, XrefRangeEnd = 953980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Stop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_Stop_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0004755C File Offset: 0x0004575C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953981, XrefRangeEnd = 954006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendScheduledShortMessage(double time, ITimeProvider timeProvider, int aCommand, int aChannel, int aData1, int aData2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeProvider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aCommand;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_SendScheduledShortMessage_Public_Static_Void_Double_ITimeProvider_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00047608 File Offset: 0x00045808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954006, XrefRangeEnd = 954029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendScheduledShortMessage(double time, ITimeProvider timeProvider, int aChannelCommand, int aData1, int aData2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeProvider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannelCommand;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_SendScheduledShortMessage_Public_Static_Void_Double_ITimeProvider_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x000476A0 File Offset: 0x000458A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 954048, RefRangeEnd = 954050, XrefRangeStart = 954029, XrefRangeEnd = 954048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendMidiMessage(MidiMessage m)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(m));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_SendMidiMessage_Public_Static_Void_MidiMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x000476F0 File Offset: 0x000458F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954050, XrefRangeEnd = 954071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendShortMessage(int aCommand, int aChannel, int aData1, int aData2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00047770 File Offset: 0x00045970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954071, XrefRangeEnd = 954090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendShortMessage(int aChannelCommand, int aData1, int aData2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChannelCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x000477DC File Offset: 0x000459DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 954097, RefRangeEnd = 954101, XrefRangeStart = 954090, XrefRangeEnd = 954097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendShortMessageInternal(int aChannelCommand, int aData1, int aData2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChannelCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_SendShortMessageInternal_Private_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00047848 File Offset: 0x00045A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954101, XrefRangeEnd = 954108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StartRecording(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_StartRecording_Public_Static_Void_AudioClip_Single_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x000478CC File Offset: 0x00045ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954108, XrefRangeEnd = 954116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StopRecording()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_StopRecording_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x00047900 File Offset: 0x00045B00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 953821, RefRangeEnd = 953822, XrefRangeStart = 953821, XrefRangeEnd = 953822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Terminate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NativeMethodInfoPtr_Terminate_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x00047934 File Offset: 0x00045B34
		// Note: this type is marked as 'beforefieldinit'.
		static Synth()
		{
			Il2CppClassPointerStore<Synth>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Synthesizer", "Synth");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth>.NativeClassPtr);
			Synth.NativeFieldInfoPtr__provider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "_provider");
			Synth.NativeFieldInfoPtr__recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "_recorder");
			Synth.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "settings");
			Synth.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "_initialized");
			Synth.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "threaded");
			Synth.NativeFieldInfoPtr_sleep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "sleep");
			Synth.NativeFieldInfoPtr_Messages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "Messages");
			Synth.NativeFieldInfoPtr_ScheduledMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth>.NativeClassPtr, "ScheduledMessages");
			Synth.NativeMethodInfoPtr_get_initialized_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664926);
			Synth.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664927);
			Synth.NativeMethodInfoPtr_ClearQueue_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664928);
			Synth.NativeMethodInfoPtr_Start_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664929);
			Synth.NativeMethodInfoPtr_PreInit_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664930);
			Synth.NativeMethodInfoPtr_Stop_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664931);
			Synth.NativeMethodInfoPtr_SendScheduledShortMessage_Public_Static_Void_Double_ITimeProvider_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664932);
			Synth.NativeMethodInfoPtr_SendScheduledShortMessage_Public_Static_Void_Double_ITimeProvider_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664933);
			Synth.NativeMethodInfoPtr_SendMidiMessage_Public_Static_Void_MidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664934);
			Synth.NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664935);
			Synth.NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664936);
			Synth.NativeMethodInfoPtr_SendShortMessageInternal_Private_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664937);
			Synth.NativeMethodInfoPtr_StartRecording_Public_Static_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664938);
			Synth.NativeMethodInfoPtr_StopRecording_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664939);
			Synth.NativeMethodInfoPtr_Terminate_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth>.NativeClassPtr, 100664940);
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x000024BB File Offset: 0x000006BB
		public Synth(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x00047B30 File Offset: 0x00045D30
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x00047B5B File Offset: 0x00045D5B
		public unsafe static ISynthProvider _provider
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr__provider, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISynthProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr__provider, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x00047B70 File Offset: 0x00045D70
		// (set) Token: 0x06000FCC RID: 4044 RVA: 0x00047B9B File Offset: 0x00045D9B
		public unsafe static ISynthRecorder _recorder
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr__recorder, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISynthRecorder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr__recorder, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x00047BB0 File Offset: 0x00045DB0
		// (set) Token: 0x06000FCE RID: 4046 RVA: 0x00047BDB File Offset: 0x00045DDB
		public unsafe static Synth.SynthSettings settings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr_settings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr_settings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x00047BF0 File Offset: 0x00045DF0
		// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x00047C0E File Offset: 0x00045E0E
		public unsafe static bool _initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr__initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr__initialized, (void*)(&value));
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x00047C20 File Offset: 0x00045E20
		// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x00047C3E File Offset: 0x00045E3E
		public unsafe static bool threaded
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr_threaded, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr_threaded, (void*)(&value));
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x00047C50 File Offset: 0x00045E50
		// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x00047C6E File Offset: 0x00045E6E
		public unsafe static int sleep
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr_sleep, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr_sleep, (void*)(&value));
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x00047C80 File Offset: 0x00045E80
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x00047CAB File Offset: 0x00045EAB
		public unsafe static NonBlockingQueue<MidiMessage> Messages
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr_Messages, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<MidiMessage>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr_Messages, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x00047CC0 File Offset: 0x00045EC0
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x00047CEB File Offset: 0x00045EEB
		public unsafe static NonBlockingQueue<ScheduledMidiMessage> ScheduledMessages
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Synth.NativeFieldInfoPtr_ScheduledMessages, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<ScheduledMidiMessage>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synth.NativeFieldInfoPtr_ScheduledMessages, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeFieldInfoPtr__provider;

		// Token: 0x04000C5F RID: 3167
		private static readonly IntPtr NativeFieldInfoPtr__recorder;

		// Token: 0x04000C60 RID: 3168
		private static readonly IntPtr NativeFieldInfoPtr_settings;

		// Token: 0x04000C61 RID: 3169
		private static readonly IntPtr NativeFieldInfoPtr__initialized;

		// Token: 0x04000C62 RID: 3170
		private static readonly IntPtr NativeFieldInfoPtr_threaded;

		// Token: 0x04000C63 RID: 3171
		private static readonly IntPtr NativeFieldInfoPtr_sleep;

		// Token: 0x04000C64 RID: 3172
		private static readonly IntPtr NativeFieldInfoPtr_Messages;

		// Token: 0x04000C65 RID: 3173
		private static readonly IntPtr NativeFieldInfoPtr_ScheduledMessages;

		// Token: 0x04000C66 RID: 3174
		private static readonly IntPtr NativeMethodInfoPtr_get_initialized_Public_Static_get_Boolean_0;

		// Token: 0x04000C67 RID: 3175
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x04000C68 RID: 3176
		private static readonly IntPtr NativeMethodInfoPtr_ClearQueue_Public_Static_Void_0;

		// Token: 0x04000C69 RID: 3177
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Void_0;

		// Token: 0x04000C6A RID: 3178
		private static readonly IntPtr NativeMethodInfoPtr_PreInit_Private_Static_Void_0;

		// Token: 0x04000C6B RID: 3179
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_0;

		// Token: 0x04000C6C RID: 3180
		private static readonly IntPtr NativeMethodInfoPtr_SendScheduledShortMessage_Public_Static_Void_Double_ITimeProvider_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000C6D RID: 3181
		private static readonly IntPtr NativeMethodInfoPtr_SendScheduledShortMessage_Public_Static_Void_Double_ITimeProvider_Int32_Int32_Int32_0;

		// Token: 0x04000C6E RID: 3182
		private static readonly IntPtr NativeMethodInfoPtr_SendMidiMessage_Public_Static_Void_MidiMessage_0;

		// Token: 0x04000C6F RID: 3183
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000C70 RID: 3184
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Int32_Int32_Int32_0;

		// Token: 0x04000C71 RID: 3185
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessageInternal_Private_Static_Void_Int32_Int32_Int32_0;

		// Token: 0x04000C72 RID: 3186
		private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Static_Void_AudioClip_Single_Single_Int32_0;

		// Token: 0x04000C73 RID: 3187
		private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Static_Void_0;

		// Token: 0x04000C74 RID: 3188
		private static readonly IntPtr NativeMethodInfoPtr_Terminate_Public_Static_Void_0;

		// Token: 0x020000D0 RID: 208
		public class BASS24SynthProvider : Synth.SynthProvider
		{
			// Token: 0x06000FD9 RID: 4057 RVA: 0x00047D00 File Offset: 0x00045F00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Start(Synth.Settings settings)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref settings;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.BASS24SynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FDA RID: 4058 RVA: 0x00047D70 File Offset: 0x00045F70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Stop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.BASS24SynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FDB RID: 4059 RVA: 0x00047DCC File Offset: 0x00045FCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int SendShortMessage(int Command, int Data1, int Data2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref Command;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.BASS24SynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FDC RID: 4060 RVA: 0x00047E60 File Offset: 0x00046060
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953556, XrefRangeEnd = 953562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StartRecording(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.BASS24SynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FDD RID: 4061 RVA: 0x00047EF4 File Offset: 0x000460F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953562, XrefRangeEnd = 953568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StopRecording()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.BASS24SynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FDE RID: 4062 RVA: 0x00047F38 File Offset: 0x00046138
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BASS24SynthProvider()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.BASS24SynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FDF RID: 4063 RVA: 0x00047F84 File Offset: 0x00046184
			// Note: this type is marked as 'beforefieldinit'.
			static BASS24SynthProvider()
			{
				Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "BASS24SynthProvider");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr);
				Synth.BASS24SynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr, 100664942);
				Synth.BASS24SynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr, 100664943);
				Synth.BASS24SynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr, 100664944);
				Synth.BASS24SynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr, 100664945);
				Synth.BASS24SynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr, 100664946);
				Synth.BASS24SynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr, 100664947);
			}

			// Token: 0x06000FE0 RID: 4064 RVA: 0x00048027 File Offset: 0x00046227
			public BASS24SynthProvider(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C75 RID: 3189
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0;

			// Token: 0x04000C76 RID: 3190
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0;

			// Token: 0x04000C77 RID: 3191
			private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000C78 RID: 3192
			private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0;

			// Token: 0x04000C79 RID: 3193
			private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000C7A RID: 3194
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000D1 RID: 209
			public static class Plugin : global::Il2CppSystem.Object
			{
				// Token: 0x06000FE1 RID: 4065 RVA: 0x00048030 File Offset: 0x00046230
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953538, XrefRangeEnd = 953544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Start(Synth.Settings settings)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref settings;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.BASS24SynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000FE2 RID: 4066 RVA: 0x00048084 File Offset: 0x00046284
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953544, XrefRangeEnd = 953550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Stop()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.BASS24SynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000FE3 RID: 4067 RVA: 0x000480C8 File Offset: 0x000462C8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953550, XrefRangeEnd = 953556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int SendShortMessage(int Command, int Data1, int Data2)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref Command;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.BASS24SynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000FE4 RID: 4068 RVA: 0x00048144 File Offset: 0x00046344
				// Note: this type is marked as 'beforefieldinit'.
				static Plugin()
				{
					Il2CppClassPointerStore<Synth.BASS24SynthProvider.Plugin>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth.BASS24SynthProvider>.NativeClassPtr, "Plugin");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.BASS24SynthProvider.Plugin>.NativeClassPtr);
					Synth.BASS24SynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider.Plugin>.NativeClassPtr, 100664948);
					Synth.BASS24SynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider.Plugin>.NativeClassPtr, 100664949);
					Synth.BASS24SynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.BASS24SynthProvider.Plugin>.NativeClassPtr, 100664950);
				}

				// Token: 0x06000FE5 RID: 4069 RVA: 0x000024BB File Offset: 0x000006BB
				public Plugin(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000C7B RID: 3195
				private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0;

				// Token: 0x04000C7C RID: 3196
				private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Int32_0;

				// Token: 0x04000C7D RID: 3197
				private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0;
			}
		}

		// Token: 0x020000D2 RID: 210
		public class SynthProvider : global::Il2CppSystem.Object
		{
			// Token: 0x06000FE6 RID: 4070 RVA: 0x000481AC File Offset: 0x000463AC
			[CallerCount(0)]
			public unsafe virtual int Start(Synth.Settings settings)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref settings;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthProvider.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Int32_Settings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FE7 RID: 4071 RVA: 0x0004821C File Offset: 0x0004641C
			[CallerCount(0)]
			public unsafe virtual int Stop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthProvider.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FE8 RID: 4072 RVA: 0x00048278 File Offset: 0x00046478
			[CallerCount(0)]
			public unsafe virtual int SendShortMessage(int Command, int Data1, int Data2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref Command;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FE9 RID: 4073 RVA: 0x0004830C File Offset: 0x0004650C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthProvider()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthProvider>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthProvider.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FEA RID: 4074 RVA: 0x00048358 File Offset: 0x00046558
			// Note: this type is marked as 'beforefieldinit'.
			static SynthProvider()
			{
				Il2CppClassPointerStore<Synth.SynthProvider>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthProvider");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthProvider>.NativeClassPtr);
				Synth.SynthProvider.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthProvider>.NativeClassPtr, 100664951);
				Synth.SynthProvider.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthProvider>.NativeClassPtr, 100664952);
				Synth.SynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthProvider>.NativeClassPtr, 100664953);
				Synth.SynthProvider.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthProvider>.NativeClassPtr, 100664954);
			}

			// Token: 0x06000FEB RID: 4075 RVA: 0x000024BB File Offset: 0x000006BB
			public SynthProvider(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C7E RID: 3198
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Int32_Settings_0;

			// Token: 0x04000C7F RID: 3199
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Int32_0;

			// Token: 0x04000C80 RID: 3200
			private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000C81 RID: 3201
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x020000D3 RID: 211
		public class CSHARPSynthProvider : Synth.SynthProvider
		{
			// Token: 0x06000FEC RID: 4076 RVA: 0x000483D4 File Offset: 0x000465D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953580, XrefRangeEnd = 953584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Start(Synth.Settings settings)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref settings;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.CSHARPSynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FED RID: 4077 RVA: 0x00048444 File Offset: 0x00046644
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Stop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.CSHARPSynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FEE RID: 4078 RVA: 0x000484A0 File Offset: 0x000466A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953584, XrefRangeEnd = 953588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int SendShortMessage(int Command, int Data1, int Data2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref Command;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.CSHARPSynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FEF RID: 4079 RVA: 0x00048534 File Offset: 0x00046734
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953588, XrefRangeEnd = 953606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StartRecording(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.CSHARPSynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FF0 RID: 4080 RVA: 0x000485C8 File Offset: 0x000467C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953606, XrefRangeEnd = 953624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StopRecording()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.CSHARPSynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FF1 RID: 4081 RVA: 0x0004860C File Offset: 0x0004680C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CSHARPSynthProvider()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.CSHARPSynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FF2 RID: 4082 RVA: 0x00048658 File Offset: 0x00046858
			// Note: this type is marked as 'beforefieldinit'.
			static CSHARPSynthProvider()
			{
				Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "CSHARPSynthProvider");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr);
				Synth.CSHARPSynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr, 100664955);
				Synth.CSHARPSynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr, 100664956);
				Synth.CSHARPSynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr, 100664957);
				Synth.CSHARPSynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr, 100664958);
				Synth.CSHARPSynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr, 100664959);
				Synth.CSHARPSynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr, 100664960);
			}

			// Token: 0x06000FF3 RID: 4083 RVA: 0x00048027 File Offset: 0x00046227
			public CSHARPSynthProvider(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C82 RID: 3202
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0;

			// Token: 0x04000C83 RID: 3203
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0;

			// Token: 0x04000C84 RID: 3204
			private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000C85 RID: 3205
			private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0;

			// Token: 0x04000C86 RID: 3206
			private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000C87 RID: 3207
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000D4 RID: 212
			public static class Plugin : global::Il2CppSystem.Object
			{
				// Token: 0x06000FF4 RID: 4084 RVA: 0x000486FC File Offset: 0x000468FC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953568, XrefRangeEnd = 953572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Start(Synth.Settings settings)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref settings;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.CSHARPSynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000FF5 RID: 4085 RVA: 0x00048750 File Offset: 0x00046950
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953572, XrefRangeEnd = 953576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Stop()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.CSHARPSynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000FF6 RID: 4086 RVA: 0x00048794 File Offset: 0x00046994
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953576, XrefRangeEnd = 953580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int SendShortMessage(int Command, int Data1, int Data2)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref Command;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.CSHARPSynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000FF7 RID: 4087 RVA: 0x00048810 File Offset: 0x00046A10
				// Note: this type is marked as 'beforefieldinit'.
				static Plugin()
				{
					Il2CppClassPointerStore<Synth.CSHARPSynthProvider.Plugin>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth.CSHARPSynthProvider>.NativeClassPtr, "Plugin");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.CSHARPSynthProvider.Plugin>.NativeClassPtr);
					Synth.CSHARPSynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider.Plugin>.NativeClassPtr, 100664961);
					Synth.CSHARPSynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider.Plugin>.NativeClassPtr, 100664962);
					Synth.CSHARPSynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.CSHARPSynthProvider.Plugin>.NativeClassPtr, 100664963);
				}

				// Token: 0x06000FF8 RID: 4088 RVA: 0x000024BB File Offset: 0x000006BB
				public Plugin(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000C88 RID: 3208
				private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0;

				// Token: 0x04000C89 RID: 3209
				private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Int32_0;

				// Token: 0x04000C8A RID: 3210
				private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0;
			}
		}

		// Token: 0x020000D5 RID: 213
		public class FLUIDSynthProvider : Synth.SynthProvider
		{
			// Token: 0x06000FF9 RID: 4089 RVA: 0x00048878 File Offset: 0x00046A78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Start(Synth.Settings settings)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref settings;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.FLUIDSynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FFA RID: 4090 RVA: 0x000488E8 File Offset: 0x00046AE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Stop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.FLUIDSynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FFB RID: 4091 RVA: 0x00048944 File Offset: 0x00046B44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int SendShortMessage(int Command, int Data1, int Data2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref Command;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.FLUIDSynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000FFC RID: 4092 RVA: 0x000489D8 File Offset: 0x00046BD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953642, XrefRangeEnd = 953648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StartRecording(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.FLUIDSynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FFD RID: 4093 RVA: 0x00048A6C File Offset: 0x00046C6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953648, XrefRangeEnd = 953654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StopRecording()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.FLUIDSynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FFE RID: 4094 RVA: 0x00048AB0 File Offset: 0x00046CB0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FLUIDSynthProvider()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.FLUIDSynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FFF RID: 4095 RVA: 0x00048AFC File Offset: 0x00046CFC
			// Note: this type is marked as 'beforefieldinit'.
			static FLUIDSynthProvider()
			{
				Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "FLUIDSynthProvider");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr);
				Synth.FLUIDSynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr, 100664964);
				Synth.FLUIDSynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr, 100664965);
				Synth.FLUIDSynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr, 100664966);
				Synth.FLUIDSynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr, 100664967);
				Synth.FLUIDSynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr, 100664968);
				Synth.FLUIDSynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr, 100664969);
			}

			// Token: 0x06001000 RID: 4096 RVA: 0x00048027 File Offset: 0x00046227
			public FLUIDSynthProvider(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C8B RID: 3211
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0;

			// Token: 0x04000C8C RID: 3212
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0;

			// Token: 0x04000C8D RID: 3213
			private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000C8E RID: 3214
			private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0;

			// Token: 0x04000C8F RID: 3215
			private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000C90 RID: 3216
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000D6 RID: 214
			public static class Plugin : global::Il2CppSystem.Object
			{
				// Token: 0x06001001 RID: 4097 RVA: 0x00048BA0 File Offset: 0x00046DA0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953624, XrefRangeEnd = 953630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Start(Synth.Settings settings)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref settings;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.FLUIDSynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06001002 RID: 4098 RVA: 0x00048BF4 File Offset: 0x00046DF4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953630, XrefRangeEnd = 953636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Stop()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.FLUIDSynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06001003 RID: 4099 RVA: 0x00048C38 File Offset: 0x00046E38
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953636, XrefRangeEnd = 953642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int SendShortMessage(int Command, int Data1, int Data2)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref Command;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.FLUIDSynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06001004 RID: 4100 RVA: 0x00048CB4 File Offset: 0x00046EB4
				// Note: this type is marked as 'beforefieldinit'.
				static Plugin()
				{
					Il2CppClassPointerStore<Synth.FLUIDSynthProvider.Plugin>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth.FLUIDSynthProvider>.NativeClassPtr, "Plugin");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.FLUIDSynthProvider.Plugin>.NativeClassPtr);
					Synth.FLUIDSynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider.Plugin>.NativeClassPtr, 100664970);
					Synth.FLUIDSynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider.Plugin>.NativeClassPtr, 100664971);
					Synth.FLUIDSynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.FLUIDSynthProvider.Plugin>.NativeClassPtr, 100664972);
				}

				// Token: 0x06001005 RID: 4101 RVA: 0x000024BB File Offset: 0x000006BB
				public Plugin(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000C91 RID: 3217
				private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0;

				// Token: 0x04000C92 RID: 3218
				private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Int32_0;

				// Token: 0x04000C93 RID: 3219
				private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0;
			}
		}

		// Token: 0x020000D7 RID: 215
		public class NATIVESynthProvider : Synth.SynthProvider
		{
			// Token: 0x06001006 RID: 4102 RVA: 0x00048D1C File Offset: 0x00046F1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953654, XrefRangeEnd = 953660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Start(Synth.Settings settings)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref settings;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.NATIVESynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001007 RID: 4103 RVA: 0x00048D8C File Offset: 0x00046F8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953660, XrefRangeEnd = 953666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Stop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.NATIVESynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001008 RID: 4104 RVA: 0x00048DE8 File Offset: 0x00046FE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953666, XrefRangeEnd = 953672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int SendShortMessage(int Command, int Data1, int Data2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref Command;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.NATIVESynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001009 RID: 4105 RVA: 0x00048E7C File Offset: 0x0004707C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NATIVESynthProvider()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.NATIVESynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600100A RID: 4106 RVA: 0x00048EC8 File Offset: 0x000470C8
			// Note: this type is marked as 'beforefieldinit'.
			static NATIVESynthProvider()
			{
				Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "NATIVESynthProvider");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr);
				Synth.NATIVESynthProvider.NativeFieldInfoPtr_soundBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr, "soundBank");
				Synth.NATIVESynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr, 100664973);
				Synth.NATIVESynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr, 100664974);
				Synth.NATIVESynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr, 100664975);
				Synth.NATIVESynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.NATIVESynthProvider>.NativeClassPtr, 100664976);
			}

			// Token: 0x0600100B RID: 4107 RVA: 0x00048027 File Offset: 0x00046227
			public NATIVESynthProvider(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004D3 RID: 1235
			// (get) Token: 0x0600100C RID: 4108 RVA: 0x00048F58 File Offset: 0x00047158
			// (set) Token: 0x0600100D RID: 4109 RVA: 0x00048F76 File Offset: 0x00047176
			public unsafe static Synth.SynthSettingsIOS.SoundBankEnum soundBank
			{
				get
				{
					Synth.SynthSettingsIOS.SoundBankEnum soundBankEnum;
					IL2CPP.il2cpp_field_static_get_value(Synth.NATIVESynthProvider.NativeFieldInfoPtr_soundBank, (void*)(&soundBankEnum));
					return soundBankEnum;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Synth.NATIVESynthProvider.NativeFieldInfoPtr_soundBank, (void*)(&value));
				}
			}

			// Token: 0x04000C94 RID: 3220
			private static readonly IntPtr NativeFieldInfoPtr_soundBank;

			// Token: 0x04000C95 RID: 3221
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0;

			// Token: 0x04000C96 RID: 3222
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0;

			// Token: 0x04000C97 RID: 3223
			private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000C98 RID: 3224
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000D8 RID: 216
		public class TINYSOUNDFONDSynthProvider : Synth.SynthProvider
		{
			// Token: 0x0600100E RID: 4110 RVA: 0x00048F88 File Offset: 0x00047188
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Start(Synth.Settings settings)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref settings;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600100F RID: 4111 RVA: 0x00048FF8 File Offset: 0x000471F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Stop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001010 RID: 4112 RVA: 0x00049054 File Offset: 0x00047254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int SendShortMessage(int Command, int Data1, int Data2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref Command;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001011 RID: 4113 RVA: 0x000490E8 File Offset: 0x000472E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953690, XrefRangeEnd = 953696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StartRecording(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001012 RID: 4114 RVA: 0x0004917C File Offset: 0x0004737C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953696, XrefRangeEnd = 953702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void StopRecording()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001013 RID: 4115 RVA: 0x000491C0 File Offset: 0x000473C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TINYSOUNDFONDSynthProvider()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001014 RID: 4116 RVA: 0x0004920C File Offset: 0x0004740C
			// Note: this type is marked as 'beforefieldinit'.
			static TINYSOUNDFONDSynthProvider()
			{
				Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "TINYSOUNDFONDSynthProvider");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr);
				Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr, 100664977);
				Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr, 100664978);
				Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr, 100664979);
				Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr, 100664980);
				Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr, 100664981);
				Synth.TINYSOUNDFONDSynthProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr, 100664982);
			}

			// Token: 0x06001015 RID: 4117 RVA: 0x00048027 File Offset: 0x00046227
			public TINYSOUNDFONDSynthProvider(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C99 RID: 3225
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Int32_Settings_0;

			// Token: 0x04000C9A RID: 3226
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Int32_0;

			// Token: 0x04000C9B RID: 3227
			private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Virtual_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000C9C RID: 3228
			private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0;

			// Token: 0x04000C9D RID: 3229
			private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000C9E RID: 3230
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000D9 RID: 217
			public static class Plugin : global::Il2CppSystem.Object
			{
				// Token: 0x06001016 RID: 4118 RVA: 0x000492B0 File Offset: 0x000474B0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953672, XrefRangeEnd = 953678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Start(Synth.Settings settings)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref settings;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.TINYSOUNDFONDSynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06001017 RID: 4119 RVA: 0x00049304 File Offset: 0x00047504
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953678, XrefRangeEnd = 953684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int Stop()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.TINYSOUNDFONDSynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06001018 RID: 4120 RVA: 0x00049348 File Offset: 0x00047548
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953684, XrefRangeEnd = 953690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static int SendShortMessage(int Command, int Data1, int Data2)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref Command;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.TINYSOUNDFONDSynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06001019 RID: 4121 RVA: 0x000493C4 File Offset: 0x000475C4
				// Note: this type is marked as 'beforefieldinit'.
				static Plugin()
				{
					Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider.Plugin>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider>.NativeClassPtr, "Plugin");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider.Plugin>.NativeClassPtr);
					Synth.TINYSOUNDFONDSynthProvider.Plugin.NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider.Plugin>.NativeClassPtr, 100664983);
					Synth.TINYSOUNDFONDSynthProvider.Plugin.NativeMethodInfoPtr_Stop_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider.Plugin>.NativeClassPtr, 100664984);
					Synth.TINYSOUNDFONDSynthProvider.Plugin.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.TINYSOUNDFONDSynthProvider.Plugin>.NativeClassPtr, 100664985);
				}

				// Token: 0x0600101A RID: 4122 RVA: 0x000024BB File Offset: 0x000006BB
				public Plugin(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000C9F RID: 3231
				private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Int32_Settings_0;

				// Token: 0x04000CA0 RID: 3232
				private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Int32_0;

				// Token: 0x04000CA1 RID: 3233
				private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_0;
			}
		}

		// Token: 0x020000DA RID: 218
		[StructLayout(2)]
		public struct Settings
		{
			// Token: 0x0600101B RID: 4123 RVA: 0x0004942C File Offset: 0x0004762C
			// Note: this type is marked as 'beforefieldinit'.
			static Settings()
			{
				Il2CppClassPointerStore<Synth.Settings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "Settings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.Settings>.NativeClassPtr);
				Synth.Settings.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.Settings>.NativeClassPtr, "sampleRate");
				Synth.Settings.NativeFieldInfoPtr_channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.Settings>.NativeClassPtr, "channels");
				Synth.Settings.NativeFieldInfoPtr_polyphony = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.Settings>.NativeClassPtr, "polyphony");
			}

			// Token: 0x0600101C RID: 4124 RVA: 0x00049493 File Offset: 0x00047693
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Synth.Settings>.NativeClassPtr, ref this));
			}

			// Token: 0x04000CA2 RID: 3234
			private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

			// Token: 0x04000CA3 RID: 3235
			private static readonly IntPtr NativeFieldInfoPtr_channels;

			// Token: 0x04000CA4 RID: 3236
			private static readonly IntPtr NativeFieldInfoPtr_polyphony;

			// Token: 0x04000CA5 RID: 3237
			[FieldOffset(0)]
			public int sampleRate;

			// Token: 0x04000CA6 RID: 3238
			[FieldOffset(4)]
			public int channels;

			// Token: 0x04000CA7 RID: 3239
			[FieldOffset(8)]
			public int polyphony;
		}

		// Token: 0x020000DB RID: 219
		public enum SynthEnum
		{
			// Token: 0x04000CA9 RID: 3241
			EnumValue0,
			// Token: 0x04000CAA RID: 3242
			EnumValue1,
			// Token: 0x04000CAB RID: 3243
			BASS24,
			// Token: 0x04000CAC RID: 3244
			EnumValue3
		}

		// Token: 0x020000DC RID: 220
		[Serializable]
		public class SynthSettings : global::Il2CppSystem.Object
		{
			// Token: 0x170004D9 RID: 1241
			// (get) Token: 0x0600101D RID: 4125 RVA: 0x000494A8 File Offset: 0x000476A8
			public unsafe int sampleRate
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 949501, RefRangeEnd = 949502, XrefRangeStart = 949501, XrefRangeEnd = 949502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettings.NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600101E RID: 4126 RVA: 0x000494F8 File Offset: 0x000476F8
			[CallerCount(0)]
			public unsafe virtual Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettings.NativeMethodInfoPtr_GetSynthEnum_Public_Abstract_Virtual_New_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600101F RID: 4127 RVA: 0x00049554 File Offset: 0x00047754
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953702, XrefRangeEnd = 953708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ISynthProvider CreateSynthProvider()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettings.NativeMethodInfoPtr_CreateSynthProvider_Public_ISynthProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISynthProvider>(intPtr3) : null;
			}

			// Token: 0x06001020 RID: 4128 RVA: 0x000495AC File Offset: 0x000477AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953708, XrefRangeEnd = 953709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettings()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettings.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001021 RID: 4129 RVA: 0x000495F8 File Offset: 0x000477F8
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettings()
			{
				Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr);
				Synth.SynthSettings.NativeFieldInfoPtr_outputSampleRateDivider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, "outputSampleRateDivider");
				Synth.SynthSettings.NativeFieldInfoPtr_polyphony = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, "polyphony");
				Synth.SynthSettings.NativeFieldInfoPtr_channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, "channels");
				Synth.SynthSettings.NativeFieldInfoPtr_preinit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, "preinit");
				Synth.SynthSettings.NativeFieldInfoPtr_volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, "volume");
				Synth.SynthSettings.NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, 100664986);
				Synth.SynthSettings.NativeMethodInfoPtr_GetSynthEnum_Public_Abstract_Virtual_New_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, 100664987);
				Synth.SynthSettings.NativeMethodInfoPtr_CreateSynthProvider_Public_ISynthProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, 100664988);
				Synth.SynthSettings.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettings>.NativeClassPtr, 100664989);
			}

			// Token: 0x06001022 RID: 4130 RVA: 0x000024BB File Offset: 0x000006BB
			public SynthSettings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004D4 RID: 1236
			// (get) Token: 0x06001023 RID: 4131 RVA: 0x000496D8 File Offset: 0x000478D8
			// (set) Token: 0x06001024 RID: 4132 RVA: 0x00049700 File Offset: 0x00047900
			public unsafe Synth.SynthSettings.OutputSampleRateDividerEnum outputSampleRateDivider
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_outputSampleRateDivider);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_outputSampleRateDivider)) = value;
				}
			}

			// Token: 0x170004D5 RID: 1237
			// (get) Token: 0x06001025 RID: 4133 RVA: 0x00049724 File Offset: 0x00047924
			// (set) Token: 0x06001026 RID: 4134 RVA: 0x0004974C File Offset: 0x0004794C
			public unsafe int polyphony
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_polyphony);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_polyphony)) = value;
				}
			}

			// Token: 0x170004D6 RID: 1238
			// (get) Token: 0x06001027 RID: 4135 RVA: 0x00049770 File Offset: 0x00047970
			// (set) Token: 0x06001028 RID: 4136 RVA: 0x00049798 File Offset: 0x00047998
			public unsafe int channels
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_channels);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_channels)) = value;
				}
			}

			// Token: 0x170004D7 RID: 1239
			// (get) Token: 0x06001029 RID: 4137 RVA: 0x000497BC File Offset: 0x000479BC
			// (set) Token: 0x0600102A RID: 4138 RVA: 0x000497E4 File Offset: 0x000479E4
			public unsafe bool preinit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_preinit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_preinit)) = value;
				}
			}

			// Token: 0x170004D8 RID: 1240
			// (get) Token: 0x0600102B RID: 4139 RVA: 0x00049808 File Offset: 0x00047A08
			// (set) Token: 0x0600102C RID: 4140 RVA: 0x00049830 File Offset: 0x00047A30
			public unsafe float volume
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_volume);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettings.NativeFieldInfoPtr_volume)) = value;
				}
			}

			// Token: 0x04000CAD RID: 3245
			private static readonly IntPtr NativeFieldInfoPtr_outputSampleRateDivider;

			// Token: 0x04000CAE RID: 3246
			private static readonly IntPtr NativeFieldInfoPtr_polyphony;

			// Token: 0x04000CAF RID: 3247
			private static readonly IntPtr NativeFieldInfoPtr_channels;

			// Token: 0x04000CB0 RID: 3248
			private static readonly IntPtr NativeFieldInfoPtr_preinit;

			// Token: 0x04000CB1 RID: 3249
			private static readonly IntPtr NativeFieldInfoPtr_volume;

			// Token: 0x04000CB2 RID: 3250
			private static readonly IntPtr NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0;

			// Token: 0x04000CB3 RID: 3251
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Abstract_Virtual_New_SynthEnum_0;

			// Token: 0x04000CB4 RID: 3252
			private static readonly IntPtr NativeMethodInfoPtr_CreateSynthProvider_Public_ISynthProvider_0;

			// Token: 0x04000CB5 RID: 3253
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

			// Token: 0x020000DD RID: 221
			public enum OutputSampleRateDividerEnum
			{
				// Token: 0x04000CB7 RID: 3255
				One = 1,
				// Token: 0x04000CB8 RID: 3256
				Two,
				// Token: 0x04000CB9 RID: 3257
				Four = 4
			}
		}

		// Token: 0x020000DE RID: 222
		[Serializable]
		public class SynthSettingsWSA : Synth.SynthSettings
		{
			// Token: 0x0600102D RID: 4141 RVA: 0x00049854 File Offset: 0x00047A54
			[CallerCount(0)]
			public unsafe override Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettingsWSA.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600102E RID: 4142 RVA: 0x000498B0 File Offset: 0x00047AB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953709, XrefRangeEnd = 953710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettingsWSA()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettingsWSA>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettingsWSA.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600102F RID: 4143 RVA: 0x000498FC File Offset: 0x00047AFC
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettingsWSA()
			{
				Il2CppClassPointerStore<Synth.SynthSettingsWSA>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettingsWSA");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettingsWSA>.NativeClassPtr);
				Synth.SynthSettingsWSA.NativeFieldInfoPtr_synthesizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsWSA>.NativeClassPtr, "synthesizer");
				Synth.SynthSettingsWSA.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsWSA>.NativeClassPtr, 100664990);
				Synth.SynthSettingsWSA.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsWSA>.NativeClassPtr, 100664991);
			}

			// Token: 0x06001030 RID: 4144 RVA: 0x00049963 File Offset: 0x00047B63
			public SynthSettingsWSA(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004DA RID: 1242
			// (get) Token: 0x06001031 RID: 4145 RVA: 0x0004996C File Offset: 0x00047B6C
			// (set) Token: 0x06001032 RID: 4146 RVA: 0x00049994 File Offset: 0x00047B94
			public unsafe Synth.SynthSettingsWSA.SynthEnum synthesizer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsWSA.NativeFieldInfoPtr_synthesizer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsWSA.NativeFieldInfoPtr_synthesizer)) = value;
				}
			}

			// Token: 0x04000CBA RID: 3258
			private static readonly IntPtr NativeFieldInfoPtr_synthesizer;

			// Token: 0x04000CBB RID: 3259
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0;

			// Token: 0x04000CBC RID: 3260
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000DF RID: 223
			public enum SynthEnum
			{
				// Token: 0x04000CBE RID: 3262
				EnumValue0,
				// Token: 0x04000CBF RID: 3263
				BASS24 = 2,
				// Token: 0x04000CC0 RID: 3264
				EnumValue3
			}
		}

		// Token: 0x020000E0 RID: 224
		[Serializable]
		public class SynthSettingsWEBGL : Synth.SynthSettings
		{
			// Token: 0x06001033 RID: 4147 RVA: 0x000499B8 File Offset: 0x00047BB8
			[CallerCount(0)]
			public unsafe override Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettingsWEBGL.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001034 RID: 4148 RVA: 0x00049A14 File Offset: 0x00047C14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettingsWEBGL()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettingsWEBGL>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettingsWEBGL.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001035 RID: 4149 RVA: 0x00049A60 File Offset: 0x00047C60
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettingsWEBGL()
			{
				Il2CppClassPointerStore<Synth.SynthSettingsWEBGL>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettingsWEBGL");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettingsWEBGL>.NativeClassPtr);
				Synth.SynthSettingsWEBGL.NativeFieldInfoPtr_synthesizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsWEBGL>.NativeClassPtr, "synthesizer");
				Synth.SynthSettingsWEBGL.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsWEBGL>.NativeClassPtr, 100664992);
				Synth.SynthSettingsWEBGL.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsWEBGL>.NativeClassPtr, 100664993);
			}

			// Token: 0x06001036 RID: 4150 RVA: 0x00049963 File Offset: 0x00047B63
			public SynthSettingsWEBGL(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004DB RID: 1243
			// (get) Token: 0x06001037 RID: 4151 RVA: 0x00049AC8 File Offset: 0x00047CC8
			// (set) Token: 0x06001038 RID: 4152 RVA: 0x00049AF0 File Offset: 0x00047CF0
			public unsafe Synth.SynthSettingsWEBGL.SynthEnum synthesizer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsWEBGL.NativeFieldInfoPtr_synthesizer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsWEBGL.NativeFieldInfoPtr_synthesizer)) = value;
				}
			}

			// Token: 0x04000CC1 RID: 3265
			private static readonly IntPtr NativeFieldInfoPtr_synthesizer;

			// Token: 0x04000CC2 RID: 3266
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0;

			// Token: 0x04000CC3 RID: 3267
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000E1 RID: 225
			public enum SynthEnum
			{
				// Token: 0x04000CC5 RID: 3269
				EnumValue0,
				// Token: 0x04000CC6 RID: 3270
				EnumValue3 = 3
			}
		}

		// Token: 0x020000E2 RID: 226
		[Serializable]
		public class SynthSettingsOSX : Synth.SynthSettings
		{
			// Token: 0x06001039 RID: 4153 RVA: 0x00049B14 File Offset: 0x00047D14
			[CallerCount(0)]
			public unsafe override Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettingsOSX.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600103A RID: 4154 RVA: 0x00049B70 File Offset: 0x00047D70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettingsOSX()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettingsOSX>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettingsOSX.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600103B RID: 4155 RVA: 0x00049BBC File Offset: 0x00047DBC
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettingsOSX()
			{
				Il2CppClassPointerStore<Synth.SynthSettingsOSX>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettingsOSX");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettingsOSX>.NativeClassPtr);
				Synth.SynthSettingsOSX.NativeFieldInfoPtr_synthesizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsOSX>.NativeClassPtr, "synthesizer");
				Synth.SynthSettingsOSX.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsOSX>.NativeClassPtr, 100664994);
				Synth.SynthSettingsOSX.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsOSX>.NativeClassPtr, 100664995);
			}

			// Token: 0x0600103C RID: 4156 RVA: 0x00049963 File Offset: 0x00047B63
			public SynthSettingsOSX(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004DC RID: 1244
			// (get) Token: 0x0600103D RID: 4157 RVA: 0x00049C24 File Offset: 0x00047E24
			// (set) Token: 0x0600103E RID: 4158 RVA: 0x00049C4C File Offset: 0x00047E4C
			public unsafe Synth.SynthSettingsOSX.SynthEnum synthesizer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsOSX.NativeFieldInfoPtr_synthesizer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsOSX.NativeFieldInfoPtr_synthesizer)) = value;
				}
			}

			// Token: 0x04000CC7 RID: 3271
			private static readonly IntPtr NativeFieldInfoPtr_synthesizer;

			// Token: 0x04000CC8 RID: 3272
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0;

			// Token: 0x04000CC9 RID: 3273
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000E3 RID: 227
			public enum SynthEnum
			{
				// Token: 0x04000CCB RID: 3275
				EnumValue0,
				// Token: 0x04000CCC RID: 3276
				BASS24 = 2,
				// Token: 0x04000CCD RID: 3277
				EnumValue1 = 1,
				// Token: 0x04000CCE RID: 3278
				EnumValue3 = 3
			}
		}

		// Token: 0x020000E4 RID: 228
		[Serializable]
		public class SynthSettingsLINUX : Synth.SynthSettings
		{
			// Token: 0x0600103F RID: 4159 RVA: 0x00049C70 File Offset: 0x00047E70
			[CallerCount(0)]
			public unsafe override Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettingsLINUX.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001040 RID: 4160 RVA: 0x00049CCC File Offset: 0x00047ECC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettingsLINUX()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettingsLINUX>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettingsLINUX.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001041 RID: 4161 RVA: 0x00049D18 File Offset: 0x00047F18
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettingsLINUX()
			{
				Il2CppClassPointerStore<Synth.SynthSettingsLINUX>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettingsLINUX");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettingsLINUX>.NativeClassPtr);
				Synth.SynthSettingsLINUX.NativeFieldInfoPtr_synthesizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsLINUX>.NativeClassPtr, "synthesizer");
				Synth.SynthSettingsLINUX.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsLINUX>.NativeClassPtr, 100664996);
				Synth.SynthSettingsLINUX.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsLINUX>.NativeClassPtr, 100664997);
			}

			// Token: 0x06001042 RID: 4162 RVA: 0x00049963 File Offset: 0x00047B63
			public SynthSettingsLINUX(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004DD RID: 1245
			// (get) Token: 0x06001043 RID: 4163 RVA: 0x00049D80 File Offset: 0x00047F80
			// (set) Token: 0x06001044 RID: 4164 RVA: 0x00049DA8 File Offset: 0x00047FA8
			public unsafe Synth.SynthSettingsLINUX.SynthEnum synthesizer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsLINUX.NativeFieldInfoPtr_synthesizer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsLINUX.NativeFieldInfoPtr_synthesizer)) = value;
				}
			}

			// Token: 0x04000CCF RID: 3279
			private static readonly IntPtr NativeFieldInfoPtr_synthesizer;

			// Token: 0x04000CD0 RID: 3280
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0;

			// Token: 0x04000CD1 RID: 3281
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000E5 RID: 229
			public enum SynthEnum
			{
				// Token: 0x04000CD3 RID: 3283
				EnumValue0,
				// Token: 0x04000CD4 RID: 3284
				BASS24 = 2,
				// Token: 0x04000CD5 RID: 3285
				EnumValue1 = 1,
				// Token: 0x04000CD6 RID: 3286
				EnumValue3 = 3
			}
		}

		// Token: 0x020000E6 RID: 230
		[Serializable]
		public class SynthSettingsWIN : Synth.SynthSettings
		{
			// Token: 0x06001045 RID: 4165 RVA: 0x00049DCC File Offset: 0x00047FCC
			[CallerCount(0)]
			public unsafe override Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettingsWIN.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001046 RID: 4166 RVA: 0x00049E28 File Offset: 0x00048028
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettingsWIN()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettingsWIN>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettingsWIN.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001047 RID: 4167 RVA: 0x00049E74 File Offset: 0x00048074
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettingsWIN()
			{
				Il2CppClassPointerStore<Synth.SynthSettingsWIN>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettingsWIN");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettingsWIN>.NativeClassPtr);
				Synth.SynthSettingsWIN.NativeFieldInfoPtr_synthesizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsWIN>.NativeClassPtr, "synthesizer");
				Synth.SynthSettingsWIN.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsWIN>.NativeClassPtr, 100664998);
				Synth.SynthSettingsWIN.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsWIN>.NativeClassPtr, 100664999);
			}

			// Token: 0x06001048 RID: 4168 RVA: 0x00049963 File Offset: 0x00047B63
			public SynthSettingsWIN(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004DE RID: 1246
			// (get) Token: 0x06001049 RID: 4169 RVA: 0x00049EDC File Offset: 0x000480DC
			// (set) Token: 0x0600104A RID: 4170 RVA: 0x00049F04 File Offset: 0x00048104
			public unsafe Synth.SynthSettingsWIN.SynthEnum synthesizer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsWIN.NativeFieldInfoPtr_synthesizer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsWIN.NativeFieldInfoPtr_synthesizer)) = value;
				}
			}

			// Token: 0x04000CD7 RID: 3287
			private static readonly IntPtr NativeFieldInfoPtr_synthesizer;

			// Token: 0x04000CD8 RID: 3288
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0;

			// Token: 0x04000CD9 RID: 3289
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000E7 RID: 231
			public enum SynthEnum
			{
				// Token: 0x04000CDB RID: 3291
				EnumValue0,
				// Token: 0x04000CDC RID: 3292
				BASS24 = 2,
				// Token: 0x04000CDD RID: 3293
				EnumValue3
			}
		}

		// Token: 0x020000E8 RID: 232
		[Serializable]
		public class SynthSettingsIOS : Synth.SynthSettings
		{
			// Token: 0x0600104B RID: 4171 RVA: 0x00049F28 File Offset: 0x00048128
			[CallerCount(0)]
			public unsafe override Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettingsIOS.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600104C RID: 4172 RVA: 0x00049F84 File Offset: 0x00048184
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettingsIOS()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettingsIOS>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettingsIOS.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600104D RID: 4173 RVA: 0x00049FD0 File Offset: 0x000481D0
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettingsIOS()
			{
				Il2CppClassPointerStore<Synth.SynthSettingsIOS>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettingsIOS");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettingsIOS>.NativeClassPtr);
				Synth.SynthSettingsIOS.NativeFieldInfoPtr_synthesizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsIOS>.NativeClassPtr, "synthesizer");
				Synth.SynthSettingsIOS.NativeFieldInfoPtr_soundBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsIOS>.NativeClassPtr, "soundBank");
				Synth.SynthSettingsIOS.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsIOS>.NativeClassPtr, 100665000);
				Synth.SynthSettingsIOS.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsIOS>.NativeClassPtr, 100665001);
			}

			// Token: 0x0600104E RID: 4174 RVA: 0x00049963 File Offset: 0x00047B63
			public SynthSettingsIOS(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004DF RID: 1247
			// (get) Token: 0x0600104F RID: 4175 RVA: 0x0004A04C File Offset: 0x0004824C
			// (set) Token: 0x06001050 RID: 4176 RVA: 0x0004A074 File Offset: 0x00048274
			public unsafe Synth.SynthSettingsIOS.SynthEnum synthesizer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsIOS.NativeFieldInfoPtr_synthesizer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsIOS.NativeFieldInfoPtr_synthesizer)) = value;
				}
			}

			// Token: 0x170004E0 RID: 1248
			// (get) Token: 0x06001051 RID: 4177 RVA: 0x0004A098 File Offset: 0x00048298
			// (set) Token: 0x06001052 RID: 4178 RVA: 0x0004A0C0 File Offset: 0x000482C0
			public unsafe Synth.SynthSettingsIOS.SoundBankEnum soundBank
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsIOS.NativeFieldInfoPtr_soundBank);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsIOS.NativeFieldInfoPtr_soundBank)) = value;
				}
			}

			// Token: 0x04000CDE RID: 3294
			private static readonly IntPtr NativeFieldInfoPtr_synthesizer;

			// Token: 0x04000CDF RID: 3295
			private static readonly IntPtr NativeFieldInfoPtr_soundBank;

			// Token: 0x04000CE0 RID: 3296
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0;

			// Token: 0x04000CE1 RID: 3297
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000E9 RID: 233
			public enum SynthEnum
			{
				// Token: 0x04000CE3 RID: 3299
				EnumValue0,
				// Token: 0x04000CE4 RID: 3300
				BASS24 = 2,
				// Token: 0x04000CE5 RID: 3301
				EnumValue1 = 1,
				// Token: 0x04000CE6 RID: 3302
				EnumValue3 = 3
			}

			// Token: 0x020000EA RID: 234
			public enum SoundBankEnum
			{
				// Token: 0x04000CE8 RID: 3304
				sf2,
				// Token: 0x04000CE9 RID: 3305
				dls,
				// Token: 0x04000CEA RID: 3306
				aupreset
			}
		}

		// Token: 0x020000EB RID: 235
		[Serializable]
		public class SynthSettingsANDROID : Synth.SynthSettings
		{
			// Token: 0x06001053 RID: 4179 RVA: 0x0004A0E4 File Offset: 0x000482E4
			[CallerCount(0)]
			public unsafe override Synth.SynthEnum GetSynthEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Synth.SynthSettingsANDROID.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001054 RID: 4180 RVA: 0x0004A140 File Offset: 0x00048340
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthSettingsANDROID()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.SynthSettingsANDROID>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.SynthSettingsANDROID.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001055 RID: 4181 RVA: 0x0004A18C File Offset: 0x0004838C
			// Note: this type is marked as 'beforefieldinit'.
			static SynthSettingsANDROID()
			{
				Il2CppClassPointerStore<Synth.SynthSettingsANDROID>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "SynthSettingsANDROID");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.SynthSettingsANDROID>.NativeClassPtr);
				Synth.SynthSettingsANDROID.NativeFieldInfoPtr_synthesizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.SynthSettingsANDROID>.NativeClassPtr, "synthesizer");
				Synth.SynthSettingsANDROID.NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsANDROID>.NativeClassPtr, 100665002);
				Synth.SynthSettingsANDROID.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.SynthSettingsANDROID>.NativeClassPtr, 100665003);
			}

			// Token: 0x06001056 RID: 4182 RVA: 0x00049963 File Offset: 0x00047B63
			public SynthSettingsANDROID(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004E1 RID: 1249
			// (get) Token: 0x06001057 RID: 4183 RVA: 0x0004A1F4 File Offset: 0x000483F4
			// (set) Token: 0x06001058 RID: 4184 RVA: 0x0004A21C File Offset: 0x0004841C
			public unsafe Synth.SynthSettingsANDROID.SynthEnum synthesizer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsANDROID.NativeFieldInfoPtr_synthesizer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.SynthSettingsANDROID.NativeFieldInfoPtr_synthesizer)) = value;
				}
			}

			// Token: 0x04000CEB RID: 3307
			private static readonly IntPtr NativeFieldInfoPtr_synthesizer;

			// Token: 0x04000CEC RID: 3308
			private static readonly IntPtr NativeMethodInfoPtr_GetSynthEnum_Public_Virtual_SynthEnum_0;

			// Token: 0x04000CED RID: 3309
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000EC RID: 236
			public enum SynthEnum
			{
				// Token: 0x04000CEF RID: 3311
				EnumValue0,
				// Token: 0x04000CF0 RID: 3312
				BASS24 = 2,
				// Token: 0x04000CF1 RID: 3313
				EnumValue3
			}
		}

		// Token: 0x020000ED RID: 237
		public static class MidiThread : global::Il2CppSystem.Object
		{
			// Token: 0x06001059 RID: 4185 RVA: 0x0004A240 File Offset: 0x00048440
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953710, XrefRangeEnd = 953736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Initialise()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.MidiThread.NativeMethodInfoPtr_Initialise_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600105A RID: 4186 RVA: 0x0004A274 File Offset: 0x00048474
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 953749, RefRangeEnd = 953751, XrefRangeStart = 953736, XrefRangeEnd = 953749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ClearQueue()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.MidiThread.NativeMethodInfoPtr_ClearQueue_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600105B RID: 4187 RVA: 0x0004A2A8 File Offset: 0x000484A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953751, XrefRangeEnd = 953791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SynthThread()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.MidiThread.NativeMethodInfoPtr_SynthThread_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600105C RID: 4188 RVA: 0x0004A2DC File Offset: 0x000484DC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 953821, RefRangeEnd = 953822, XrefRangeStart = 953791, XrefRangeEnd = 953821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Terminate()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.MidiThread.NativeMethodInfoPtr_Terminate_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600105D RID: 4189 RVA: 0x0004A310 File Offset: 0x00048510
			// Note: this type is marked as 'beforefieldinit'.
			static MidiThread()
			{
				Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "MidiThread");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr);
				Synth.MidiThread.NativeFieldInfoPtr__terminating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr, "_terminating");
				Synth.MidiThread.NativeFieldInfoPtr__thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr, "_thread");
				Synth.MidiThread.NativeMethodInfoPtr_Initialise_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr, 100665004);
				Synth.MidiThread.NativeMethodInfoPtr_ClearQueue_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr, 100665005);
				Synth.MidiThread.NativeMethodInfoPtr_SynthThread_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr, 100665006);
				Synth.MidiThread.NativeMethodInfoPtr_Terminate_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.MidiThread>.NativeClassPtr, 100665007);
			}

			// Token: 0x0600105E RID: 4190 RVA: 0x000024BB File Offset: 0x000006BB
			public MidiThread(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004E2 RID: 1250
			// (get) Token: 0x0600105F RID: 4191 RVA: 0x0004A3B4 File Offset: 0x000485B4
			// (set) Token: 0x06001060 RID: 4192 RVA: 0x0004A3D2 File Offset: 0x000485D2
			public unsafe static bool _terminating
			{
				get
				{
					bool flag;
					IL2CPP.il2cpp_field_static_get_value(Synth.MidiThread.NativeFieldInfoPtr__terminating, (void*)(&flag));
					return flag;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Synth.MidiThread.NativeFieldInfoPtr__terminating, (void*)(&value));
				}
			}

			// Token: 0x170004E3 RID: 1251
			// (get) Token: 0x06001061 RID: 4193 RVA: 0x0004A3E4 File Offset: 0x000485E4
			// (set) Token: 0x06001062 RID: 4194 RVA: 0x0004A40F File Offset: 0x0004860F
			public unsafe static Thread _thread
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Synth.MidiThread.NativeFieldInfoPtr__thread, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Synth.MidiThread.NativeFieldInfoPtr__thread, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000CF2 RID: 3314
			private static readonly IntPtr NativeFieldInfoPtr__terminating;

			// Token: 0x04000CF3 RID: 3315
			private static readonly IntPtr NativeFieldInfoPtr__thread;

			// Token: 0x04000CF4 RID: 3316
			private static readonly IntPtr NativeMethodInfoPtr_Initialise_Public_Static_Void_0;

			// Token: 0x04000CF5 RID: 3317
			private static readonly IntPtr NativeMethodInfoPtr_ClearQueue_Public_Static_Void_0;

			// Token: 0x04000CF6 RID: 3318
			private static readonly IntPtr NativeMethodInfoPtr_SynthThread_Private_Static_Void_0;

			// Token: 0x04000CF7 RID: 3319
			private static readonly IntPtr NativeMethodInfoPtr_Terminate_Public_Static_Void_0;
		}

		// Token: 0x020000EE RID: 238
		[ObfuscatedName("ForieroEngine.MIDIUnified.Synthesizer.Synth/<>c__DisplayClass15_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInsachInUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06001063 RID: 4195 RVA: 0x0004A424 File Offset: 0x00048624
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInsachInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001064 RID: 4196 RVA: 0x0004A470 File Offset: 0x00048670
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953822, XrefRangeEnd = 953835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Start_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeMethodInfoPtr__Start_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001065 RID: 4197 RVA: 0x0004A4B4 File Offset: 0x000486B4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInsachInUnique()
			{
				Il2CppClassPointerStore<Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Synth>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique>.NativeClassPtr);
				Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique>.NativeClassPtr, "sampleRate");
				Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeFieldInfoPtr_channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique>.NativeClassPtr, "channels");
				Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique>.NativeClassPtr, 100665008);
				Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeMethodInfoPtr__Start_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique>.NativeClassPtr, 100665009);
			}

			// Token: 0x06001066 RID: 4198 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedInsachInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004E4 RID: 1252
			// (get) Token: 0x06001067 RID: 4199 RVA: 0x0004A530 File Offset: 0x00048730
			// (set) Token: 0x06001068 RID: 4200 RVA: 0x0004A558 File Offset: 0x00048758
			public unsafe int sampleRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeFieldInfoPtr_sampleRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeFieldInfoPtr_sampleRate)) = value;
				}
			}

			// Token: 0x170004E5 RID: 1253
			// (get) Token: 0x06001069 RID: 4201 RVA: 0x0004A57C File Offset: 0x0004877C
			// (set) Token: 0x0600106A RID: 4202 RVA: 0x0004A5A4 File Offset: 0x000487A4
			public unsafe int channels
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeFieldInfoPtr_channels);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synth.ObjectCompilerGeneratedNPrivateSealedInsachInUnique.NativeFieldInfoPtr_channels)) = value;
				}
			}

			// Token: 0x04000CF8 RID: 3320
			private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

			// Token: 0x04000CF9 RID: 3321
			private static readonly IntPtr NativeFieldInfoPtr_channels;

			// Token: 0x04000CFA RID: 3322
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000CFB RID: 3323
			private static readonly IntPtr NativeMethodInfoPtr__Start_b__0_Internal_Void_0;
		}
	}
}
