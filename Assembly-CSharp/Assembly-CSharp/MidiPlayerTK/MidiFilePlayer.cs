using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000077 RID: 119
	public class MidiFilePlayer : MidiSynth
	{
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x00077FAC File Offset: 0x000761AC
		// (set) Token: 0x06001450 RID: 5200 RVA: 0x00078004 File Offset: 0x00076204
		public unsafe virtual string MPTK_MidiName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 59617, RefRangeEnd = 59620, XrefRangeStart = 59612, XrefRangeEnd = 59617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_MidiName_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x00078068 File Offset: 0x00076268
		// (set) Token: 0x06001452 RID: 5202 RVA: 0x000780B8 File Offset: 0x000762B8
		public unsafe int MPTK_MidiIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 59643, RefRangeEnd = 59648, XrefRangeStart = 59620, XrefRangeEnd = 59643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0007810C File Offset: 0x0007630C
		// (set) Token: 0x06001454 RID: 5204 RVA: 0x0007815C File Offset: 0x0007635C
		public unsafe bool MPTK_PlayOnStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PlayOnStart_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_PlayOnStart_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x000781B0 File Offset: 0x000763B0
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x00078200 File Offset: 0x00076400
		public unsafe bool MPTK_Loop
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Loop_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Loop_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x00078254 File Offset: 0x00076454
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x000782A4 File Offset: 0x000764A4
		public unsafe double MPTK_Tempo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Tempo_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59648, XrefRangeEnd = 59649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Tempo_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x000782F8 File Offset: 0x000764F8
		public unsafe string MPTK_SequenceTrackName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59649, XrefRangeEnd = 59650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_SequenceTrackName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x00078344 File Offset: 0x00076544
		public unsafe string MPTK_ProgramName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59650, XrefRangeEnd = 59651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_ProgramName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x00078390 File Offset: 0x00076590
		public unsafe string MPTK_TrackInstrumentName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59651, XrefRangeEnd = 59652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TrackInstrumentName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x000783DC File Offset: 0x000765DC
		public unsafe string MPTK_TextEvent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59652, XrefRangeEnd = 59653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TextEvent_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x00078428 File Offset: 0x00076628
		public unsafe string MPTK_Copyright
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59653, XrefRangeEnd = 59654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Copyright_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x00078474 File Offset: 0x00076674
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x000784C4 File Offset: 0x000766C4
		public unsafe float MPTK_Speed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Speed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59654, XrefRangeEnd = 59668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Speed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x00078518 File Offset: 0x00076718
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x00078568 File Offset: 0x00076768
		public unsafe double MPTK_Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Position_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 59674, RefRangeEnd = 59676, XrefRangeStart = 59668, XrefRangeEnd = 59674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Position_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x000785BC File Offset: 0x000767BC
		public unsafe bool MPTK_IsPaused
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_IsPaused_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x0007860C File Offset: 0x0007680C
		public unsafe bool MPTK_IsPlaying
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_IsPlaying_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x0007865C File Offset: 0x0007685C
		public unsafe MidiLoad MPTK_MidiLoaded
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiLoaded_Public_get_MidiLoad_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiLoad>(intPtr3) : null;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x000786B4 File Offset: 0x000768B4
		public unsafe TimeSpan MPTK_Duration
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 59678, RefRangeEnd = 59683, XrefRangeStart = 59676, XrefRangeEnd = 59678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Duration_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x00078704 File Offset: 0x00076904
		public unsafe float MPTK_DurationMS
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59683, XrefRangeEnd = 59684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_DurationMS_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x00078754 File Offset: 0x00076954
		public unsafe long MPTK_TickLast
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickLast_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x000787A4 File Offset: 0x000769A4
		public unsafe long MPTK_TickFirstNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickFirstNote_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x000787F4 File Offset: 0x000769F4
		public unsafe long MPTK_TickLastNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickLastNote_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x00078844 File Offset: 0x00076A44
		public unsafe double MPTK_PositionFirstNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PositionFirstNote_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x00078894 File Offset: 0x00076A94
		public unsafe double MPTK_PositionLastNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PositionLastNote_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x000788E4 File Offset: 0x00076AE4
		public unsafe int MPTK_TrackCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 59684, RefRangeEnd = 59685, XrefRangeStart = 59684, XrefRangeEnd = 59684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TrackCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x00078934 File Offset: 0x00076B34
		// (set) Token: 0x0600146E RID: 5230 RVA: 0x00078984 File Offset: 0x00076B84
		public unsafe long MPTK_TickCurrent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickCurrent_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 59690, RefRangeEnd = 59691, XrefRangeStart = 59685, XrefRangeEnd = 59690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_TickCurrent_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x000789D8 File Offset: 0x00076BD8
		public unsafe MPTKEvent MPTK_LastEventPlayed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_LastEventPlayed_Public_get_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr3) : null;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x00078A30 File Offset: 0x00076C30
		public unsafe double MPTK_PulseLenght
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59691, XrefRangeEnd = 59692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PulseLenght_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00078A80 File Offset: 0x00076C80
		public unsafe TimeSpan MPTK_PlayTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59692, XrefRangeEnd = 59696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PlayTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x00078AD0 File Offset: 0x00076CD0
		public unsafe double MPTK_RealTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_RealTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x00078B20 File Offset: 0x00076D20
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x00078B70 File Offset: 0x00076D70
		public unsafe bool MPTK_KeepNoteOff
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_KeepNoteOff_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_KeepNoteOff_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x00078BC4 File Offset: 0x00076DC4
		// (set) Token: 0x06001476 RID: 5238 RVA: 0x00078C14 File Offset: 0x00076E14
		public unsafe bool MPTK_KeepEndTrack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_KeepEndTrack_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_KeepEndTrack_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x00078C68 File Offset: 0x00076E68
		// (set) Token: 0x06001478 RID: 5240 RVA: 0x00078CB8 File Offset: 0x00076EB8
		public unsafe int MPTK_Quantization
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Quantization_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59696, XrefRangeEnd = 59710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Quantization_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x00078D0C File Offset: 0x00076F0C
		public unsafe List<MPTKEvent> MPTK_MidiEvents
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiEvents_Public_get_List_1_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x00078D64 File Offset: 0x00076F64
		public unsafe int MPTK_DeltaTicksPerQuarterNote
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59710, XrefRangeEnd = 59714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_DeltaTicksPerQuarterNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00078DB4 File Offset: 0x00076FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59714, XrefRangeEnd = 59731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x00078DF8 File Offset: 0x00076FF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 59732, RefRangeEnd = 59734, XrefRangeStart = 59731, XrefRangeEnd = 59732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AwakeMidiFilePlayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_AwakeMidiFilePlayer_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x00078E3C File Offset: 0x0007703C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59734, XrefRangeEnd = 59772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00078E80 File Offset: 0x00077080
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 59801, RefRangeEnd = 59804, XrefRangeStart = 59772, XrefRangeEnd = 59801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartMidiFilePlayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_StartMidiFilePlayer_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00078EC4 File Offset: 0x000770C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59804, XrefRangeEnd = 59805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x00078F08 File Offset: 0x00077108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59805, XrefRangeEnd = 59807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x00078F4C File Offset: 0x0007714C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59807, XrefRangeEnd = 59808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void OnApplicationPause(bool pause)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pause;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00078FA0 File Offset: 0x000771A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59808, XrefRangeEnd = 59810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationFocus(bool hasFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hasFocus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00078FF4 File Offset: 0x000771F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59810, XrefRangeEnd = 59815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> TheadPlayIfReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_TheadPlayIfReady_Protected_IEnumerator_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0007904C File Offset: 0x0007724C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59815, XrefRangeEnd = 59896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MPTK_Play(bool alreadyLoaded = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alreadyLoaded;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x000790AC File Offset: 0x000772AC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 59906, RefRangeEnd = 59916, XrefRangeStart = 59896, XrefRangeEnd = 59906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x000790F0 File Offset: 0x000772F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 59922, RefRangeEnd = 59926, XrefRangeStart = 59916, XrefRangeEnd = 59922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_RePlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_RePlay_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00079134 File Offset: 0x00077334
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 59944, RefRangeEnd = 59948, XrefRangeStart = 59926, XrefRangeEnd = 59944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Pause(float timeToPauseMS = -1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeToPauseMS;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_Pause_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x00079188 File Offset: 0x00077388
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 59954, RefRangeEnd = 59959, XrefRangeStart = 59948, XrefRangeEnd = 59954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_UnPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_UnPause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x000791CC File Offset: 0x000773CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59959, XrefRangeEnd = 59999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_Next_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x00079210 File Offset: 0x00077410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59999, XrefRangeEnd = 60039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00079254 File Offset: 0x00077454
		[CallerCount(0)]
		public unsafe MPTKEvent.EnumLength MPTK_NoteLength(MPTKEvent note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(note);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_NoteLength_Public_EnumLength_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x000792BC File Offset: 0x000774BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60039, XrefRangeEnd = 60065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiLoad MPTK_Load()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_Load_Public_MidiLoad_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiLoad>(intPtr3) : null;
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00079314 File Offset: 0x00077514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60065, XrefRangeEnd = 60072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MPTKEvent> MPTK_ReadMidiEvents(long fromTicks = 0L, long toTicks = 9223372036854775807L)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fromTicks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toTicks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00079390 File Offset: 0x00077590
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 60078, RefRangeEnd = 60082, XrefRangeStart = 60072, XrefRangeEnd = 60078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadLegacyPlay(Il2CppStructArray<byte> midiBytesToPlay = null, float fromPosition = 0f, float toPosition = 0f, bool alreadyLoaded = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytesToPlay);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alreadyLoaded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_ThreadLegacyPlay_Public_IEnumerator_1_Single_Il2CppStructArray_1_Byte_Single_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00079438 File Offset: 0x00077638
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 60088, RefRangeEnd = 60093, XrefRangeStart = 60082, XrefRangeEnd = 60088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadCorePlay(Il2CppStructArray<byte> midiBytesToPlay = null, float fromPosition = 0f, float toPosition = 0f, bool alreadyLoaded = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytesToPlay);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alreadyLoaded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_ThreadCorePlay_Public_IEnumerator_1_Single_Il2CppStructArray_1_Byte_Single_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x000794E0 File Offset: 0x000776E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 60093, RefRangeEnd = 60094, XrefRangeStart = 60093, XrefRangeEnd = 60093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_StartPlaying_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00079524 File Offset: 0x00077724
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 60100, RefRangeEnd = 60104, XrefRangeStart = 60094, XrefRangeEnd = 60100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadInternalMidiPlaying(string currentMidiName, float fromPosition = 0f, float toPosition = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(currentMidiName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_ThreadInternalMidiPlaying_Protected_IEnumerator_1_Single_String_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x000795B8 File Offset: 0x000777B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 60141, RefRangeEnd = 60144, XrefRangeStart = 60104, XrefRangeEnd = 60141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_SearchMidiToPlay(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_SearchMidiToPlay_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x00079620 File Offset: 0x00077820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60144, XrefRangeEnd = 60166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_PreLoad(string uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_PreLoad_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x00079688 File Offset: 0x00077888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60166, XrefRangeEnd = 60191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_SortEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_SortEvents_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x000796CC File Offset: 0x000778CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60191, XrefRangeEnd = 60217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_PlayNextOrPrevious(int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_PlayNextOrPrevious_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00079720 File Offset: 0x00077920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60217, XrefRangeEnd = 60232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_SwitchMidiWithDelay(int index, string name, float volume, float delayToStopMillisecond, float delayToStartMillisecond)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayToStopMillisecond;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayToStartMillisecond;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_SwitchMidiWithDelay_Public_Void_Int32_String_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x000797C8 File Offset: 0x000779C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60232, XrefRangeEnd = 60248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MPTK_Play(float delayRampUp, float startDelay = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delayRampUp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startDelay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Virtual_New_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0007983C File Offset: 0x00077A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60248, XrefRangeEnd = 60291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Play(Il2CppStructArray<byte> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x00079898 File Offset: 0x00077A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60291, XrefRangeEnd = 60335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Play(MidiFileWriter2 mfw2, float delayRampUp = 0f, float fromPosition = 0f, float toPosition = 0f, long fromTick = 0L, long toTick = 0L, bool timePosition = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mfw2);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayRampUp;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toPosition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromTick;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toTick;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Void_MidiFileWriter2_Single_Single_Single_Int64_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x00079964 File Offset: 0x00077B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60335, XrefRangeEnd = 60351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MPTK_Stop(float delayRampDown, float stopDelay = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delayRampDown;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stopDelay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiFilePlayer.NativeMethodInfoPtr_MPTK_Stop_Public_Virtual_New_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000799D8 File Offset: 0x00077BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60351, XrefRangeEnd = 60356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopAndPlayMidi(int index, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_StopAndPlayMidi_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x00079A44 File Offset: 0x00077C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60356, XrefRangeEnd = 60361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> TheadPlayWithDelay(float delayToStopMillisecond, float delayToStartMillisecond)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delayToStopMillisecond;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayToStartMillisecond;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_TheadPlayWithDelay_Protected_IEnumerator_1_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x00079AC0 File Offset: 0x00077CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60361, XrefRangeEnd = 60367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayAndPauseMidi(int index, string name, int pauseMillisecond = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pauseMillisecond;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_PlayAndPauseMidi_Public_Void_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x00079B40 File Offset: 0x00077D40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 60373, RefRangeEnd = 60375, XrefRangeStart = 60367, XrefRangeEnd = 60373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadMFWPlay(MidiFileWriter2 mfw2, float fromPosition = 0f, float toPosition = 0f, long fromTick = 0L, long toTick = 0L, bool timePosition = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mfw2);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromTick;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toTick;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr_ThreadMFWPlay_Protected_IEnumerator_1_Single_MidiFileWriter2_Single_Single_Int64_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x00079C0C File Offset: 0x00077E0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 60406, RefRangeEnd = 60409, XrefRangeStart = 60375, XrefRangeEnd = 60406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiFilePlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x00079C58 File Offset: 0x00077E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60409, XrefRangeEnd = 60410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _MPTK_Play_b__120_0(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr__MPTK_Play_b__120_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00079CC0 File Offset: 0x00077EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _MPTK_Next_b__126_0(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr__MPTK_Next_b__126_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x00079D28 File Offset: 0x00077F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _MPTK_Previous_b__127_0(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.NativeMethodInfoPtr__MPTK_Previous_b__127_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x00079D90 File Offset: 0x00077F90
		// Note: this type is marked as 'beforefieldinit'.
		static MidiFilePlayer()
		{
			Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiFilePlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr);
			MidiFilePlayer.NativeFieldInfoPtr_midiNameToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "midiNameToPlay");
			MidiFilePlayer.NativeFieldInfoPtr_MPTK_StartPlayAtFirstNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "MPTK_StartPlayAtFirstNote");
			MidiFilePlayer.NativeFieldInfoPtr_ModeStopPlayLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "ModeStopPlayLabel");
			MidiFilePlayer.NativeFieldInfoPtr_MPTK_ModeStopVoice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "MPTK_ModeStopVoice");
			MidiFilePlayer.NativeFieldInfoPtr_midiIndexToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "midiIndexToPlay");
			MidiFilePlayer.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "speed");
			MidiFilePlayer.NativeFieldInfoPtr_durationEditorModeOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "durationEditorModeOnly");
			MidiFilePlayer.NativeFieldInfoPtr_playTimeEditorModeOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "playTimeEditorModeOnly");
			MidiFilePlayer.NativeFieldInfoPtr_MPTK_StatusLastMidiLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "MPTK_StatusLastMidiLoaded");
			MidiFilePlayer.NativeFieldInfoPtr_OnEventNotesMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "OnEventNotesMidi");
			MidiFilePlayer.NativeFieldInfoPtr_OnEventStartPlayMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "OnEventStartPlayMidi");
			MidiFilePlayer.NativeFieldInfoPtr_OnEventEndPlayMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "OnEventEndPlayMidi");
			MidiFilePlayer.NativeFieldInfoPtr_quantization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "quantization");
			MidiFilePlayer.NativeFieldInfoPtr_playOnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "playOnStart");
			MidiFilePlayer.NativeFieldInfoPtr_replayMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "replayMidi");
			MidiFilePlayer.NativeFieldInfoPtr_stopMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "stopMidi");
			MidiFilePlayer.NativeFieldInfoPtr_midiIsPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "midiIsPlaying");
			MidiFilePlayer.NativeFieldInfoPtr_loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "loop");
			MidiFilePlayer.NativeFieldInfoPtr_keepNoteOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "keepNoteOff");
			MidiFilePlayer.NativeFieldInfoPtr_keepEndTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "keepEndTrack");
			MidiFilePlayer.NativeFieldInfoPtr_needDelayToStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "needDelayToStart");
			MidiFilePlayer.NativeFieldInfoPtr_needDelayToStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "needDelayToStop");
			MidiFilePlayer.NativeFieldInfoPtr_timeRampUpSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "timeRampUpSecond");
			MidiFilePlayer.NativeFieldInfoPtr_delayRampUpSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "delayRampUpSecond");
			MidiFilePlayer.NativeFieldInfoPtr_timeRampDnSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "timeRampDnSecond");
			MidiFilePlayer.NativeFieldInfoPtr_delayRampDnSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "delayRampDnSecond");
			MidiFilePlayer.NativeFieldInfoPtr_nextMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "nextMidi");
			MidiFilePlayer.NativeFieldInfoPtr_prevMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "prevMidi");
			MidiFilePlayer.NativeFieldInfoPtr_delayMilliSeconde = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "delayMilliSeconde");
			MidiFilePlayer.NativeFieldInfoPtr_lastMidiTimePlayAS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "lastMidiTimePlayAS");
			MidiFilePlayer.NativeFieldInfoPtr_timeAtStartMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "timeAtStartMidi");
			MidiFilePlayer.NativeFieldInfoPtr_distancePause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "distancePause");
			MidiFilePlayer.NativeFieldInfoPtr_pauseWhenFocusLost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "pauseWhenFocusLost");
			MidiFilePlayer.NativeFieldInfoPtr_MPTK_PauseOnFocusLoss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "MPTK_PauseOnFocusLoss");
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667025);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_MidiName_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667026);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667027);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667028);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PlayOnStart_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667029);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_PlayOnStart_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667030);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Loop_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667031);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Loop_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667032);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Tempo_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667033);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Tempo_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667034);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_SequenceTrackName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667035);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_ProgramName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667036);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TrackInstrumentName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667037);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TextEvent_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667038);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Copyright_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667039);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Speed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667040);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Speed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667041);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Position_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667042);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Position_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667043);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_IsPaused_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667044);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_IsPlaying_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667045);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiLoaded_Public_get_MidiLoad_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667046);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Duration_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667047);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_DurationMS_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667048);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickLast_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667049);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickFirstNote_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667050);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickLastNote_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667051);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PositionFirstNote_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667052);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PositionLastNote_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667053);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TrackCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667054);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_TickCurrent_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667055);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_TickCurrent_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667056);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_LastEventPlayed_Public_get_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667057);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PulseLenght_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667058);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_PlayTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667059);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_RealTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667060);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_KeepNoteOff_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667061);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_KeepNoteOff_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667062);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_KeepEndTrack_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667063);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_KeepEndTrack_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667064);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_Quantization_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667065);
			MidiFilePlayer.NativeMethodInfoPtr_set_MPTK_Quantization_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667066);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_MidiEvents_Public_get_List_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667067);
			MidiFilePlayer.NativeMethodInfoPtr_get_MPTK_DeltaTicksPerQuarterNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667068);
			MidiFilePlayer.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667069);
			MidiFilePlayer.NativeMethodInfoPtr_AwakeMidiFilePlayer_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667070);
			MidiFilePlayer.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667071);
			MidiFilePlayer.NativeMethodInfoPtr_StartMidiFilePlayer_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667072);
			MidiFilePlayer.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667073);
			MidiFilePlayer.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667074);
			MidiFilePlayer.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667075);
			MidiFilePlayer.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667076);
			MidiFilePlayer.NativeMethodInfoPtr_TheadPlayIfReady_Protected_IEnumerator_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667077);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667078);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667079);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_RePlay_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667080);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Pause_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667081);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_UnPause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667082);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Next_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667083);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667084);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_NoteLength_Public_EnumLength_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667085);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Load_Public_MidiLoad_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667086);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667087);
			MidiFilePlayer.NativeMethodInfoPtr_ThreadLegacyPlay_Public_IEnumerator_1_Single_Il2CppStructArray_1_Byte_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667088);
			MidiFilePlayer.NativeMethodInfoPtr_ThreadCorePlay_Public_IEnumerator_1_Single_Il2CppStructArray_1_Byte_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667089);
			MidiFilePlayer.NativeMethodInfoPtr_StartPlaying_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667090);
			MidiFilePlayer.NativeMethodInfoPtr_ThreadInternalMidiPlaying_Protected_IEnumerator_1_Single_String_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667091);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_SearchMidiToPlay_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667092);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_PreLoad_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667093);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_SortEvents_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667094);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_PlayNextOrPrevious_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667095);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_SwitchMidiWithDelay_Public_Void_Int32_String_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667096);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Virtual_New_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667097);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667098);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Play_Public_Void_MidiFileWriter2_Single_Single_Single_Int64_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667099);
			MidiFilePlayer.NativeMethodInfoPtr_MPTK_Stop_Public_Virtual_New_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667100);
			MidiFilePlayer.NativeMethodInfoPtr_StopAndPlayMidi_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667101);
			MidiFilePlayer.NativeMethodInfoPtr_TheadPlayWithDelay_Protected_IEnumerator_1_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667102);
			MidiFilePlayer.NativeMethodInfoPtr_PlayAndPauseMidi_Public_Void_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667103);
			MidiFilePlayer.NativeMethodInfoPtr_ThreadMFWPlay_Protected_IEnumerator_1_Single_MidiFileWriter2_Single_Single_Int64_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667104);
			MidiFilePlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667105);
			MidiFilePlayer.NativeMethodInfoPtr__MPTK_Play_b__120_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667106);
			MidiFilePlayer.NativeMethodInfoPtr__MPTK_Next_b__126_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667107);
			MidiFilePlayer.NativeMethodInfoPtr__MPTK_Previous_b__127_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, 100667108);
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x0007A6F8 File Offset: 0x000788F8
		public MidiFilePlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0007A704 File Offset: 0x00078904
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x0007A72D File Offset: 0x0007892D
		public unsafe string midiNameToPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_midiNameToPlay);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_midiNameToPlay), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x0007A754 File Offset: 0x00078954
		// (set) Token: 0x060014A8 RID: 5288 RVA: 0x0007A77C File Offset: 0x0007897C
		public unsafe bool MPTK_StartPlayAtFirstNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_StartPlayAtFirstNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_StartPlayAtFirstNote)) = value;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0007A7A0 File Offset: 0x000789A0
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x0007A7D4 File Offset: 0x000789D4
		public unsafe Il2CppStringArray ModeStopPlayLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_ModeStopPlayLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_ModeStopPlayLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0007A7FC File Offset: 0x000789FC
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x0007A824 File Offset: 0x00078A24
		public unsafe MidiFilePlayer.ModeStopPlay MPTK_ModeStopVoice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_ModeStopVoice);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_ModeStopVoice)) = value;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x0007A848 File Offset: 0x00078A48
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x0007A870 File Offset: 0x00078A70
		public unsafe int midiIndexToPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_midiIndexToPlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_midiIndexToPlay)) = value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x0007A894 File Offset: 0x00078A94
		// (set) Token: 0x060014B0 RID: 5296 RVA: 0x0007A8BC File Offset: 0x00078ABC
		public unsafe float speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_speed)) = value;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0007A8E0 File Offset: 0x00078AE0
		// (set) Token: 0x060014B2 RID: 5298 RVA: 0x0007A909 File Offset: 0x00078B09
		public unsafe string durationEditorModeOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_durationEditorModeOnly);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_durationEditorModeOnly), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x0007A930 File Offset: 0x00078B30
		// (set) Token: 0x060014B4 RID: 5300 RVA: 0x0007A959 File Offset: 0x00078B59
		public unsafe string playTimeEditorModeOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_playTimeEditorModeOnly);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_playTimeEditorModeOnly), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0007A980 File Offset: 0x00078B80
		// (set) Token: 0x060014B6 RID: 5302 RVA: 0x0007A9A8 File Offset: 0x00078BA8
		public unsafe LoadingStatusMidiEnum MPTK_StatusLastMidiLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_StatusLastMidiLoaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_StatusLastMidiLoaded)) = value;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x0007A9CC File Offset: 0x00078BCC
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x0007AA00 File Offset: 0x00078C00
		public unsafe EventNotesMidiClass OnEventNotesMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_OnEventNotesMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventNotesMidiClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_OnEventNotesMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x0007AA28 File Offset: 0x00078C28
		// (set) Token: 0x060014BA RID: 5306 RVA: 0x0007AA5C File Offset: 0x00078C5C
		public unsafe EventStartMidiClass OnEventStartPlayMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_OnEventStartPlayMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventStartMidiClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_OnEventStartPlayMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x0007AA84 File Offset: 0x00078C84
		// (set) Token: 0x060014BC RID: 5308 RVA: 0x0007AAB8 File Offset: 0x00078CB8
		public unsafe EventEndMidiClass OnEventEndPlayMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_OnEventEndPlayMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventEndMidiClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_OnEventEndPlayMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x0007AAE0 File Offset: 0x00078CE0
		// (set) Token: 0x060014BE RID: 5310 RVA: 0x0007AB08 File Offset: 0x00078D08
		public unsafe int quantization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_quantization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_quantization)) = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x0007AB2C File Offset: 0x00078D2C
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x0007AB54 File Offset: 0x00078D54
		public unsafe bool playOnStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_playOnStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_playOnStart)) = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x0007AB78 File Offset: 0x00078D78
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x0007ABA0 File Offset: 0x00078DA0
		public unsafe bool replayMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_replayMidi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_replayMidi)) = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0007ABC4 File Offset: 0x00078DC4
		// (set) Token: 0x060014C4 RID: 5316 RVA: 0x0007ABEC File Offset: 0x00078DEC
		public unsafe bool stopMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_stopMidi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_stopMidi)) = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x0007AC10 File Offset: 0x00078E10
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x0007AC38 File Offset: 0x00078E38
		public unsafe bool midiIsPlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_midiIsPlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_midiIsPlaying)) = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x0007AC5C File Offset: 0x00078E5C
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x0007AC84 File Offset: 0x00078E84
		public unsafe bool loop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_loop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_loop)) = value;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x0007ACA8 File Offset: 0x00078EA8
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x0007ACD0 File Offset: 0x00078ED0
		public unsafe bool keepNoteOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_keepNoteOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_keepNoteOff)) = value;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x0007ACF4 File Offset: 0x00078EF4
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x0007AD1C File Offset: 0x00078F1C
		public unsafe bool keepEndTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_keepEndTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_keepEndTrack)) = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x0007AD40 File Offset: 0x00078F40
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x0007AD68 File Offset: 0x00078F68
		public unsafe bool needDelayToStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_needDelayToStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_needDelayToStart)) = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x0007AD8C File Offset: 0x00078F8C
		// (set) Token: 0x060014D0 RID: 5328 RVA: 0x0007ADB4 File Offset: 0x00078FB4
		public unsafe bool needDelayToStop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_needDelayToStop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_needDelayToStop)) = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x0007ADD8 File Offset: 0x00078FD8
		// (set) Token: 0x060014D2 RID: 5330 RVA: 0x0007AE00 File Offset: 0x00079000
		public unsafe float timeRampUpSecond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_timeRampUpSecond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_timeRampUpSecond)) = value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x0007AE24 File Offset: 0x00079024
		// (set) Token: 0x060014D4 RID: 5332 RVA: 0x0007AE4C File Offset: 0x0007904C
		public unsafe float delayRampUpSecond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_delayRampUpSecond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_delayRampUpSecond)) = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x0007AE70 File Offset: 0x00079070
		// (set) Token: 0x060014D6 RID: 5334 RVA: 0x0007AE98 File Offset: 0x00079098
		public unsafe float timeRampDnSecond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_timeRampDnSecond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_timeRampDnSecond)) = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x0007AEBC File Offset: 0x000790BC
		// (set) Token: 0x060014D8 RID: 5336 RVA: 0x0007AEE4 File Offset: 0x000790E4
		public unsafe float delayRampDnSecond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_delayRampDnSecond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_delayRampDnSecond)) = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x0007AF08 File Offset: 0x00079108
		// (set) Token: 0x060014DA RID: 5338 RVA: 0x0007AF30 File Offset: 0x00079130
		public unsafe bool nextMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_nextMidi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_nextMidi)) = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x0007AF54 File Offset: 0x00079154
		// (set) Token: 0x060014DC RID: 5340 RVA: 0x0007AF7C File Offset: 0x0007917C
		public unsafe bool prevMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_prevMidi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_prevMidi)) = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x0007AFA0 File Offset: 0x000791A0
		// (set) Token: 0x060014DE RID: 5342 RVA: 0x0007AFC8 File Offset: 0x000791C8
		public unsafe float delayMilliSeconde
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_delayMilliSeconde);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_delayMilliSeconde)) = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x0007AFEC File Offset: 0x000791EC
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x0007B014 File Offset: 0x00079214
		public unsafe double lastMidiTimePlayAS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_lastMidiTimePlayAS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_lastMidiTimePlayAS)) = value;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x0007B038 File Offset: 0x00079238
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x0007B060 File Offset: 0x00079260
		public unsafe double timeAtStartMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_timeAtStartMidi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_timeAtStartMidi)) = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x0007B084 File Offset: 0x00079284
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x0007B0AC File Offset: 0x000792AC
		public unsafe bool distancePause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_distancePause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_distancePause)) = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x0007B0D0 File Offset: 0x000792D0
		// (set) Token: 0x060014E6 RID: 5350 RVA: 0x0007B0F8 File Offset: 0x000792F8
		public unsafe bool pauseWhenFocusLost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_pauseWhenFocusLost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_pauseWhenFocusLost)) = value;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x0007B11C File Offset: 0x0007931C
		// (set) Token: 0x060014E8 RID: 5352 RVA: 0x0007B144 File Offset: 0x00079344
		public unsafe bool MPTK_PauseOnFocusLoss
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_PauseOnFocusLoss);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.NativeFieldInfoPtr_MPTK_PauseOnFocusLoss)) = value;
			}
		}

		// Token: 0x0400118A RID: 4490
		private static readonly IntPtr NativeFieldInfoPtr_midiNameToPlay;

		// Token: 0x0400118B RID: 4491
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_StartPlayAtFirstNote;

		// Token: 0x0400118C RID: 4492
		private static readonly IntPtr NativeFieldInfoPtr_ModeStopPlayLabel;

		// Token: 0x0400118D RID: 4493
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ModeStopVoice;

		// Token: 0x0400118E RID: 4494
		private static readonly IntPtr NativeFieldInfoPtr_midiIndexToPlay;

		// Token: 0x0400118F RID: 4495
		private static readonly IntPtr NativeFieldInfoPtr_speed;

		// Token: 0x04001190 RID: 4496
		private static readonly IntPtr NativeFieldInfoPtr_durationEditorModeOnly;

		// Token: 0x04001191 RID: 4497
		private static readonly IntPtr NativeFieldInfoPtr_playTimeEditorModeOnly;

		// Token: 0x04001192 RID: 4498
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_StatusLastMidiLoaded;

		// Token: 0x04001193 RID: 4499
		private static readonly IntPtr NativeFieldInfoPtr_OnEventNotesMidi;

		// Token: 0x04001194 RID: 4500
		private static readonly IntPtr NativeFieldInfoPtr_OnEventStartPlayMidi;

		// Token: 0x04001195 RID: 4501
		private static readonly IntPtr NativeFieldInfoPtr_OnEventEndPlayMidi;

		// Token: 0x04001196 RID: 4502
		private static readonly IntPtr NativeFieldInfoPtr_quantization;

		// Token: 0x04001197 RID: 4503
		private static readonly IntPtr NativeFieldInfoPtr_playOnStart;

		// Token: 0x04001198 RID: 4504
		private static readonly IntPtr NativeFieldInfoPtr_replayMidi;

		// Token: 0x04001199 RID: 4505
		private static readonly IntPtr NativeFieldInfoPtr_stopMidi;

		// Token: 0x0400119A RID: 4506
		private static readonly IntPtr NativeFieldInfoPtr_midiIsPlaying;

		// Token: 0x0400119B RID: 4507
		private static readonly IntPtr NativeFieldInfoPtr_loop;

		// Token: 0x0400119C RID: 4508
		private static readonly IntPtr NativeFieldInfoPtr_keepNoteOff;

		// Token: 0x0400119D RID: 4509
		private static readonly IntPtr NativeFieldInfoPtr_keepEndTrack;

		// Token: 0x0400119E RID: 4510
		private static readonly IntPtr NativeFieldInfoPtr_needDelayToStart;

		// Token: 0x0400119F RID: 4511
		private static readonly IntPtr NativeFieldInfoPtr_needDelayToStop;

		// Token: 0x040011A0 RID: 4512
		private static readonly IntPtr NativeFieldInfoPtr_timeRampUpSecond;

		// Token: 0x040011A1 RID: 4513
		private static readonly IntPtr NativeFieldInfoPtr_delayRampUpSecond;

		// Token: 0x040011A2 RID: 4514
		private static readonly IntPtr NativeFieldInfoPtr_timeRampDnSecond;

		// Token: 0x040011A3 RID: 4515
		private static readonly IntPtr NativeFieldInfoPtr_delayRampDnSecond;

		// Token: 0x040011A4 RID: 4516
		private static readonly IntPtr NativeFieldInfoPtr_nextMidi;

		// Token: 0x040011A5 RID: 4517
		private static readonly IntPtr NativeFieldInfoPtr_prevMidi;

		// Token: 0x040011A6 RID: 4518
		private static readonly IntPtr NativeFieldInfoPtr_delayMilliSeconde;

		// Token: 0x040011A7 RID: 4519
		private static readonly IntPtr NativeFieldInfoPtr_lastMidiTimePlayAS;

		// Token: 0x040011A8 RID: 4520
		private static readonly IntPtr NativeFieldInfoPtr_timeAtStartMidi;

		// Token: 0x040011A9 RID: 4521
		private static readonly IntPtr NativeFieldInfoPtr_distancePause;

		// Token: 0x040011AA RID: 4522
		private static readonly IntPtr NativeFieldInfoPtr_pauseWhenFocusLost;

		// Token: 0x040011AB RID: 4523
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_PauseOnFocusLoss;

		// Token: 0x040011AC RID: 4524
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiName_Public_Virtual_New_get_String_0;

		// Token: 0x040011AD RID: 4525
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_MidiName_Public_Virtual_New_set_Void_String_0;

		// Token: 0x040011AE RID: 4526
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0;

		// Token: 0x040011AF RID: 4527
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0;

		// Token: 0x040011B0 RID: 4528
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PlayOnStart_Public_get_Boolean_0;

		// Token: 0x040011B1 RID: 4529
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_PlayOnStart_Public_set_Void_Boolean_0;

		// Token: 0x040011B2 RID: 4530
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Loop_Public_get_Boolean_0;

		// Token: 0x040011B3 RID: 4531
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Loop_Public_set_Void_Boolean_0;

		// Token: 0x040011B4 RID: 4532
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Tempo_Public_get_Double_0;

		// Token: 0x040011B5 RID: 4533
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Tempo_Public_set_Void_Double_0;

		// Token: 0x040011B6 RID: 4534
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SequenceTrackName_Public_get_String_0;

		// Token: 0x040011B7 RID: 4535
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ProgramName_Public_get_String_0;

		// Token: 0x040011B8 RID: 4536
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TrackInstrumentName_Public_get_String_0;

		// Token: 0x040011B9 RID: 4537
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TextEvent_Public_get_String_0;

		// Token: 0x040011BA RID: 4538
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Copyright_Public_get_String_0;

		// Token: 0x040011BB RID: 4539
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Speed_Public_get_Single_0;

		// Token: 0x040011BC RID: 4540
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Speed_Public_set_Void_Single_0;

		// Token: 0x040011BD RID: 4541
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Position_Public_get_Double_0;

		// Token: 0x040011BE RID: 4542
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Position_Public_set_Void_Double_0;

		// Token: 0x040011BF RID: 4543
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_IsPaused_Public_get_Boolean_0;

		// Token: 0x040011C0 RID: 4544
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_IsPlaying_Public_get_Boolean_0;

		// Token: 0x040011C1 RID: 4545
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiLoaded_Public_get_MidiLoad_0;

		// Token: 0x040011C2 RID: 4546
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Duration_Public_get_TimeSpan_0;

		// Token: 0x040011C3 RID: 4547
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_DurationMS_Public_get_Single_0;

		// Token: 0x040011C4 RID: 4548
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TickLast_Public_get_Int64_0;

		// Token: 0x040011C5 RID: 4549
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TickFirstNote_Public_get_Int64_0;

		// Token: 0x040011C6 RID: 4550
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TickLastNote_Public_get_Int64_0;

		// Token: 0x040011C7 RID: 4551
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PositionFirstNote_Public_get_Double_0;

		// Token: 0x040011C8 RID: 4552
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PositionLastNote_Public_get_Double_0;

		// Token: 0x040011C9 RID: 4553
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TrackCount_Public_get_Int32_0;

		// Token: 0x040011CA RID: 4554
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TickCurrent_Public_get_Int64_0;

		// Token: 0x040011CB RID: 4555
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_TickCurrent_Public_set_Void_Int64_0;

		// Token: 0x040011CC RID: 4556
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_LastEventPlayed_Public_get_MPTKEvent_0;

		// Token: 0x040011CD RID: 4557
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PulseLenght_Public_get_Double_0;

		// Token: 0x040011CE RID: 4558
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PlayTime_Public_get_TimeSpan_0;

		// Token: 0x040011CF RID: 4559
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_RealTime_Public_get_Double_0;

		// Token: 0x040011D0 RID: 4560
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_KeepNoteOff_Public_get_Boolean_0;

		// Token: 0x040011D1 RID: 4561
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_KeepNoteOff_Public_set_Void_Boolean_0;

		// Token: 0x040011D2 RID: 4562
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_KeepEndTrack_Public_get_Boolean_0;

		// Token: 0x040011D3 RID: 4563
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_KeepEndTrack_Public_set_Void_Boolean_0;

		// Token: 0x040011D4 RID: 4564
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Quantization_Public_get_Int32_0;

		// Token: 0x040011D5 RID: 4565
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Quantization_Public_set_Void_Int32_0;

		// Token: 0x040011D6 RID: 4566
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiEvents_Public_get_List_1_MPTKEvent_0;

		// Token: 0x040011D7 RID: 4567
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_DeltaTicksPerQuarterNote_Public_get_Int32_0;

		// Token: 0x040011D8 RID: 4568
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040011D9 RID: 4569
		private static readonly IntPtr NativeMethodInfoPtr_AwakeMidiFilePlayer_Protected_Void_0;

		// Token: 0x040011DA RID: 4570
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040011DB RID: 4571
		private static readonly IntPtr NativeMethodInfoPtr_StartMidiFilePlayer_Protected_Void_0;

		// Token: 0x040011DC RID: 4572
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x040011DD RID: 4573
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

		// Token: 0x040011DE RID: 4574
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0;

		// Token: 0x040011DF RID: 4575
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0;

		// Token: 0x040011E0 RID: 4576
		private static readonly IntPtr NativeMethodInfoPtr_TheadPlayIfReady_Protected_IEnumerator_1_Single_0;

		// Token: 0x040011E1 RID: 4577
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Play_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x040011E2 RID: 4578
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Stop_Public_Void_0;

		// Token: 0x040011E3 RID: 4579
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_RePlay_Public_Void_0;

		// Token: 0x040011E4 RID: 4580
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Pause_Public_Void_Single_0;

		// Token: 0x040011E5 RID: 4581
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_UnPause_Public_Void_0;

		// Token: 0x040011E6 RID: 4582
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Next_Public_Void_0;

		// Token: 0x040011E7 RID: 4583
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Previous_Public_Void_0;

		// Token: 0x040011E8 RID: 4584
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_NoteLength_Public_EnumLength_MPTKEvent_0;

		// Token: 0x040011E9 RID: 4585
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_MidiLoad_0;

		// Token: 0x040011EA RID: 4586
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0;

		// Token: 0x040011EB RID: 4587
		private static readonly IntPtr NativeMethodInfoPtr_ThreadLegacyPlay_Public_IEnumerator_1_Single_Il2CppStructArray_1_Byte_Single_Single_Boolean_0;

		// Token: 0x040011EC RID: 4588
		private static readonly IntPtr NativeMethodInfoPtr_ThreadCorePlay_Public_IEnumerator_1_Single_Il2CppStructArray_1_Byte_Single_Single_Boolean_0;

		// Token: 0x040011ED RID: 4589
		private static readonly IntPtr NativeMethodInfoPtr_StartPlaying_Protected_Void_0;

		// Token: 0x040011EE RID: 4590
		private static readonly IntPtr NativeMethodInfoPtr_ThreadInternalMidiPlaying_Protected_IEnumerator_1_Single_String_Single_Single_0;

		// Token: 0x040011EF RID: 4591
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SearchMidiToPlay_Public_Boolean_String_0;

		// Token: 0x040011F0 RID: 4592
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PreLoad_Public_Boolean_String_0;

		// Token: 0x040011F1 RID: 4593
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SortEvents_Public_Void_0;

		// Token: 0x040011F2 RID: 4594
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayNextOrPrevious_Public_Void_Int32_0;

		// Token: 0x040011F3 RID: 4595
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SwitchMidiWithDelay_Public_Void_Int32_String_Single_Single_Single_0;

		// Token: 0x040011F4 RID: 4596
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Play_Public_Virtual_New_Void_Single_Single_0;

		// Token: 0x040011F5 RID: 4597
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Play_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040011F6 RID: 4598
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Play_Public_Void_MidiFileWriter2_Single_Single_Single_Int64_Int64_Boolean_0;

		// Token: 0x040011F7 RID: 4599
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Stop_Public_Virtual_New_Void_Single_Single_0;

		// Token: 0x040011F8 RID: 4600
		private static readonly IntPtr NativeMethodInfoPtr_StopAndPlayMidi_Public_Void_Int32_String_0;

		// Token: 0x040011F9 RID: 4601
		private static readonly IntPtr NativeMethodInfoPtr_TheadPlayWithDelay_Protected_IEnumerator_1_Single_Single_Single_0;

		// Token: 0x040011FA RID: 4602
		private static readonly IntPtr NativeMethodInfoPtr_PlayAndPauseMidi_Public_Void_Int32_String_Int32_0;

		// Token: 0x040011FB RID: 4603
		private static readonly IntPtr NativeMethodInfoPtr_ThreadMFWPlay_Protected_IEnumerator_1_Single_MidiFileWriter2_Single_Single_Int64_Int64_Boolean_0;

		// Token: 0x040011FC RID: 4604
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040011FD RID: 4605
		private static readonly IntPtr NativeMethodInfoPtr__MPTK_Play_b__120_0_Private_Boolean_String_0;

		// Token: 0x040011FE RID: 4606
		private static readonly IntPtr NativeMethodInfoPtr__MPTK_Next_b__126_0_Private_Boolean_String_0;

		// Token: 0x040011FF RID: 4607
		private static readonly IntPtr NativeMethodInfoPtr__MPTK_Previous_b__127_0_Private_Boolean_String_0;

		// Token: 0x02000078 RID: 120
		public enum ModeStopPlay
		{
			// Token: 0x04001201 RID: 4609
			StopNoWaiting,
			// Token: 0x04001202 RID: 4610
			StopWhenAllVoicesReleased,
			// Token: 0x04001203 RID: 4611
			StopWhenAllVoicesEnded
		}

		// Token: 0x02000079 RID: 121
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<TheadPlayIfReady>d__119")]
		public sealed class _TheadPlayIfReady_d__119 : Object
		{
			// Token: 0x060014E9 RID: 5353 RVA: 0x0007B168 File Offset: 0x00079368
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TheadPlayIfReady_d__119(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014EA RID: 5354 RVA: 0x0007B1C8 File Offset: 0x000793C8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014EB RID: 5355 RVA: 0x0007B20C File Offset: 0x0007940C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59212, XrefRangeEnd = 59214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000328 RID: 808
			// (get) Token: 0x060014EC RID: 5356 RVA: 0x0007B25C File Offset: 0x0007945C
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060014ED RID: 5357 RVA: 0x0007B2AC File Offset: 0x000794AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59214, XrefRangeEnd = 59220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000329 RID: 809
			// (get) Token: 0x060014EE RID: 5358 RVA: 0x0007B2F0 File Offset: 0x000794F0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59220, XrefRangeEnd = 59223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060014EF RID: 5359 RVA: 0x0007B348 File Offset: 0x00079548
			// Note: this type is marked as 'beforefieldinit'.
			static _TheadPlayIfReady_d__119()
			{
				Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<TheadPlayIfReady>d__119");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr);
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, "<>1__state");
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, "<>2__current");
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, "<>4__this");
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, 100667109);
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, 100667110);
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, 100667111);
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, 100667112);
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, 100667113);
				MidiFilePlayer._TheadPlayIfReady_d__119.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayIfReady_d__119>.NativeClassPtr, 100667114);
			}

			// Token: 0x060014F0 RID: 5360 RVA: 0x00003C40 File Offset: 0x00001E40
			public _TheadPlayIfReady_d__119(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000325 RID: 805
			// (get) Token: 0x060014F1 RID: 5361 RVA: 0x0007B428 File Offset: 0x00079628
			// (set) Token: 0x060014F2 RID: 5362 RVA: 0x0007B450 File Offset: 0x00079650
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000326 RID: 806
			// (get) Token: 0x060014F3 RID: 5363 RVA: 0x0007B474 File Offset: 0x00079674
			// (set) Token: 0x060014F4 RID: 5364 RVA: 0x0007B49C File Offset: 0x0007969C
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000327 RID: 807
			// (get) Token: 0x060014F5 RID: 5365 RVA: 0x0007B4C0 File Offset: 0x000796C0
			// (set) Token: 0x060014F6 RID: 5366 RVA: 0x0007B4F4 File Offset: 0x000796F4
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayIfReady_d__119.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001204 RID: 4612
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04001205 RID: 4613
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04001206 RID: 4614
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x04001207 RID: 4615
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001208 RID: 4616
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001209 RID: 4617
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400120A RID: 4618
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x0400120B RID: 4619
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400120C RID: 4620
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200007A RID: 122
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<ThreadLegacyPlay>d__131")]
		public sealed class _ThreadLegacyPlay_d__131 : Object
		{
			// Token: 0x060014F7 RID: 5367 RVA: 0x0007B51C File Offset: 0x0007971C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadLegacyPlay_d__131(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014F8 RID: 5368 RVA: 0x0007B57C File Offset: 0x0007977C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014F9 RID: 5369 RVA: 0x0007B5C0 File Offset: 0x000797C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59223, XrefRangeEnd = 59415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x060014FA RID: 5370 RVA: 0x0007B610 File Offset: 0x00079810
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060014FB RID: 5371 RVA: 0x0007B660 File Offset: 0x00079860
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59415, XrefRangeEnd = 59421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x060014FC RID: 5372 RVA: 0x0007B6A4 File Offset: 0x000798A4
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59421, XrefRangeEnd = 59424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060014FD RID: 5373 RVA: 0x0007B6FC File Offset: 0x000798FC
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadLegacyPlay_d__131()
			{
				Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<ThreadLegacyPlay>d__131");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr);
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "<>1__state");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "<>2__current");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "<>4__this");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_alreadyLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "alreadyLoaded");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_midiBytesToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "midiBytesToPlay");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_fromPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "fromPosition");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__deltaTime_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "<deltaTime>5__2");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__first_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "<first>5__3");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__currentMidiName_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, "<currentMidiName>5__4");
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, 100667115);
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, 100667116);
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, 100667117);
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, 100667118);
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, 100667119);
				MidiFilePlayer._ThreadLegacyPlay_d__131.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadLegacyPlay_d__131>.NativeClassPtr, 100667120);
			}

			// Token: 0x060014FE RID: 5374 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadLegacyPlay_d__131(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700032A RID: 810
			// (get) Token: 0x060014FF RID: 5375 RVA: 0x0007B854 File Offset: 0x00079A54
			// (set) Token: 0x06001500 RID: 5376 RVA: 0x0007B87C File Offset: 0x00079A7C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700032B RID: 811
			// (get) Token: 0x06001501 RID: 5377 RVA: 0x0007B8A0 File Offset: 0x00079AA0
			// (set) Token: 0x06001502 RID: 5378 RVA: 0x0007B8C8 File Offset: 0x00079AC8
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x06001503 RID: 5379 RVA: 0x0007B8EC File Offset: 0x00079AEC
			// (set) Token: 0x06001504 RID: 5380 RVA: 0x0007B920 File Offset: 0x00079B20
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700032D RID: 813
			// (get) Token: 0x06001505 RID: 5381 RVA: 0x0007B948 File Offset: 0x00079B48
			// (set) Token: 0x06001506 RID: 5382 RVA: 0x0007B970 File Offset: 0x00079B70
			public unsafe bool alreadyLoaded
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_alreadyLoaded);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_alreadyLoaded)) = value;
				}
			}

			// Token: 0x1700032E RID: 814
			// (get) Token: 0x06001507 RID: 5383 RVA: 0x0007B994 File Offset: 0x00079B94
			// (set) Token: 0x06001508 RID: 5384 RVA: 0x0007B9C8 File Offset: 0x00079BC8
			public unsafe Il2CppStructArray<byte> midiBytesToPlay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_midiBytesToPlay);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_midiBytesToPlay), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700032F RID: 815
			// (get) Token: 0x06001509 RID: 5385 RVA: 0x0007B9F0 File Offset: 0x00079BF0
			// (set) Token: 0x0600150A RID: 5386 RVA: 0x0007BA18 File Offset: 0x00079C18
			public unsafe float fromPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_fromPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr_fromPosition)) = value;
				}
			}

			// Token: 0x17000330 RID: 816
			// (get) Token: 0x0600150B RID: 5387 RVA: 0x0007BA3C File Offset: 0x00079C3C
			// (set) Token: 0x0600150C RID: 5388 RVA: 0x0007BA64 File Offset: 0x00079C64
			public unsafe double _deltaTime_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__deltaTime_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__deltaTime_5__2)) = value;
				}
			}

			// Token: 0x17000331 RID: 817
			// (get) Token: 0x0600150D RID: 5389 RVA: 0x0007BA88 File Offset: 0x00079C88
			// (set) Token: 0x0600150E RID: 5390 RVA: 0x0007BAB0 File Offset: 0x00079CB0
			public unsafe bool _first_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__first_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__first_5__3)) = value;
				}
			}

			// Token: 0x17000332 RID: 818
			// (get) Token: 0x0600150F RID: 5391 RVA: 0x0007BAD4 File Offset: 0x00079CD4
			// (set) Token: 0x06001510 RID: 5392 RVA: 0x0007BAFD File Offset: 0x00079CFD
			public unsafe string _currentMidiName_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__currentMidiName_5__4);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadLegacyPlay_d__131.NativeFieldInfoPtr__currentMidiName_5__4), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400120D RID: 4621
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400120E RID: 4622
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x0400120F RID: 4623
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x04001210 RID: 4624
			private static readonly IntPtr NativeFieldInfoPtr_alreadyLoaded;

			// Token: 0x04001211 RID: 4625
			private static readonly IntPtr NativeFieldInfoPtr_midiBytesToPlay;

			// Token: 0x04001212 RID: 4626
			private static readonly IntPtr NativeFieldInfoPtr_fromPosition;

			// Token: 0x04001213 RID: 4627
			private static readonly IntPtr NativeFieldInfoPtr__deltaTime_5__2;

			// Token: 0x04001214 RID: 4628
			private static readonly IntPtr NativeFieldInfoPtr__first_5__3;

			// Token: 0x04001215 RID: 4629
			private static readonly IntPtr NativeFieldInfoPtr__currentMidiName_5__4;

			// Token: 0x04001216 RID: 4630
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001217 RID: 4631
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001218 RID: 4632
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001219 RID: 4633
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x0400121A RID: 4634
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400121B RID: 4635
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200007B RID: 123
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<ThreadCorePlay>d__132")]
		public sealed class _ThreadCorePlay_d__132 : Object
		{
			// Token: 0x06001511 RID: 5393 RVA: 0x0007BB24 File Offset: 0x00079D24
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadCorePlay_d__132(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001512 RID: 5394 RVA: 0x0007BB84 File Offset: 0x00079D84
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001513 RID: 5395 RVA: 0x0007BBC8 File Offset: 0x00079DC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59424, XrefRangeEnd = 59465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06001514 RID: 5396 RVA: 0x0007BC18 File Offset: 0x00079E18
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001515 RID: 5397 RVA: 0x0007BC68 File Offset: 0x00079E68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59465, XrefRangeEnd = 59471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700033D RID: 829
			// (get) Token: 0x06001516 RID: 5398 RVA: 0x0007BCAC File Offset: 0x00079EAC
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59471, XrefRangeEnd = 59474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001517 RID: 5399 RVA: 0x0007BD04 File Offset: 0x00079F04
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadCorePlay_d__132()
			{
				Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<ThreadCorePlay>d__132");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr);
				MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, "<>1__state");
				MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, "<>2__current");
				MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, "<>4__this");
				MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_alreadyLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, "alreadyLoaded");
				MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_midiBytesToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, "midiBytesToPlay");
				MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_fromPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, "fromPosition");
				MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_toPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, "toPosition");
				MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, 100667121);
				MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, 100667122);
				MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, 100667123);
				MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, 100667124);
				MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, 100667125);
				MidiFilePlayer._ThreadCorePlay_d__132.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadCorePlay_d__132>.NativeClassPtr, 100667126);
			}

			// Token: 0x06001518 RID: 5400 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadCorePlay_d__132(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000335 RID: 821
			// (get) Token: 0x06001519 RID: 5401 RVA: 0x0007BE34 File Offset: 0x0007A034
			// (set) Token: 0x0600151A RID: 5402 RVA: 0x0007BE5C File Offset: 0x0007A05C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000336 RID: 822
			// (get) Token: 0x0600151B RID: 5403 RVA: 0x0007BE80 File Offset: 0x0007A080
			// (set) Token: 0x0600151C RID: 5404 RVA: 0x0007BEA8 File Offset: 0x0007A0A8
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000337 RID: 823
			// (get) Token: 0x0600151D RID: 5405 RVA: 0x0007BECC File Offset: 0x0007A0CC
			// (set) Token: 0x0600151E RID: 5406 RVA: 0x0007BF00 File Offset: 0x0007A100
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000338 RID: 824
			// (get) Token: 0x0600151F RID: 5407 RVA: 0x0007BF28 File Offset: 0x0007A128
			// (set) Token: 0x06001520 RID: 5408 RVA: 0x0007BF50 File Offset: 0x0007A150
			public unsafe bool alreadyLoaded
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_alreadyLoaded);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_alreadyLoaded)) = value;
				}
			}

			// Token: 0x17000339 RID: 825
			// (get) Token: 0x06001521 RID: 5409 RVA: 0x0007BF74 File Offset: 0x0007A174
			// (set) Token: 0x06001522 RID: 5410 RVA: 0x0007BFA8 File Offset: 0x0007A1A8
			public unsafe Il2CppStructArray<byte> midiBytesToPlay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_midiBytesToPlay);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_midiBytesToPlay), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700033A RID: 826
			// (get) Token: 0x06001523 RID: 5411 RVA: 0x0007BFD0 File Offset: 0x0007A1D0
			// (set) Token: 0x06001524 RID: 5412 RVA: 0x0007BFF8 File Offset: 0x0007A1F8
			public unsafe float fromPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_fromPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_fromPosition)) = value;
				}
			}

			// Token: 0x1700033B RID: 827
			// (get) Token: 0x06001525 RID: 5413 RVA: 0x0007C01C File Offset: 0x0007A21C
			// (set) Token: 0x06001526 RID: 5414 RVA: 0x0007C044 File Offset: 0x0007A244
			public unsafe float toPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_toPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadCorePlay_d__132.NativeFieldInfoPtr_toPosition)) = value;
				}
			}

			// Token: 0x0400121C RID: 4636
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400121D RID: 4637
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x0400121E RID: 4638
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x0400121F RID: 4639
			private static readonly IntPtr NativeFieldInfoPtr_alreadyLoaded;

			// Token: 0x04001220 RID: 4640
			private static readonly IntPtr NativeFieldInfoPtr_midiBytesToPlay;

			// Token: 0x04001221 RID: 4641
			private static readonly IntPtr NativeFieldInfoPtr_fromPosition;

			// Token: 0x04001222 RID: 4642
			private static readonly IntPtr NativeFieldInfoPtr_toPosition;

			// Token: 0x04001223 RID: 4643
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001224 RID: 4644
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001225 RID: 4645
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001226 RID: 4646
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04001227 RID: 4647
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001228 RID: 4648
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200007C RID: 124
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<ThreadInternalMidiPlaying>d__134")]
		public sealed class _ThreadInternalMidiPlaying_d__134 : Object
		{
			// Token: 0x06001527 RID: 5415 RVA: 0x0007C068 File Offset: 0x0007A268
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadInternalMidiPlaying_d__134(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001528 RID: 5416 RVA: 0x0007C0C8 File Offset: 0x0007A2C8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001529 RID: 5417 RVA: 0x0007C10C File Offset: 0x0007A30C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59474, XrefRangeEnd = 59550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000343 RID: 835
			// (get) Token: 0x0600152A RID: 5418 RVA: 0x0007C15C File Offset: 0x0007A35C
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600152B RID: 5419 RVA: 0x0007C1AC File Offset: 0x0007A3AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59550, XrefRangeEnd = 59556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000344 RID: 836
			// (get) Token: 0x0600152C RID: 5420 RVA: 0x0007C1F0 File Offset: 0x0007A3F0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59556, XrefRangeEnd = 59559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600152D RID: 5421 RVA: 0x0007C248 File Offset: 0x0007A448
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadInternalMidiPlaying_d__134()
			{
				Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<ThreadInternalMidiPlaying>d__134");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr);
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, "<>1__state");
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, "<>2__current");
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, "<>4__this");
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_fromPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, "fromPosition");
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_currentMidiName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, "currentMidiName");
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, 100667127);
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, 100667128);
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, 100667129);
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, 100667130);
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, 100667131);
				MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadInternalMidiPlaying_d__134>.NativeClassPtr, 100667132);
			}

			// Token: 0x0600152E RID: 5422 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadInternalMidiPlaying_d__134(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x0600152F RID: 5423 RVA: 0x0007C350 File Offset: 0x0007A550
			// (set) Token: 0x06001530 RID: 5424 RVA: 0x0007C378 File Offset: 0x0007A578
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700033F RID: 831
			// (get) Token: 0x06001531 RID: 5425 RVA: 0x0007C39C File Offset: 0x0007A59C
			// (set) Token: 0x06001532 RID: 5426 RVA: 0x0007C3C4 File Offset: 0x0007A5C4
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000340 RID: 832
			// (get) Token: 0x06001533 RID: 5427 RVA: 0x0007C3E8 File Offset: 0x0007A5E8
			// (set) Token: 0x06001534 RID: 5428 RVA: 0x0007C41C File Offset: 0x0007A61C
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000341 RID: 833
			// (get) Token: 0x06001535 RID: 5429 RVA: 0x0007C444 File Offset: 0x0007A644
			// (set) Token: 0x06001536 RID: 5430 RVA: 0x0007C46C File Offset: 0x0007A66C
			public unsafe float fromPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_fromPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_fromPosition)) = value;
				}
			}

			// Token: 0x17000342 RID: 834
			// (get) Token: 0x06001537 RID: 5431 RVA: 0x0007C490 File Offset: 0x0007A690
			// (set) Token: 0x06001538 RID: 5432 RVA: 0x0007C4B9 File Offset: 0x0007A6B9
			public unsafe string currentMidiName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_currentMidiName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadInternalMidiPlaying_d__134.NativeFieldInfoPtr_currentMidiName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001229 RID: 4649
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400122A RID: 4650
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x0400122B RID: 4651
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x0400122C RID: 4652
			private static readonly IntPtr NativeFieldInfoPtr_fromPosition;

			// Token: 0x0400122D RID: 4653
			private static readonly IntPtr NativeFieldInfoPtr_currentMidiName;

			// Token: 0x0400122E RID: 4654
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400122F RID: 4655
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001230 RID: 4656
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001231 RID: 4657
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04001232 RID: 4658
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001233 RID: 4659
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200007D RID: 125
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<>c__DisplayClass135_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaUnique : Object
		{
			// Token: 0x06001539 RID: 5433 RVA: 0x0007C4E0 File Offset: 0x0007A6E0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600153A RID: 5434 RVA: 0x0007C52C File Offset: 0x0007A72C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59559, XrefRangeEnd = 59561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MPTK_SearchMidiToPlay_b__0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__MPTK_SearchMidiToPlay_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600153B RID: 5435 RVA: 0x0007C594 File Offset: 0x0007A794
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaUnique()
			{
				Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<>c__DisplayClass135_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, "name");
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100667133);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__MPTK_SearchMidiToPlay_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100667134);
			}

			// Token: 0x0600153C RID: 5436 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedStnaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000345 RID: 837
			// (get) Token: 0x0600153D RID: 5437 RVA: 0x0007C5FC File Offset: 0x0007A7FC
			// (set) Token: 0x0600153E RID: 5438 RVA: 0x0007C625 File Offset: 0x0007A825
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001234 RID: 4660
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04001235 RID: 4661
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001236 RID: 4662
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_SearchMidiToPlay_b__0_Internal_Boolean_String_0;
		}

		// Token: 0x0200007E RID: 126
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique : Object
		{
			// Token: 0x0600153F RID: 5439 RVA: 0x0007C64C File Offset: 0x0007A84C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001540 RID: 5440 RVA: 0x0007C698 File Offset: 0x0007A898
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59561, XrefRangeEnd = 59563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _MPTK_SortEvents_b__137_0(MPTKEvent e1, MPTKEvent e2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeMethodInfoPtr__MPTK_SortEvents_b__137_0_Internal_Int32_MPTKEvent_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001541 RID: 5441 RVA: 0x0007C718 File Offset: 0x0007A918
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique()
			{
				Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>.NativeClassPtr);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>.NativeClassPtr, "<>9");
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeFieldInfoPtr___9__137_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>.NativeClassPtr, "<>9__137_0");
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>.NativeClassPtr, 100667136);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeMethodInfoPtr__MPTK_SortEvents_b__137_0_Internal_Int32_MPTKEvent_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>.NativeClassPtr, 100667137);
			}

			// Token: 0x06001542 RID: 5442 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000346 RID: 838
			// (get) Token: 0x06001543 RID: 5443 RVA: 0x0007C794 File Offset: 0x0007A994
			// (set) Token: 0x06001544 RID: 5444 RVA: 0x0007C7BF File Offset: 0x0007A9BF
			public unsafe static MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000347 RID: 839
			// (get) Token: 0x06001545 RID: 5445 RVA: 0x0007C7D4 File Offset: 0x0007A9D4
			// (set) Token: 0x06001546 RID: 5446 RVA: 0x0007C7FF File Offset: 0x0007A9FF
			public unsafe static Comparison<MPTKEvent> __9__137_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeFieldInfoPtr___9__137_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<MPTKEvent>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedObCo1MPUnique.NativeFieldInfoPtr___9__137_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001237 RID: 4663
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001238 RID: 4664
			private static readonly IntPtr NativeFieldInfoPtr___9__137_0;

			// Token: 0x04001239 RID: 4665
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400123A RID: 4666
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_SortEvents_b__137_0_Internal_Int32_MPTKEvent_MPTKEvent_0;
		}

		// Token: 0x0200007F RID: 127
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<>c__DisplayClass140_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0 : Object
		{
			// Token: 0x06001547 RID: 5447 RVA: 0x0007C814 File Offset: 0x0007AA14
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001548 RID: 5448 RVA: 0x0007C860 File Offset: 0x0007AA60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59563, XrefRangeEnd = 59565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MPTK_Play_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeMethodInfoPtr__MPTK_Play_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001549 RID: 5449 RVA: 0x0007C8A4 File Offset: 0x0007AAA4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0()
			{
				Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<>c__DisplayClass140_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0>.NativeClassPtr);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0>.NativeClassPtr, "<>4__this");
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeFieldInfoPtr_delayRampUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0>.NativeClassPtr, "delayRampUp");
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0>.NativeClassPtr, 100667138);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeMethodInfoPtr__MPTK_Play_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0>.NativeClassPtr, 100667139);
			}

			// Token: 0x0600154A RID: 5450 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000348 RID: 840
			// (get) Token: 0x0600154B RID: 5451 RVA: 0x0007C920 File Offset: 0x0007AB20
			// (set) Token: 0x0600154C RID: 5452 RVA: 0x0007C954 File Offset: 0x0007AB54
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000349 RID: 841
			// (get) Token: 0x0600154D RID: 5453 RVA: 0x0007C97C File Offset: 0x0007AB7C
			// (set) Token: 0x0600154E RID: 5454 RVA: 0x0007C9A4 File Offset: 0x0007ABA4
			public unsafe float delayRampUp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeFieldInfoPtr_delayRampUp);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo0.NativeFieldInfoPtr_delayRampUp)) = value;
				}
			}

			// Token: 0x0400123B RID: 4667
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x0400123C RID: 4668
			private static readonly IntPtr NativeFieldInfoPtr_delayRampUp;

			// Token: 0x0400123D RID: 4669
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400123E RID: 4670
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_Play_b__0_Internal_Void_0;
		}

		// Token: 0x02000080 RID: 128
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<>c__DisplayClass143_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1 : Object
		{
			// Token: 0x0600154F RID: 5455 RVA: 0x0007C9C8 File Offset: 0x0007ABC8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001550 RID: 5456 RVA: 0x0007CA14 File Offset: 0x0007AC14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59565, XrefRangeEnd = 59566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MPTK_Stop_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeMethodInfoPtr__MPTK_Stop_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001551 RID: 5457 RVA: 0x0007CA58 File Offset: 0x0007AC58
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1()
			{
				Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<>c__DisplayClass143_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1>.NativeClassPtr);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1>.NativeClassPtr, "<>4__this");
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeFieldInfoPtr_delayRampDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1>.NativeClassPtr, "delayRampDown");
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1>.NativeClassPtr, 100667140);
				MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeMethodInfoPtr__MPTK_Stop_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1>.NativeClassPtr, 100667141);
			}

			// Token: 0x06001552 RID: 5458 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700034A RID: 842
			// (get) Token: 0x06001553 RID: 5459 RVA: 0x0007CAD4 File Offset: 0x0007ACD4
			// (set) Token: 0x06001554 RID: 5460 RVA: 0x0007CB08 File Offset: 0x0007AD08
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700034B RID: 843
			// (get) Token: 0x06001555 RID: 5461 RVA: 0x0007CB30 File Offset: 0x0007AD30
			// (set) Token: 0x06001556 RID: 5462 RVA: 0x0007CB58 File Offset: 0x0007AD58
			public unsafe float delayRampDown
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeFieldInfoPtr_delayRampDown);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer.ObjectCompilerGeneratedNPrivateSealedMiSideVoVo1.NativeFieldInfoPtr_delayRampDown)) = value;
				}
			}

			// Token: 0x0400123F RID: 4671
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x04001240 RID: 4672
			private static readonly IntPtr NativeFieldInfoPtr_delayRampDown;

			// Token: 0x04001241 RID: 4673
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001242 RID: 4674
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_Stop_b__0_Internal_Void_0;
		}

		// Token: 0x02000081 RID: 129
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<TheadPlayWithDelay>d__145")]
		public sealed class _TheadPlayWithDelay_d__145 : Object
		{
			// Token: 0x06001557 RID: 5463 RVA: 0x0007CB7C File Offset: 0x0007AD7C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TheadPlayWithDelay_d__145(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001558 RID: 5464 RVA: 0x0007CBDC File Offset: 0x0007ADDC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001559 RID: 5465 RVA: 0x0007CC20 File Offset: 0x0007AE20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59566, XrefRangeEnd = 59570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000351 RID: 849
			// (get) Token: 0x0600155A RID: 5466 RVA: 0x0007CC70 File Offset: 0x0007AE70
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600155B RID: 5467 RVA: 0x0007CCC0 File Offset: 0x0007AEC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59570, XrefRangeEnd = 59576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000352 RID: 850
			// (get) Token: 0x0600155C RID: 5468 RVA: 0x0007CD04 File Offset: 0x0007AF04
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59576, XrefRangeEnd = 59579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600155D RID: 5469 RVA: 0x0007CD5C File Offset: 0x0007AF5C
			// Note: this type is marked as 'beforefieldinit'.
			static _TheadPlayWithDelay_d__145()
			{
				Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<TheadPlayWithDelay>d__145");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr);
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, "<>1__state");
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, "<>2__current");
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_delayToStopMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, "delayToStopMillisecond");
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, "<>4__this");
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_delayToStartMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, "delayToStartMillisecond");
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, 100667142);
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, 100667143);
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, 100667144);
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, 100667145);
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, 100667146);
				MidiFilePlayer._TheadPlayWithDelay_d__145.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._TheadPlayWithDelay_d__145>.NativeClassPtr, 100667147);
			}

			// Token: 0x0600155E RID: 5470 RVA: 0x00003C40 File Offset: 0x00001E40
			public _TheadPlayWithDelay_d__145(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700034C RID: 844
			// (get) Token: 0x0600155F RID: 5471 RVA: 0x0007CE64 File Offset: 0x0007B064
			// (set) Token: 0x06001560 RID: 5472 RVA: 0x0007CE8C File Offset: 0x0007B08C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700034D RID: 845
			// (get) Token: 0x06001561 RID: 5473 RVA: 0x0007CEB0 File Offset: 0x0007B0B0
			// (set) Token: 0x06001562 RID: 5474 RVA: 0x0007CED8 File Offset: 0x0007B0D8
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x1700034E RID: 846
			// (get) Token: 0x06001563 RID: 5475 RVA: 0x0007CEFC File Offset: 0x0007B0FC
			// (set) Token: 0x06001564 RID: 5476 RVA: 0x0007CF24 File Offset: 0x0007B124
			public unsafe float delayToStopMillisecond
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_delayToStopMillisecond);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_delayToStopMillisecond)) = value;
				}
			}

			// Token: 0x1700034F RID: 847
			// (get) Token: 0x06001565 RID: 5477 RVA: 0x0007CF48 File Offset: 0x0007B148
			// (set) Token: 0x06001566 RID: 5478 RVA: 0x0007CF7C File Offset: 0x0007B17C
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000350 RID: 848
			// (get) Token: 0x06001567 RID: 5479 RVA: 0x0007CFA4 File Offset: 0x0007B1A4
			// (set) Token: 0x06001568 RID: 5480 RVA: 0x0007CFCC File Offset: 0x0007B1CC
			public unsafe float delayToStartMillisecond
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_delayToStartMillisecond);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._TheadPlayWithDelay_d__145.NativeFieldInfoPtr_delayToStartMillisecond)) = value;
				}
			}

			// Token: 0x04001243 RID: 4675
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04001244 RID: 4676
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04001245 RID: 4677
			private static readonly IntPtr NativeFieldInfoPtr_delayToStopMillisecond;

			// Token: 0x04001246 RID: 4678
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x04001247 RID: 4679
			private static readonly IntPtr NativeFieldInfoPtr_delayToStartMillisecond;

			// Token: 0x04001248 RID: 4680
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001249 RID: 4681
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400124A RID: 4682
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400124B RID: 4683
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x0400124C RID: 4684
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400124D RID: 4685
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000082 RID: 130
		[ObfuscatedName("MidiPlayerTK.MidiFilePlayer/<ThreadMFWPlay>d__147")]
		public sealed class _ThreadMFWPlay_d__147 : Object
		{
			// Token: 0x06001569 RID: 5481 RVA: 0x0007CFF0 File Offset: 0x0007B1F0
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadMFWPlay_d__147(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600156A RID: 5482 RVA: 0x0007D050 File Offset: 0x0007B250
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600156B RID: 5483 RVA: 0x0007D094 File Offset: 0x0007B294
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59579, XrefRangeEnd = 59603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700035C RID: 860
			// (get) Token: 0x0600156C RID: 5484 RVA: 0x0007D0E4 File Offset: 0x0007B2E4
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600156D RID: 5485 RVA: 0x0007D134 File Offset: 0x0007B334
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59603, XrefRangeEnd = 59609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700035D RID: 861
			// (get) Token: 0x0600156E RID: 5486 RVA: 0x0007D178 File Offset: 0x0007B378
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59609, XrefRangeEnd = 59612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600156F RID: 5487 RVA: 0x0007D1D0 File Offset: 0x0007B3D0
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadMFWPlay_d__147()
			{
				Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFilePlayer>.NativeClassPtr, "<ThreadMFWPlay>d__147");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr);
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "<>1__state");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "<>2__current");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "<>4__this");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_mfw2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "mfw2");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_timePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "timePosition");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_fromTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "fromTick");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_toTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "toTick");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_fromPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "fromPosition");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_toPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, "toPosition");
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, 100667148);
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, 100667149);
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, 100667150);
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, 100667151);
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, 100667152);
				MidiFilePlayer._ThreadMFWPlay_d__147.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFilePlayer._ThreadMFWPlay_d__147>.NativeClassPtr, 100667153);
			}

			// Token: 0x06001570 RID: 5488 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadMFWPlay_d__147(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000353 RID: 851
			// (get) Token: 0x06001571 RID: 5489 RVA: 0x0007D328 File Offset: 0x0007B528
			// (set) Token: 0x06001572 RID: 5490 RVA: 0x0007D350 File Offset: 0x0007B550
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000354 RID: 852
			// (get) Token: 0x06001573 RID: 5491 RVA: 0x0007D374 File Offset: 0x0007B574
			// (set) Token: 0x06001574 RID: 5492 RVA: 0x0007D39C File Offset: 0x0007B59C
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000355 RID: 853
			// (get) Token: 0x06001575 RID: 5493 RVA: 0x0007D3C0 File Offset: 0x0007B5C0
			// (set) Token: 0x06001576 RID: 5494 RVA: 0x0007D3F4 File Offset: 0x0007B5F4
			public unsafe MidiFilePlayer field_Public_MidiFilePlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_field_Public_MidiFilePlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000356 RID: 854
			// (get) Token: 0x06001577 RID: 5495 RVA: 0x0007D41C File Offset: 0x0007B61C
			// (set) Token: 0x06001578 RID: 5496 RVA: 0x0007D450 File Offset: 0x0007B650
			public unsafe MidiFileWriter2 mfw2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_mfw2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFileWriter2>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_mfw2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000357 RID: 855
			// (get) Token: 0x06001579 RID: 5497 RVA: 0x0007D478 File Offset: 0x0007B678
			// (set) Token: 0x0600157A RID: 5498 RVA: 0x0007D4A0 File Offset: 0x0007B6A0
			public unsafe bool timePosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_timePosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_timePosition)) = value;
				}
			}

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x0600157B RID: 5499 RVA: 0x0007D4C4 File Offset: 0x0007B6C4
			// (set) Token: 0x0600157C RID: 5500 RVA: 0x0007D4EC File Offset: 0x0007B6EC
			public unsafe long fromTick
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_fromTick);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_fromTick)) = value;
				}
			}

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x0600157D RID: 5501 RVA: 0x0007D510 File Offset: 0x0007B710
			// (set) Token: 0x0600157E RID: 5502 RVA: 0x0007D538 File Offset: 0x0007B738
			public unsafe long toTick
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_toTick);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_toTick)) = value;
				}
			}

			// Token: 0x1700035A RID: 858
			// (get) Token: 0x0600157F RID: 5503 RVA: 0x0007D55C File Offset: 0x0007B75C
			// (set) Token: 0x06001580 RID: 5504 RVA: 0x0007D584 File Offset: 0x0007B784
			public unsafe float fromPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_fromPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_fromPosition)) = value;
				}
			}

			// Token: 0x1700035B RID: 859
			// (get) Token: 0x06001581 RID: 5505 RVA: 0x0007D5A8 File Offset: 0x0007B7A8
			// (set) Token: 0x06001582 RID: 5506 RVA: 0x0007D5D0 File Offset: 0x0007B7D0
			public unsafe float toPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_toPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFilePlayer._ThreadMFWPlay_d__147.NativeFieldInfoPtr_toPosition)) = value;
				}
			}

			// Token: 0x0400124E RID: 4686
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400124F RID: 4687
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04001250 RID: 4688
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiFilePlayer_0;

			// Token: 0x04001251 RID: 4689
			private static readonly IntPtr NativeFieldInfoPtr_mfw2;

			// Token: 0x04001252 RID: 4690
			private static readonly IntPtr NativeFieldInfoPtr_timePosition;

			// Token: 0x04001253 RID: 4691
			private static readonly IntPtr NativeFieldInfoPtr_fromTick;

			// Token: 0x04001254 RID: 4692
			private static readonly IntPtr NativeFieldInfoPtr_toTick;

			// Token: 0x04001255 RID: 4693
			private static readonly IntPtr NativeFieldInfoPtr_fromPosition;

			// Token: 0x04001256 RID: 4694
			private static readonly IntPtr NativeFieldInfoPtr_toPosition;

			// Token: 0x04001257 RID: 4695
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001258 RID: 4696
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001259 RID: 4697
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400125A RID: 4698
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x0400125B RID: 4699
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400125C RID: 4700
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
