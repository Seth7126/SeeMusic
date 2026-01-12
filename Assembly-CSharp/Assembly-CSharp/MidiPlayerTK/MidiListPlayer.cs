using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	// Token: 0x02000070 RID: 112
	public class MidiListPlayer : MonoBehaviour
	{
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060013A4 RID: 5028 RVA: 0x0007481C File Offset: 0x00072A1C
		// (set) Token: 0x060013A5 RID: 5029 RVA: 0x0007486C File Offset: 0x00072A6C
		public unsafe float MPTK_Volume
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Volume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57883, XrefRangeEnd = 57887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_set_MPTK_Volume_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x000748C0 File Offset: 0x00072AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57887, XrefRangeEnd = 57890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVolume(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_SetVolume_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x00074914 File Offset: 0x00072B14
		// (set) Token: 0x060013A8 RID: 5032 RVA: 0x00074964 File Offset: 0x00072B64
		public unsafe int MPTK_PlayIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_PlayIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 57986, RefRangeEnd = 57991, XrefRangeStart = 57890, XrefRangeEnd = 57986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_set_MPTK_PlayIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x000749B8 File Offset: 0x00072BB8
		public unsafe MidiListPlayer.MidiListPlayerStatus GetFirstAvailable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_GetFirstAvailable_Private_get_MidiListPlayerStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr3) : null;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x00074A10 File Offset: 0x00072C10
		public unsafe MidiListPlayer.MidiListPlayerStatus MPTK_GetPlaying
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetPlaying_Public_get_MidiListPlayerStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr3) : null;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x00074A68 File Offset: 0x00072C68
		public unsafe MidiListPlayer.MidiListPlayerStatus MPTK_GetStarting
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetStarting_Public_get_MidiListPlayerStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr3) : null;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x00074AC0 File Offset: 0x00072CC0
		public unsafe MidiListPlayer.MidiListPlayerStatus MPTK_GetEnding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetEnding_Public_get_MidiListPlayerStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr3) : null;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x00074B18 File Offset: 0x00072D18
		public unsafe MidiListPlayer.MidiListPlayerStatus MPTK_GetPausing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetPausing_Public_get_MidiListPlayerStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr3) : null;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x00074B70 File Offset: 0x00072D70
		// (set) Token: 0x060013AF RID: 5039 RVA: 0x00074BC0 File Offset: 0x00072DC0
		public unsafe bool MPTK_PlayOnStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_PlayOnStart_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_set_MPTK_PlayOnStart_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060013B0 RID: 5040 RVA: 0x00074C14 File Offset: 0x00072E14
		// (set) Token: 0x060013B1 RID: 5041 RVA: 0x00074C64 File Offset: 0x00072E64
		public unsafe bool MPTK_Loop
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Loop_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_set_MPTK_Loop_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x00074CB8 File Offset: 0x00072EB8
		// (set) Token: 0x060013B3 RID: 5043 RVA: 0x00074D08 File Offset: 0x00072F08
		public unsafe double MPTK_Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Position_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57991, XrefRangeEnd = 57992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_set_MPTK_Position_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x00074D5C File Offset: 0x00072F5C
		public unsafe long MPTK_TickLast
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_TickLast_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x00074DAC File Offset: 0x00072FAC
		// (set) Token: 0x060013B6 RID: 5046 RVA: 0x00074DFC File Offset: 0x00072FFC
		public unsafe long MPTK_TickCurrent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_TickCurrent_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57992, XrefRangeEnd = 57993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_set_MPTK_TickCurrent_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x00074E50 File Offset: 0x00073050
		public unsafe TimeSpan MPTK_Duration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57993, XrefRangeEnd = 57998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Duration_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x00074EA0 File Offset: 0x000730A0
		public unsafe bool MPTK_IsPaused
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_IsPaused_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x00074EF0 File Offset: 0x000730F0
		public unsafe bool MPTK_IsPlaying
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_get_MPTK_IsPlaying_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00074F40 File Offset: 0x00073140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57998, XrefRangeEnd = 58050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x00074F84 File Offset: 0x00073184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58050, XrefRangeEnd = 58059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EventStartPlayMidi(string midiname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(midiname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_EventStartPlayMidi_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x00074FE0 File Offset: 0x000731E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58059, XrefRangeEnd = 58068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EventEndPlayMidi(string midiname, EventEndMidiEnum reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(midiname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_EventEndPlayMidi_Public_Void_String_EventEndMidiEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0007504C File Offset: 0x0007324C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58068, XrefRangeEnd = 58098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00075090 File Offset: 0x00073290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58098, XrefRangeEnd = 58114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x000750D4 File Offset: 0x000732D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58114, XrefRangeEnd = 58122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_NewList()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_NewList_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x00075118 File Offset: 0x00073318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58122, XrefRangeEnd = 58151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddMidi(string name, float start = 0f, float end = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_AddMidi_Public_Void_String_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x00075198 File Offset: 0x00073398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58151, XrefRangeEnd = 58197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ChangeMidi(string name, int indexList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_ChangeMidi_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00075204 File Offset: 0x00073404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58197, XrefRangeEnd = 58216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_RemoveMidi(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_RemoveMidi_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x00075260 File Offset: 0x00073460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58216, XrefRangeEnd = 58222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_RemoveMidiAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_RemoveMidiAt_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x000752B4 File Offset: 0x000734B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58222, XrefRangeEnd = 58226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiListPlayer.MPTK_MidiPlayItem MPTK_GetAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_GetAt_Public_MPTK_MidiPlayItem_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MPTK_MidiPlayItem>(intPtr3) : null;
			}
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0007531C File Offset: 0x0007351C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 58240, RefRangeEnd = 58242, XrefRangeStart = 58226, XrefRangeEnd = 58240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ReIndexMidi()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_ReIndexMidi_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00075360 File Offset: 0x00073560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58242, XrefRangeEnd = 58267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x000753A4 File Offset: 0x000735A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58267, XrefRangeEnd = 58273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x000753E8 File Offset: 0x000735E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58273, XrefRangeEnd = 58278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_RePlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_RePlay_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0007542C File Offset: 0x0007362C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58278, XrefRangeEnd = 58284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00075470 File Offset: 0x00073670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58284, XrefRangeEnd = 58291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_UnPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_UnPause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x000754B4 File Offset: 0x000736B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 58302, RefRangeEnd = 58303, XrefRangeStart = 58291, XrefRangeEnd = 58302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_Next_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x000754F8 File Offset: 0x000736F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58303, XrefRangeEnd = 58314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x0007553C File Offset: 0x0007373C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58314, XrefRangeEnd = 58315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiListPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00075588 File Offset: 0x00073788
		// Note: this type is marked as 'beforefieldinit'.
		static MidiListPlayer()
		{
			Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiListPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr);
			MidiListPlayer.NativeFieldInfoPtr_showDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "showDefault");
			MidiListPlayer.NativeFieldInfoPtr_volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "volume");
			MidiListPlayer.NativeFieldInfoPtr_indexlabFormatMidiTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "indexlabFormatMidiTime");
			MidiListPlayer.NativeFieldInfoPtr_MPTK_PlayList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "MPTK_PlayList");
			MidiListPlayer.NativeFieldInfoPtr_OnEventStartPlayMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "OnEventStartPlayMidi");
			MidiListPlayer.NativeFieldInfoPtr_OnEventEndPlayMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "OnEventEndPlayMidi");
			MidiListPlayer.NativeFieldInfoPtr_MPTK_MidiFilePlayer_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "MPTK_MidiFilePlayer_1");
			MidiListPlayer.NativeFieldInfoPtr_MPTK_MidiFilePlayer_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "MPTK_MidiFilePlayer_2");
			MidiListPlayer.NativeFieldInfoPtr_MPTK_OverlayTimeMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "MPTK_OverlayTimeMS");
			MidiListPlayer.NativeFieldInfoPtr_playOnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "playOnStart");
			MidiListPlayer.NativeFieldInfoPtr_loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "loop");
			MidiListPlayer.NativeFieldInfoPtr_playIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "playIndex");
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Volume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666924);
			MidiListPlayer.NativeMethodInfoPtr_set_MPTK_Volume_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666925);
			MidiListPlayer.NativeMethodInfoPtr_SetVolume_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666926);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_PlayIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666927);
			MidiListPlayer.NativeMethodInfoPtr_set_MPTK_PlayIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666928);
			MidiListPlayer.NativeMethodInfoPtr_get_GetFirstAvailable_Private_get_MidiListPlayerStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666929);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetPlaying_Public_get_MidiListPlayerStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666930);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetStarting_Public_get_MidiListPlayerStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666931);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetEnding_Public_get_MidiListPlayerStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666932);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_GetPausing_Public_get_MidiListPlayerStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666933);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_PlayOnStart_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666934);
			MidiListPlayer.NativeMethodInfoPtr_set_MPTK_PlayOnStart_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666935);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Loop_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666936);
			MidiListPlayer.NativeMethodInfoPtr_set_MPTK_Loop_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666937);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Position_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666938);
			MidiListPlayer.NativeMethodInfoPtr_set_MPTK_Position_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666939);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_TickLast_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666940);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_TickCurrent_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666941);
			MidiListPlayer.NativeMethodInfoPtr_set_MPTK_TickCurrent_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666942);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_Duration_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666943);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_IsPaused_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666944);
			MidiListPlayer.NativeMethodInfoPtr_get_MPTK_IsPlaying_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666945);
			MidiListPlayer.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666946);
			MidiListPlayer.NativeMethodInfoPtr_EventStartPlayMidi_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666947);
			MidiListPlayer.NativeMethodInfoPtr_EventEndPlayMidi_Public_Void_String_EventEndMidiEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666948);
			MidiListPlayer.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666949);
			MidiListPlayer.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666950);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_NewList_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666951);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_AddMidi_Public_Void_String_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666952);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_ChangeMidi_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666953);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_RemoveMidi_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666954);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_RemoveMidiAt_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666955);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_GetAt_Public_MPTK_MidiPlayItem_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666956);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_ReIndexMidi_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666957);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666958);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666959);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_RePlay_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666960);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666961);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_UnPause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666962);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_Next_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666963);
			MidiListPlayer.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666964);
			MidiListPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, 100666965);
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x000057FC File Offset: 0x000039FC
		public MidiListPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x000759F0 File Offset: 0x00073BF0
		// (set) Token: 0x060013D1 RID: 5073 RVA: 0x00075A18 File Offset: 0x00073C18
		public unsafe bool showDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_showDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_showDefault)) = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x00075A3C File Offset: 0x00073C3C
		// (set) Token: 0x060013D3 RID: 5075 RVA: 0x00075A64 File Offset: 0x00073C64
		public unsafe float volume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_volume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_volume)) = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x00075A88 File Offset: 0x00073C88
		// (set) Token: 0x060013D5 RID: 5077 RVA: 0x00075AB0 File Offset: 0x00073CB0
		public unsafe int indexlabFormatMidiTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_indexlabFormatMidiTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_indexlabFormatMidiTime)) = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00075AD4 File Offset: 0x00073CD4
		// (set) Token: 0x060013D7 RID: 5079 RVA: 0x00075B08 File Offset: 0x00073D08
		public unsafe List<MidiListPlayer.MPTK_MidiPlayItem> MPTK_PlayList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_PlayList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiListPlayer.MPTK_MidiPlayItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_PlayList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x00075B30 File Offset: 0x00073D30
		// (set) Token: 0x060013D9 RID: 5081 RVA: 0x00075B64 File Offset: 0x00073D64
		public unsafe EventStartMidiClass OnEventStartPlayMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_OnEventStartPlayMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventStartMidiClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_OnEventStartPlayMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x00075B8C File Offset: 0x00073D8C
		// (set) Token: 0x060013DB RID: 5083 RVA: 0x00075BC0 File Offset: 0x00073DC0
		public unsafe EventEndMidiClass OnEventEndPlayMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_OnEventEndPlayMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventEndMidiClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_OnEventEndPlayMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x00075BE8 File Offset: 0x00073DE8
		// (set) Token: 0x060013DD RID: 5085 RVA: 0x00075C1C File Offset: 0x00073E1C
		public unsafe MidiListPlayer.MidiListPlayerStatus MPTK_MidiFilePlayer_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_MidiFilePlayer_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_MidiFilePlayer_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x00075C44 File Offset: 0x00073E44
		// (set) Token: 0x060013DF RID: 5087 RVA: 0x00075C78 File Offset: 0x00073E78
		public unsafe MidiListPlayer.MidiListPlayerStatus MPTK_MidiFilePlayer_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_MidiFilePlayer_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_MidiFilePlayer_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x00075CA0 File Offset: 0x00073EA0
		// (set) Token: 0x060013E1 RID: 5089 RVA: 0x00075CC8 File Offset: 0x00073EC8
		public unsafe float MPTK_OverlayTimeMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_OverlayTimeMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_MPTK_OverlayTimeMS)) = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x00075CEC File Offset: 0x00073EEC
		// (set) Token: 0x060013E3 RID: 5091 RVA: 0x00075D14 File Offset: 0x00073F14
		public unsafe bool playOnStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_playOnStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_playOnStart)) = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x00075D38 File Offset: 0x00073F38
		// (set) Token: 0x060013E5 RID: 5093 RVA: 0x00075D60 File Offset: 0x00073F60
		public unsafe bool loop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_loop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_loop)) = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x00075D84 File Offset: 0x00073F84
		// (set) Token: 0x060013E7 RID: 5095 RVA: 0x00075DAC File Offset: 0x00073FAC
		public unsafe int playIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_playIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.NativeFieldInfoPtr_playIndex)) = value;
			}
		}

		// Token: 0x04001103 RID: 4355
		private static readonly IntPtr NativeFieldInfoPtr_showDefault;

		// Token: 0x04001104 RID: 4356
		private static readonly IntPtr NativeFieldInfoPtr_volume;

		// Token: 0x04001105 RID: 4357
		private static readonly IntPtr NativeFieldInfoPtr_indexlabFormatMidiTime;

		// Token: 0x04001106 RID: 4358
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_PlayList;

		// Token: 0x04001107 RID: 4359
		private static readonly IntPtr NativeFieldInfoPtr_OnEventStartPlayMidi;

		// Token: 0x04001108 RID: 4360
		private static readonly IntPtr NativeFieldInfoPtr_OnEventEndPlayMidi;

		// Token: 0x04001109 RID: 4361
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiFilePlayer_1;

		// Token: 0x0400110A RID: 4362
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiFilePlayer_2;

		// Token: 0x0400110B RID: 4363
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_OverlayTimeMS;

		// Token: 0x0400110C RID: 4364
		private static readonly IntPtr NativeFieldInfoPtr_playOnStart;

		// Token: 0x0400110D RID: 4365
		private static readonly IntPtr NativeFieldInfoPtr_loop;

		// Token: 0x0400110E RID: 4366
		private static readonly IntPtr NativeFieldInfoPtr_playIndex;

		// Token: 0x0400110F RID: 4367
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Volume_Public_get_Single_0;

		// Token: 0x04001110 RID: 4368
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Volume_Public_set_Void_Single_0;

		// Token: 0x04001111 RID: 4369
		private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Private_Void_Single_0;

		// Token: 0x04001112 RID: 4370
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PlayIndex_Public_get_Int32_0;

		// Token: 0x04001113 RID: 4371
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_PlayIndex_Public_set_Void_Int32_0;

		// Token: 0x04001114 RID: 4372
		private static readonly IntPtr NativeMethodInfoPtr_get_GetFirstAvailable_Private_get_MidiListPlayerStatus_0;

		// Token: 0x04001115 RID: 4373
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_GetPlaying_Public_get_MidiListPlayerStatus_0;

		// Token: 0x04001116 RID: 4374
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_GetStarting_Public_get_MidiListPlayerStatus_0;

		// Token: 0x04001117 RID: 4375
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_GetEnding_Public_get_MidiListPlayerStatus_0;

		// Token: 0x04001118 RID: 4376
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_GetPausing_Public_get_MidiListPlayerStatus_0;

		// Token: 0x04001119 RID: 4377
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PlayOnStart_Public_get_Boolean_0;

		// Token: 0x0400111A RID: 4378
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_PlayOnStart_Public_set_Void_Boolean_0;

		// Token: 0x0400111B RID: 4379
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Loop_Public_get_Boolean_0;

		// Token: 0x0400111C RID: 4380
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Loop_Public_set_Void_Boolean_0;

		// Token: 0x0400111D RID: 4381
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Position_Public_get_Double_0;

		// Token: 0x0400111E RID: 4382
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Position_Public_set_Void_Double_0;

		// Token: 0x0400111F RID: 4383
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TickLast_Public_get_Int64_0;

		// Token: 0x04001120 RID: 4384
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TickCurrent_Public_get_Int64_0;

		// Token: 0x04001121 RID: 4385
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_TickCurrent_Public_set_Void_Int64_0;

		// Token: 0x04001122 RID: 4386
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Duration_Public_get_TimeSpan_0;

		// Token: 0x04001123 RID: 4387
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_IsPaused_Public_get_Boolean_0;

		// Token: 0x04001124 RID: 4388
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_IsPlaying_Public_get_Boolean_0;

		// Token: 0x04001125 RID: 4389
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04001126 RID: 4390
		private static readonly IntPtr NativeMethodInfoPtr_EventStartPlayMidi_Public_Void_String_0;

		// Token: 0x04001127 RID: 4391
		private static readonly IntPtr NativeMethodInfoPtr_EventEndPlayMidi_Public_Void_String_EventEndMidiEnum_0;

		// Token: 0x04001128 RID: 4392
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04001129 RID: 4393
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x0400112A RID: 4394
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_NewList_Public_Void_0;

		// Token: 0x0400112B RID: 4395
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddMidi_Public_Void_String_Single_Single_0;

		// Token: 0x0400112C RID: 4396
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChangeMidi_Public_Void_String_Int32_0;

		// Token: 0x0400112D RID: 4397
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_RemoveMidi_Public_Void_String_0;

		// Token: 0x0400112E RID: 4398
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_RemoveMidiAt_Public_Void_Int32_0;

		// Token: 0x0400112F RID: 4399
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_GetAt_Public_MPTK_MidiPlayItem_Int32_0;

		// Token: 0x04001130 RID: 4400
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ReIndexMidi_Public_Void_0;

		// Token: 0x04001131 RID: 4401
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Play_Public_Void_0;

		// Token: 0x04001132 RID: 4402
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Stop_Public_Void_0;

		// Token: 0x04001133 RID: 4403
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_RePlay_Public_Void_0;

		// Token: 0x04001134 RID: 4404
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Pause_Public_Void_0;

		// Token: 0x04001135 RID: 4405
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_UnPause_Public_Void_0;

		// Token: 0x04001136 RID: 4406
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Next_Public_Void_0;

		// Token: 0x04001137 RID: 4407
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Previous_Public_Void_0;

		// Token: 0x04001138 RID: 4408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000071 RID: 113
		[Serializable]
		public class MPTK_MidiPlayItem : global::Il2CppSystem.Object
		{
			// Token: 0x060013E8 RID: 5096 RVA: 0x00075DD0 File Offset: 0x00073FD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57825, XrefRangeEnd = 57866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiListPlayer.MPTK_MidiPlayItem.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060013E9 RID: 5097 RVA: 0x00075E28 File Offset: 0x00074028
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MPTK_MidiPlayItem()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.MPTK_MidiPlayItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013EA RID: 5098 RVA: 0x00075E74 File Offset: 0x00074074
			// Note: this type is marked as 'beforefieldinit'.
			static MPTK_MidiPlayItem()
			{
				Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "MPTK_MidiPlayItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr);
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_MidiName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "MidiName");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_UIAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "UIAction");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_Selected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "Selected");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "Index");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_StartFrom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "StartFrom");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_EndFrom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "EndFrom");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_LastTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "LastTick");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_RealDurationMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "RealDurationMs");
				MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_TickLengthMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, "TickLengthMs");
				MidiListPlayer.MPTK_MidiPlayItem.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, 100666966);
				MidiListPlayer.MPTK_MidiPlayItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.MPTK_MidiPlayItem>.NativeClassPtr, 100666967);
			}

			// Token: 0x060013EB RID: 5099 RVA: 0x00003C40 File Offset: 0x00001E40
			public MPTK_MidiPlayItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x060013EC RID: 5100 RVA: 0x00075F7C File Offset: 0x0007417C
			// (set) Token: 0x060013ED RID: 5101 RVA: 0x00075FA5 File Offset: 0x000741A5
			public unsafe string MidiName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_MidiName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_MidiName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x060013EE RID: 5102 RVA: 0x00075FCC File Offset: 0x000741CC
			// (set) Token: 0x060013EF RID: 5103 RVA: 0x00075FF4 File Offset: 0x000741F4
			public unsafe bool UIAction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_UIAction);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_UIAction)) = value;
				}
			}

			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x060013F0 RID: 5104 RVA: 0x00076018 File Offset: 0x00074218
			// (set) Token: 0x060013F1 RID: 5105 RVA: 0x00076040 File Offset: 0x00074240
			public unsafe bool Selected
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_Selected);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_Selected)) = value;
				}
			}

			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x060013F2 RID: 5106 RVA: 0x00076064 File Offset: 0x00074264
			// (set) Token: 0x060013F3 RID: 5107 RVA: 0x0007608C File Offset: 0x0007428C
			public unsafe int Index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_Index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_Index)) = value;
				}
			}

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x060013F4 RID: 5108 RVA: 0x000760B0 File Offset: 0x000742B0
			// (set) Token: 0x060013F5 RID: 5109 RVA: 0x000760D8 File Offset: 0x000742D8
			public unsafe float StartFrom
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_StartFrom);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_StartFrom)) = value;
				}
			}

			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x060013F6 RID: 5110 RVA: 0x000760FC File Offset: 0x000742FC
			// (set) Token: 0x060013F7 RID: 5111 RVA: 0x00076124 File Offset: 0x00074324
			public unsafe float EndFrom
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_EndFrom);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_EndFrom)) = value;
				}
			}

			// Token: 0x170002D7 RID: 727
			// (get) Token: 0x060013F8 RID: 5112 RVA: 0x00076148 File Offset: 0x00074348
			// (set) Token: 0x060013F9 RID: 5113 RVA: 0x00076170 File Offset: 0x00074370
			public unsafe long LastTick
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_LastTick);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_LastTick)) = value;
				}
			}

			// Token: 0x170002D8 RID: 728
			// (get) Token: 0x060013FA RID: 5114 RVA: 0x00076194 File Offset: 0x00074394
			// (set) Token: 0x060013FB RID: 5115 RVA: 0x000761BC File Offset: 0x000743BC
			public unsafe float RealDurationMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_RealDurationMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_RealDurationMs)) = value;
				}
			}

			// Token: 0x170002D9 RID: 729
			// (get) Token: 0x060013FC RID: 5116 RVA: 0x000761E0 File Offset: 0x000743E0
			// (set) Token: 0x060013FD RID: 5117 RVA: 0x00076208 File Offset: 0x00074408
			public unsafe double TickLengthMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_TickLengthMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MPTK_MidiPlayItem.NativeFieldInfoPtr_TickLengthMs)) = value;
				}
			}

			// Token: 0x04001139 RID: 4409
			private static readonly IntPtr NativeFieldInfoPtr_MidiName;

			// Token: 0x0400113A RID: 4410
			private static readonly IntPtr NativeFieldInfoPtr_UIAction;

			// Token: 0x0400113B RID: 4411
			private static readonly IntPtr NativeFieldInfoPtr_Selected;

			// Token: 0x0400113C RID: 4412
			private static readonly IntPtr NativeFieldInfoPtr_Index;

			// Token: 0x0400113D RID: 4413
			private static readonly IntPtr NativeFieldInfoPtr_StartFrom;

			// Token: 0x0400113E RID: 4414
			private static readonly IntPtr NativeFieldInfoPtr_EndFrom;

			// Token: 0x0400113F RID: 4415
			private static readonly IntPtr NativeFieldInfoPtr_LastTick;

			// Token: 0x04001140 RID: 4416
			private static readonly IntPtr NativeFieldInfoPtr_RealDurationMs;

			// Token: 0x04001141 RID: 4417
			private static readonly IntPtr NativeFieldInfoPtr_TickLengthMs;

			// Token: 0x04001142 RID: 4418
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x04001143 RID: 4419
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000072 RID: 114
		public enum enStatusPlayer
		{
			// Token: 0x04001145 RID: 4421
			Starting,
			// Token: 0x04001146 RID: 4422
			Playing,
			// Token: 0x04001147 RID: 4423
			Ending,
			// Token: 0x04001148 RID: 4424
			Stopped
		}

		// Token: 0x02000073 RID: 115
		[Serializable]
		public class MidiListPlayerStatus : global::Il2CppSystem.Object
		{
			// Token: 0x060013FE RID: 5118 RVA: 0x0007622C File Offset: 0x0007442C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57866, XrefRangeEnd = 57867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MidiListPlayerStatus()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.MidiListPlayerStatus.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013FF RID: 5119 RVA: 0x00076278 File Offset: 0x00074478
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 57872, RefRangeEnd = 57881, XrefRangeStart = 57867, XrefRangeEnd = 57872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateVolume()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.MidiListPlayerStatus.NativeMethodInfoPtr_UpdateVolume_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001400 RID: 5120 RVA: 0x000762BC File Offset: 0x000744BC
			// Note: this type is marked as 'beforefieldinit'.
			static MidiListPlayerStatus()
			{
				Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "MidiListPlayerStatus");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr);
				MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_MPTK_MidiFilePlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr, "MPTK_MidiFilePlayer");
				MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_StatusPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr, "StatusPlayer");
				MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_EndAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr, "EndAt");
				MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_Volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr, "Volume");
				MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_PctVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr, "PctVolume");
				MidiListPlayer.MidiListPlayerStatus.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr, 100666968);
				MidiListPlayer.MidiListPlayerStatus.NativeMethodInfoPtr_UpdateVolume_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.MidiListPlayerStatus>.NativeClassPtr, 100666969);
			}

			// Token: 0x06001401 RID: 5121 RVA: 0x00003C40 File Offset: 0x00001E40
			public MidiListPlayerStatus(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002DA RID: 730
			// (get) Token: 0x06001402 RID: 5122 RVA: 0x00076374 File Offset: 0x00074574
			// (set) Token: 0x06001403 RID: 5123 RVA: 0x000763A8 File Offset: 0x000745A8
			public unsafe MidiFilePlayer MPTK_MidiFilePlayer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_MPTK_MidiFilePlayer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFilePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_MPTK_MidiFilePlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002DB RID: 731
			// (get) Token: 0x06001404 RID: 5124 RVA: 0x000763D0 File Offset: 0x000745D0
			// (set) Token: 0x06001405 RID: 5125 RVA: 0x000763F8 File Offset: 0x000745F8
			public unsafe MidiListPlayer.enStatusPlayer StatusPlayer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_StatusPlayer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_StatusPlayer)) = value;
				}
			}

			// Token: 0x170002DC RID: 732
			// (get) Token: 0x06001406 RID: 5126 RVA: 0x0007641C File Offset: 0x0007461C
			// (set) Token: 0x06001407 RID: 5127 RVA: 0x00076444 File Offset: 0x00074644
			public unsafe float EndAt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_EndAt);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_EndAt)) = value;
				}
			}

			// Token: 0x170002DD RID: 733
			// (get) Token: 0x06001408 RID: 5128 RVA: 0x00076468 File Offset: 0x00074668
			// (set) Token: 0x06001409 RID: 5129 RVA: 0x00076490 File Offset: 0x00074690
			public unsafe float Volume
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_Volume);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_Volume)) = value;
				}
			}

			// Token: 0x170002DE RID: 734
			// (get) Token: 0x0600140A RID: 5130 RVA: 0x000764B4 File Offset: 0x000746B4
			// (set) Token: 0x0600140B RID: 5131 RVA: 0x000764DC File Offset: 0x000746DC
			public unsafe float PctVolume
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_PctVolume);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.MidiListPlayerStatus.NativeFieldInfoPtr_PctVolume)) = value;
				}
			}

			// Token: 0x04001149 RID: 4425
			private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiFilePlayer;

			// Token: 0x0400114A RID: 4426
			private static readonly IntPtr NativeFieldInfoPtr_StatusPlayer;

			// Token: 0x0400114B RID: 4427
			private static readonly IntPtr NativeFieldInfoPtr_EndAt;

			// Token: 0x0400114C RID: 4428
			private static readonly IntPtr NativeFieldInfoPtr_Volume;

			// Token: 0x0400114D RID: 4429
			private static readonly IntPtr NativeFieldInfoPtr_PctVolume;

			// Token: 0x0400114E RID: 4430
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400114F RID: 4431
			private static readonly IntPtr NativeMethodInfoPtr_UpdateVolume_Public_Void_0;
		}

		// Token: 0x02000074 RID: 116
		[ObfuscatedName("MidiPlayerTK.MidiListPlayer/<>c__DisplayClass13_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMimpUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600140C RID: 5132 RVA: 0x00076500 File Offset: 0x00074700
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMimpUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600140D RID: 5133 RVA: 0x0007654C File Offset: 0x0007474C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57881, XrefRangeEnd = 57883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _set_MPTK_PlayIndex_b__0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique.NativeMethodInfoPtr__set_MPTK_PlayIndex_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600140E RID: 5134 RVA: 0x000765B4 File Offset: 0x000747B4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMimpUnique()
			{
				Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique>.NativeClassPtr);
				MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique.NativeFieldInfoPtr_mps1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique>.NativeClassPtr, "mps1");
				MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique>.NativeClassPtr, 100666970);
				MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique.NativeMethodInfoPtr__set_MPTK_PlayIndex_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique>.NativeClassPtr, 100666971);
			}

			// Token: 0x0600140F RID: 5135 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedMimpUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002DF RID: 735
			// (get) Token: 0x06001410 RID: 5136 RVA: 0x0007661C File Offset: 0x0007481C
			// (set) Token: 0x06001411 RID: 5137 RVA: 0x00076650 File Offset: 0x00074850
			public unsafe MidiListPlayer.MidiListPlayerStatus mps1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique.NativeFieldInfoPtr_mps1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiListPlayer.MidiListPlayerStatus>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedMimpUnique.NativeFieldInfoPtr_mps1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001150 RID: 4432
			private static readonly IntPtr NativeFieldInfoPtr_mps1;

			// Token: 0x04001151 RID: 4433
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001152 RID: 4434
			private static readonly IntPtr NativeMethodInfoPtr__set_MPTK_PlayIndex_b__0_Internal_Boolean_String_0;
		}

		// Token: 0x02000075 RID: 117
		[ObfuscatedName("MidiPlayerTK.MidiListPlayer/<>c__DisplayClass60_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06001412 RID: 5138 RVA: 0x00076678 File Offset: 0x00074878
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001413 RID: 5139 RVA: 0x000766C4 File Offset: 0x000748C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MPTK_RemoveMidi_b__0(MidiListPlayer.MPTK_MidiPlayItem s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__MPTK_RemoveMidi_b__0_Internal_Boolean_MPTK_MidiPlayItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001414 RID: 5140 RVA: 0x0007672C File Offset: 0x0007492C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaUnique()
			{
				Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiListPlayer>.NativeClassPtr, "<>c__DisplayClass60_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr);
				MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, "name");
				MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100666972);
				MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__MPTK_RemoveMidi_b__0_Internal_Boolean_MPTK_MidiPlayItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100666973);
			}

			// Token: 0x06001415 RID: 5141 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedStnaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002E0 RID: 736
			// (get) Token: 0x06001416 RID: 5142 RVA: 0x00076794 File Offset: 0x00074994
			// (set) Token: 0x06001417 RID: 5143 RVA: 0x000767BD File Offset: 0x000749BD
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiListPlayer.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001153 RID: 4435
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04001154 RID: 4436
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001155 RID: 4437
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_RemoveMidi_b__0_Internal_Boolean_MPTK_MidiPlayItem_0;
		}
	}
}
