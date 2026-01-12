using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace MidiPlayerTK
{
	// Token: 0x020001B3 RID: 435
	public class MidiInReader : MidiSynth
	{
		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06004DF6 RID: 19958 RVA: 0x001A7040 File Offset: 0x001A5240
		// (set) Token: 0x06004DF7 RID: 19959 RVA: 0x001A7090 File Offset: 0x001A5290
		public unsafe bool MPTK_RealTimeRead
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_get_MPTK_RealTimeRead_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183026, XrefRangeEnd = 183044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_set_MPTK_RealTimeRead_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06004DF8 RID: 19960 RVA: 0x001A70E4 File Offset: 0x001A52E4
		public unsafe int MPTK_CountEndpoints
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183044, XrefRangeEnd = 183048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_get_MPTK_CountEndpoints_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004DF9 RID: 19961 RVA: 0x001A7134 File Offset: 0x001A5334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183048, XrefRangeEnd = 183058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string MPTK_GetEndpointDescription(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_MPTK_GetEndpointDescription_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004DFA RID: 19962 RVA: 0x001A7194 File Offset: 0x001A5394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183058, XrefRangeEnd = 183059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DFB RID: 19963 RVA: 0x001A71D8 File Offset: 0x001A53D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183059, XrefRangeEnd = 183094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x001A721C File Offset: 0x001A541C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183094, XrefRangeEnd = 183098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x001A7260 File Offset: 0x001A5460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183098, XrefRangeEnd = 183104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorMidiPlugin()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_ErrorMidiPlugin_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x001A7294 File Offset: 0x001A5494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183104, XrefRangeEnd = 183130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x001A72D8 File Offset: 0x001A54D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183144, RefRangeEnd = 183145, XrefRangeStart = 183130, XrefRangeEnd = 183144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessEvent(MPTKEvent midievent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midievent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr_ProcessEvent_Private_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x001A7334 File Offset: 0x001A5534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183145, XrefRangeEnd = 183149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiInReader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInReader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E01 RID: 19969 RVA: 0x001A7380 File Offset: 0x001A5580
		// Note: this type is marked as 'beforefieldinit'.
		static MidiInReader()
		{
			Il2CppClassPointerStore<MidiInReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiInReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr);
			MidiInReader.NativeFieldInfoPtr_MPTK_ReadMidiInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, "MPTK_ReadMidiInput");
			MidiInReader.NativeFieldInfoPtr_realTimeRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, "realTimeRead");
			MidiInReader.NativeFieldInfoPtr_MPTK_DelayToRefreshDeviceMilliSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, "MPTK_DelayToRefreshDeviceMilliSeconds");
			MidiInReader.NativeFieldInfoPtr_timeTorefresh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, "timeTorefresh");
			MidiInReader.NativeFieldInfoPtr_OnEventInputMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, "OnEventInputMidi");
			MidiInReader.NativeMethodInfoPtr_get_MPTK_RealTimeRead_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675981);
			MidiInReader.NativeMethodInfoPtr_set_MPTK_RealTimeRead_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675982);
			MidiInReader.NativeMethodInfoPtr_get_MPTK_CountEndpoints_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675983);
			MidiInReader.NativeMethodInfoPtr_MPTK_GetEndpointDescription_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675984);
			MidiInReader.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675985);
			MidiInReader.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675986);
			MidiInReader.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675987);
			MidiInReader.NativeMethodInfoPtr_ErrorMidiPlugin_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675988);
			MidiInReader.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675989);
			MidiInReader.NativeMethodInfoPtr_ProcessEvent_Private_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675990);
			MidiInReader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInReader>.NativeClassPtr, 100675991);
		}

		// Token: 0x06004E02 RID: 19970 RVA: 0x0007A6F8 File Offset: 0x000788F8
		public MidiInReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06004E03 RID: 19971 RVA: 0x001A74F0 File Offset: 0x001A56F0
		// (set) Token: 0x06004E04 RID: 19972 RVA: 0x001A7518 File Offset: 0x001A5718
		public unsafe bool MPTK_ReadMidiInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_MPTK_ReadMidiInput);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_MPTK_ReadMidiInput)) = value;
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06004E05 RID: 19973 RVA: 0x001A753C File Offset: 0x001A573C
		// (set) Token: 0x06004E06 RID: 19974 RVA: 0x001A7564 File Offset: 0x001A5764
		public unsafe bool realTimeRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_realTimeRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_realTimeRead)) = value;
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06004E07 RID: 19975 RVA: 0x001A7588 File Offset: 0x001A5788
		// (set) Token: 0x06004E08 RID: 19976 RVA: 0x001A75B0 File Offset: 0x001A57B0
		public unsafe float MPTK_DelayToRefreshDeviceMilliSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_MPTK_DelayToRefreshDeviceMilliSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_MPTK_DelayToRefreshDeviceMilliSeconds)) = value;
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06004E09 RID: 19977 RVA: 0x001A75D4 File Offset: 0x001A57D4
		// (set) Token: 0x06004E0A RID: 19978 RVA: 0x001A75FC File Offset: 0x001A57FC
		public unsafe float timeTorefresh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_timeTorefresh);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_timeTorefresh)) = value;
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06004E0B RID: 19979 RVA: 0x001A7620 File Offset: 0x001A5820
		// (set) Token: 0x06004E0C RID: 19980 RVA: 0x001A7654 File Offset: 0x001A5854
		public unsafe EventMidiClass OnEventInputMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_OnEventInputMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventMidiClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInReader.NativeFieldInfoPtr_OnEventInputMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003FEC RID: 16364
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ReadMidiInput;

		// Token: 0x04003FED RID: 16365
		private static readonly IntPtr NativeFieldInfoPtr_realTimeRead;

		// Token: 0x04003FEE RID: 16366
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_DelayToRefreshDeviceMilliSeconds;

		// Token: 0x04003FEF RID: 16367
		private static readonly IntPtr NativeFieldInfoPtr_timeTorefresh;

		// Token: 0x04003FF0 RID: 16368
		private static readonly IntPtr NativeFieldInfoPtr_OnEventInputMidi;

		// Token: 0x04003FF1 RID: 16369
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_RealTimeRead_Public_get_Boolean_0;

		// Token: 0x04003FF2 RID: 16370
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_RealTimeRead_Public_set_Void_Boolean_0;

		// Token: 0x04003FF3 RID: 16371
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_CountEndpoints_Public_get_Int32_0;

		// Token: 0x04003FF4 RID: 16372
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_GetEndpointDescription_Public_String_Int32_0;

		// Token: 0x04003FF5 RID: 16373
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003FF6 RID: 16374
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04003FF7 RID: 16375
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0;

		// Token: 0x04003FF8 RID: 16376
		private static readonly IntPtr NativeMethodInfoPtr_ErrorMidiPlugin_Public_Static_Void_0;

		// Token: 0x04003FF9 RID: 16377
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003FFA RID: 16378
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEvent_Private_Void_MPTKEvent_0;

		// Token: 0x04003FFB RID: 16379
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
