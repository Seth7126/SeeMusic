using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.Threading;
using UnityEngine;

namespace MidiPlayerTK
{
	// Token: 0x0200020E RID: 526
	public class MidiSynth : MonoBehaviour
	{
		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06006138 RID: 24888 RVA: 0x002134B8 File Offset: 0x002116B8
		// (set) Token: 0x06006139 RID: 24889 RVA: 0x00213508 File Offset: 0x00211708
		public unsafe bool MPTK_KeepPlayingNonLooped
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_KeepPlayingNonLooped_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_KeepPlayingNonLooped_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x0600613A RID: 24890 RVA: 0x0021355C File Offset: 0x0021175C
		// (set) Token: 0x0600613B RID: 24891 RVA: 0x002135AC File Offset: 0x002117AC
		public unsafe int MPTK_SynthRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SynthRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 230681, RefRangeEnd = 230684, XrefRangeStart = 230646, XrefRangeEnd = 230681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SynthRate_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600613C RID: 24892 RVA: 0x00213600 File Offset: 0x00211800
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 230697, RefRangeEnd = 230699, XrefRangeStart = 230684, XrefRangeEnd = 230697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetAudio(AudioConfiguration ac)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ac;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ResetAudio_Private_Static_Void_AudioConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x0600613D RID: 24893 RVA: 0x00213648 File Offset: 0x00211848
		// (set) Token: 0x0600613E RID: 24894 RVA: 0x00213698 File Offset: 0x00211898
		public unsafe int MPTK_IndexSynthRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_IndexSynthRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230699, XrefRangeEnd = 230709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_IndexSynthRate_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x0600613F RID: 24895 RVA: 0x002136EC File Offset: 0x002118EC
		// (set) Token: 0x06006140 RID: 24896 RVA: 0x0021373C File Offset: 0x0021193C
		public unsafe int MPTK_IndexSynthBuffSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_IndexSynthBuffSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 230733, RefRangeEnd = 230734, XrefRangeStart = 230709, XrefRangeEnd = 230733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_IndexSynthBuffSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06006141 RID: 24897 RVA: 0x00213790 File Offset: 0x00211990
		// (set) Token: 0x06006142 RID: 24898 RVA: 0x002137E0 File Offset: 0x002119E0
		public unsafe float MPTK_MaxDistance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_MaxDistance_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230734, XrefRangeEnd = 230739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_MaxDistance_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06006143 RID: 24899 RVA: 0x00213834 File Offset: 0x00211A34
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 230763, RefRangeEnd = 230768, XrefRangeStart = 230739, XrefRangeEnd = 230763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSpatialization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_SetSpatialization_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06006144 RID: 24900 RVA: 0x00213878 File Offset: 0x00211A78
		// (set) Token: 0x06006145 RID: 24901 RVA: 0x002138C8 File Offset: 0x00211AC8
		public unsafe bool MPTK_PauseOnDistance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230768, XrefRangeEnd = 230774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_PauseOnDistance_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230774, XrefRangeEnd = 230780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_PauseOnDistance_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06006146 RID: 24902 RVA: 0x0021391C File Offset: 0x00211B1C
		// (set) Token: 0x06006147 RID: 24903 RVA: 0x0021396C File Offset: 0x00211B6C
		public unsafe bool MPTK_Spatialize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_Spatialize_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 230781, RefRangeEnd = 230782, XrefRangeStart = 230780, XrefRangeEnd = 230781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_Spatialize_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06006148 RID: 24904 RVA: 0x002139C0 File Offset: 0x00211BC0
		public unsafe int MPTK_SpatialSynthIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SpatialSynthIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06006149 RID: 24905 RVA: 0x00213A10 File Offset: 0x00211C10
		// (set) Token: 0x0600614A RID: 24906 RVA: 0x00213A60 File Offset: 0x00211C60
		public unsafe float MPTK_Volume
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_Volume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 230785, RefRangeEnd = 230789, XrefRangeStart = 230782, XrefRangeEnd = 230785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_Volume_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x0600614B RID: 24907 RVA: 0x00213AB4 File Offset: 0x00211CB4
		// (set) Token: 0x0600614C RID: 24908 RVA: 0x00213B04 File Offset: 0x00211D04
		public unsafe int MPTK_Transpose
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_Transpose_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230789, XrefRangeEnd = 230797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_Transpose_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x0600614D RID: 24909 RVA: 0x00213B58 File Offset: 0x00211D58
		// (set) Token: 0x0600614E RID: 24910 RVA: 0x00213BA8 File Offset: 0x00211DA8
		public unsafe int MPTK_TransExcludedChannel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_TransExcludedChannel_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230797, XrefRangeEnd = 230805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_TransExcludedChannel_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600614F RID: 24911 RVA: 0x00213BFC File Offset: 0x00211DFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 230874, RefRangeEnd = 230878, XrefRangeStart = 230805, XrefRangeEnd = 230874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006150 RID: 24912 RVA: 0x00213C40 File Offset: 0x00211E40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 230956, RefRangeEnd = 230959, XrefRangeStart = 230878, XrefRangeEnd = 230956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006151 RID: 24913 RVA: 0x00213C84 File Offset: 0x00211E84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 230965, RefRangeEnd = 230967, XrefRangeStart = 230959, XrefRangeEnd = 230965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadLeanStartAudio(AudioSource audioSource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioSource);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ThreadLeanStartAudio_Public_IEnumerator_1_Single_AudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06006152 RID: 24914 RVA: 0x00213CF4 File Offset: 0x00211EF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 230989, RefRangeEnd = 230991, XrefRangeStart = 230967, XrefRangeEnd = 230989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAudioConfigurationChanged(bool deviceWasChanged)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceWasChanged;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_OnAudioConfigurationChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006153 RID: 24915 RVA: 0x00213D48 File Offset: 0x00211F48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231041, RefRangeEnd = 231042, XrefRangeStart = 230991, XrefRangeEnd = 231041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetInfoAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_GetInfoAudio_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006154 RID: 24916 RVA: 0x00213D8C File Offset: 0x00211F8C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 231155, RefRangeEnd = 231164, XrefRangeStart = 231042, XrefRangeEnd = 231155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_InitSynth(int channelCount = 16, bool resetActiveVoices = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channelCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetActiveVoices;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_InitSynth_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006155 RID: 24917 RVA: 0x00213DF4 File Offset: 0x00211FF4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 231205, RefRangeEnd = 231211, XrefRangeStart = 231164, XrefRangeEnd = 231205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_StartSequencerMidi()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_StartSequencerMidi_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006156 RID: 24918 RVA: 0x00213E38 File Offset: 0x00212038
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 231211, RefRangeEnd = 231217, XrefRangeStart = 231211, XrefRangeEnd = 231211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_StopSynth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_StopSynth_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006157 RID: 24919 RVA: 0x00213E7C File Offset: 0x0021207C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231227, RefRangeEnd = 231228, XrefRangeStart = 231217, XrefRangeEnd = 231227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ClearAllSound(bool destroyAudioSource = false, int _idSession = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref destroyAudioSource;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _idSession;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ClearAllSound_Public_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006158 RID: 24920 RVA: 0x00213EE4 File Offset: 0x002120E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 231233, RefRangeEnd = 231241, XrefRangeStart = 231228, XrefRangeEnd = 231233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadClearAllSound(bool destroyAudioSource = false, int _idSession = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref destroyAudioSource;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _idSession;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ThreadClearAllSound_Public_IEnumerator_1_Single_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06006159 RID: 24921 RVA: 0x00213F60 File Offset: 0x00212160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231241, XrefRangeEnd = 231246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator MPTK_WaitAllNotesOff(int _idSession = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref _idSession;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_WaitAllNotesOff_Public_IEnumerator_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x0600615A RID: 24922 RVA: 0x00213FC8 File Offset: 0x002121C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 231251, RefRangeEnd = 231254, XrefRangeStart = 231246, XrefRangeEnd = 231251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadWaitAllStop(int _idSession = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref _idSession;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ThreadWaitAllStop_Public_IEnumerator_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600615B RID: 24923 RVA: 0x00214030 File Offset: 0x00212230
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 231259, RefRangeEnd = 231261, XrefRangeStart = 231254, XrefRangeEnd = 231259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadDestroyAllVoice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ThreadDestroyAllVoice_Protected_IEnumerator_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600615C RID: 24924 RVA: 0x00214088 File Offset: 0x00212288
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 231211, RefRangeEnd = 231217, XrefRangeStart = 231211, XrefRangeEnd = 231217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600615D RID: 24925 RVA: 0x002140CC File Offset: 0x002122CC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationPause(bool pause)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pause;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600615E RID: 24926 RVA: 0x00214120 File Offset: 0x00212320
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 231264, RefRangeEnd = 231266, XrefRangeStart = 231261, XrefRangeEnd = 231264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetMidi()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ResetMidi_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x00214164 File Offset: 0x00212364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231266, XrefRangeEnd = 231267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetMPTKChannels()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ResetMPTKChannels_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006160 RID: 24928 RVA: 0x002141A8 File Offset: 0x002123A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231268, RefRangeEnd = 231269, XrefRangeStart = 231267, XrefRangeEnd = 231268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ResetStat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ResetStat_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006161 RID: 24929 RVA: 0x002141EC File Offset: 0x002123EC
		[CallerCount(0)]
		public unsafe void fluid_mod_set_source1(HiMod mod, int src, int flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref src;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_mod_set_source1_Private_Void_HiMod_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006162 RID: 24930 RVA: 0x0021426C File Offset: 0x0021246C
		[CallerCount(0)]
		public unsafe void fluid_mod_set_source2(HiMod mod, int src, int flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref src;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_mod_set_source2_Private_Void_HiMod_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006163 RID: 24931 RVA: 0x002142EC File Offset: 0x002124EC
		[CallerCount(0)]
		public unsafe void fluid_mod_set_dest(HiMod mod, int dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_mod_set_dest_Private_Void_HiMod_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006164 RID: 24932 RVA: 0x00214358 File Offset: 0x00212558
		[CallerCount(0)]
		public unsafe void fluid_mod_set_amount(HiMod mod, float amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_mod_set_amount_Private_Void_HiMod_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006165 RID: 24933 RVA: 0x002143C4 File Offset: 0x002125C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231269, XrefRangeEnd = 231326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string MPTK_ChannelInfo(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelInfo_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006166 RID: 24934 RVA: 0x00214424 File Offset: 0x00212624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231326, XrefRangeEnd = 231332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ChannelEnableSet(int channel, bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelEnableSet_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006167 RID: 24935 RVA: 0x0021448C File Offset: 0x0021268C
		[CallerCount(0)]
		public unsafe bool MPTK_ChannelEnableGet(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelEnableGet_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006168 RID: 24936 RVA: 0x002144F0 File Offset: 0x002126F0
		[CallerCount(0)]
		public unsafe int MPTK_ChannelNoteCount(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelNoteCount_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006169 RID: 24937 RVA: 0x00214554 File Offset: 0x00212754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231332, XrefRangeEnd = 231339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ChannelVolumeSet(int channel, float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelVolumeSet_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600616A RID: 24938 RVA: 0x002145BC File Offset: 0x002127BC
		[CallerCount(0)]
		public unsafe float MPTK_ChannelVolumeGet(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelVolumeGet_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600616B RID: 24939 RVA: 0x00214620 File Offset: 0x00212820
		[CallerCount(0)]
		public unsafe int MPTK_ChannelPresetGetIndex(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelPresetGetIndex_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600616C RID: 24940 RVA: 0x00214684 File Offset: 0x00212884
		[CallerCount(0)]
		public unsafe int MPTK_ChannelBankGetIndex(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelBankGetIndex_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600616D RID: 24941 RVA: 0x002146E8 File Offset: 0x002128E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 231342, RefRangeEnd = 231344, XrefRangeStart = 231339, XrefRangeEnd = 231342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string MPTK_ChannelPresetGetName(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelPresetGetName_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600616E RID: 24942 RVA: 0x00214748 File Offset: 0x00212948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231344, XrefRangeEnd = 231345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MPTK_ChannelControllerGet(int channel, int controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controller;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelControllerGet_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600616F RID: 24943 RVA: 0x002147C0 File Offset: 0x002129C0
		[CallerCount(0)]
		public unsafe int MPTK_ChannelCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006170 RID: 24944 RVA: 0x00214810 File Offset: 0x00212A10
		[CallerCount(0)]
		public unsafe bool CheckParamChannel(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_CheckParamChannel_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006171 RID: 24945 RVA: 0x00214874 File Offset: 0x00212A74
		[CallerCount(0)]
		public unsafe int MPTK_ChannelForcedPresetGet(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelForcedPresetGet_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006172 RID: 24946 RVA: 0x002148D8 File Offset: 0x00212AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231345, XrefRangeEnd = 231394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_ChannelForcedPresetSet(int channel, int preset, int bank = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bank;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelForcedPresetSet_Public_Boolean_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006173 RID: 24947 RVA: 0x00214960 File Offset: 0x00212B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231394, XrefRangeEnd = 231410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_ChannelPresetChange(int channel, int preset, int bank = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bank;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChannelPresetChange_Public_Boolean_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006174 RID: 24948 RVA: 0x002149E8 File Offset: 0x00212BE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231515, RefRangeEnd = 231516, XrefRangeStart = 231410, XrefRangeEnd = 231515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_voice fluid_synth_alloc_voice(HiSample hiSample, int chan, int _idSession, int key, int vel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hiSample);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chan;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _idSession;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_alloc_voice_Public_fluid_voice_HiSample_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<fluid_voice>(intPtr3) : null;
		}

		// Token: 0x06006175 RID: 24949 RVA: 0x00214AA4 File Offset: 0x00212CA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231526, RefRangeEnd = 231527, XrefRangeStart = 231516, XrefRangeEnd = 231526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_kill_by_exclusive_class(fluid_voice new_voice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(new_voice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_kill_by_exclusive_class_Public_Void_fluid_voice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006176 RID: 24950 RVA: 0x00214B00 File Offset: 0x00212D00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 231542, RefRangeEnd = 231545, XrefRangeStart = 231527, XrefRangeEnd = 231542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiPreset fluid_synth_find_preset(int banknum, int prognum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref banknum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prognum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_find_preset_Public_HiPreset_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<HiPreset>(intPtr3) : null;
		}

		// Token: 0x06006177 RID: 24951 RVA: 0x00214B7C File Offset: 0x00212D7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 231549, RefRangeEnd = 231551, XrefRangeStart = 231545, XrefRangeEnd = 231549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiPreset CheckBankAndPresetExist(int banknum, int prognum, ImSoundFont sfont)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref banknum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prognum;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sfont);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_CheckBankAndPresetExist_Private_HiPreset_Int32_Int32_ImSoundFont_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<HiPreset>(intPtr3) : null;
		}

		// Token: 0x06006178 RID: 24952 RVA: 0x00214C10 File Offset: 0x00212E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231828, RefRangeEnd = 231829, XrefRangeStart = 231551, XrefRangeEnd = 231828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void synth_noteon(MPTKEvent note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(note);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_synth_noteon_Public_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006179 RID: 24953 RVA: 0x00214C6C File Offset: 0x00212E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231829, XrefRangeEnd = 231845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_release_voice_on_same_note(int chan, int key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_release_voice_on_same_note_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600617A RID: 24954 RVA: 0x00214CD4 File Offset: 0x00212ED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 231851, RefRangeEnd = 231853, XrefRangeStart = 231845, XrefRangeEnd = 231851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_noteoff(int pchan, int pkey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pchan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pkey;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_noteoff_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600617B RID: 24955 RVA: 0x00214D3C File Offset: 0x00212F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231853, XrefRangeEnd = 231859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_soundoff(int pchan)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pchan;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_soundoff_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600617C RID: 24956 RVA: 0x00214D90 File Offset: 0x00212F90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231865, RefRangeEnd = 231866, XrefRangeStart = 231859, XrefRangeEnd = 231865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_damp_voices(int pchan)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pchan;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_damp_voices_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600617D RID: 24957 RVA: 0x00214DE4 File Offset: 0x00212FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231866, XrefRangeEnd = 231869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_cc(int chan, MPTKController num, int val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref num;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_cc_Public_Void_Int32_MPTKController_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600617E RID: 24958 RVA: 0x00214E60 File Offset: 0x00213060
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231875, RefRangeEnd = 231876, XrefRangeStart = 231869, XrefRangeEnd = 231875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_modulate_voices(int chan, int is_cc, int ctrl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref is_cc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctrl;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_modulate_voices_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600617F RID: 24959 RVA: 0x00214EDC File Offset: 0x002130DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231876, XrefRangeEnd = 231882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_modulate_voices_all(int chan)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chan;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_modulate_voices_all_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006180 RID: 24960 RVA: 0x00214F30 File Offset: 0x00213130
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 231907, RefRangeEnd = 231911, XrefRangeStart = 231882, XrefRangeEnd = 231907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_program_change(int pchan, int preset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pchan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_program_change_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006181 RID: 24961 RVA: 0x00214F98 File Offset: 0x00213198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231911, XrefRangeEnd = 231916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_synth_pitch_bend(int chan, int val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_fluid_synth_pitch_bend_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006182 RID: 24962 RVA: 0x00215000 File Offset: 0x00213200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 231935, RefRangeEnd = 231936, XrefRangeStart = 231916, XrefRangeEnd = 231935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayEvents(List<MPTKEvent> midievents, bool playNoteOff = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midievents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playNoteOff;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_PlayEvents_Protected_Void_List_1_MPTKEvent_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006183 RID: 24963 RVA: 0x0021506C File Offset: 0x0021326C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 231946, RefRangeEnd = 231950, XrefRangeStart = 231936, XrefRangeEnd = 231946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopEvent(MPTKEvent midievent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midievent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_StopEvent_Protected_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006184 RID: 24964 RVA: 0x002150C8 File Offset: 0x002132C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 231950, XrefRangeEnd = 231951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_StopDirectEvent(MPTKEvent midievent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midievent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_StopDirectEvent_Public_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006185 RID: 24965 RVA: 0x00215124 File Offset: 0x00213324
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 231998, RefRangeEnd = 232006, XrefRangeStart = 231951, XrefRangeEnd = 231998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_PlayDirectEvent(MPTKEvent midiEvent, bool playNoteOff = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playNoteOff;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_PlayDirectEvent_Public_Void_MPTKEvent_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006186 RID: 24966 RVA: 0x00215190 File Offset: 0x00213390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232006, XrefRangeEnd = 232014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAudioFilterRead(Il2CppStructArray<float> data, int channels)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006187 RID: 24967 RVA: 0x002151FC File Offset: 0x002133FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232014, XrefRangeEnd = 232024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteAllSamples(long ticks, Il2CppStructArray<float> reverb_buf, Il2CppStructArray<float> chorus_buf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reverb_buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chorus_buf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_WriteAllSamples_Private_Void_Int64_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006188 RID: 24968 RVA: 0x00215280 File Offset: 0x00213480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232024, XrefRangeEnd = 232052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessQueueCommand()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ProcessQueueCommand_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006189 RID: 24969 RVA: 0x002152C4 File Offset: 0x002134C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232052, XrefRangeEnd = 232059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveVoiceToFree(fluid_voice v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MoveVoiceToFree_Public_Void_fluid_voice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600618A RID: 24970 RVA: 0x00215320 File Offset: 0x00213520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232059, XrefRangeEnd = 232087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugVoice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_DebugVoice_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600618B RID: 24971 RVA: 0x00215364 File Offset: 0x00213564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232087, XrefRangeEnd = 232137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveVoiceToFree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MoveVoiceToFree_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600618C RID: 24972 RVA: 0x002153A8 File Offset: 0x002135A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232137, XrefRangeEnd = 232174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AutoCleanVoice(long ticks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_AutoCleanVoice_Private_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600618D RID: 24973 RVA: 0x002153FC File Offset: 0x002135FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232174, XrefRangeEnd = 232214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThreadMidiPlayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ThreadMidiPlayer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600618E RID: 24974 RVA: 0x00215440 File Offset: 0x00213640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 232245, RefRangeEnd = 232246, XrefRangeStart = 232214, XrefRangeEnd = 232245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayMidi()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_PlayMidi_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600618F RID: 24975 RVA: 0x00215484 File Offset: 0x00213684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232246, XrefRangeEnd = 232250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnAudioFrameStart(MidiSynth.OnAudioFrameStartHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_add_OnAudioFrameStart_Public_add_Void_OnAudioFrameStartHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006190 RID: 24976 RVA: 0x002154E0 File Offset: 0x002136E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232250, XrefRangeEnd = 232254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnAudioFrameStart(MidiSynth.OnAudioFrameStartHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_remove_OnAudioFrameStart_Public_rem_Void_OnAudioFrameStartHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06006191 RID: 24977 RVA: 0x0021553C File Offset: 0x0021373C
		// (set) Token: 0x06006192 RID: 24978 RVA: 0x0021558C File Offset: 0x0021378C
		public unsafe float MPTK_SFFilterQModOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFFilterQModOffset_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 232269, RefRangeEnd = 232270, XrefRangeStart = 232254, XrefRangeEnd = 232269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFFilterQModOffset_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06006193 RID: 24979 RVA: 0x002155E0 File Offset: 0x002137E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232270, XrefRangeEnd = 232271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_SFFilterSetDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_SFFilterSetDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06006194 RID: 24980 RVA: 0x00215624 File Offset: 0x00213824
		// (set) Token: 0x06006195 RID: 24981 RVA: 0x00215674 File Offset: 0x00213874
		public unsafe float MPTK_SFReverbRoomSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbRoomSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232271, XrefRangeEnd = 232273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbRoomSize_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06006196 RID: 24982 RVA: 0x002156C8 File Offset: 0x002138C8
		// (set) Token: 0x06006197 RID: 24983 RVA: 0x00215718 File Offset: 0x00213918
		public unsafe float MPTK_SFReverbDamp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbDamp_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232273, XrefRangeEnd = 232275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbDamp_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06006198 RID: 24984 RVA: 0x0021576C File Offset: 0x0021396C
		// (set) Token: 0x06006199 RID: 24985 RVA: 0x002157BC File Offset: 0x002139BC
		public unsafe float MPTK_SFReverbWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232275, XrefRangeEnd = 232277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x0600619A RID: 24986 RVA: 0x00215810 File Offset: 0x00213A10
		// (set) Token: 0x0600619B RID: 24987 RVA: 0x00215860 File Offset: 0x00213A60
		public unsafe float MPTK_SFReverbLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbLevel_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232277, XrefRangeEnd = 232279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbLevel_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600619C RID: 24988 RVA: 0x002158B4 File Offset: 0x00213AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232279, XrefRangeEnd = 232283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_SFReverbSetDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_SFReverbSetDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x0600619D RID: 24989 RVA: 0x002158F8 File Offset: 0x00213AF8
		// (set) Token: 0x0600619E RID: 24990 RVA: 0x00215948 File Offset: 0x00213B48
		public unsafe float MPTK_SFChorusLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusLevel_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232283, XrefRangeEnd = 232285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusLevel_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x0600619F RID: 24991 RVA: 0x0021599C File Offset: 0x00213B9C
		// (set) Token: 0x060061A0 RID: 24992 RVA: 0x002159EC File Offset: 0x00213BEC
		public unsafe float MPTK_SFChorusSpeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232285, XrefRangeEnd = 232286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusSpeed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x060061A1 RID: 24993 RVA: 0x00215A40 File Offset: 0x00213C40
		// (set) Token: 0x060061A2 RID: 24994 RVA: 0x00215A90 File Offset: 0x00213C90
		public unsafe float MPTK_SFChorusDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusDepth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232286, XrefRangeEnd = 232288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusDepth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x060061A3 RID: 24995 RVA: 0x00215AE4 File Offset: 0x00213CE4
		// (set) Token: 0x060061A4 RID: 24996 RVA: 0x00215B34 File Offset: 0x00213D34
		public unsafe float MPTK_SFChorusWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232288, XrefRangeEnd = 232290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060061A5 RID: 24997 RVA: 0x00215B88 File Offset: 0x00213D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232290, XrefRangeEnd = 232294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_SFChorusSetDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_SFChorusSetDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061A6 RID: 24998 RVA: 0x00215BCC File Offset: 0x00213DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232294, XrefRangeEnd = 232311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ReverbSetDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ReverbSetDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x060061A7 RID: 24999 RVA: 0x00215C10 File Offset: 0x00213E10
		// (set) Token: 0x060061A8 RID: 25000 RVA: 0x00215C60 File Offset: 0x00213E60
		public unsafe bool MPTK_ApplyUnityReverb
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplyUnityReverb_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232311, XrefRangeEnd = 232316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplyUnityReverb_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x060061A9 RID: 25001 RVA: 0x00215CB4 File Offset: 0x00213EB4
		// (set) Token: 0x060061AA RID: 25002 RVA: 0x00215D04 File Offset: 0x00213F04
		public unsafe float MPTK_ReverbDryLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDryLevel_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 232322, RefRangeEnd = 232323, XrefRangeStart = 232316, XrefRangeEnd = 232322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDryLevel_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x060061AB RID: 25003 RVA: 0x00215D58 File Offset: 0x00213F58
		// (set) Token: 0x060061AC RID: 25004 RVA: 0x00215DA8 File Offset: 0x00213FA8
		public unsafe float MPTK_ReverbRoom
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbRoom_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbRoom_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x060061AD RID: 25005 RVA: 0x00215DFC File Offset: 0x00213FFC
		// (set) Token: 0x060061AE RID: 25006 RVA: 0x00215E4C File Offset: 0x0021404C
		public unsafe float MPTK_ReverbRoomHF
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbRoomHF_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbRoomHF_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x060061AF RID: 25007 RVA: 0x00215EA0 File Offset: 0x002140A0
		// (set) Token: 0x060061B0 RID: 25008 RVA: 0x00215EF0 File Offset: 0x002140F0
		public unsafe float MPTK_ReverbRoomLF
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbRoomLF_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbRoomLF_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x060061B1 RID: 25009 RVA: 0x00215F44 File Offset: 0x00214144
		// (set) Token: 0x060061B2 RID: 25010 RVA: 0x00215F94 File Offset: 0x00214194
		public unsafe float MPTK_ReverbDecayTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDecayTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 232328, RefRangeEnd = 232329, XrefRangeStart = 232323, XrefRangeEnd = 232328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDecayTime_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x060061B3 RID: 25011 RVA: 0x00215FE8 File Offset: 0x002141E8
		// (set) Token: 0x060061B4 RID: 25012 RVA: 0x00216038 File Offset: 0x00214238
		public unsafe float MPTK_ReverbDecayHFRatio
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDecayHFRatio_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDecayHFRatio_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x060061B5 RID: 25013 RVA: 0x0021608C File Offset: 0x0021428C
		// (set) Token: 0x060061B6 RID: 25014 RVA: 0x002160DC File Offset: 0x002142DC
		public unsafe float MPTK_ReverbReflectionLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbReflectionLevel_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbReflectionLevel_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x060061B7 RID: 25015 RVA: 0x00216130 File Offset: 0x00214330
		// (set) Token: 0x060061B8 RID: 25016 RVA: 0x00216180 File Offset: 0x00214380
		public unsafe float MPTK_ReverbReflectionDelay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbReflectionDelay_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbReflectionDelay_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x060061B9 RID: 25017 RVA: 0x002161D4 File Offset: 0x002143D4
		// (set) Token: 0x060061BA RID: 25018 RVA: 0x00216224 File Offset: 0x00214424
		public unsafe float MPTK_ReverbLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbLevel_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 232335, RefRangeEnd = 232336, XrefRangeStart = 232329, XrefRangeEnd = 232335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbLevel_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x060061BB RID: 25019 RVA: 0x00216278 File Offset: 0x00214478
		// (set) Token: 0x060061BC RID: 25020 RVA: 0x002162C8 File Offset: 0x002144C8
		public unsafe float MPTK_ReverbDelay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDelay_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDelay_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x060061BD RID: 25021 RVA: 0x0021631C File Offset: 0x0021451C
		// (set) Token: 0x060061BE RID: 25022 RVA: 0x0021636C File Offset: 0x0021456C
		public unsafe float MPTK_ReverbHFReference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbHFReference_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbHFReference_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x060061BF RID: 25023 RVA: 0x002163C0 File Offset: 0x002145C0
		// (set) Token: 0x060061C0 RID: 25024 RVA: 0x00216410 File Offset: 0x00214610
		public unsafe float MPTK_ReverbLFReference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbLFReference_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbLFReference_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x060061C1 RID: 25025 RVA: 0x00216464 File Offset: 0x00214664
		// (set) Token: 0x060061C2 RID: 25026 RVA: 0x002164B4 File Offset: 0x002146B4
		public unsafe float MPTK_ReverbDiffusion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDiffusion_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDiffusion_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x060061C3 RID: 25027 RVA: 0x00216508 File Offset: 0x00214708
		// (set) Token: 0x060061C4 RID: 25028 RVA: 0x00216558 File Offset: 0x00214758
		public unsafe float MPTK_ReverbDensity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDensity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060061C5 RID: 25029 RVA: 0x002165AC File Offset: 0x002147AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232336, XrefRangeEnd = 232371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ChorusSetDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_MPTK_ChorusSetDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x060061C6 RID: 25030 RVA: 0x002165F0 File Offset: 0x002147F0
		// (set) Token: 0x060061C7 RID: 25031 RVA: 0x00216640 File Offset: 0x00214840
		public unsafe bool MPTK_ApplyUnityChorus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplyUnityChorus_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232371, XrefRangeEnd = 232376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplyUnityChorus_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x060061C8 RID: 25032 RVA: 0x00216694 File Offset: 0x00214894
		// (set) Token: 0x060061C9 RID: 25033 RVA: 0x002166E4 File Offset: 0x002148E4
		public unsafe float MPTK_ChorusDryMix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusDryMix_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232376, XrefRangeEnd = 232381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusDryMix_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x060061CA RID: 25034 RVA: 0x00216738 File Offset: 0x00214938
		// (set) Token: 0x060061CB RID: 25035 RVA: 0x00216788 File Offset: 0x00214988
		public unsafe float MPTK_ChorusWetMix1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusWetMix1_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232381, XrefRangeEnd = 232386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusWetMix1_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x060061CC RID: 25036 RVA: 0x002167DC File Offset: 0x002149DC
		// (set) Token: 0x060061CD RID: 25037 RVA: 0x0021682C File Offset: 0x00214A2C
		public unsafe float MPTK_ChorusWetMix2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusWetMix2_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232386, XrefRangeEnd = 232391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusWetMix2_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x060061CE RID: 25038 RVA: 0x00216880 File Offset: 0x00214A80
		// (set) Token: 0x060061CF RID: 25039 RVA: 0x002168D0 File Offset: 0x00214AD0
		public unsafe float MPTK_ChorusWetMix3
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusWetMix3_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232391, XrefRangeEnd = 232396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusWetMix3_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x060061D0 RID: 25040 RVA: 0x00216924 File Offset: 0x00214B24
		// (set) Token: 0x060061D1 RID: 25041 RVA: 0x00216974 File Offset: 0x00214B74
		public unsafe float MPTK_ChorusDelay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusDelay_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232396, XrefRangeEnd = 232401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusDelay_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x060061D2 RID: 25042 RVA: 0x002169C8 File Offset: 0x00214BC8
		// (set) Token: 0x060061D3 RID: 25043 RVA: 0x00216A18 File Offset: 0x00214C18
		public unsafe float MPTK_ChorusRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232401, XrefRangeEnd = 232406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x060061D4 RID: 25044 RVA: 0x00216A6C File Offset: 0x00214C6C
		// (set) Token: 0x060061D5 RID: 25045 RVA: 0x00216ABC File Offset: 0x00214CBC
		public unsafe float MPTK_ChorusDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusDepth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232406, XrefRangeEnd = 232411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusDepth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060061D6 RID: 25046 RVA: 0x00216B10 File Offset: 0x00214D10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 232445, RefRangeEnd = 232447, XrefRangeStart = 232411, XrefRangeEnd = 232445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitEffect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_InitEffect_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061D7 RID: 25047 RVA: 0x00216B54 File Offset: 0x00214D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232447, XrefRangeEnd = 232448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParamSfReverb()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_SetParamSfReverb_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061D8 RID: 25048 RVA: 0x00216B98 File Offset: 0x00214D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232448, XrefRangeEnd = 232449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParamSfChorus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_SetParamSfChorus_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061D9 RID: 25049 RVA: 0x00216BDC File Offset: 0x00214DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232449, XrefRangeEnd = 232454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareBufferEffect(out Il2CppStructArray<float> reverb_buf, out Il2CppStructArray<float> chorus_buf)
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
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_PrepareBufferEffect_Private_Void_byref_Il2CppStructArray_1_Single_byref_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			reverb_buf = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			chorus_buf = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
		}

		// Token: 0x060061DA RID: 25050 RVA: 0x00216C7C File Offset: 0x00214E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232454, XrefRangeEnd = 232456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessEffect(Il2CppStructArray<float> reverb_buf, Il2CppStructArray<float> chorus_buf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reverb_buf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chorus_buf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_ProcessEffect_Private_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x060061DB RID: 25051 RVA: 0x00216CF0 File Offset: 0x00214EF0
		public unsafe bool MPTK_IsSpatialSynthMaster
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_IsSpatialSynthMaster_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x060061DC RID: 25052 RVA: 0x00216D40 File Offset: 0x00214F40
		public unsafe string MPTK_InstrumentPlayed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232456, XrefRangeEnd = 232459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_InstrumentPlayed_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x060061DD RID: 25053 RVA: 0x00216D8C File Offset: 0x00214F8C
		public unsafe string MPTK_TrackName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232459, XrefRangeEnd = 232462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_TrackName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x060061DE RID: 25054 RVA: 0x00216DD8 File Offset: 0x00214FD8
		// (set) Token: 0x060061DF RID: 25055 RVA: 0x00216E28 File Offset: 0x00215028
		public unsafe bool MPTK_ApplySFFilter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplySFFilter_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplySFFilter_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x060061E0 RID: 25056 RVA: 0x00216E7C File Offset: 0x0021507C
		// (set) Token: 0x060061E1 RID: 25057 RVA: 0x00216ECC File Offset: 0x002150CC
		public unsafe bool MPTK_ApplySFReverb
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplySFReverb_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplySFReverb_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x060061E2 RID: 25058 RVA: 0x00216F20 File Offset: 0x00215120
		// (set) Token: 0x060061E3 RID: 25059 RVA: 0x00216F70 File Offset: 0x00215170
		public unsafe bool MPTK_ApplySFChorus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplySFChorus_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplySFChorus_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060061E4 RID: 25060 RVA: 0x00216FC4 File Offset: 0x002151C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 232482, RefRangeEnd = 232483, XrefRangeStart = 232462, XrefRangeEnd = 232482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlaySpatialEvent(MPTKEvent midievent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midievent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_PlaySpatialEvent_Private_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060061E5 RID: 25061 RVA: 0x00217020 File Offset: 0x00215220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232483, XrefRangeEnd = 232550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpatialSendEvents(List<MPTKEvent> midievents)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midievents);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_SpatialSendEvents_Protected_Void_List_1_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060061E6 RID: 25062 RVA: 0x0021707C File Offset: 0x0021527C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 232618, RefRangeEnd = 232619, XrefRangeStart = 232550, XrefRangeEnd = 232618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildSpatialSynth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_BuildSpatialSynth_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061E7 RID: 25063 RVA: 0x002170C0 File Offset: 0x002152C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232619, XrefRangeEnd = 232642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061E8 RID: 25064 RVA: 0x00217104 File Offset: 0x00215304
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSpatialSynth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_RemoveSpatialSynth_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061E9 RID: 25065 RVA: 0x00217148 File Offset: 0x00215348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232642, XrefRangeEnd = 232648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_StartFrame_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061EA RID: 25066 RVA: 0x0021718C File Offset: 0x0021538C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 232654, RefRangeEnd = 232655, XrefRangeStart = 232648, XrefRangeEnd = 232654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartMidiEvent(MPTKEvent midi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr_StartMidiEvent_Private_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060061EB RID: 25067 RVA: 0x002171E8 File Offset: 0x002153E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 232684, RefRangeEnd = 232687, XrefRangeStart = 232655, XrefRangeEnd = 232684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiSynth()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061EC RID: 25068 RVA: 0x00217234 File Offset: 0x00215434
		// Note: this type is marked as 'beforefieldinit'.
		static MidiSynth()
		{
			Il2CppClassPointerStore<MidiSynth>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiSynth");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr);
			MidiSynth.NativeFieldInfoPtr_CoreAudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "CoreAudioSource");
			MidiSynth.NativeFieldInfoPtr_ReverbFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "ReverbFilter");
			MidiSynth.NativeFieldInfoPtr_ChorusFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "ChorusFilter");
			MidiSynth.NativeFieldInfoPtr_timeMidiFromStartPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "timeMidiFromStartPlay");
			MidiSynth.NativeFieldInfoPtr_waitThreadMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "waitThreadMidi");
			MidiSynth.NativeFieldInfoPtr_DevicePerformance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "DevicePerformance");
			MidiSynth.NativeFieldInfoPtr_lastTimeMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "lastTimeMidi");
			MidiSynth.NativeFieldInfoPtr_watchPerfMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "watchPerfMidi");
			MidiSynth.NativeFieldInfoPtr_MaxDspLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MaxDspLoad");
			MidiSynth.NativeFieldInfoPtr_lastIdSynth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "lastIdSynth");
			MidiSynth.NativeFieldInfoPtr_IdSynth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "IdSynth");
			MidiSynth.NativeFieldInfoPtr_IdSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "IdSession");
			MidiSynth.NativeFieldInfoPtr_FLUID_BUFSIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "FLUID_BUFSIZE");
			MidiSynth.NativeFieldInfoPtr_FLUID_MAX_BUFSIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "FLUID_MAX_BUFSIZE");
			MidiSynth.NativeFieldInfoPtr_AudioBufferLenght = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "AudioBufferLenght");
			MidiSynth.NativeFieldInfoPtr_AudioNumBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "AudioNumBuffers");
			MidiSynth.NativeFieldInfoPtr_AudioEngine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "AudioEngine");
			MidiSynth.NativeFieldInfoPtr_OutputRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "OutputRate");
			MidiSynth.NativeFieldInfoPtr_DspBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "DspBufferSize");
			MidiSynth.NativeFieldInfoPtr_MPTK_ResetChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ResetChannel");
			MidiSynth.NativeFieldInfoPtr_playOnlyFirstWave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "playOnlyFirstWave");
			MidiSynth.NativeFieldInfoPtr_playNoteOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "playNoteOff");
			MidiSynth.NativeFieldInfoPtr_MPTK_EnablePresetDrum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_EnablePresetDrum");
			MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseSameNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ReleaseSameNote");
			MidiSynth.NativeFieldInfoPtr_MPTK_KillByExclusiveClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_KillByExclusiveClass");
			MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseTimeMod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ReleaseTimeMod");
			MidiSynth.NativeFieldInfoPtr_MPTK_CutOffVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_CutOffVolume");
			MidiSynth.NativeFieldInfoPtr_MPTK_LeanSynthStarting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_LeanSynthStarting");
			MidiSynth.NativeFieldInfoPtr_MPTK_AutoBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_AutoBuffer");
			MidiSynth.NativeFieldInfoPtr_MPTK_AutoCleanVoiceLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_AutoCleanVoiceLimit");
			MidiSynth.NativeFieldInfoPtr_MPTK_AutoCleanVoiceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_AutoCleanVoiceTime");
			MidiSynth.NativeFieldInfoPtr_MPTK_ApplyRealTimeModulator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ApplyRealTimeModulator");
			MidiSynth.NativeFieldInfoPtr_MPTK_ApplyModLfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ApplyModLfo");
			MidiSynth.NativeFieldInfoPtr_MPTK_ApplyVibLfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ApplyVibLfo");
			MidiSynth.NativeFieldInfoPtr_StatDspLoadPCT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDspLoadPCT");
			MidiSynth.NativeFieldInfoPtr_StatDspLoadMIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDspLoadMIN");
			MidiSynth.NativeFieldInfoPtr_StatDspLoadMAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDspLoadMAX");
			MidiSynth.NativeFieldInfoPtr_StatDspLoadAVG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDspLoadAVG");
			MidiSynth.NativeFieldInfoPtr_StatDspBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDspBufferSize");
			MidiSynth.NativeFieldInfoPtr_StatDspChannelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDspChannelCount");
			MidiSynth.NativeFieldInfoPtr_StatDspLoadMA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDspLoadMA");
			MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDeltaThreadMidiMS");
			MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDeltaThreadMidiMAX");
			MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDeltaThreadMidiMIN");
			MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiAVG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDeltaThreadMidiAVG");
			MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDeltaThreadMidiMA");
			MidiSynth.NativeFieldInfoPtr_StatReadMidiMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatReadMidiMS");
			MidiSynth.NativeFieldInfoPtr_StatEnqueueMidiMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatEnqueueMidiMS");
			MidiSynth.NativeFieldInfoPtr_StatProcessMidiMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatProcessMidiMS");
			MidiSynth.NativeFieldInfoPtr_StatProcessMidiMAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatProcessMidiMAX");
			MidiSynth.NativeFieldInfoPtr_StatDeltaAudioFilterReadMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatDeltaAudioFilterReadMS");
			MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatAudioFilterReadMS");
			MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatAudioFilterReadMAX");
			MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatAudioFilterReadMIN");
			MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadAVG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatAudioFilterReadAVG");
			MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatAudioFilterReadMA");
			MidiSynth.NativeFieldInfoPtr_StatSampleWriteMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatSampleWriteMS");
			MidiSynth.NativeFieldInfoPtr_StatSampleWriteAVG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatSampleWriteAVG");
			MidiSynth.NativeFieldInfoPtr_StatSampleWriteMA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatSampleWriteMA");
			MidiSynth.NativeFieldInfoPtr_StatProcessListMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatProcessListMS");
			MidiSynth.NativeFieldInfoPtr_StatProcessListAVG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatProcessListAVG");
			MidiSynth.NativeFieldInfoPtr_StatProcessListMA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "StatProcessListMA");
			MidiSynth.NativeFieldInfoPtr_lastTimePlayCore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "lastTimePlayCore");
			MidiSynth.NativeFieldInfoPtr_watchOnAudioFilterRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "watchOnAudioFilterRead");
			MidiSynth.NativeFieldInfoPtr_watchMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "watchMidi");
			MidiSynth.NativeFieldInfoPtr_pauseMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "pauseMidi");
			MidiSynth.NativeFieldInfoPtr_midiThread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "midiThread");
			MidiSynth.NativeFieldInfoPtr_needClearingFreeVoices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "needClearingFreeVoices");
			MidiSynth.NativeFieldInfoPtr_keepPlayingNonLooped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "keepPlayingNonLooped");
			MidiSynth.NativeFieldInfoPtr_MPTK_CorePlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_CorePlayer");
			MidiSynth.NativeFieldInfoPtr_MPTK_AudioSettingFromUnity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_AudioSettingFromUnity");
			MidiSynth.NativeFieldInfoPtr_MPTK_EnableFreeSynthRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_EnableFreeSynthRate");
			MidiSynth.NativeFieldInfoPtr_indexSynthRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "indexSynthRate");
			MidiSynth.NativeFieldInfoPtr_tabDspBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "tabDspBufferSize");
			MidiSynth.NativeFieldInfoPtr_indexBuffSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "indexBuffSize");
			MidiSynth.NativeFieldInfoPtr_MPTK_DirectSendToPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_DirectSendToPlayer");
			MidiSynth.NativeFieldInfoPtr_MPTK_EnableChangeTempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_EnableChangeTempo");
			MidiSynth.NativeFieldInfoPtr_maxDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "maxDistance");
			MidiSynth.NativeFieldInfoPtr_SpatialSynths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "SpatialSynths");
			MidiSynth.NativeFieldInfoPtr_spatialSynthIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "spatialSynthIndex");
			MidiSynth.NativeFieldInfoPtr_MPTK_EnablePanChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_EnablePanChange");
			MidiSynth.NativeFieldInfoPtr_volumeGlobal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "volumeGlobal");
			MidiSynth.NativeFieldInfoPtr_volumeStartStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "volumeStartStop");
			MidiSynth.NativeFieldInfoPtr_MPTK_LogEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_LogEvents");
			MidiSynth.NativeFieldInfoPtr_MPTK_LogWave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_LogWave");
			MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_StatVoiceCountPlaying");
			MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_StatVoiceCountActive");
			MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_StatVoiceCountFree");
			MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceRatioReused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_StatVoiceRatioReused");
			MidiSynth.NativeFieldInfoPtr_MPTK_StatVoicePlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_StatVoicePlayed");
			MidiSynth.NativeFieldInfoPtr_midiLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "midiLoaded");
			MidiSynth.NativeFieldInfoPtr_sequencerPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sequencerPause");
			MidiSynth.NativeFieldInfoPtr_SynthElapsedMilli = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "SynthElapsedMilli");
			MidiSynth.NativeFieldInfoPtr_timeToPauseMilliSeconde = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "timeToPauseMilliSeconde");
			MidiSynth.NativeFieldInfoPtr_playPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "playPause");
			MidiSynth.NativeFieldInfoPtr_distanceToListener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "distanceToListener");
			MidiSynth.NativeFieldInfoPtr_transpose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "transpose");
			MidiSynth.NativeFieldInfoPtr_transExcludedChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "transExcludedChannel");
			MidiSynth.NativeFieldInfoPtr_MptkChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MptkChannels");
			MidiSynth.NativeFieldInfoPtr_Channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "Channels");
			MidiSynth.NativeFieldInfoPtr_ActiveVoices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "ActiveVoices");
			MidiSynth.NativeFieldInfoPtr_FreeVoices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "FreeVoices");
			MidiSynth.NativeFieldInfoPtr_QueueSynthCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "QueueSynthCommand");
			MidiSynth.NativeFieldInfoPtr_QueueMidiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "QueueMidiEvents");
			MidiSynth.NativeFieldInfoPtr_InterpolationMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "InterpolationMethod");
			MidiSynth.NativeFieldInfoPtr_gain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "gain");
			MidiSynth.NativeFieldInfoPtr_VerboseSynth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseSynth");
			MidiSynth.NativeFieldInfoPtr_VerboseOverload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseOverload");
			MidiSynth.NativeFieldInfoPtr_VerboseVoice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseVoice");
			MidiSynth.NativeFieldInfoPtr_VerboseKillByExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseKillByExclusive");
			MidiSynth.NativeFieldInfoPtr_VerboseGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseGenerator");
			MidiSynth.NativeFieldInfoPtr_VerboseCalcGen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseCalcGen");
			MidiSynth.NativeFieldInfoPtr_VerboseController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseController");
			MidiSynth.NativeFieldInfoPtr_VerboseEnvVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseEnvVolume");
			MidiSynth.NativeFieldInfoPtr_VerboseEnvModulation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseEnvModulation");
			MidiSynth.NativeFieldInfoPtr_VerboseFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseFilter");
			MidiSynth.NativeFieldInfoPtr_VerboseVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "VerboseVolume");
			MidiSynth.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "state");
			MidiSynth.NativeFieldInfoPtr_AudiosourceTemplate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "AudiosourceTemplate");
			MidiSynth.NativeFieldInfoPtr_AdsrSimplified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "AdsrSimplified");
			MidiSynth.NativeFieldInfoPtr_MPTK_WeakDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_WeakDevice");
			MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseTimeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ReleaseTimeMin");
			MidiSynth.NativeFieldInfoPtr_DampVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "DampVolume");
			MidiSynth.NativeFieldInfoPtr_OnEventSynthAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "OnEventSynthAwake");
			MidiSynth.NativeFieldInfoPtr_OnEventSynthStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "OnEventSynthStarted");
			MidiSynth.NativeFieldInfoPtr_left_buf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "left_buf");
			MidiSynth.NativeFieldInfoPtr_right_buf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "right_buf");
			MidiSynth.NativeFieldInfoPtr_default_vel2att_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_vel2att_mod");
			MidiSynth.NativeFieldInfoPtr_default_vel2filter_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_vel2filter_mod");
			MidiSynth.NativeFieldInfoPtr_default_at2viblfo_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_at2viblfo_mod");
			MidiSynth.NativeFieldInfoPtr_default_mod2viblfo_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_mod2viblfo_mod");
			MidiSynth.NativeFieldInfoPtr_default_att_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_att_mod");
			MidiSynth.NativeFieldInfoPtr_default_pan_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_pan_mod");
			MidiSynth.NativeFieldInfoPtr_default_expr_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_expr_mod");
			MidiSynth.NativeFieldInfoPtr_default_reverb_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_reverb_mod");
			MidiSynth.NativeFieldInfoPtr_default_chorus_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_chorus_mod");
			MidiSynth.NativeFieldInfoPtr_default_pitch_bend_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "default_pitch_bend_mod");
			MidiSynth.NativeFieldInfoPtr_countvoiceReused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "countvoiceReused");
			MidiSynth.NativeFieldInfoPtr_showMidiInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showMidiInfo");
			MidiSynth.NativeFieldInfoPtr_showSynthParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showSynthParameter");
			MidiSynth.NativeFieldInfoPtr_showSpatialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showSpatialization");
			MidiSynth.NativeFieldInfoPtr_showUnitySynthParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showUnitySynthParameter");
			MidiSynth.NativeFieldInfoPtr_showUnityPerformanceParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showUnityPerformanceParameter");
			MidiSynth.NativeFieldInfoPtr_showSoundFontEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showSoundFontEffect");
			MidiSynth.NativeFieldInfoPtr_showUnitySynthEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showUnitySynthEffect");
			MidiSynth.NativeFieldInfoPtr_showMidiParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showMidiParameter");
			MidiSynth.NativeFieldInfoPtr_showSynthEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showSynthEvents");
			MidiSynth.NativeFieldInfoPtr_showEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showEvents");
			MidiSynth.NativeFieldInfoPtr_showDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "showDefault");
			MidiSynth.NativeFieldInfoPtr_spatialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "spatialize");
			MidiSynth.NativeFieldInfoPtr_histoDspSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "histoDspSize");
			MidiSynth.NativeFieldInfoPtr_histoCurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "histoCurrent");
			MidiSynth.NativeFieldInfoPtr_OnAudioFrameStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "OnAudioFrameStart");
			MidiSynth.NativeFieldInfoPtr_OnMidiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "OnMidiEvent");
			MidiSynth.NativeFieldInfoPtr_MPTK_SFFilterFreqOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_SFFilterFreqOffset");
			MidiSynth.NativeFieldInfoPtr_filterQModOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "filterQModOffset");
			MidiSynth.NativeFieldInfoPtr_applySFReverb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "applySFReverb");
			MidiSynth.NativeFieldInfoPtr_applySFChorus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "applySFChorus");
			MidiSynth.NativeFieldInfoPtr_applySFFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "applySFFilter");
			MidiSynth.NativeFieldInfoPtr_MPTK_SFReverbAmplify = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_SFReverbAmplify");
			MidiSynth.NativeFieldInfoPtr_MPTK_SFChorusAmplify = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_SFChorusAmplify");
			MidiSynth.NativeFieldInfoPtr_reverb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverb");
			MidiSynth.NativeFieldInfoPtr_fx_reverb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "fx_reverb");
			MidiSynth.NativeFieldInfoPtr_chorus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorus");
			MidiSynth.NativeFieldInfoPtr_fx_chorus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "fx_chorus");
			MidiSynth.NativeFieldInfoPtr_sfReverbRoomSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfReverbRoomSize");
			MidiSynth.NativeFieldInfoPtr_sfReverbDamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfReverbDamp");
			MidiSynth.NativeFieldInfoPtr_sfReverbWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfReverbWidth");
			MidiSynth.NativeFieldInfoPtr_sfReverbLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfReverbLevel");
			MidiSynth.NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_N = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "FLUID_CHORUS_DEFAULT_N");
			MidiSynth.NativeFieldInfoPtr_sfChorusLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfChorusLevel");
			MidiSynth.NativeFieldInfoPtr_sfChorusSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfChorusSpeed");
			MidiSynth.NativeFieldInfoPtr_sfChorusDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfChorusDepth");
			MidiSynth.NativeFieldInfoPtr_sfChorusWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "sfChorusWidth");
			MidiSynth.NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_TYPE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "FLUID_CHORUS_DEFAULT_TYPE");
			MidiSynth.NativeFieldInfoPtr_applyReverb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "applyReverb");
			MidiSynth.NativeFieldInfoPtr_reverbRoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbRoom");
			MidiSynth.NativeFieldInfoPtr_reverbRoomHF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbRoomHF");
			MidiSynth.NativeFieldInfoPtr_reverbRoomLF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbRoomLF");
			MidiSynth.NativeFieldInfoPtr_reverbReflectionLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbReflectionLevel");
			MidiSynth.NativeFieldInfoPtr_reverbReflectionDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbReflectionDelay");
			MidiSynth.NativeFieldInfoPtr_reverbDryLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbDryLevel");
			MidiSynth.NativeFieldInfoPtr_reverbDecayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbDecayTime");
			MidiSynth.NativeFieldInfoPtr_reverbDecayHFRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbDecayHFRatio");
			MidiSynth.NativeFieldInfoPtr_reverbLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbLevel");
			MidiSynth.NativeFieldInfoPtr_reverbDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbDelay");
			MidiSynth.NativeFieldInfoPtr_reverbHfReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbHfReference");
			MidiSynth.NativeFieldInfoPtr_reverbLfReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbLfReference");
			MidiSynth.NativeFieldInfoPtr_reverbDiffusion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbDiffusion");
			MidiSynth.NativeFieldInfoPtr_reverbDensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "reverbDensity");
			MidiSynth.NativeFieldInfoPtr_applyChorus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "applyChorus");
			MidiSynth.NativeFieldInfoPtr_chorusDryMix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorusDryMix");
			MidiSynth.NativeFieldInfoPtr_chorusWetMix1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorusWetMix1");
			MidiSynth.NativeFieldInfoPtr_chorusWetMix2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorusWetMix2");
			MidiSynth.NativeFieldInfoPtr_chorusWetMix3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorusWetMix3");
			MidiSynth.NativeFieldInfoPtr_chorusDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorusDelay");
			MidiSynth.NativeFieldInfoPtr_chorusRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorusRate");
			MidiSynth.NativeFieldInfoPtr_chorusDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "chorusDepth");
			MidiSynth.NativeFieldInfoPtr_isSpatialSynthMaster = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "isSpatialSynthMaster");
			MidiSynth.NativeFieldInfoPtr_MPTK_ModeSpatializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_ModeSpatializer");
			MidiSynth.NativeFieldInfoPtr_MPTK_MaxSpatialSynth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_MaxSpatialSynth");
			MidiSynth.NativeFieldInfoPtr_MPTK_SpatialSynthEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "MPTK_SpatialSynthEnabled");
			MidiSynth.NativeFieldInfoPtr_instrumentPlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "instrumentPlayed");
			MidiSynth.NativeFieldInfoPtr_trackName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "trackName");
			MidiSynth.NativeMethodInfoPtr_get_MPTK_KeepPlayingNonLooped_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679588);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_KeepPlayingNonLooped_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679589);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SynthRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679590);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SynthRate_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679591);
			MidiSynth.NativeMethodInfoPtr_ResetAudio_Private_Static_Void_AudioConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679592);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_IndexSynthRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679593);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_IndexSynthRate_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679594);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_IndexSynthBuffSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679595);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_IndexSynthBuffSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679596);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_MaxDistance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679597);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_MaxDistance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679598);
			MidiSynth.NativeMethodInfoPtr_SetSpatialization_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679599);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_PauseOnDistance_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679600);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_PauseOnDistance_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679601);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_Spatialize_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679602);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_Spatialize_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679603);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SpatialSynthIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679604);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_Volume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679605);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_Volume_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679606);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_Transpose_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679607);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_Transpose_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679608);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_TransExcludedChannel_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679609);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_TransExcludedChannel_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679610);
			MidiSynth.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679611);
			MidiSynth.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679612);
			MidiSynth.NativeMethodInfoPtr_ThreadLeanStartAudio_Public_IEnumerator_1_Single_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679613);
			MidiSynth.NativeMethodInfoPtr_OnAudioConfigurationChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679614);
			MidiSynth.NativeMethodInfoPtr_GetInfoAudio_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679615);
			MidiSynth.NativeMethodInfoPtr_MPTK_InitSynth_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679616);
			MidiSynth.NativeMethodInfoPtr_MPTK_StartSequencerMidi_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679617);
			MidiSynth.NativeMethodInfoPtr_MPTK_StopSynth_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679618);
			MidiSynth.NativeMethodInfoPtr_MPTK_ClearAllSound_Public_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679619);
			MidiSynth.NativeMethodInfoPtr_ThreadClearAllSound_Public_IEnumerator_1_Single_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679620);
			MidiSynth.NativeMethodInfoPtr_MPTK_WaitAllNotesOff_Public_IEnumerator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679621);
			MidiSynth.NativeMethodInfoPtr_ThreadWaitAllStop_Public_IEnumerator_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679622);
			MidiSynth.NativeMethodInfoPtr_ThreadDestroyAllVoice_Protected_IEnumerator_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679623);
			MidiSynth.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679624);
			MidiSynth.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679625);
			MidiSynth.NativeMethodInfoPtr_ResetMidi_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679626);
			MidiSynth.NativeMethodInfoPtr_ResetMPTKChannels_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679627);
			MidiSynth.NativeMethodInfoPtr_MPTK_ResetStat_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679628);
			MidiSynth.NativeMethodInfoPtr_fluid_mod_set_source1_Private_Void_HiMod_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679629);
			MidiSynth.NativeMethodInfoPtr_fluid_mod_set_source2_Private_Void_HiMod_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679630);
			MidiSynth.NativeMethodInfoPtr_fluid_mod_set_dest_Private_Void_HiMod_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679631);
			MidiSynth.NativeMethodInfoPtr_fluid_mod_set_amount_Private_Void_HiMod_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679632);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelInfo_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679633);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelEnableSet_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679634);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelEnableGet_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679635);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelNoteCount_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679636);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelVolumeSet_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679637);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelVolumeGet_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679638);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelPresetGetIndex_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679639);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelBankGetIndex_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679640);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelPresetGetName_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679641);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelControllerGet_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679642);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679643);
			MidiSynth.NativeMethodInfoPtr_CheckParamChannel_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679644);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelForcedPresetGet_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679645);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelForcedPresetSet_Public_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679646);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChannelPresetChange_Public_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679647);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_alloc_voice_Public_fluid_voice_HiSample_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679648);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_kill_by_exclusive_class_Public_Void_fluid_voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679649);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_find_preset_Public_HiPreset_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679650);
			MidiSynth.NativeMethodInfoPtr_CheckBankAndPresetExist_Private_HiPreset_Int32_Int32_ImSoundFont_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679651);
			MidiSynth.NativeMethodInfoPtr_synth_noteon_Public_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679652);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_release_voice_on_same_note_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679653);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_noteoff_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679654);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_soundoff_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679655);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_damp_voices_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679656);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_cc_Public_Void_Int32_MPTKController_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679657);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_modulate_voices_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679658);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_modulate_voices_all_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679659);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_program_change_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679660);
			MidiSynth.NativeMethodInfoPtr_fluid_synth_pitch_bend_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679661);
			MidiSynth.NativeMethodInfoPtr_PlayEvents_Protected_Void_List_1_MPTKEvent_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679662);
			MidiSynth.NativeMethodInfoPtr_StopEvent_Protected_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679663);
			MidiSynth.NativeMethodInfoPtr_MPTK_StopDirectEvent_Public_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679664);
			MidiSynth.NativeMethodInfoPtr_MPTK_PlayDirectEvent_Public_Void_MPTKEvent_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679665);
			MidiSynth.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679666);
			MidiSynth.NativeMethodInfoPtr_WriteAllSamples_Private_Void_Int64_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679667);
			MidiSynth.NativeMethodInfoPtr_ProcessQueueCommand_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679668);
			MidiSynth.NativeMethodInfoPtr_MoveVoiceToFree_Public_Void_fluid_voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679669);
			MidiSynth.NativeMethodInfoPtr_DebugVoice_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679670);
			MidiSynth.NativeMethodInfoPtr_MoveVoiceToFree_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679671);
			MidiSynth.NativeMethodInfoPtr_AutoCleanVoice_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679672);
			MidiSynth.NativeMethodInfoPtr_ThreadMidiPlayer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679673);
			MidiSynth.NativeMethodInfoPtr_PlayMidi_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679674);
			MidiSynth.NativeMethodInfoPtr_add_OnAudioFrameStart_Public_add_Void_OnAudioFrameStartHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679675);
			MidiSynth.NativeMethodInfoPtr_remove_OnAudioFrameStart_Public_rem_Void_OnAudioFrameStartHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679676);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFFilterQModOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679677);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFFilterQModOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679678);
			MidiSynth.NativeMethodInfoPtr_MPTK_SFFilterSetDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679679);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbRoomSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679680);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbRoomSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679681);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbDamp_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679682);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbDamp_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679683);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679684);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679685);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFReverbLevel_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679686);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFReverbLevel_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679687);
			MidiSynth.NativeMethodInfoPtr_MPTK_SFReverbSetDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679688);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusLevel_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679689);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusLevel_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679690);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679691);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusSpeed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679692);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusDepth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679693);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusDepth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679694);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_SFChorusWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679695);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_SFChorusWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679696);
			MidiSynth.NativeMethodInfoPtr_MPTK_SFChorusSetDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679697);
			MidiSynth.NativeMethodInfoPtr_MPTK_ReverbSetDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679698);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplyUnityReverb_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679699);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplyUnityReverb_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679700);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDryLevel_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679701);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDryLevel_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679702);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbRoom_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679703);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbRoom_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679704);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbRoomHF_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679705);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbRoomHF_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679706);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbRoomLF_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679707);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbRoomLF_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679708);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDecayTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679709);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDecayTime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679710);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDecayHFRatio_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679711);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDecayHFRatio_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679712);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbReflectionLevel_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679713);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbReflectionLevel_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679714);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbReflectionDelay_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679715);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbReflectionDelay_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679716);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbLevel_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679717);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbLevel_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679718);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDelay_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679719);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDelay_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679720);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbHFReference_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679721);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbHFReference_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679722);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbLFReference_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679723);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbLFReference_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679724);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDiffusion_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679725);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDiffusion_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679726);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ReverbDensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679727);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ReverbDensity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679728);
			MidiSynth.NativeMethodInfoPtr_MPTK_ChorusSetDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679729);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplyUnityChorus_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679730);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplyUnityChorus_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679731);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusDryMix_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679732);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusDryMix_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679733);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusWetMix1_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679734);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusWetMix1_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679735);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusWetMix2_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679736);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusWetMix2_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679737);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusWetMix3_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679738);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusWetMix3_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679739);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusDelay_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679740);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusDelay_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679741);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679742);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679743);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ChorusDepth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679744);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ChorusDepth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679745);
			MidiSynth.NativeMethodInfoPtr_InitEffect_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679746);
			MidiSynth.NativeMethodInfoPtr_SetParamSfReverb_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679747);
			MidiSynth.NativeMethodInfoPtr_SetParamSfChorus_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679748);
			MidiSynth.NativeMethodInfoPtr_PrepareBufferEffect_Private_Void_byref_Il2CppStructArray_1_Single_byref_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679749);
			MidiSynth.NativeMethodInfoPtr_ProcessEffect_Private_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679750);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_IsSpatialSynthMaster_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679751);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_InstrumentPlayed_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679752);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_TrackName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679753);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplySFFilter_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679754);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplySFFilter_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679755);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplySFReverb_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679756);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplySFReverb_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679757);
			MidiSynth.NativeMethodInfoPtr_get_MPTK_ApplySFChorus_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679758);
			MidiSynth.NativeMethodInfoPtr_set_MPTK_ApplySFChorus_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679759);
			MidiSynth.NativeMethodInfoPtr_PlaySpatialEvent_Private_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679760);
			MidiSynth.NativeMethodInfoPtr_SpatialSendEvents_Protected_Void_List_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679761);
			MidiSynth.NativeMethodInfoPtr_BuildSpatialSynth_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679762);
			MidiSynth.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679763);
			MidiSynth.NativeMethodInfoPtr_RemoveSpatialSynth_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679764);
			MidiSynth.NativeMethodInfoPtr_StartFrame_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679765);
			MidiSynth.NativeMethodInfoPtr_StartMidiEvent_Private_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679766);
			MidiSynth.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, 100679767);
		}

		// Token: 0x060061ED RID: 25069 RVA: 0x000057FC File Offset: 0x000039FC
		public MidiSynth(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x060061EE RID: 25070 RVA: 0x00219064 File Offset: 0x00217264
		// (set) Token: 0x060061EF RID: 25071 RVA: 0x00219098 File Offset: 0x00217298
		public unsafe AudioSource CoreAudioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_CoreAudioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_CoreAudioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x060061F0 RID: 25072 RVA: 0x002190C0 File Offset: 0x002172C0
		// (set) Token: 0x060061F1 RID: 25073 RVA: 0x002190F4 File Offset: 0x002172F4
		public unsafe AudioReverbFilter ReverbFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_ReverbFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioReverbFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_ReverbFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x060061F2 RID: 25074 RVA: 0x0021911C File Offset: 0x0021731C
		// (set) Token: 0x060061F3 RID: 25075 RVA: 0x00219150 File Offset: 0x00217350
		public unsafe AudioChorusFilter ChorusFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_ChorusFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioChorusFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_ChorusFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x060061F4 RID: 25076 RVA: 0x00219178 File Offset: 0x00217378
		// (set) Token: 0x060061F5 RID: 25077 RVA: 0x002191A0 File Offset: 0x002173A0
		public unsafe double timeMidiFromStartPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_timeMidiFromStartPlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_timeMidiFromStartPlay)) = value;
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x060061F6 RID: 25078 RVA: 0x002191C4 File Offset: 0x002173C4
		// (set) Token: 0x060061F7 RID: 25079 RVA: 0x002191EC File Offset: 0x002173EC
		public unsafe int waitThreadMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_waitThreadMidi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_waitThreadMidi)) = value;
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x060061F8 RID: 25080 RVA: 0x00219210 File Offset: 0x00217410
		// (set) Token: 0x060061F9 RID: 25081 RVA: 0x00219238 File Offset: 0x00217438
		public unsafe int DevicePerformance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_DevicePerformance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_DevicePerformance)) = value;
			}
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x060061FA RID: 25082 RVA: 0x0021925C File Offset: 0x0021745C
		// (set) Token: 0x060061FB RID: 25083 RVA: 0x00219284 File Offset: 0x00217484
		public unsafe double lastTimeMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_lastTimeMidi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_lastTimeMidi)) = value;
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x060061FC RID: 25084 RVA: 0x002192A8 File Offset: 0x002174A8
		// (set) Token: 0x060061FD RID: 25085 RVA: 0x002192DC File Offset: 0x002174DC
		public unsafe Stopwatch watchPerfMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_watchPerfMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_watchPerfMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x060061FE RID: 25086 RVA: 0x00219304 File Offset: 0x00217504
		// (set) Token: 0x060061FF RID: 25087 RVA: 0x0021932C File Offset: 0x0021752C
		public unsafe float MaxDspLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MaxDspLoad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MaxDspLoad)) = value;
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06006200 RID: 25088 RVA: 0x00219350 File Offset: 0x00217550
		// (set) Token: 0x06006201 RID: 25089 RVA: 0x0021936E File Offset: 0x0021756E
		public unsafe static int lastIdSynth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_lastIdSynth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_lastIdSynth, (void*)(&value));
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06006202 RID: 25090 RVA: 0x00219380 File Offset: 0x00217580
		// (set) Token: 0x06006203 RID: 25091 RVA: 0x002193A8 File Offset: 0x002175A8
		public unsafe int IdSynth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_IdSynth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_IdSynth)) = value;
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06006204 RID: 25092 RVA: 0x002193CC File Offset: 0x002175CC
		// (set) Token: 0x06006205 RID: 25093 RVA: 0x002193F4 File Offset: 0x002175F4
		public unsafe int IdSession
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_IdSession);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_IdSession)) = value;
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06006206 RID: 25094 RVA: 0x00219418 File Offset: 0x00217618
		// (set) Token: 0x06006207 RID: 25095 RVA: 0x00219440 File Offset: 0x00217640
		public unsafe int FLUID_BUFSIZE
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_FLUID_BUFSIZE);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_FLUID_BUFSIZE)) = value;
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06006208 RID: 25096 RVA: 0x00219464 File Offset: 0x00217664
		// (set) Token: 0x06006209 RID: 25097 RVA: 0x0021948C File Offset: 0x0021768C
		public unsafe int FLUID_MAX_BUFSIZE
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_FLUID_MAX_BUFSIZE);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_FLUID_MAX_BUFSIZE)) = value;
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x0600620A RID: 25098 RVA: 0x002194B0 File Offset: 0x002176B0
		// (set) Token: 0x0600620B RID: 25099 RVA: 0x002194D8 File Offset: 0x002176D8
		public unsafe int AudioBufferLenght
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudioBufferLenght);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudioBufferLenght)) = value;
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x0600620C RID: 25100 RVA: 0x002194FC File Offset: 0x002176FC
		// (set) Token: 0x0600620D RID: 25101 RVA: 0x00219524 File Offset: 0x00217724
		public unsafe int AudioNumBuffers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudioNumBuffers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudioNumBuffers)) = value;
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x0600620E RID: 25102 RVA: 0x00219548 File Offset: 0x00217748
		// (set) Token: 0x0600620F RID: 25103 RVA: 0x00219571 File Offset: 0x00217771
		public unsafe string AudioEngine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudioEngine);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudioEngine), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06006210 RID: 25104 RVA: 0x00219598 File Offset: 0x00217798
		// (set) Token: 0x06006211 RID: 25105 RVA: 0x002195C0 File Offset: 0x002177C0
		public unsafe float OutputRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OutputRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OutputRate)) = value;
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06006212 RID: 25106 RVA: 0x002195E4 File Offset: 0x002177E4
		// (set) Token: 0x06006213 RID: 25107 RVA: 0x0021960C File Offset: 0x0021780C
		public unsafe int DspBufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_DspBufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_DspBufferSize)) = value;
			}
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06006214 RID: 25108 RVA: 0x00219630 File Offset: 0x00217830
		// (set) Token: 0x06006215 RID: 25109 RVA: 0x00219658 File Offset: 0x00217858
		public unsafe bool MPTK_ResetChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ResetChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ResetChannel)) = value;
			}
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06006216 RID: 25110 RVA: 0x0021967C File Offset: 0x0021787C
		// (set) Token: 0x06006217 RID: 25111 RVA: 0x002196A4 File Offset: 0x002178A4
		public unsafe bool playOnlyFirstWave
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_playOnlyFirstWave);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_playOnlyFirstWave)) = value;
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06006218 RID: 25112 RVA: 0x002196C8 File Offset: 0x002178C8
		// (set) Token: 0x06006219 RID: 25113 RVA: 0x002196F0 File Offset: 0x002178F0
		public unsafe bool playNoteOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_playNoteOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_playNoteOff)) = value;
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x0600621A RID: 25114 RVA: 0x00219714 File Offset: 0x00217914
		// (set) Token: 0x0600621B RID: 25115 RVA: 0x0021973C File Offset: 0x0021793C
		public unsafe bool MPTK_EnablePresetDrum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnablePresetDrum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnablePresetDrum)) = value;
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x0600621C RID: 25116 RVA: 0x00219760 File Offset: 0x00217960
		// (set) Token: 0x0600621D RID: 25117 RVA: 0x00219788 File Offset: 0x00217988
		public unsafe bool MPTK_ReleaseSameNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseSameNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseSameNote)) = value;
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x0600621E RID: 25118 RVA: 0x002197AC File Offset: 0x002179AC
		// (set) Token: 0x0600621F RID: 25119 RVA: 0x002197D4 File Offset: 0x002179D4
		public unsafe bool MPTK_KillByExclusiveClass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_KillByExclusiveClass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_KillByExclusiveClass)) = value;
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06006220 RID: 25120 RVA: 0x002197F8 File Offset: 0x002179F8
		// (set) Token: 0x06006221 RID: 25121 RVA: 0x00219820 File Offset: 0x00217A20
		public unsafe float MPTK_ReleaseTimeMod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseTimeMod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseTimeMod)) = value;
			}
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06006222 RID: 25122 RVA: 0x00219844 File Offset: 0x00217A44
		// (set) Token: 0x06006223 RID: 25123 RVA: 0x0021986C File Offset: 0x00217A6C
		public unsafe float MPTK_CutOffVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_CutOffVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_CutOffVolume)) = value;
			}
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06006224 RID: 25124 RVA: 0x00219890 File Offset: 0x00217A90
		// (set) Token: 0x06006225 RID: 25125 RVA: 0x002198B8 File Offset: 0x00217AB8
		public unsafe float MPTK_LeanSynthStarting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_LeanSynthStarting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_LeanSynthStarting)) = value;
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06006226 RID: 25126 RVA: 0x002198DC File Offset: 0x00217ADC
		// (set) Token: 0x06006227 RID: 25127 RVA: 0x00219904 File Offset: 0x00217B04
		public unsafe bool MPTK_AutoBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AutoBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AutoBuffer)) = value;
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06006228 RID: 25128 RVA: 0x00219928 File Offset: 0x00217B28
		// (set) Token: 0x06006229 RID: 25129 RVA: 0x00219950 File Offset: 0x00217B50
		public unsafe int MPTK_AutoCleanVoiceLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AutoCleanVoiceLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AutoCleanVoiceLimit)) = value;
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x0600622A RID: 25130 RVA: 0x00219974 File Offset: 0x00217B74
		// (set) Token: 0x0600622B RID: 25131 RVA: 0x0021999C File Offset: 0x00217B9C
		public unsafe float MPTK_AutoCleanVoiceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AutoCleanVoiceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AutoCleanVoiceTime)) = value;
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x0600622C RID: 25132 RVA: 0x002199C0 File Offset: 0x00217BC0
		// (set) Token: 0x0600622D RID: 25133 RVA: 0x002199E8 File Offset: 0x00217BE8
		public unsafe bool MPTK_ApplyRealTimeModulator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ApplyRealTimeModulator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ApplyRealTimeModulator)) = value;
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x0600622E RID: 25134 RVA: 0x00219A0C File Offset: 0x00217C0C
		// (set) Token: 0x0600622F RID: 25135 RVA: 0x00219A34 File Offset: 0x00217C34
		public unsafe bool MPTK_ApplyModLfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ApplyModLfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ApplyModLfo)) = value;
			}
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06006230 RID: 25136 RVA: 0x00219A58 File Offset: 0x00217C58
		// (set) Token: 0x06006231 RID: 25137 RVA: 0x00219A80 File Offset: 0x00217C80
		public unsafe bool MPTK_ApplyVibLfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ApplyVibLfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ApplyVibLfo)) = value;
			}
		}

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06006232 RID: 25138 RVA: 0x00219AA4 File Offset: 0x00217CA4
		// (set) Token: 0x06006233 RID: 25139 RVA: 0x00219ACC File Offset: 0x00217CCC
		public unsafe float StatDspLoadPCT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadPCT);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadPCT)) = value;
			}
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06006234 RID: 25140 RVA: 0x00219AF0 File Offset: 0x00217CF0
		// (set) Token: 0x06006235 RID: 25141 RVA: 0x00219B18 File Offset: 0x00217D18
		public unsafe float StatDspLoadMIN
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadMIN);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadMIN)) = value;
			}
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06006236 RID: 25142 RVA: 0x00219B3C File Offset: 0x00217D3C
		// (set) Token: 0x06006237 RID: 25143 RVA: 0x00219B64 File Offset: 0x00217D64
		public unsafe float StatDspLoadMAX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadMAX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadMAX)) = value;
			}
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06006238 RID: 25144 RVA: 0x00219B88 File Offset: 0x00217D88
		// (set) Token: 0x06006239 RID: 25145 RVA: 0x00219BB0 File Offset: 0x00217DB0
		public unsafe float StatDspLoadAVG
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadAVG);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadAVG)) = value;
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x0600623A RID: 25146 RVA: 0x00219BD4 File Offset: 0x00217DD4
		// (set) Token: 0x0600623B RID: 25147 RVA: 0x00219BFC File Offset: 0x00217DFC
		public unsafe int StatDspBufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspBufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspBufferSize)) = value;
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x0600623C RID: 25148 RVA: 0x00219C20 File Offset: 0x00217E20
		// (set) Token: 0x0600623D RID: 25149 RVA: 0x00219C48 File Offset: 0x00217E48
		public unsafe int StatDspChannelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspChannelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspChannelCount)) = value;
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x0600623E RID: 25150 RVA: 0x00219C6C File Offset: 0x00217E6C
		// (set) Token: 0x0600623F RID: 25151 RVA: 0x00219CA0 File Offset: 0x00217EA0
		public unsafe MovingAverage StatDspLoadMA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadMA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MovingAverage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDspLoadMA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06006240 RID: 25152 RVA: 0x00219CC8 File Offset: 0x00217EC8
		// (set) Token: 0x06006241 RID: 25153 RVA: 0x00219CF0 File Offset: 0x00217EF0
		public unsafe double StatDeltaThreadMidiMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMS)) = value;
			}
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06006242 RID: 25154 RVA: 0x00219D14 File Offset: 0x00217F14
		// (set) Token: 0x06006243 RID: 25155 RVA: 0x00219D3C File Offset: 0x00217F3C
		public unsafe double StatDeltaThreadMidiMAX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMAX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMAX)) = value;
			}
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06006244 RID: 25156 RVA: 0x00219D60 File Offset: 0x00217F60
		// (set) Token: 0x06006245 RID: 25157 RVA: 0x00219D88 File Offset: 0x00217F88
		public unsafe double StatDeltaThreadMidiMIN
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMIN);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMIN)) = value;
			}
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06006246 RID: 25158 RVA: 0x00219DAC File Offset: 0x00217FAC
		// (set) Token: 0x06006247 RID: 25159 RVA: 0x00219DD4 File Offset: 0x00217FD4
		public unsafe float StatDeltaThreadMidiAVG
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiAVG);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiAVG)) = value;
			}
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06006248 RID: 25160 RVA: 0x00219DF8 File Offset: 0x00217FF8
		// (set) Token: 0x06006249 RID: 25161 RVA: 0x00219E2C File Offset: 0x0021802C
		public unsafe MovingAverage StatDeltaThreadMidiMA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MovingAverage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaThreadMidiMA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x0600624A RID: 25162 RVA: 0x00219E54 File Offset: 0x00218054
		// (set) Token: 0x0600624B RID: 25163 RVA: 0x00219E7C File Offset: 0x0021807C
		public unsafe float StatReadMidiMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatReadMidiMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatReadMidiMS)) = value;
			}
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x0600624C RID: 25164 RVA: 0x00219EA0 File Offset: 0x002180A0
		// (set) Token: 0x0600624D RID: 25165 RVA: 0x00219EC8 File Offset: 0x002180C8
		public unsafe float StatEnqueueMidiMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatEnqueueMidiMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatEnqueueMidiMS)) = value;
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x0600624E RID: 25166 RVA: 0x00219EEC File Offset: 0x002180EC
		// (set) Token: 0x0600624F RID: 25167 RVA: 0x00219F14 File Offset: 0x00218114
		public unsafe float StatProcessMidiMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessMidiMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessMidiMS)) = value;
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06006250 RID: 25168 RVA: 0x00219F38 File Offset: 0x00218138
		// (set) Token: 0x06006251 RID: 25169 RVA: 0x00219F60 File Offset: 0x00218160
		public unsafe float StatProcessMidiMAX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessMidiMAX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessMidiMAX)) = value;
			}
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06006252 RID: 25170 RVA: 0x00219F84 File Offset: 0x00218184
		// (set) Token: 0x06006253 RID: 25171 RVA: 0x00219FAC File Offset: 0x002181AC
		public unsafe double StatDeltaAudioFilterReadMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaAudioFilterReadMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatDeltaAudioFilterReadMS)) = value;
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06006254 RID: 25172 RVA: 0x00219FD0 File Offset: 0x002181D0
		// (set) Token: 0x06006255 RID: 25173 RVA: 0x00219FF8 File Offset: 0x002181F8
		public unsafe float StatAudioFilterReadMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMS)) = value;
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06006256 RID: 25174 RVA: 0x0021A01C File Offset: 0x0021821C
		// (set) Token: 0x06006257 RID: 25175 RVA: 0x0021A044 File Offset: 0x00218244
		public unsafe double StatAudioFilterReadMAX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMAX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMAX)) = value;
			}
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06006258 RID: 25176 RVA: 0x0021A068 File Offset: 0x00218268
		// (set) Token: 0x06006259 RID: 25177 RVA: 0x0021A090 File Offset: 0x00218290
		public unsafe double StatAudioFilterReadMIN
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMIN);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMIN)) = value;
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x0600625A RID: 25178 RVA: 0x0021A0B4 File Offset: 0x002182B4
		// (set) Token: 0x0600625B RID: 25179 RVA: 0x0021A0DC File Offset: 0x002182DC
		public unsafe float StatAudioFilterReadAVG
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadAVG);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadAVG)) = value;
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x0600625C RID: 25180 RVA: 0x0021A100 File Offset: 0x00218300
		// (set) Token: 0x0600625D RID: 25181 RVA: 0x0021A134 File Offset: 0x00218334
		public unsafe MovingAverage StatAudioFilterReadMA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MovingAverage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatAudioFilterReadMA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x0600625E RID: 25182 RVA: 0x0021A15C File Offset: 0x0021835C
		// (set) Token: 0x0600625F RID: 25183 RVA: 0x0021A184 File Offset: 0x00218384
		public unsafe float StatSampleWriteMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatSampleWriteMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatSampleWriteMS)) = value;
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06006260 RID: 25184 RVA: 0x0021A1A8 File Offset: 0x002183A8
		// (set) Token: 0x06006261 RID: 25185 RVA: 0x0021A1D0 File Offset: 0x002183D0
		public unsafe float StatSampleWriteAVG
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatSampleWriteAVG);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatSampleWriteAVG)) = value;
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06006262 RID: 25186 RVA: 0x0021A1F4 File Offset: 0x002183F4
		// (set) Token: 0x06006263 RID: 25187 RVA: 0x0021A228 File Offset: 0x00218428
		public unsafe MovingAverage StatSampleWriteMA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatSampleWriteMA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MovingAverage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatSampleWriteMA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06006264 RID: 25188 RVA: 0x0021A250 File Offset: 0x00218450
		// (set) Token: 0x06006265 RID: 25189 RVA: 0x0021A278 File Offset: 0x00218478
		public unsafe float StatProcessListMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessListMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessListMS)) = value;
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06006266 RID: 25190 RVA: 0x0021A29C File Offset: 0x0021849C
		// (set) Token: 0x06006267 RID: 25191 RVA: 0x0021A2C4 File Offset: 0x002184C4
		public unsafe float StatProcessListAVG
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessListAVG);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessListAVG)) = value;
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06006268 RID: 25192 RVA: 0x0021A2E8 File Offset: 0x002184E8
		// (set) Token: 0x06006269 RID: 25193 RVA: 0x0021A31C File Offset: 0x0021851C
		public unsafe MovingAverage StatProcessListMA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessListMA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MovingAverage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_StatProcessListMA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x0600626A RID: 25194 RVA: 0x0021A344 File Offset: 0x00218544
		// (set) Token: 0x0600626B RID: 25195 RVA: 0x0021A36C File Offset: 0x0021856C
		public unsafe double lastTimePlayCore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_lastTimePlayCore);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_lastTimePlayCore)) = value;
			}
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x0600626C RID: 25196 RVA: 0x0021A390 File Offset: 0x00218590
		// (set) Token: 0x0600626D RID: 25197 RVA: 0x0021A3C4 File Offset: 0x002185C4
		public unsafe Stopwatch watchOnAudioFilterRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_watchOnAudioFilterRead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_watchOnAudioFilterRead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x0600626E RID: 25198 RVA: 0x0021A3EC File Offset: 0x002185EC
		// (set) Token: 0x0600626F RID: 25199 RVA: 0x0021A420 File Offset: 0x00218620
		public unsafe Stopwatch watchMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_watchMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_watchMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06006270 RID: 25200 RVA: 0x0021A448 File Offset: 0x00218648
		// (set) Token: 0x06006271 RID: 25201 RVA: 0x0021A47C File Offset: 0x0021867C
		public unsafe Stopwatch pauseMidi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_pauseMidi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_pauseMidi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06006272 RID: 25202 RVA: 0x0021A4A4 File Offset: 0x002186A4
		// (set) Token: 0x06006273 RID: 25203 RVA: 0x0021A4D8 File Offset: 0x002186D8
		public unsafe Thread midiThread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_midiThread);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_midiThread), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06006274 RID: 25204 RVA: 0x0021A500 File Offset: 0x00218700
		// (set) Token: 0x06006275 RID: 25205 RVA: 0x0021A528 File Offset: 0x00218728
		public unsafe bool needClearingFreeVoices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_needClearingFreeVoices);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_needClearingFreeVoices)) = value;
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06006276 RID: 25206 RVA: 0x0021A54C File Offset: 0x0021874C
		// (set) Token: 0x06006277 RID: 25207 RVA: 0x0021A574 File Offset: 0x00218774
		public unsafe bool keepPlayingNonLooped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_keepPlayingNonLooped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_keepPlayingNonLooped)) = value;
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06006278 RID: 25208 RVA: 0x0021A598 File Offset: 0x00218798
		// (set) Token: 0x06006279 RID: 25209 RVA: 0x0021A5C0 File Offset: 0x002187C0
		public unsafe bool MPTK_CorePlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_CorePlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_CorePlayer)) = value;
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x0600627A RID: 25210 RVA: 0x0021A5E4 File Offset: 0x002187E4
		// (set) Token: 0x0600627B RID: 25211 RVA: 0x0021A60C File Offset: 0x0021880C
		public unsafe bool MPTK_AudioSettingFromUnity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AudioSettingFromUnity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_AudioSettingFromUnity)) = value;
			}
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x0600627C RID: 25212 RVA: 0x0021A630 File Offset: 0x00218830
		// (set) Token: 0x0600627D RID: 25213 RVA: 0x0021A658 File Offset: 0x00218858
		public unsafe bool MPTK_EnableFreeSynthRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnableFreeSynthRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnableFreeSynthRate)) = value;
			}
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x0600627E RID: 25214 RVA: 0x0021A67C File Offset: 0x0021887C
		// (set) Token: 0x0600627F RID: 25215 RVA: 0x0021A6A4 File Offset: 0x002188A4
		public unsafe int indexSynthRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_indexSynthRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_indexSynthRate)) = value;
			}
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06006280 RID: 25216 RVA: 0x0021A6C8 File Offset: 0x002188C8
		// (set) Token: 0x06006281 RID: 25217 RVA: 0x0021A6FC File Offset: 0x002188FC
		public unsafe Il2CppStructArray<int> tabDspBufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_tabDspBufferSize);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_tabDspBufferSize), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06006282 RID: 25218 RVA: 0x0021A724 File Offset: 0x00218924
		// (set) Token: 0x06006283 RID: 25219 RVA: 0x0021A74C File Offset: 0x0021894C
		public unsafe int indexBuffSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_indexBuffSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_indexBuffSize)) = value;
			}
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06006284 RID: 25220 RVA: 0x0021A770 File Offset: 0x00218970
		// (set) Token: 0x06006285 RID: 25221 RVA: 0x0021A798 File Offset: 0x00218998
		public unsafe bool MPTK_DirectSendToPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_DirectSendToPlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_DirectSendToPlayer)) = value;
			}
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06006286 RID: 25222 RVA: 0x0021A7BC File Offset: 0x002189BC
		// (set) Token: 0x06006287 RID: 25223 RVA: 0x0021A7E4 File Offset: 0x002189E4
		public unsafe bool MPTK_EnableChangeTempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnableChangeTempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnableChangeTempo)) = value;
			}
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06006288 RID: 25224 RVA: 0x0021A808 File Offset: 0x00218A08
		// (set) Token: 0x06006289 RID: 25225 RVA: 0x0021A830 File Offset: 0x00218A30
		public unsafe float maxDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_maxDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_maxDistance)) = value;
			}
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x0600628A RID: 25226 RVA: 0x0021A854 File Offset: 0x00218A54
		// (set) Token: 0x0600628B RID: 25227 RVA: 0x0021A87F File Offset: 0x00218A7F
		public unsafe static List<MidiFilePlayer> SpatialSynths
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_SpatialSynths, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiFilePlayer>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_SpatialSynths, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x0600628C RID: 25228 RVA: 0x0021A894 File Offset: 0x00218A94
		// (set) Token: 0x0600628D RID: 25229 RVA: 0x0021A8BC File Offset: 0x00218ABC
		public unsafe int spatialSynthIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_spatialSynthIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_spatialSynthIndex)) = value;
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x0600628E RID: 25230 RVA: 0x0021A8E0 File Offset: 0x00218AE0
		// (set) Token: 0x0600628F RID: 25231 RVA: 0x0021A908 File Offset: 0x00218B08
		public unsafe bool MPTK_EnablePanChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnablePanChange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_EnablePanChange)) = value;
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06006290 RID: 25232 RVA: 0x0021A92C File Offset: 0x00218B2C
		// (set) Token: 0x06006291 RID: 25233 RVA: 0x0021A954 File Offset: 0x00218B54
		public unsafe float volumeGlobal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_volumeGlobal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_volumeGlobal)) = value;
			}
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06006292 RID: 25234 RVA: 0x0021A978 File Offset: 0x00218B78
		// (set) Token: 0x06006293 RID: 25235 RVA: 0x0021A9A0 File Offset: 0x00218BA0
		public unsafe float volumeStartStop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_volumeStartStop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_volumeStartStop)) = value;
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06006294 RID: 25236 RVA: 0x0021A9C4 File Offset: 0x00218BC4
		// (set) Token: 0x06006295 RID: 25237 RVA: 0x0021A9EC File Offset: 0x00218BEC
		public unsafe bool MPTK_LogEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_LogEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_LogEvents)) = value;
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06006296 RID: 25238 RVA: 0x0021AA10 File Offset: 0x00218C10
		// (set) Token: 0x06006297 RID: 25239 RVA: 0x0021AA38 File Offset: 0x00218C38
		public unsafe bool MPTK_LogWave
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_LogWave);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_LogWave)) = value;
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06006298 RID: 25240 RVA: 0x0021AA5C File Offset: 0x00218C5C
		// (set) Token: 0x06006299 RID: 25241 RVA: 0x0021AA84 File Offset: 0x00218C84
		public unsafe int MPTK_StatVoiceCountPlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountPlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountPlaying)) = value;
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x0600629A RID: 25242 RVA: 0x0021AAA8 File Offset: 0x00218CA8
		// (set) Token: 0x0600629B RID: 25243 RVA: 0x0021AAD0 File Offset: 0x00218CD0
		public unsafe int MPTK_StatVoiceCountActive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountActive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountActive)) = value;
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x0600629C RID: 25244 RVA: 0x0021AAF4 File Offset: 0x00218CF4
		// (set) Token: 0x0600629D RID: 25245 RVA: 0x0021AB1C File Offset: 0x00218D1C
		public unsafe int MPTK_StatVoiceCountFree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountFree);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceCountFree)) = value;
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x0600629E RID: 25246 RVA: 0x0021AB40 File Offset: 0x00218D40
		// (set) Token: 0x0600629F RID: 25247 RVA: 0x0021AB68 File Offset: 0x00218D68
		public unsafe float MPTK_StatVoiceRatioReused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceRatioReused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoiceRatioReused)) = value;
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x060062A0 RID: 25248 RVA: 0x0021AB8C File Offset: 0x00218D8C
		// (set) Token: 0x060062A1 RID: 25249 RVA: 0x0021ABB4 File Offset: 0x00218DB4
		public unsafe int MPTK_StatVoicePlayed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoicePlayed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_StatVoicePlayed)) = value;
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x060062A2 RID: 25250 RVA: 0x0021ABD8 File Offset: 0x00218DD8
		// (set) Token: 0x060062A3 RID: 25251 RVA: 0x0021AC0C File Offset: 0x00218E0C
		public unsafe MidiLoad midiLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_midiLoaded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiLoad>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_midiLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x060062A4 RID: 25252 RVA: 0x0021AC34 File Offset: 0x00218E34
		// (set) Token: 0x060062A5 RID: 25253 RVA: 0x0021AC5C File Offset: 0x00218E5C
		public unsafe bool sequencerPause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sequencerPause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sequencerPause)) = value;
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060062A6 RID: 25254 RVA: 0x0021AC80 File Offset: 0x00218E80
		// (set) Token: 0x060062A7 RID: 25255 RVA: 0x0021ACA8 File Offset: 0x00218EA8
		public unsafe double SynthElapsedMilli
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_SynthElapsedMilli);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_SynthElapsedMilli)) = value;
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060062A8 RID: 25256 RVA: 0x0021ACCC File Offset: 0x00218ECC
		// (set) Token: 0x060062A9 RID: 25257 RVA: 0x0021ACF4 File Offset: 0x00218EF4
		public unsafe float timeToPauseMilliSeconde
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_timeToPauseMilliSeconde);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_timeToPauseMilliSeconde)) = value;
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060062AA RID: 25258 RVA: 0x0021AD18 File Offset: 0x00218F18
		// (set) Token: 0x060062AB RID: 25259 RVA: 0x0021AD40 File Offset: 0x00218F40
		public unsafe bool playPause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_playPause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_playPause)) = value;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060062AC RID: 25260 RVA: 0x0021AD64 File Offset: 0x00218F64
		// (set) Token: 0x060062AD RID: 25261 RVA: 0x0021AD8C File Offset: 0x00218F8C
		public unsafe float distanceToListener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_distanceToListener);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_distanceToListener)) = value;
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x060062AE RID: 25262 RVA: 0x0021ADB0 File Offset: 0x00218FB0
		// (set) Token: 0x060062AF RID: 25263 RVA: 0x0021ADD8 File Offset: 0x00218FD8
		public unsafe int transpose
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_transpose);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_transpose)) = value;
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x060062B0 RID: 25264 RVA: 0x0021ADFC File Offset: 0x00218FFC
		// (set) Token: 0x060062B1 RID: 25265 RVA: 0x0021AE24 File Offset: 0x00219024
		public unsafe int transExcludedChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_transExcludedChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_transExcludedChannel)) = value;
			}
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x060062B2 RID: 25266 RVA: 0x0021AE48 File Offset: 0x00219048
		// (set) Token: 0x060062B3 RID: 25267 RVA: 0x0021AE7C File Offset: 0x0021907C
		public unsafe Il2CppReferenceArray<mptk_channel> MptkChannels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MptkChannels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<mptk_channel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MptkChannels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x060062B4 RID: 25268 RVA: 0x0021AEA4 File Offset: 0x002190A4
		// (set) Token: 0x060062B5 RID: 25269 RVA: 0x0021AED8 File Offset: 0x002190D8
		public unsafe Il2CppReferenceArray<fluid_channel> Channels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_Channels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<fluid_channel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_Channels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x060062B6 RID: 25270 RVA: 0x0021AF00 File Offset: 0x00219100
		// (set) Token: 0x060062B7 RID: 25271 RVA: 0x0021AF34 File Offset: 0x00219134
		public unsafe List<fluid_voice> ActiveVoices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_ActiveVoices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<fluid_voice>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_ActiveVoices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x060062B8 RID: 25272 RVA: 0x0021AF5C File Offset: 0x0021915C
		// (set) Token: 0x060062B9 RID: 25273 RVA: 0x0021AF90 File Offset: 0x00219190
		public unsafe List<fluid_voice> FreeVoices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_FreeVoices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<fluid_voice>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_FreeVoices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x060062BA RID: 25274 RVA: 0x0021AFB8 File Offset: 0x002191B8
		// (set) Token: 0x060062BB RID: 25275 RVA: 0x0021AFEC File Offset: 0x002191EC
		public unsafe Queue<MidiSynth.SynthCommand> QueueSynthCommand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_QueueSynthCommand);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<MidiSynth.SynthCommand>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_QueueSynthCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x060062BC RID: 25276 RVA: 0x0021B014 File Offset: 0x00219214
		// (set) Token: 0x060062BD RID: 25277 RVA: 0x0021B048 File Offset: 0x00219248
		public unsafe Queue<List<MPTKEvent>> QueueMidiEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_QueueMidiEvents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<List<MPTKEvent>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_QueueMidiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x060062BE RID: 25278 RVA: 0x0021B070 File Offset: 0x00219270
		// (set) Token: 0x060062BF RID: 25279 RVA: 0x0021B098 File Offset: 0x00219298
		public unsafe fluid_interp InterpolationMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_InterpolationMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_InterpolationMethod)) = value;
			}
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x060062C0 RID: 25280 RVA: 0x0021B0BC File Offset: 0x002192BC
		// (set) Token: 0x060062C1 RID: 25281 RVA: 0x0021B0E4 File Offset: 0x002192E4
		public unsafe float gain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_gain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_gain)) = value;
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x060062C2 RID: 25282 RVA: 0x0021B108 File Offset: 0x00219308
		// (set) Token: 0x060062C3 RID: 25283 RVA: 0x0021B130 File Offset: 0x00219330
		public unsafe bool VerboseSynth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseSynth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseSynth)) = value;
			}
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x060062C4 RID: 25284 RVA: 0x0021B154 File Offset: 0x00219354
		// (set) Token: 0x060062C5 RID: 25285 RVA: 0x0021B17C File Offset: 0x0021937C
		public unsafe bool VerboseOverload
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseOverload);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseOverload)) = value;
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x060062C6 RID: 25286 RVA: 0x0021B1A0 File Offset: 0x002193A0
		// (set) Token: 0x060062C7 RID: 25287 RVA: 0x0021B1C8 File Offset: 0x002193C8
		public unsafe bool VerboseVoice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseVoice);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseVoice)) = value;
			}
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x060062C8 RID: 25288 RVA: 0x0021B1EC File Offset: 0x002193EC
		// (set) Token: 0x060062C9 RID: 25289 RVA: 0x0021B214 File Offset: 0x00219414
		public unsafe bool VerboseKillByExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseKillByExclusive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseKillByExclusive)) = value;
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x060062CA RID: 25290 RVA: 0x0021B238 File Offset: 0x00219438
		// (set) Token: 0x060062CB RID: 25291 RVA: 0x0021B260 File Offset: 0x00219460
		public unsafe bool VerboseGenerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseGenerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseGenerator)) = value;
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x060062CC RID: 25292 RVA: 0x0021B284 File Offset: 0x00219484
		// (set) Token: 0x060062CD RID: 25293 RVA: 0x0021B2AC File Offset: 0x002194AC
		public unsafe bool VerboseCalcGen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseCalcGen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseCalcGen)) = value;
			}
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x060062CE RID: 25294 RVA: 0x0021B2D0 File Offset: 0x002194D0
		// (set) Token: 0x060062CF RID: 25295 RVA: 0x0021B2F8 File Offset: 0x002194F8
		public unsafe bool VerboseController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseController);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseController)) = value;
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x060062D0 RID: 25296 RVA: 0x0021B31C File Offset: 0x0021951C
		// (set) Token: 0x060062D1 RID: 25297 RVA: 0x0021B344 File Offset: 0x00219544
		public unsafe bool VerboseEnvVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseEnvVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseEnvVolume)) = value;
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x060062D2 RID: 25298 RVA: 0x0021B368 File Offset: 0x00219568
		// (set) Token: 0x060062D3 RID: 25299 RVA: 0x0021B390 File Offset: 0x00219590
		public unsafe bool VerboseEnvModulation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseEnvModulation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseEnvModulation)) = value;
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x060062D4 RID: 25300 RVA: 0x0021B3B4 File Offset: 0x002195B4
		// (set) Token: 0x060062D5 RID: 25301 RVA: 0x0021B3DC File Offset: 0x002195DC
		public unsafe bool VerboseFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseFilter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseFilter)) = value;
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x060062D6 RID: 25302 RVA: 0x0021B400 File Offset: 0x00219600
		// (set) Token: 0x060062D7 RID: 25303 RVA: 0x0021B428 File Offset: 0x00219628
		public unsafe bool VerboseVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_VerboseVolume)) = value;
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x060062D8 RID: 25304 RVA: 0x0021B44C File Offset: 0x0021964C
		// (set) Token: 0x060062D9 RID: 25305 RVA: 0x0021B474 File Offset: 0x00219674
		public unsafe fluid_synth_status state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x060062DA RID: 25306 RVA: 0x0021B498 File Offset: 0x00219698
		// (set) Token: 0x060062DB RID: 25307 RVA: 0x0021B4CC File Offset: 0x002196CC
		public unsafe VoiceAudioSource AudiosourceTemplate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudiosourceTemplate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VoiceAudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AudiosourceTemplate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x060062DC RID: 25308 RVA: 0x0021B4F4 File Offset: 0x002196F4
		// (set) Token: 0x060062DD RID: 25309 RVA: 0x0021B51C File Offset: 0x0021971C
		public unsafe bool AdsrSimplified
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AdsrSimplified);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_AdsrSimplified)) = value;
			}
		}

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x060062DE RID: 25310 RVA: 0x0021B540 File Offset: 0x00219740
		// (set) Token: 0x060062DF RID: 25311 RVA: 0x0021B568 File Offset: 0x00219768
		public unsafe bool MPTK_WeakDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_WeakDevice);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_WeakDevice)) = value;
			}
		}

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x060062E0 RID: 25312 RVA: 0x0021B58C File Offset: 0x0021978C
		// (set) Token: 0x060062E1 RID: 25313 RVA: 0x0021B5B4 File Offset: 0x002197B4
		public unsafe uint MPTK_ReleaseTimeMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseTimeMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ReleaseTimeMin)) = value;
			}
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x060062E2 RID: 25314 RVA: 0x0021B5D8 File Offset: 0x002197D8
		// (set) Token: 0x060062E3 RID: 25315 RVA: 0x0021B600 File Offset: 0x00219800
		public unsafe int DampVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_DampVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_DampVolume)) = value;
			}
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x060062E4 RID: 25316 RVA: 0x0021B624 File Offset: 0x00219824
		// (set) Token: 0x060062E5 RID: 25317 RVA: 0x0021B658 File Offset: 0x00219858
		public unsafe EventSynthClass OnEventSynthAwake
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnEventSynthAwake);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventSynthClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnEventSynthAwake), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x060062E6 RID: 25318 RVA: 0x0021B680 File Offset: 0x00219880
		// (set) Token: 0x060062E7 RID: 25319 RVA: 0x0021B6B4 File Offset: 0x002198B4
		public unsafe EventSynthClass OnEventSynthStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnEventSynthStarted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventSynthClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnEventSynthStarted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x060062E8 RID: 25320 RVA: 0x0021B6DC File Offset: 0x002198DC
		// (set) Token: 0x060062E9 RID: 25321 RVA: 0x0021B710 File Offset: 0x00219910
		public unsafe Il2CppStructArray<float> left_buf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_left_buf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_left_buf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x060062EA RID: 25322 RVA: 0x0021B738 File Offset: 0x00219938
		// (set) Token: 0x060062EB RID: 25323 RVA: 0x0021B76C File Offset: 0x0021996C
		public unsafe Il2CppStructArray<float> right_buf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_right_buf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_right_buf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x060062EC RID: 25324 RVA: 0x0021B794 File Offset: 0x00219994
		// (set) Token: 0x060062ED RID: 25325 RVA: 0x0021B7BF File Offset: 0x002199BF
		public unsafe static HiMod default_vel2att_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_vel2att_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_vel2att_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x060062EE RID: 25326 RVA: 0x0021B7D4 File Offset: 0x002199D4
		// (set) Token: 0x060062EF RID: 25327 RVA: 0x0021B7FF File Offset: 0x002199FF
		public unsafe static HiMod default_vel2filter_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_vel2filter_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_vel2filter_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x060062F0 RID: 25328 RVA: 0x0021B814 File Offset: 0x00219A14
		// (set) Token: 0x060062F1 RID: 25329 RVA: 0x0021B83F File Offset: 0x00219A3F
		public unsafe static HiMod default_at2viblfo_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_at2viblfo_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_at2viblfo_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x060062F2 RID: 25330 RVA: 0x0021B854 File Offset: 0x00219A54
		// (set) Token: 0x060062F3 RID: 25331 RVA: 0x0021B87F File Offset: 0x00219A7F
		public unsafe static HiMod default_mod2viblfo_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_mod2viblfo_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_mod2viblfo_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x060062F4 RID: 25332 RVA: 0x0021B894 File Offset: 0x00219A94
		// (set) Token: 0x060062F5 RID: 25333 RVA: 0x0021B8BF File Offset: 0x00219ABF
		public unsafe static HiMod default_att_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_att_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_att_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x060062F6 RID: 25334 RVA: 0x0021B8D4 File Offset: 0x00219AD4
		// (set) Token: 0x060062F7 RID: 25335 RVA: 0x0021B8FF File Offset: 0x00219AFF
		public unsafe static HiMod default_pan_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_pan_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_pan_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x060062F8 RID: 25336 RVA: 0x0021B914 File Offset: 0x00219B14
		// (set) Token: 0x060062F9 RID: 25337 RVA: 0x0021B93F File Offset: 0x00219B3F
		public unsafe static HiMod default_expr_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_expr_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_expr_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x060062FA RID: 25338 RVA: 0x0021B954 File Offset: 0x00219B54
		// (set) Token: 0x060062FB RID: 25339 RVA: 0x0021B97F File Offset: 0x00219B7F
		public unsafe static HiMod default_reverb_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_reverb_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_reverb_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x060062FC RID: 25340 RVA: 0x0021B994 File Offset: 0x00219B94
		// (set) Token: 0x060062FD RID: 25341 RVA: 0x0021B9BF File Offset: 0x00219BBF
		public unsafe static HiMod default_chorus_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_chorus_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_chorus_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x060062FE RID: 25342 RVA: 0x0021B9D4 File Offset: 0x00219BD4
		// (set) Token: 0x060062FF RID: 25343 RVA: 0x0021B9FF File Offset: 0x00219BFF
		public unsafe static HiMod default_pitch_bend_mod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_default_pitch_bend_mod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiMod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_default_pitch_bend_mod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06006300 RID: 25344 RVA: 0x0021BA14 File Offset: 0x00219C14
		// (set) Token: 0x06006301 RID: 25345 RVA: 0x0021BA3C File Offset: 0x00219C3C
		public unsafe int countvoiceReused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_countvoiceReused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_countvoiceReused)) = value;
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06006302 RID: 25346 RVA: 0x0021BA60 File Offset: 0x00219C60
		// (set) Token: 0x06006303 RID: 25347 RVA: 0x0021BA88 File Offset: 0x00219C88
		public unsafe bool showMidiInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showMidiInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showMidiInfo)) = value;
			}
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06006304 RID: 25348 RVA: 0x0021BAAC File Offset: 0x00219CAC
		// (set) Token: 0x06006305 RID: 25349 RVA: 0x0021BAD4 File Offset: 0x00219CD4
		public unsafe bool showSynthParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSynthParameter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSynthParameter)) = value;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06006306 RID: 25350 RVA: 0x0021BAF8 File Offset: 0x00219CF8
		// (set) Token: 0x06006307 RID: 25351 RVA: 0x0021BB20 File Offset: 0x00219D20
		public unsafe bool showSpatialization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSpatialization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSpatialization)) = value;
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06006308 RID: 25352 RVA: 0x0021BB44 File Offset: 0x00219D44
		// (set) Token: 0x06006309 RID: 25353 RVA: 0x0021BB6C File Offset: 0x00219D6C
		public unsafe bool showUnitySynthParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showUnitySynthParameter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showUnitySynthParameter)) = value;
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x0600630A RID: 25354 RVA: 0x0021BB90 File Offset: 0x00219D90
		// (set) Token: 0x0600630B RID: 25355 RVA: 0x0021BBB8 File Offset: 0x00219DB8
		public unsafe bool showUnityPerformanceParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showUnityPerformanceParameter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showUnityPerformanceParameter)) = value;
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x0600630C RID: 25356 RVA: 0x0021BBDC File Offset: 0x00219DDC
		// (set) Token: 0x0600630D RID: 25357 RVA: 0x0021BC04 File Offset: 0x00219E04
		public unsafe bool showSoundFontEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSoundFontEffect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSoundFontEffect)) = value;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x0600630E RID: 25358 RVA: 0x0021BC28 File Offset: 0x00219E28
		// (set) Token: 0x0600630F RID: 25359 RVA: 0x0021BC50 File Offset: 0x00219E50
		public unsafe bool showUnitySynthEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showUnitySynthEffect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showUnitySynthEffect)) = value;
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06006310 RID: 25360 RVA: 0x0021BC74 File Offset: 0x00219E74
		// (set) Token: 0x06006311 RID: 25361 RVA: 0x0021BC9C File Offset: 0x00219E9C
		public unsafe bool showMidiParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showMidiParameter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showMidiParameter)) = value;
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06006312 RID: 25362 RVA: 0x0021BCC0 File Offset: 0x00219EC0
		// (set) Token: 0x06006313 RID: 25363 RVA: 0x0021BCE8 File Offset: 0x00219EE8
		public unsafe bool showSynthEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSynthEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showSynthEvents)) = value;
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06006314 RID: 25364 RVA: 0x0021BD0C File Offset: 0x00219F0C
		// (set) Token: 0x06006315 RID: 25365 RVA: 0x0021BD34 File Offset: 0x00219F34
		public unsafe bool showEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showEvents)) = value;
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06006316 RID: 25366 RVA: 0x0021BD58 File Offset: 0x00219F58
		// (set) Token: 0x06006317 RID: 25367 RVA: 0x0021BD80 File Offset: 0x00219F80
		public unsafe bool showDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_showDefault)) = value;
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06006318 RID: 25368 RVA: 0x0021BDA4 File Offset: 0x00219FA4
		// (set) Token: 0x06006319 RID: 25369 RVA: 0x0021BDCC File Offset: 0x00219FCC
		public unsafe bool spatialize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_spatialize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_spatialize)) = value;
			}
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x0600631A RID: 25370 RVA: 0x0021BDF0 File Offset: 0x00219FF0
		// (set) Token: 0x0600631B RID: 25371 RVA: 0x0021BE24 File Offset: 0x0021A024
		public unsafe Il2CppStructArray<int> histoDspSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_histoDspSize);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_histoDspSize), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x0600631C RID: 25372 RVA: 0x0021BE4C File Offset: 0x0021A04C
		// (set) Token: 0x0600631D RID: 25373 RVA: 0x0021BE74 File Offset: 0x0021A074
		public unsafe int histoCurrent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_histoCurrent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_histoCurrent)) = value;
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x0600631E RID: 25374 RVA: 0x0021BE98 File Offset: 0x0021A098
		// (set) Token: 0x0600631F RID: 25375 RVA: 0x0021BECC File Offset: 0x0021A0CC
		public unsafe MidiSynth.OnAudioFrameStartHandler OnAudioFrameStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnAudioFrameStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth.OnAudioFrameStartHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnAudioFrameStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06006320 RID: 25376 RVA: 0x0021BEF4 File Offset: 0x0021A0F4
		// (set) Token: 0x06006321 RID: 25377 RVA: 0x0021BF28 File Offset: 0x0021A128
		public unsafe Action<MPTKEvent> OnMidiEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnMidiEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MPTKEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_OnMidiEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06006322 RID: 25378 RVA: 0x0021BF50 File Offset: 0x0021A150
		// (set) Token: 0x06006323 RID: 25379 RVA: 0x0021BF78 File Offset: 0x0021A178
		public unsafe float MPTK_SFFilterFreqOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SFFilterFreqOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SFFilterFreqOffset)) = value;
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06006324 RID: 25380 RVA: 0x0021BF9C File Offset: 0x0021A19C
		// (set) Token: 0x06006325 RID: 25381 RVA: 0x0021BFC4 File Offset: 0x0021A1C4
		public unsafe float filterQModOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_filterQModOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_filterQModOffset)) = value;
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06006326 RID: 25382 RVA: 0x0021BFE8 File Offset: 0x0021A1E8
		// (set) Token: 0x06006327 RID: 25383 RVA: 0x0021C010 File Offset: 0x0021A210
		public unsafe bool applySFReverb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applySFReverb);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applySFReverb)) = value;
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06006328 RID: 25384 RVA: 0x0021C034 File Offset: 0x0021A234
		// (set) Token: 0x06006329 RID: 25385 RVA: 0x0021C05C File Offset: 0x0021A25C
		public unsafe bool applySFChorus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applySFChorus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applySFChorus)) = value;
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x0600632A RID: 25386 RVA: 0x0021C080 File Offset: 0x0021A280
		// (set) Token: 0x0600632B RID: 25387 RVA: 0x0021C0A8 File Offset: 0x0021A2A8
		public unsafe bool applySFFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applySFFilter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applySFFilter)) = value;
			}
		}

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x0600632C RID: 25388 RVA: 0x0021C0CC File Offset: 0x0021A2CC
		// (set) Token: 0x0600632D RID: 25389 RVA: 0x0021C0F4 File Offset: 0x0021A2F4
		public unsafe float MPTK_SFReverbAmplify
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SFReverbAmplify);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SFReverbAmplify)) = value;
			}
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x0600632E RID: 25390 RVA: 0x0021C118 File Offset: 0x0021A318
		// (set) Token: 0x0600632F RID: 25391 RVA: 0x0021C140 File Offset: 0x0021A340
		public unsafe float MPTK_SFChorusAmplify
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SFChorusAmplify);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SFChorusAmplify)) = value;
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x06006330 RID: 25392 RVA: 0x0021C164 File Offset: 0x0021A364
		// (set) Token: 0x06006331 RID: 25393 RVA: 0x0021C198 File Offset: 0x0021A398
		public unsafe fluid_revmodel reverb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<fluid_revmodel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x06006332 RID: 25394 RVA: 0x0021C1C0 File Offset: 0x0021A3C0
		// (set) Token: 0x06006333 RID: 25395 RVA: 0x0021C1F4 File Offset: 0x0021A3F4
		public unsafe Il2CppStructArray<float> fx_reverb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_fx_reverb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_fx_reverb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06006334 RID: 25396 RVA: 0x0021C21C File Offset: 0x0021A41C
		// (set) Token: 0x06006335 RID: 25397 RVA: 0x0021C250 File Offset: 0x0021A450
		public unsafe fluid_chorus chorus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<fluid_chorus>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06006336 RID: 25398 RVA: 0x0021C278 File Offset: 0x0021A478
		// (set) Token: 0x06006337 RID: 25399 RVA: 0x0021C2AC File Offset: 0x0021A4AC
		public unsafe Il2CppStructArray<float> fx_chorus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_fx_chorus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_fx_chorus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06006338 RID: 25400 RVA: 0x0021C2D4 File Offset: 0x0021A4D4
		// (set) Token: 0x06006339 RID: 25401 RVA: 0x0021C2FC File Offset: 0x0021A4FC
		public unsafe float sfReverbRoomSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbRoomSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbRoomSize)) = value;
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x0600633A RID: 25402 RVA: 0x0021C320 File Offset: 0x0021A520
		// (set) Token: 0x0600633B RID: 25403 RVA: 0x0021C348 File Offset: 0x0021A548
		public unsafe float sfReverbDamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbDamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbDamp)) = value;
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x0600633C RID: 25404 RVA: 0x0021C36C File Offset: 0x0021A56C
		// (set) Token: 0x0600633D RID: 25405 RVA: 0x0021C394 File Offset: 0x0021A594
		public unsafe float sfReverbWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbWidth)) = value;
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x0600633E RID: 25406 RVA: 0x0021C3B8 File Offset: 0x0021A5B8
		// (set) Token: 0x0600633F RID: 25407 RVA: 0x0021C3E0 File Offset: 0x0021A5E0
		public unsafe float sfReverbLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfReverbLevel)) = value;
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06006340 RID: 25408 RVA: 0x0021C404 File Offset: 0x0021A604
		// (set) Token: 0x06006341 RID: 25409 RVA: 0x0021C422 File Offset: 0x0021A622
		public unsafe static int FLUID_CHORUS_DEFAULT_N
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_N, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_N, (void*)(&value));
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06006342 RID: 25410 RVA: 0x0021C434 File Offset: 0x0021A634
		// (set) Token: 0x06006343 RID: 25411 RVA: 0x0021C45C File Offset: 0x0021A65C
		public unsafe float sfChorusLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusLevel)) = value;
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06006344 RID: 25412 RVA: 0x0021C480 File Offset: 0x0021A680
		// (set) Token: 0x06006345 RID: 25413 RVA: 0x0021C4A8 File Offset: 0x0021A6A8
		public unsafe float sfChorusSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusSpeed)) = value;
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06006346 RID: 25414 RVA: 0x0021C4CC File Offset: 0x0021A6CC
		// (set) Token: 0x06006347 RID: 25415 RVA: 0x0021C4F4 File Offset: 0x0021A6F4
		public unsafe float sfChorusDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusDepth)) = value;
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06006348 RID: 25416 RVA: 0x0021C518 File Offset: 0x0021A718
		// (set) Token: 0x06006349 RID: 25417 RVA: 0x0021C540 File Offset: 0x0021A740
		public unsafe float sfChorusWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_sfChorusWidth)) = value;
			}
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x0600634A RID: 25418 RVA: 0x0021C564 File Offset: 0x0021A764
		// (set) Token: 0x0600634B RID: 25419 RVA: 0x0021C582 File Offset: 0x0021A782
		public unsafe static fluid_chorus.fluid_chorus_mod FLUID_CHORUS_DEFAULT_TYPE
		{
			get
			{
				fluid_chorus.fluid_chorus_mod fluid_chorus_mod;
				IL2CPP.il2cpp_field_static_get_value(MidiSynth.NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_TYPE, (void*)(&fluid_chorus_mod));
				return fluid_chorus_mod;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSynth.NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_TYPE, (void*)(&value));
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x0600634C RID: 25420 RVA: 0x0021C594 File Offset: 0x0021A794
		// (set) Token: 0x0600634D RID: 25421 RVA: 0x0021C5BC File Offset: 0x0021A7BC
		public unsafe bool applyReverb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applyReverb);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applyReverb)) = value;
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x0600634E RID: 25422 RVA: 0x0021C5E0 File Offset: 0x0021A7E0
		// (set) Token: 0x0600634F RID: 25423 RVA: 0x0021C608 File Offset: 0x0021A808
		public unsafe float reverbRoom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbRoom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbRoom)) = value;
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x06006350 RID: 25424 RVA: 0x0021C62C File Offset: 0x0021A82C
		// (set) Token: 0x06006351 RID: 25425 RVA: 0x0021C654 File Offset: 0x0021A854
		public unsafe float reverbRoomHF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbRoomHF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbRoomHF)) = value;
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x06006352 RID: 25426 RVA: 0x0021C678 File Offset: 0x0021A878
		// (set) Token: 0x06006353 RID: 25427 RVA: 0x0021C6A0 File Offset: 0x0021A8A0
		public unsafe float reverbRoomLF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbRoomLF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbRoomLF)) = value;
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06006354 RID: 25428 RVA: 0x0021C6C4 File Offset: 0x0021A8C4
		// (set) Token: 0x06006355 RID: 25429 RVA: 0x0021C6EC File Offset: 0x0021A8EC
		public unsafe float reverbReflectionLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbReflectionLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbReflectionLevel)) = value;
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06006356 RID: 25430 RVA: 0x0021C710 File Offset: 0x0021A910
		// (set) Token: 0x06006357 RID: 25431 RVA: 0x0021C738 File Offset: 0x0021A938
		public unsafe float reverbReflectionDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbReflectionDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbReflectionDelay)) = value;
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06006358 RID: 25432 RVA: 0x0021C75C File Offset: 0x0021A95C
		// (set) Token: 0x06006359 RID: 25433 RVA: 0x0021C784 File Offset: 0x0021A984
		public unsafe float reverbDryLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDryLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDryLevel)) = value;
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x0600635A RID: 25434 RVA: 0x0021C7A8 File Offset: 0x0021A9A8
		// (set) Token: 0x0600635B RID: 25435 RVA: 0x0021C7D0 File Offset: 0x0021A9D0
		public unsafe float reverbDecayTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDecayTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDecayTime)) = value;
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x0600635C RID: 25436 RVA: 0x0021C7F4 File Offset: 0x0021A9F4
		// (set) Token: 0x0600635D RID: 25437 RVA: 0x0021C81C File Offset: 0x0021AA1C
		public unsafe float reverbDecayHFRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDecayHFRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDecayHFRatio)) = value;
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x0600635E RID: 25438 RVA: 0x0021C840 File Offset: 0x0021AA40
		// (set) Token: 0x0600635F RID: 25439 RVA: 0x0021C868 File Offset: 0x0021AA68
		public unsafe float reverbLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbLevel)) = value;
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x06006360 RID: 25440 RVA: 0x0021C88C File Offset: 0x0021AA8C
		// (set) Token: 0x06006361 RID: 25441 RVA: 0x0021C8B4 File Offset: 0x0021AAB4
		public unsafe float reverbDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDelay)) = value;
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x06006362 RID: 25442 RVA: 0x0021C8D8 File Offset: 0x0021AAD8
		// (set) Token: 0x06006363 RID: 25443 RVA: 0x0021C900 File Offset: 0x0021AB00
		public unsafe float reverbHfReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbHfReference);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbHfReference)) = value;
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06006364 RID: 25444 RVA: 0x0021C924 File Offset: 0x0021AB24
		// (set) Token: 0x06006365 RID: 25445 RVA: 0x0021C94C File Offset: 0x0021AB4C
		public unsafe float reverbLfReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbLfReference);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbLfReference)) = value;
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06006366 RID: 25446 RVA: 0x0021C970 File Offset: 0x0021AB70
		// (set) Token: 0x06006367 RID: 25447 RVA: 0x0021C998 File Offset: 0x0021AB98
		public unsafe float reverbDiffusion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDiffusion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDiffusion)) = value;
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06006368 RID: 25448 RVA: 0x0021C9BC File Offset: 0x0021ABBC
		// (set) Token: 0x06006369 RID: 25449 RVA: 0x0021C9E4 File Offset: 0x0021ABE4
		public unsafe float reverbDensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_reverbDensity)) = value;
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x0600636A RID: 25450 RVA: 0x0021CA08 File Offset: 0x0021AC08
		// (set) Token: 0x0600636B RID: 25451 RVA: 0x0021CA30 File Offset: 0x0021AC30
		public unsafe bool applyChorus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applyChorus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_applyChorus)) = value;
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x0600636C RID: 25452 RVA: 0x0021CA54 File Offset: 0x0021AC54
		// (set) Token: 0x0600636D RID: 25453 RVA: 0x0021CA7C File Offset: 0x0021AC7C
		public unsafe float chorusDryMix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusDryMix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusDryMix)) = value;
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x0600636E RID: 25454 RVA: 0x0021CAA0 File Offset: 0x0021ACA0
		// (set) Token: 0x0600636F RID: 25455 RVA: 0x0021CAC8 File Offset: 0x0021ACC8
		public unsafe float chorusWetMix1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusWetMix1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusWetMix1)) = value;
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06006370 RID: 25456 RVA: 0x0021CAEC File Offset: 0x0021ACEC
		// (set) Token: 0x06006371 RID: 25457 RVA: 0x0021CB14 File Offset: 0x0021AD14
		public unsafe float chorusWetMix2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusWetMix2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusWetMix2)) = value;
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x06006372 RID: 25458 RVA: 0x0021CB38 File Offset: 0x0021AD38
		// (set) Token: 0x06006373 RID: 25459 RVA: 0x0021CB60 File Offset: 0x0021AD60
		public unsafe float chorusWetMix3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusWetMix3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusWetMix3)) = value;
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06006374 RID: 25460 RVA: 0x0021CB84 File Offset: 0x0021AD84
		// (set) Token: 0x06006375 RID: 25461 RVA: 0x0021CBAC File Offset: 0x0021ADAC
		public unsafe float chorusDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusDelay)) = value;
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06006376 RID: 25462 RVA: 0x0021CBD0 File Offset: 0x0021ADD0
		// (set) Token: 0x06006377 RID: 25463 RVA: 0x0021CBF8 File Offset: 0x0021ADF8
		public unsafe float chorusRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusRate)) = value;
			}
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06006378 RID: 25464 RVA: 0x0021CC1C File Offset: 0x0021AE1C
		// (set) Token: 0x06006379 RID: 25465 RVA: 0x0021CC44 File Offset: 0x0021AE44
		public unsafe float chorusDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_chorusDepth)) = value;
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x0600637A RID: 25466 RVA: 0x0021CC68 File Offset: 0x0021AE68
		// (set) Token: 0x0600637B RID: 25467 RVA: 0x0021CC90 File Offset: 0x0021AE90
		public unsafe bool isSpatialSynthMaster
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_isSpatialSynthMaster);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_isSpatialSynthMaster)) = value;
			}
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x0600637C RID: 25468 RVA: 0x0021CCB4 File Offset: 0x0021AEB4
		// (set) Token: 0x0600637D RID: 25469 RVA: 0x0021CCDC File Offset: 0x0021AEDC
		public unsafe MidiSynth.ModeSpatializer MPTK_ModeSpatializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ModeSpatializer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_ModeSpatializer)) = value;
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x0600637E RID: 25470 RVA: 0x0021CD00 File Offset: 0x0021AF00
		// (set) Token: 0x0600637F RID: 25471 RVA: 0x0021CD28 File Offset: 0x0021AF28
		public unsafe int MPTK_MaxSpatialSynth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_MaxSpatialSynth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_MaxSpatialSynth)) = value;
			}
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x06006380 RID: 25472 RVA: 0x0021CD4C File Offset: 0x0021AF4C
		// (set) Token: 0x06006381 RID: 25473 RVA: 0x0021CD74 File Offset: 0x0021AF74
		public unsafe bool MPTK_SpatialSynthEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SpatialSynthEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_MPTK_SpatialSynthEnabled)) = value;
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06006382 RID: 25474 RVA: 0x0021CD98 File Offset: 0x0021AF98
		// (set) Token: 0x06006383 RID: 25475 RVA: 0x0021CDC1 File Offset: 0x0021AFC1
		public unsafe string instrumentPlayed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_instrumentPlayed);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_instrumentPlayed), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06006384 RID: 25476 RVA: 0x0021CDE8 File Offset: 0x0021AFE8
		// (set) Token: 0x06006385 RID: 25477 RVA: 0x0021CE11 File Offset: 0x0021B011
		public unsafe string trackName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_trackName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.NativeFieldInfoPtr_trackName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040050F0 RID: 20720
		private static readonly IntPtr NativeFieldInfoPtr_CoreAudioSource;

		// Token: 0x040050F1 RID: 20721
		private static readonly IntPtr NativeFieldInfoPtr_ReverbFilter;

		// Token: 0x040050F2 RID: 20722
		private static readonly IntPtr NativeFieldInfoPtr_ChorusFilter;

		// Token: 0x040050F3 RID: 20723
		private static readonly IntPtr NativeFieldInfoPtr_timeMidiFromStartPlay;

		// Token: 0x040050F4 RID: 20724
		private static readonly IntPtr NativeFieldInfoPtr_waitThreadMidi;

		// Token: 0x040050F5 RID: 20725
		private static readonly IntPtr NativeFieldInfoPtr_DevicePerformance;

		// Token: 0x040050F6 RID: 20726
		private static readonly IntPtr NativeFieldInfoPtr_lastTimeMidi;

		// Token: 0x040050F7 RID: 20727
		private static readonly IntPtr NativeFieldInfoPtr_watchPerfMidi;

		// Token: 0x040050F8 RID: 20728
		private static readonly IntPtr NativeFieldInfoPtr_MaxDspLoad;

		// Token: 0x040050F9 RID: 20729
		private static readonly IntPtr NativeFieldInfoPtr_lastIdSynth;

		// Token: 0x040050FA RID: 20730
		private static readonly IntPtr NativeFieldInfoPtr_IdSynth;

		// Token: 0x040050FB RID: 20731
		private static readonly IntPtr NativeFieldInfoPtr_IdSession;

		// Token: 0x040050FC RID: 20732
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_BUFSIZE;

		// Token: 0x040050FD RID: 20733
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_MAX_BUFSIZE;

		// Token: 0x040050FE RID: 20734
		private static readonly IntPtr NativeFieldInfoPtr_AudioBufferLenght;

		// Token: 0x040050FF RID: 20735
		private static readonly IntPtr NativeFieldInfoPtr_AudioNumBuffers;

		// Token: 0x04005100 RID: 20736
		private static readonly IntPtr NativeFieldInfoPtr_AudioEngine;

		// Token: 0x04005101 RID: 20737
		private static readonly IntPtr NativeFieldInfoPtr_OutputRate;

		// Token: 0x04005102 RID: 20738
		private static readonly IntPtr NativeFieldInfoPtr_DspBufferSize;

		// Token: 0x04005103 RID: 20739
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ResetChannel;

		// Token: 0x04005104 RID: 20740
		private static readonly IntPtr NativeFieldInfoPtr_playOnlyFirstWave;

		// Token: 0x04005105 RID: 20741
		private static readonly IntPtr NativeFieldInfoPtr_playNoteOff;

		// Token: 0x04005106 RID: 20742
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_EnablePresetDrum;

		// Token: 0x04005107 RID: 20743
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ReleaseSameNote;

		// Token: 0x04005108 RID: 20744
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KillByExclusiveClass;

		// Token: 0x04005109 RID: 20745
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ReleaseTimeMod;

		// Token: 0x0400510A RID: 20746
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_CutOffVolume;

		// Token: 0x0400510B RID: 20747
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LeanSynthStarting;

		// Token: 0x0400510C RID: 20748
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_AutoBuffer;

		// Token: 0x0400510D RID: 20749
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_AutoCleanVoiceLimit;

		// Token: 0x0400510E RID: 20750
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_AutoCleanVoiceTime;

		// Token: 0x0400510F RID: 20751
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ApplyRealTimeModulator;

		// Token: 0x04005110 RID: 20752
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ApplyModLfo;

		// Token: 0x04005111 RID: 20753
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ApplyVibLfo;

		// Token: 0x04005112 RID: 20754
		private static readonly IntPtr NativeFieldInfoPtr_StatDspLoadPCT;

		// Token: 0x04005113 RID: 20755
		private static readonly IntPtr NativeFieldInfoPtr_StatDspLoadMIN;

		// Token: 0x04005114 RID: 20756
		private static readonly IntPtr NativeFieldInfoPtr_StatDspLoadMAX;

		// Token: 0x04005115 RID: 20757
		private static readonly IntPtr NativeFieldInfoPtr_StatDspLoadAVG;

		// Token: 0x04005116 RID: 20758
		private static readonly IntPtr NativeFieldInfoPtr_StatDspBufferSize;

		// Token: 0x04005117 RID: 20759
		private static readonly IntPtr NativeFieldInfoPtr_StatDspChannelCount;

		// Token: 0x04005118 RID: 20760
		private static readonly IntPtr NativeFieldInfoPtr_StatDspLoadMA;

		// Token: 0x04005119 RID: 20761
		private static readonly IntPtr NativeFieldInfoPtr_StatDeltaThreadMidiMS;

		// Token: 0x0400511A RID: 20762
		private static readonly IntPtr NativeFieldInfoPtr_StatDeltaThreadMidiMAX;

		// Token: 0x0400511B RID: 20763
		private static readonly IntPtr NativeFieldInfoPtr_StatDeltaThreadMidiMIN;

		// Token: 0x0400511C RID: 20764
		private static readonly IntPtr NativeFieldInfoPtr_StatDeltaThreadMidiAVG;

		// Token: 0x0400511D RID: 20765
		private static readonly IntPtr NativeFieldInfoPtr_StatDeltaThreadMidiMA;

		// Token: 0x0400511E RID: 20766
		private static readonly IntPtr NativeFieldInfoPtr_StatReadMidiMS;

		// Token: 0x0400511F RID: 20767
		private static readonly IntPtr NativeFieldInfoPtr_StatEnqueueMidiMS;

		// Token: 0x04005120 RID: 20768
		private static readonly IntPtr NativeFieldInfoPtr_StatProcessMidiMS;

		// Token: 0x04005121 RID: 20769
		private static readonly IntPtr NativeFieldInfoPtr_StatProcessMidiMAX;

		// Token: 0x04005122 RID: 20770
		private static readonly IntPtr NativeFieldInfoPtr_StatDeltaAudioFilterReadMS;

		// Token: 0x04005123 RID: 20771
		private static readonly IntPtr NativeFieldInfoPtr_StatAudioFilterReadMS;

		// Token: 0x04005124 RID: 20772
		private static readonly IntPtr NativeFieldInfoPtr_StatAudioFilterReadMAX;

		// Token: 0x04005125 RID: 20773
		private static readonly IntPtr NativeFieldInfoPtr_StatAudioFilterReadMIN;

		// Token: 0x04005126 RID: 20774
		private static readonly IntPtr NativeFieldInfoPtr_StatAudioFilterReadAVG;

		// Token: 0x04005127 RID: 20775
		private static readonly IntPtr NativeFieldInfoPtr_StatAudioFilterReadMA;

		// Token: 0x04005128 RID: 20776
		private static readonly IntPtr NativeFieldInfoPtr_StatSampleWriteMS;

		// Token: 0x04005129 RID: 20777
		private static readonly IntPtr NativeFieldInfoPtr_StatSampleWriteAVG;

		// Token: 0x0400512A RID: 20778
		private static readonly IntPtr NativeFieldInfoPtr_StatSampleWriteMA;

		// Token: 0x0400512B RID: 20779
		private static readonly IntPtr NativeFieldInfoPtr_StatProcessListMS;

		// Token: 0x0400512C RID: 20780
		private static readonly IntPtr NativeFieldInfoPtr_StatProcessListAVG;

		// Token: 0x0400512D RID: 20781
		private static readonly IntPtr NativeFieldInfoPtr_StatProcessListMA;

		// Token: 0x0400512E RID: 20782
		private static readonly IntPtr NativeFieldInfoPtr_lastTimePlayCore;

		// Token: 0x0400512F RID: 20783
		private static readonly IntPtr NativeFieldInfoPtr_watchOnAudioFilterRead;

		// Token: 0x04005130 RID: 20784
		private static readonly IntPtr NativeFieldInfoPtr_watchMidi;

		// Token: 0x04005131 RID: 20785
		private static readonly IntPtr NativeFieldInfoPtr_pauseMidi;

		// Token: 0x04005132 RID: 20786
		private static readonly IntPtr NativeFieldInfoPtr_midiThread;

		// Token: 0x04005133 RID: 20787
		private static readonly IntPtr NativeFieldInfoPtr_needClearingFreeVoices;

		// Token: 0x04005134 RID: 20788
		private static readonly IntPtr NativeFieldInfoPtr_keepPlayingNonLooped;

		// Token: 0x04005135 RID: 20789
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_CorePlayer;

		// Token: 0x04005136 RID: 20790
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_AudioSettingFromUnity;

		// Token: 0x04005137 RID: 20791
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_EnableFreeSynthRate;

		// Token: 0x04005138 RID: 20792
		private static readonly IntPtr NativeFieldInfoPtr_indexSynthRate;

		// Token: 0x04005139 RID: 20793
		private static readonly IntPtr NativeFieldInfoPtr_tabDspBufferSize;

		// Token: 0x0400513A RID: 20794
		private static readonly IntPtr NativeFieldInfoPtr_indexBuffSize;

		// Token: 0x0400513B RID: 20795
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_DirectSendToPlayer;

		// Token: 0x0400513C RID: 20796
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_EnableChangeTempo;

		// Token: 0x0400513D RID: 20797
		private static readonly IntPtr NativeFieldInfoPtr_maxDistance;

		// Token: 0x0400513E RID: 20798
		private static readonly IntPtr NativeFieldInfoPtr_SpatialSynths;

		// Token: 0x0400513F RID: 20799
		private static readonly IntPtr NativeFieldInfoPtr_spatialSynthIndex;

		// Token: 0x04005140 RID: 20800
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_EnablePanChange;

		// Token: 0x04005141 RID: 20801
		private static readonly IntPtr NativeFieldInfoPtr_volumeGlobal;

		// Token: 0x04005142 RID: 20802
		private static readonly IntPtr NativeFieldInfoPtr_volumeStartStop;

		// Token: 0x04005143 RID: 20803
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LogEvents;

		// Token: 0x04005144 RID: 20804
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LogWave;

		// Token: 0x04005145 RID: 20805
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_StatVoiceCountPlaying;

		// Token: 0x04005146 RID: 20806
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_StatVoiceCountActive;

		// Token: 0x04005147 RID: 20807
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_StatVoiceCountFree;

		// Token: 0x04005148 RID: 20808
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_StatVoiceRatioReused;

		// Token: 0x04005149 RID: 20809
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_StatVoicePlayed;

		// Token: 0x0400514A RID: 20810
		private static readonly IntPtr NativeFieldInfoPtr_midiLoaded;

		// Token: 0x0400514B RID: 20811
		private static readonly IntPtr NativeFieldInfoPtr_sequencerPause;

		// Token: 0x0400514C RID: 20812
		private static readonly IntPtr NativeFieldInfoPtr_SynthElapsedMilli;

		// Token: 0x0400514D RID: 20813
		private static readonly IntPtr NativeFieldInfoPtr_timeToPauseMilliSeconde;

		// Token: 0x0400514E RID: 20814
		private static readonly IntPtr NativeFieldInfoPtr_playPause;

		// Token: 0x0400514F RID: 20815
		private static readonly IntPtr NativeFieldInfoPtr_distanceToListener;

		// Token: 0x04005150 RID: 20816
		private static readonly IntPtr NativeFieldInfoPtr_transpose;

		// Token: 0x04005151 RID: 20817
		private static readonly IntPtr NativeFieldInfoPtr_transExcludedChannel;

		// Token: 0x04005152 RID: 20818
		private static readonly IntPtr NativeFieldInfoPtr_MptkChannels;

		// Token: 0x04005153 RID: 20819
		private static readonly IntPtr NativeFieldInfoPtr_Channels;

		// Token: 0x04005154 RID: 20820
		private static readonly IntPtr NativeFieldInfoPtr_ActiveVoices;

		// Token: 0x04005155 RID: 20821
		private static readonly IntPtr NativeFieldInfoPtr_FreeVoices;

		// Token: 0x04005156 RID: 20822
		private static readonly IntPtr NativeFieldInfoPtr_QueueSynthCommand;

		// Token: 0x04005157 RID: 20823
		private static readonly IntPtr NativeFieldInfoPtr_QueueMidiEvents;

		// Token: 0x04005158 RID: 20824
		private static readonly IntPtr NativeFieldInfoPtr_InterpolationMethod;

		// Token: 0x04005159 RID: 20825
		private static readonly IntPtr NativeFieldInfoPtr_gain;

		// Token: 0x0400515A RID: 20826
		private static readonly IntPtr NativeFieldInfoPtr_VerboseSynth;

		// Token: 0x0400515B RID: 20827
		private static readonly IntPtr NativeFieldInfoPtr_VerboseOverload;

		// Token: 0x0400515C RID: 20828
		private static readonly IntPtr NativeFieldInfoPtr_VerboseVoice;

		// Token: 0x0400515D RID: 20829
		private static readonly IntPtr NativeFieldInfoPtr_VerboseKillByExclusive;

		// Token: 0x0400515E RID: 20830
		private static readonly IntPtr NativeFieldInfoPtr_VerboseGenerator;

		// Token: 0x0400515F RID: 20831
		private static readonly IntPtr NativeFieldInfoPtr_VerboseCalcGen;

		// Token: 0x04005160 RID: 20832
		private static readonly IntPtr NativeFieldInfoPtr_VerboseController;

		// Token: 0x04005161 RID: 20833
		private static readonly IntPtr NativeFieldInfoPtr_VerboseEnvVolume;

		// Token: 0x04005162 RID: 20834
		private static readonly IntPtr NativeFieldInfoPtr_VerboseEnvModulation;

		// Token: 0x04005163 RID: 20835
		private static readonly IntPtr NativeFieldInfoPtr_VerboseFilter;

		// Token: 0x04005164 RID: 20836
		private static readonly IntPtr NativeFieldInfoPtr_VerboseVolume;

		// Token: 0x04005165 RID: 20837
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04005166 RID: 20838
		private static readonly IntPtr NativeFieldInfoPtr_AudiosourceTemplate;

		// Token: 0x04005167 RID: 20839
		private static readonly IntPtr NativeFieldInfoPtr_AdsrSimplified;

		// Token: 0x04005168 RID: 20840
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_WeakDevice;

		// Token: 0x04005169 RID: 20841
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ReleaseTimeMin;

		// Token: 0x0400516A RID: 20842
		private static readonly IntPtr NativeFieldInfoPtr_DampVolume;

		// Token: 0x0400516B RID: 20843
		private static readonly IntPtr NativeFieldInfoPtr_OnEventSynthAwake;

		// Token: 0x0400516C RID: 20844
		private static readonly IntPtr NativeFieldInfoPtr_OnEventSynthStarted;

		// Token: 0x0400516D RID: 20845
		private static readonly IntPtr NativeFieldInfoPtr_left_buf;

		// Token: 0x0400516E RID: 20846
		private static readonly IntPtr NativeFieldInfoPtr_right_buf;

		// Token: 0x0400516F RID: 20847
		private static readonly IntPtr NativeFieldInfoPtr_default_vel2att_mod;

		// Token: 0x04005170 RID: 20848
		private static readonly IntPtr NativeFieldInfoPtr_default_vel2filter_mod;

		// Token: 0x04005171 RID: 20849
		private static readonly IntPtr NativeFieldInfoPtr_default_at2viblfo_mod;

		// Token: 0x04005172 RID: 20850
		private static readonly IntPtr NativeFieldInfoPtr_default_mod2viblfo_mod;

		// Token: 0x04005173 RID: 20851
		private static readonly IntPtr NativeFieldInfoPtr_default_att_mod;

		// Token: 0x04005174 RID: 20852
		private static readonly IntPtr NativeFieldInfoPtr_default_pan_mod;

		// Token: 0x04005175 RID: 20853
		private static readonly IntPtr NativeFieldInfoPtr_default_expr_mod;

		// Token: 0x04005176 RID: 20854
		private static readonly IntPtr NativeFieldInfoPtr_default_reverb_mod;

		// Token: 0x04005177 RID: 20855
		private static readonly IntPtr NativeFieldInfoPtr_default_chorus_mod;

		// Token: 0x04005178 RID: 20856
		private static readonly IntPtr NativeFieldInfoPtr_default_pitch_bend_mod;

		// Token: 0x04005179 RID: 20857
		private static readonly IntPtr NativeFieldInfoPtr_countvoiceReused;

		// Token: 0x0400517A RID: 20858
		private static readonly IntPtr NativeFieldInfoPtr_showMidiInfo;

		// Token: 0x0400517B RID: 20859
		private static readonly IntPtr NativeFieldInfoPtr_showSynthParameter;

		// Token: 0x0400517C RID: 20860
		private static readonly IntPtr NativeFieldInfoPtr_showSpatialization;

		// Token: 0x0400517D RID: 20861
		private static readonly IntPtr NativeFieldInfoPtr_showUnitySynthParameter;

		// Token: 0x0400517E RID: 20862
		private static readonly IntPtr NativeFieldInfoPtr_showUnityPerformanceParameter;

		// Token: 0x0400517F RID: 20863
		private static readonly IntPtr NativeFieldInfoPtr_showSoundFontEffect;

		// Token: 0x04005180 RID: 20864
		private static readonly IntPtr NativeFieldInfoPtr_showUnitySynthEffect;

		// Token: 0x04005181 RID: 20865
		private static readonly IntPtr NativeFieldInfoPtr_showMidiParameter;

		// Token: 0x04005182 RID: 20866
		private static readonly IntPtr NativeFieldInfoPtr_showSynthEvents;

		// Token: 0x04005183 RID: 20867
		private static readonly IntPtr NativeFieldInfoPtr_showEvents;

		// Token: 0x04005184 RID: 20868
		private static readonly IntPtr NativeFieldInfoPtr_showDefault;

		// Token: 0x04005185 RID: 20869
		private static readonly IntPtr NativeFieldInfoPtr_spatialize;

		// Token: 0x04005186 RID: 20870
		private static readonly IntPtr NativeFieldInfoPtr_histoDspSize;

		// Token: 0x04005187 RID: 20871
		private static readonly IntPtr NativeFieldInfoPtr_histoCurrent;

		// Token: 0x04005188 RID: 20872
		private static readonly IntPtr NativeFieldInfoPtr_OnAudioFrameStart;

		// Token: 0x04005189 RID: 20873
		private static readonly IntPtr NativeFieldInfoPtr_OnMidiEvent;

		// Token: 0x0400518A RID: 20874
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_SFFilterFreqOffset;

		// Token: 0x0400518B RID: 20875
		private static readonly IntPtr NativeFieldInfoPtr_filterQModOffset;

		// Token: 0x0400518C RID: 20876
		private static readonly IntPtr NativeFieldInfoPtr_applySFReverb;

		// Token: 0x0400518D RID: 20877
		private static readonly IntPtr NativeFieldInfoPtr_applySFChorus;

		// Token: 0x0400518E RID: 20878
		private static readonly IntPtr NativeFieldInfoPtr_applySFFilter;

		// Token: 0x0400518F RID: 20879
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_SFReverbAmplify;

		// Token: 0x04005190 RID: 20880
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_SFChorusAmplify;

		// Token: 0x04005191 RID: 20881
		private static readonly IntPtr NativeFieldInfoPtr_reverb;

		// Token: 0x04005192 RID: 20882
		private static readonly IntPtr NativeFieldInfoPtr_fx_reverb;

		// Token: 0x04005193 RID: 20883
		private static readonly IntPtr NativeFieldInfoPtr_chorus;

		// Token: 0x04005194 RID: 20884
		private static readonly IntPtr NativeFieldInfoPtr_fx_chorus;

		// Token: 0x04005195 RID: 20885
		private static readonly IntPtr NativeFieldInfoPtr_sfReverbRoomSize;

		// Token: 0x04005196 RID: 20886
		private static readonly IntPtr NativeFieldInfoPtr_sfReverbDamp;

		// Token: 0x04005197 RID: 20887
		private static readonly IntPtr NativeFieldInfoPtr_sfReverbWidth;

		// Token: 0x04005198 RID: 20888
		private static readonly IntPtr NativeFieldInfoPtr_sfReverbLevel;

		// Token: 0x04005199 RID: 20889
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_N;

		// Token: 0x0400519A RID: 20890
		private static readonly IntPtr NativeFieldInfoPtr_sfChorusLevel;

		// Token: 0x0400519B RID: 20891
		private static readonly IntPtr NativeFieldInfoPtr_sfChorusSpeed;

		// Token: 0x0400519C RID: 20892
		private static readonly IntPtr NativeFieldInfoPtr_sfChorusDepth;

		// Token: 0x0400519D RID: 20893
		private static readonly IntPtr NativeFieldInfoPtr_sfChorusWidth;

		// Token: 0x0400519E RID: 20894
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_CHORUS_DEFAULT_TYPE;

		// Token: 0x0400519F RID: 20895
		private static readonly IntPtr NativeFieldInfoPtr_applyReverb;

		// Token: 0x040051A0 RID: 20896
		private static readonly IntPtr NativeFieldInfoPtr_reverbRoom;

		// Token: 0x040051A1 RID: 20897
		private static readonly IntPtr NativeFieldInfoPtr_reverbRoomHF;

		// Token: 0x040051A2 RID: 20898
		private static readonly IntPtr NativeFieldInfoPtr_reverbRoomLF;

		// Token: 0x040051A3 RID: 20899
		private static readonly IntPtr NativeFieldInfoPtr_reverbReflectionLevel;

		// Token: 0x040051A4 RID: 20900
		private static readonly IntPtr NativeFieldInfoPtr_reverbReflectionDelay;

		// Token: 0x040051A5 RID: 20901
		private static readonly IntPtr NativeFieldInfoPtr_reverbDryLevel;

		// Token: 0x040051A6 RID: 20902
		private static readonly IntPtr NativeFieldInfoPtr_reverbDecayTime;

		// Token: 0x040051A7 RID: 20903
		private static readonly IntPtr NativeFieldInfoPtr_reverbDecayHFRatio;

		// Token: 0x040051A8 RID: 20904
		private static readonly IntPtr NativeFieldInfoPtr_reverbLevel;

		// Token: 0x040051A9 RID: 20905
		private static readonly IntPtr NativeFieldInfoPtr_reverbDelay;

		// Token: 0x040051AA RID: 20906
		private static readonly IntPtr NativeFieldInfoPtr_reverbHfReference;

		// Token: 0x040051AB RID: 20907
		private static readonly IntPtr NativeFieldInfoPtr_reverbLfReference;

		// Token: 0x040051AC RID: 20908
		private static readonly IntPtr NativeFieldInfoPtr_reverbDiffusion;

		// Token: 0x040051AD RID: 20909
		private static readonly IntPtr NativeFieldInfoPtr_reverbDensity;

		// Token: 0x040051AE RID: 20910
		private static readonly IntPtr NativeFieldInfoPtr_applyChorus;

		// Token: 0x040051AF RID: 20911
		private static readonly IntPtr NativeFieldInfoPtr_chorusDryMix;

		// Token: 0x040051B0 RID: 20912
		private static readonly IntPtr NativeFieldInfoPtr_chorusWetMix1;

		// Token: 0x040051B1 RID: 20913
		private static readonly IntPtr NativeFieldInfoPtr_chorusWetMix2;

		// Token: 0x040051B2 RID: 20914
		private static readonly IntPtr NativeFieldInfoPtr_chorusWetMix3;

		// Token: 0x040051B3 RID: 20915
		private static readonly IntPtr NativeFieldInfoPtr_chorusDelay;

		// Token: 0x040051B4 RID: 20916
		private static readonly IntPtr NativeFieldInfoPtr_chorusRate;

		// Token: 0x040051B5 RID: 20917
		private static readonly IntPtr NativeFieldInfoPtr_chorusDepth;

		// Token: 0x040051B6 RID: 20918
		private static readonly IntPtr NativeFieldInfoPtr_isSpatialSynthMaster;

		// Token: 0x040051B7 RID: 20919
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ModeSpatializer;

		// Token: 0x040051B8 RID: 20920
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MaxSpatialSynth;

		// Token: 0x040051B9 RID: 20921
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_SpatialSynthEnabled;

		// Token: 0x040051BA RID: 20922
		private static readonly IntPtr NativeFieldInfoPtr_instrumentPlayed;

		// Token: 0x040051BB RID: 20923
		private static readonly IntPtr NativeFieldInfoPtr_trackName;

		// Token: 0x040051BC RID: 20924
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_KeepPlayingNonLooped_Public_get_Boolean_0;

		// Token: 0x040051BD RID: 20925
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_KeepPlayingNonLooped_Public_set_Void_Boolean_0;

		// Token: 0x040051BE RID: 20926
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SynthRate_Public_get_Int32_0;

		// Token: 0x040051BF RID: 20927
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SynthRate_Public_set_Void_Int32_0;

		// Token: 0x040051C0 RID: 20928
		private static readonly IntPtr NativeMethodInfoPtr_ResetAudio_Private_Static_Void_AudioConfiguration_0;

		// Token: 0x040051C1 RID: 20929
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_IndexSynthRate_Public_get_Int32_0;

		// Token: 0x040051C2 RID: 20930
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_IndexSynthRate_Public_set_Void_Int32_0;

		// Token: 0x040051C3 RID: 20931
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_IndexSynthBuffSize_Public_get_Int32_0;

		// Token: 0x040051C4 RID: 20932
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_IndexSynthBuffSize_Public_set_Void_Int32_0;

		// Token: 0x040051C5 RID: 20933
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MaxDistance_Public_get_Single_0;

		// Token: 0x040051C6 RID: 20934
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_MaxDistance_Public_set_Void_Single_0;

		// Token: 0x040051C7 RID: 20935
		private static readonly IntPtr NativeMethodInfoPtr_SetSpatialization_Protected_Void_0;

		// Token: 0x040051C8 RID: 20936
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PauseOnDistance_Public_get_Boolean_0;

		// Token: 0x040051C9 RID: 20937
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_PauseOnDistance_Public_set_Void_Boolean_0;

		// Token: 0x040051CA RID: 20938
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Spatialize_Public_get_Boolean_0;

		// Token: 0x040051CB RID: 20939
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Spatialize_Public_set_Void_Boolean_0;

		// Token: 0x040051CC RID: 20940
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SpatialSynthIndex_Public_get_Int32_0;

		// Token: 0x040051CD RID: 20941
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Volume_Public_get_Single_0;

		// Token: 0x040051CE RID: 20942
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Volume_Public_set_Void_Single_0;

		// Token: 0x040051CF RID: 20943
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Transpose_Public_get_Int32_0;

		// Token: 0x040051D0 RID: 20944
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_Transpose_Public_set_Void_Int32_0;

		// Token: 0x040051D1 RID: 20945
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TransExcludedChannel_Public_get_Int32_0;

		// Token: 0x040051D2 RID: 20946
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_TransExcludedChannel_Public_set_Void_Int32_0;

		// Token: 0x040051D3 RID: 20947
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x040051D4 RID: 20948
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x040051D5 RID: 20949
		private static readonly IntPtr NativeMethodInfoPtr_ThreadLeanStartAudio_Public_IEnumerator_1_Single_AudioSource_0;

		// Token: 0x040051D6 RID: 20950
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioConfigurationChanged_Private_Void_Boolean_0;

		// Token: 0x040051D7 RID: 20951
		private static readonly IntPtr NativeMethodInfoPtr_GetInfoAudio_Private_Void_0;

		// Token: 0x040051D8 RID: 20952
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_InitSynth_Public_Void_Int32_Boolean_0;

		// Token: 0x040051D9 RID: 20953
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_StartSequencerMidi_Public_Void_0;

		// Token: 0x040051DA RID: 20954
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_StopSynth_Public_Void_0;

		// Token: 0x040051DB RID: 20955
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ClearAllSound_Public_Void_Boolean_Int32_0;

		// Token: 0x040051DC RID: 20956
		private static readonly IntPtr NativeMethodInfoPtr_ThreadClearAllSound_Public_IEnumerator_1_Single_Boolean_Int32_0;

		// Token: 0x040051DD RID: 20957
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_WaitAllNotesOff_Public_IEnumerator_Int32_0;

		// Token: 0x040051DE RID: 20958
		private static readonly IntPtr NativeMethodInfoPtr_ThreadWaitAllStop_Public_IEnumerator_1_Single_Int32_0;

		// Token: 0x040051DF RID: 20959
		private static readonly IntPtr NativeMethodInfoPtr_ThreadDestroyAllVoice_Protected_IEnumerator_1_Single_0;

		// Token: 0x040051E0 RID: 20960
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

		// Token: 0x040051E1 RID: 20961
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0;

		// Token: 0x040051E2 RID: 20962
		private static readonly IntPtr NativeMethodInfoPtr_ResetMidi_Protected_Void_0;

		// Token: 0x040051E3 RID: 20963
		private static readonly IntPtr NativeMethodInfoPtr_ResetMPTKChannels_Protected_Void_0;

		// Token: 0x040051E4 RID: 20964
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ResetStat_Public_Void_0;

		// Token: 0x040051E5 RID: 20965
		private static readonly IntPtr NativeMethodInfoPtr_fluid_mod_set_source1_Private_Void_HiMod_Int32_Int32_0;

		// Token: 0x040051E6 RID: 20966
		private static readonly IntPtr NativeMethodInfoPtr_fluid_mod_set_source2_Private_Void_HiMod_Int32_Int32_0;

		// Token: 0x040051E7 RID: 20967
		private static readonly IntPtr NativeMethodInfoPtr_fluid_mod_set_dest_Private_Void_HiMod_Int32_0;

		// Token: 0x040051E8 RID: 20968
		private static readonly IntPtr NativeMethodInfoPtr_fluid_mod_set_amount_Private_Void_HiMod_Single_0;

		// Token: 0x040051E9 RID: 20969
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelInfo_Public_String_Int32_0;

		// Token: 0x040051EA RID: 20970
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelEnableSet_Public_Void_Int32_Boolean_0;

		// Token: 0x040051EB RID: 20971
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelEnableGet_Public_Boolean_Int32_0;

		// Token: 0x040051EC RID: 20972
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelNoteCount_Public_Int32_Int32_0;

		// Token: 0x040051ED RID: 20973
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelVolumeSet_Public_Void_Int32_Single_0;

		// Token: 0x040051EE RID: 20974
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelVolumeGet_Public_Single_Int32_0;

		// Token: 0x040051EF RID: 20975
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelPresetGetIndex_Public_Int32_Int32_0;

		// Token: 0x040051F0 RID: 20976
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelBankGetIndex_Public_Int32_Int32_0;

		// Token: 0x040051F1 RID: 20977
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelPresetGetName_Public_String_Int32_0;

		// Token: 0x040051F2 RID: 20978
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelControllerGet_Public_Int32_Int32_Int32_0;

		// Token: 0x040051F3 RID: 20979
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelCount_Public_Int32_0;

		// Token: 0x040051F4 RID: 20980
		private static readonly IntPtr NativeMethodInfoPtr_CheckParamChannel_Private_Boolean_Int32_0;

		// Token: 0x040051F5 RID: 20981
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelForcedPresetGet_Public_Int32_Int32_0;

		// Token: 0x040051F6 RID: 20982
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelForcedPresetSet_Public_Boolean_Int32_Int32_Int32_0;

		// Token: 0x040051F7 RID: 20983
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChannelPresetChange_Public_Boolean_Int32_Int32_Int32_0;

		// Token: 0x040051F8 RID: 20984
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_alloc_voice_Public_fluid_voice_HiSample_Int32_Int32_Int32_Int32_0;

		// Token: 0x040051F9 RID: 20985
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_kill_by_exclusive_class_Public_Void_fluid_voice_0;

		// Token: 0x040051FA RID: 20986
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_find_preset_Public_HiPreset_Int32_Int32_0;

		// Token: 0x040051FB RID: 20987
		private static readonly IntPtr NativeMethodInfoPtr_CheckBankAndPresetExist_Private_HiPreset_Int32_Int32_ImSoundFont_0;

		// Token: 0x040051FC RID: 20988
		private static readonly IntPtr NativeMethodInfoPtr_synth_noteon_Public_Void_MPTKEvent_0;

		// Token: 0x040051FD RID: 20989
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_release_voice_on_same_note_Private_Void_Int32_Int32_0;

		// Token: 0x040051FE RID: 20990
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_noteoff_Public_Void_Int32_Int32_0;

		// Token: 0x040051FF RID: 20991
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_soundoff_Public_Void_Int32_0;

		// Token: 0x04005200 RID: 20992
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_damp_voices_Public_Void_Int32_0;

		// Token: 0x04005201 RID: 20993
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_cc_Public_Void_Int32_MPTKController_Int32_0;

		// Token: 0x04005202 RID: 20994
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_modulate_voices_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04005203 RID: 20995
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_modulate_voices_all_Public_Void_Int32_0;

		// Token: 0x04005204 RID: 20996
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_program_change_Public_Void_Int32_Int32_0;

		// Token: 0x04005205 RID: 20997
		private static readonly IntPtr NativeMethodInfoPtr_fluid_synth_pitch_bend_Private_Void_Int32_Int32_0;

		// Token: 0x04005206 RID: 20998
		private static readonly IntPtr NativeMethodInfoPtr_PlayEvents_Protected_Void_List_1_MPTKEvent_Boolean_0;

		// Token: 0x04005207 RID: 20999
		private static readonly IntPtr NativeMethodInfoPtr_StopEvent_Protected_Void_MPTKEvent_0;

		// Token: 0x04005208 RID: 21000
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_StopDirectEvent_Public_Void_MPTKEvent_0;

		// Token: 0x04005209 RID: 21001
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayDirectEvent_Public_Void_MPTKEvent_Boolean_0;

		// Token: 0x0400520A RID: 21002
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x0400520B RID: 21003
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllSamples_Private_Void_Int64_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x0400520C RID: 21004
		private static readonly IntPtr NativeMethodInfoPtr_ProcessQueueCommand_Private_Void_0;

		// Token: 0x0400520D RID: 21005
		private static readonly IntPtr NativeMethodInfoPtr_MoveVoiceToFree_Public_Void_fluid_voice_0;

		// Token: 0x0400520E RID: 21006
		private static readonly IntPtr NativeMethodInfoPtr_DebugVoice_Public_Void_0;

		// Token: 0x0400520F RID: 21007
		private static readonly IntPtr NativeMethodInfoPtr_MoveVoiceToFree_Private_Void_0;

		// Token: 0x04005210 RID: 21008
		private static readonly IntPtr NativeMethodInfoPtr_AutoCleanVoice_Private_Void_Int64_0;

		// Token: 0x04005211 RID: 21009
		private static readonly IntPtr NativeMethodInfoPtr_ThreadMidiPlayer_Private_Void_0;

		// Token: 0x04005212 RID: 21010
		private static readonly IntPtr NativeMethodInfoPtr_PlayMidi_Private_Void_0;

		// Token: 0x04005213 RID: 21011
		private static readonly IntPtr NativeMethodInfoPtr_add_OnAudioFrameStart_Public_add_Void_OnAudioFrameStartHandler_0;

		// Token: 0x04005214 RID: 21012
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnAudioFrameStart_Public_rem_Void_OnAudioFrameStartHandler_0;

		// Token: 0x04005215 RID: 21013
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFFilterQModOffset_Public_get_Single_0;

		// Token: 0x04005216 RID: 21014
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFFilterQModOffset_Public_set_Void_Single_0;

		// Token: 0x04005217 RID: 21015
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SFFilterSetDefault_Public_Void_0;

		// Token: 0x04005218 RID: 21016
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFReverbRoomSize_Public_get_Single_0;

		// Token: 0x04005219 RID: 21017
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFReverbRoomSize_Public_set_Void_Single_0;

		// Token: 0x0400521A RID: 21018
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFReverbDamp_Public_get_Single_0;

		// Token: 0x0400521B RID: 21019
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFReverbDamp_Public_set_Void_Single_0;

		// Token: 0x0400521C RID: 21020
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFReverbWidth_Public_get_Single_0;

		// Token: 0x0400521D RID: 21021
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFReverbWidth_Public_set_Void_Single_0;

		// Token: 0x0400521E RID: 21022
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFReverbLevel_Public_get_Single_0;

		// Token: 0x0400521F RID: 21023
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFReverbLevel_Public_set_Void_Single_0;

		// Token: 0x04005220 RID: 21024
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SFReverbSetDefault_Public_Void_0;

		// Token: 0x04005221 RID: 21025
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFChorusLevel_Public_get_Single_0;

		// Token: 0x04005222 RID: 21026
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFChorusLevel_Public_set_Void_Single_0;

		// Token: 0x04005223 RID: 21027
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFChorusSpeed_Public_get_Single_0;

		// Token: 0x04005224 RID: 21028
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFChorusSpeed_Public_set_Void_Single_0;

		// Token: 0x04005225 RID: 21029
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFChorusDepth_Public_get_Single_0;

		// Token: 0x04005226 RID: 21030
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFChorusDepth_Public_set_Void_Single_0;

		// Token: 0x04005227 RID: 21031
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SFChorusWidth_Public_get_Single_0;

		// Token: 0x04005228 RID: 21032
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_SFChorusWidth_Public_set_Void_Single_0;

		// Token: 0x04005229 RID: 21033
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SFChorusSetDefault_Public_Void_0;

		// Token: 0x0400522A RID: 21034
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ReverbSetDefault_Public_Void_0;

		// Token: 0x0400522B RID: 21035
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ApplyUnityReverb_Public_get_Boolean_0;

		// Token: 0x0400522C RID: 21036
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ApplyUnityReverb_Public_set_Void_Boolean_0;

		// Token: 0x0400522D RID: 21037
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbDryLevel_Public_get_Single_0;

		// Token: 0x0400522E RID: 21038
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbDryLevel_Public_set_Void_Single_0;

		// Token: 0x0400522F RID: 21039
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbRoom_Public_get_Single_0;

		// Token: 0x04005230 RID: 21040
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbRoom_Public_set_Void_Single_0;

		// Token: 0x04005231 RID: 21041
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbRoomHF_Public_get_Single_0;

		// Token: 0x04005232 RID: 21042
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbRoomHF_Public_set_Void_Single_0;

		// Token: 0x04005233 RID: 21043
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbRoomLF_Public_get_Single_0;

		// Token: 0x04005234 RID: 21044
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbRoomLF_Public_set_Void_Single_0;

		// Token: 0x04005235 RID: 21045
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbDecayTime_Public_get_Single_0;

		// Token: 0x04005236 RID: 21046
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbDecayTime_Public_set_Void_Single_0;

		// Token: 0x04005237 RID: 21047
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbDecayHFRatio_Public_get_Single_0;

		// Token: 0x04005238 RID: 21048
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbDecayHFRatio_Public_set_Void_Single_0;

		// Token: 0x04005239 RID: 21049
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbReflectionLevel_Public_get_Single_0;

		// Token: 0x0400523A RID: 21050
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbReflectionLevel_Public_set_Void_Single_0;

		// Token: 0x0400523B RID: 21051
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbReflectionDelay_Public_get_Single_0;

		// Token: 0x0400523C RID: 21052
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbReflectionDelay_Public_set_Void_Single_0;

		// Token: 0x0400523D RID: 21053
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbLevel_Public_get_Single_0;

		// Token: 0x0400523E RID: 21054
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbLevel_Public_set_Void_Single_0;

		// Token: 0x0400523F RID: 21055
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbDelay_Public_get_Single_0;

		// Token: 0x04005240 RID: 21056
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbDelay_Public_set_Void_Single_0;

		// Token: 0x04005241 RID: 21057
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbHFReference_Public_get_Single_0;

		// Token: 0x04005242 RID: 21058
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbHFReference_Public_set_Void_Single_0;

		// Token: 0x04005243 RID: 21059
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbLFReference_Public_get_Single_0;

		// Token: 0x04005244 RID: 21060
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbLFReference_Public_set_Void_Single_0;

		// Token: 0x04005245 RID: 21061
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbDiffusion_Public_get_Single_0;

		// Token: 0x04005246 RID: 21062
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbDiffusion_Public_set_Void_Single_0;

		// Token: 0x04005247 RID: 21063
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ReverbDensity_Public_get_Single_0;

		// Token: 0x04005248 RID: 21064
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ReverbDensity_Public_set_Void_Single_0;

		// Token: 0x04005249 RID: 21065
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ChorusSetDefault_Public_Void_0;

		// Token: 0x0400524A RID: 21066
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ApplyUnityChorus_Public_get_Boolean_0;

		// Token: 0x0400524B RID: 21067
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ApplyUnityChorus_Public_set_Void_Boolean_0;

		// Token: 0x0400524C RID: 21068
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ChorusDryMix_Public_get_Single_0;

		// Token: 0x0400524D RID: 21069
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ChorusDryMix_Public_set_Void_Single_0;

		// Token: 0x0400524E RID: 21070
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ChorusWetMix1_Public_get_Single_0;

		// Token: 0x0400524F RID: 21071
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ChorusWetMix1_Public_set_Void_Single_0;

		// Token: 0x04005250 RID: 21072
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ChorusWetMix2_Public_get_Single_0;

		// Token: 0x04005251 RID: 21073
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ChorusWetMix2_Public_set_Void_Single_0;

		// Token: 0x04005252 RID: 21074
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ChorusWetMix3_Public_get_Single_0;

		// Token: 0x04005253 RID: 21075
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ChorusWetMix3_Public_set_Void_Single_0;

		// Token: 0x04005254 RID: 21076
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ChorusDelay_Public_get_Single_0;

		// Token: 0x04005255 RID: 21077
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ChorusDelay_Public_set_Void_Single_0;

		// Token: 0x04005256 RID: 21078
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ChorusRate_Public_get_Single_0;

		// Token: 0x04005257 RID: 21079
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ChorusRate_Public_set_Void_Single_0;

		// Token: 0x04005258 RID: 21080
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ChorusDepth_Public_get_Single_0;

		// Token: 0x04005259 RID: 21081
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ChorusDepth_Public_set_Void_Single_0;

		// Token: 0x0400525A RID: 21082
		private static readonly IntPtr NativeMethodInfoPtr_InitEffect_Private_Void_0;

		// Token: 0x0400525B RID: 21083
		private static readonly IntPtr NativeMethodInfoPtr_SetParamSfReverb_Private_Void_0;

		// Token: 0x0400525C RID: 21084
		private static readonly IntPtr NativeMethodInfoPtr_SetParamSfChorus_Public_Void_0;

		// Token: 0x0400525D RID: 21085
		private static readonly IntPtr NativeMethodInfoPtr_PrepareBufferEffect_Private_Void_byref_Il2CppStructArray_1_Single_byref_Il2CppStructArray_1_Single_0;

		// Token: 0x0400525E RID: 21086
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEffect_Private_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x0400525F RID: 21087
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_IsSpatialSynthMaster_Public_get_Boolean_0;

		// Token: 0x04005260 RID: 21088
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_InstrumentPlayed_Public_get_String_0;

		// Token: 0x04005261 RID: 21089
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TrackName_Public_get_String_0;

		// Token: 0x04005262 RID: 21090
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ApplySFFilter_Public_get_Boolean_0;

		// Token: 0x04005263 RID: 21091
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ApplySFFilter_Public_set_Void_Boolean_0;

		// Token: 0x04005264 RID: 21092
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ApplySFReverb_Public_get_Boolean_0;

		// Token: 0x04005265 RID: 21093
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ApplySFReverb_Public_set_Void_Boolean_0;

		// Token: 0x04005266 RID: 21094
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ApplySFChorus_Public_get_Boolean_0;

		// Token: 0x04005267 RID: 21095
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_ApplySFChorus_Public_set_Void_Boolean_0;

		// Token: 0x04005268 RID: 21096
		private static readonly IntPtr NativeMethodInfoPtr_PlaySpatialEvent_Private_Void_MPTKEvent_0;

		// Token: 0x04005269 RID: 21097
		private static readonly IntPtr NativeMethodInfoPtr_SpatialSendEvents_Protected_Void_List_1_MPTKEvent_0;

		// Token: 0x0400526A RID: 21098
		private static readonly IntPtr NativeMethodInfoPtr_BuildSpatialSynth_Private_Void_0;

		// Token: 0x0400526B RID: 21099
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400526C RID: 21100
		private static readonly IntPtr NativeMethodInfoPtr_RemoveSpatialSynth_Private_Void_0;

		// Token: 0x0400526D RID: 21101
		private static readonly IntPtr NativeMethodInfoPtr_StartFrame_Private_Void_0;

		// Token: 0x0400526E RID: 21102
		private static readonly IntPtr NativeMethodInfoPtr_StartMidiEvent_Private_Void_MPTKEvent_0;

		// Token: 0x0400526F RID: 21103
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200020F RID: 527
		public class SynthCommand : global::Il2CppSystem.Object
		{
			// Token: 0x06006386 RID: 25478 RVA: 0x0021CE38 File Offset: 0x0021B038
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynthCommand()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth.SynthCommand>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.SynthCommand.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006387 RID: 25479 RVA: 0x0021CE84 File Offset: 0x0021B084
			// Note: this type is marked as 'beforefieldinit'.
			static SynthCommand()
			{
				Il2CppClassPointerStore<MidiSynth.SynthCommand>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "SynthCommand");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSynth.SynthCommand>.NativeClassPtr);
				MidiSynth.SynthCommand.NativeFieldInfoPtr_Command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth.SynthCommand>.NativeClassPtr, "Command");
				MidiSynth.SynthCommand.NativeFieldInfoPtr_IdSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth.SynthCommand>.NativeClassPtr, "IdSession");
				MidiSynth.SynthCommand.NativeFieldInfoPtr_MidiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth.SynthCommand>.NativeClassPtr, "MidiEvent");
				MidiSynth.SynthCommand.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth.SynthCommand>.NativeClassPtr, 100679769);
			}

			// Token: 0x06006388 RID: 25480 RVA: 0x00003C40 File Offset: 0x00001E40
			public SynthCommand(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700125F RID: 4703
			// (get) Token: 0x06006389 RID: 25481 RVA: 0x0021CF00 File Offset: 0x0021B100
			// (set) Token: 0x0600638A RID: 25482 RVA: 0x0021CF28 File Offset: 0x0021B128
			public unsafe MidiSynth.SynthCommand.enCmd Command
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.SynthCommand.NativeFieldInfoPtr_Command);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.SynthCommand.NativeFieldInfoPtr_Command)) = value;
				}
			}

			// Token: 0x17001260 RID: 4704
			// (get) Token: 0x0600638B RID: 25483 RVA: 0x0021CF4C File Offset: 0x0021B14C
			// (set) Token: 0x0600638C RID: 25484 RVA: 0x0021CF74 File Offset: 0x0021B174
			public unsafe int IdSession
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.SynthCommand.NativeFieldInfoPtr_IdSession);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.SynthCommand.NativeFieldInfoPtr_IdSession)) = value;
				}
			}

			// Token: 0x17001261 RID: 4705
			// (get) Token: 0x0600638D RID: 25485 RVA: 0x0021CF98 File Offset: 0x0021B198
			// (set) Token: 0x0600638E RID: 25486 RVA: 0x0021CFCC File Offset: 0x0021B1CC
			public unsafe MPTKEvent MidiEvent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.SynthCommand.NativeFieldInfoPtr_MidiEvent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth.SynthCommand.NativeFieldInfoPtr_MidiEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04005270 RID: 21104
			private static readonly IntPtr NativeFieldInfoPtr_Command;

			// Token: 0x04005271 RID: 21105
			private static readonly IntPtr NativeFieldInfoPtr_IdSession;

			// Token: 0x04005272 RID: 21106
			private static readonly IntPtr NativeFieldInfoPtr_MidiEvent;

			// Token: 0x04005273 RID: 21107
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000210 RID: 528
			public enum enCmd
			{
				// Token: 0x04005275 RID: 21109
				StartEvent,
				// Token: 0x04005276 RID: 21110
				StopEvent,
				// Token: 0x04005277 RID: 21111
				ClearAllVoices,
				// Token: 0x04005278 RID: 21112
				NoteOffAll
			}
		}

		// Token: 0x02000211 RID: 529
		public sealed class OnAudioFrameStartHandler : MulticastDelegate
		{
			// Token: 0x0600638F RID: 25487 RVA: 0x0021CFF4 File Offset: 0x0021B1F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230534, XrefRangeEnd = 230540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnAudioFrameStartHandler(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth.OnAudioFrameStartHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006390 RID: 25488 RVA: 0x0021D06C File Offset: 0x0021B26C
			[CallerCount(0)]
			public unsafe void Invoke(double synthTime)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref synthTime;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06006391 RID: 25489 RVA: 0x0021D0C0 File Offset: 0x0021B2C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230540, XrefRangeEnd = 230544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(double synthTime, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref synthTime;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Double_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06006392 RID: 25490 RVA: 0x0021D158 File Offset: 0x0021B358
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06006393 RID: 25491 RVA: 0x0021D1B4 File Offset: 0x0021B3B4
			// Note: this type is marked as 'beforefieldinit'.
			static OnAudioFrameStartHandler()
			{
				Il2CppClassPointerStore<MidiSynth.OnAudioFrameStartHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "OnAudioFrameStartHandler");
				MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth.OnAudioFrameStartHandler>.NativeClassPtr, 100679770);
				MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth.OnAudioFrameStartHandler>.NativeClassPtr, 100679771);
				MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Double_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth.OnAudioFrameStartHandler>.NativeClassPtr, 100679772);
				MidiSynth.OnAudioFrameStartHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth.OnAudioFrameStartHandler>.NativeClassPtr, 100679773);
			}

			// Token: 0x06006394 RID: 25492 RVA: 0x000158D1 File Offset: 0x00013AD1
			public OnAudioFrameStartHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06006395 RID: 25493 RVA: 0x0021D225 File Offset: 0x0021B425
			public static implicit operator MidiSynth.OnAudioFrameStartHandler(Action<double> A_0)
			{
				return DelegateSupport.ConvertDelegate<MidiSynth.OnAudioFrameStartHandler>(A_0);
			}

			// Token: 0x06006396 RID: 25494 RVA: 0x0021D22D File Offset: 0x0021B42D
			public static MidiSynth.OnAudioFrameStartHandler operator +(MidiSynth.OnAudioFrameStartHandler A_0, MidiSynth.OnAudioFrameStartHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MidiSynth.OnAudioFrameStartHandler>();
			}

			// Token: 0x06006397 RID: 25495 RVA: 0x0021D23B File Offset: 0x0021B43B
			public static MidiSynth.OnAudioFrameStartHandler operator -(MidiSynth.OnAudioFrameStartHandler A_0, MidiSynth.OnAudioFrameStartHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MidiSynth.OnAudioFrameStartHandler>();
				}
				return delegate2;
			}

			// Token: 0x04005279 RID: 21113
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400527A RID: 21114
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Double_0;

			// Token: 0x0400527B RID: 21115
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Double_AsyncCallback_Object_0;

			// Token: 0x0400527C RID: 21116
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000212 RID: 530
		public enum ModeSpatializer
		{
			// Token: 0x0400527E RID: 21118
			Channel,
			// Token: 0x0400527F RID: 21119
			Track
		}

		// Token: 0x02000213 RID: 531
		[ObfuscatedName("MidiPlayerTK.MidiSynth/<ThreadLeanStartAudio>d__187")]
		public sealed class _ThreadLeanStartAudio_d__187 : global::Il2CppSystem.Object
		{
			// Token: 0x06006398 RID: 25496 RVA: 0x0021D24C File Offset: 0x0021B44C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadLeanStartAudio_d__187(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06006399 RID: 25497 RVA: 0x0021D2AC File Offset: 0x0021B4AC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600639A RID: 25498 RVA: 0x0021D2F0 File Offset: 0x0021B4F0
			[CallerCount(0)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001267 RID: 4711
			// (get) Token: 0x0600639B RID: 25499 RVA: 0x0021D340 File Offset: 0x0021B540
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600639C RID: 25500 RVA: 0x0021D390 File Offset: 0x0021B590
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230544, XrefRangeEnd = 230550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001268 RID: 4712
			// (get) Token: 0x0600639D RID: 25501 RVA: 0x0021D3D4 File Offset: 0x0021B5D4
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230550, XrefRangeEnd = 230553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600639E RID: 25502 RVA: 0x0021D42C File Offset: 0x0021B62C
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadLeanStartAudio_d__187()
			{
				Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "<ThreadLeanStartAudio>d__187");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr);
				MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, "<>1__state");
				MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, "<>2__current");
				MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, "audioSource");
				MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Public_MidiSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, "<>4__this");
				MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr__increment_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, "<increment>5__2");
				MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, 100679774);
				MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, 100679775);
				MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, 100679776);
				MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, 100679777);
				MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, 100679778);
				MidiSynth._ThreadLeanStartAudio_d__187.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadLeanStartAudio_d__187>.NativeClassPtr, 100679779);
			}

			// Token: 0x0600639F RID: 25503 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadLeanStartAudio_d__187(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001262 RID: 4706
			// (get) Token: 0x060063A0 RID: 25504 RVA: 0x0021D534 File Offset: 0x0021B734
			// (set) Token: 0x060063A1 RID: 25505 RVA: 0x0021D55C File Offset: 0x0021B75C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001263 RID: 4707
			// (get) Token: 0x060063A2 RID: 25506 RVA: 0x0021D580 File Offset: 0x0021B780
			// (set) Token: 0x060063A3 RID: 25507 RVA: 0x0021D5A8 File Offset: 0x0021B7A8
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17001264 RID: 4708
			// (get) Token: 0x060063A4 RID: 25508 RVA: 0x0021D5CC File Offset: 0x0021B7CC
			// (set) Token: 0x060063A5 RID: 25509 RVA: 0x0021D600 File Offset: 0x0021B800
			public unsafe AudioSource audioSource
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_audioSource);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001265 RID: 4709
			// (get) Token: 0x060063A6 RID: 25510 RVA: 0x0021D628 File Offset: 0x0021B828
			// (set) Token: 0x060063A7 RID: 25511 RVA: 0x0021D65C File Offset: 0x0021B85C
			public unsafe MidiSynth field_Public_MidiSynth_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Public_MidiSynth_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr_field_Public_MidiSynth_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001266 RID: 4710
			// (get) Token: 0x060063A8 RID: 25512 RVA: 0x0021D684 File Offset: 0x0021B884
			// (set) Token: 0x060063A9 RID: 25513 RVA: 0x0021D6AC File Offset: 0x0021B8AC
			public unsafe float _increment_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr__increment_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadLeanStartAudio_d__187.NativeFieldInfoPtr__increment_5__2)) = value;
				}
			}

			// Token: 0x04005280 RID: 21120
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04005281 RID: 21121
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04005282 RID: 21122
			private static readonly IntPtr NativeFieldInfoPtr_audioSource;

			// Token: 0x04005283 RID: 21123
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSynth_0;

			// Token: 0x04005284 RID: 21124
			private static readonly IntPtr NativeFieldInfoPtr__increment_5__2;

			// Token: 0x04005285 RID: 21125
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04005286 RID: 21126
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04005287 RID: 21127
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04005288 RID: 21128
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04005289 RID: 21129
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400528A RID: 21130
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000214 RID: 532
		[ObfuscatedName("MidiPlayerTK.MidiSynth/<ThreadClearAllSound>d__194")]
		public sealed class _ThreadClearAllSound_d__194 : global::Il2CppSystem.Object
		{
			// Token: 0x060063AA RID: 25514 RVA: 0x0021D6D0 File Offset: 0x0021B8D0
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadClearAllSound_d__194(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060063AB RID: 25515 RVA: 0x0021D730 File Offset: 0x0021B930
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060063AC RID: 25516 RVA: 0x0021D774 File Offset: 0x0021B974
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230553, XrefRangeEnd = 230563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700126F RID: 4719
			// (get) Token: 0x060063AD RID: 25517 RVA: 0x0021D7C4 File Offset: 0x0021B9C4
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060063AE RID: 25518 RVA: 0x0021D814 File Offset: 0x0021BA14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230563, XrefRangeEnd = 230569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001270 RID: 4720
			// (get) Token: 0x060063AF RID: 25519 RVA: 0x0021D858 File Offset: 0x0021BA58
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230569, XrefRangeEnd = 230572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060063B0 RID: 25520 RVA: 0x0021D8B0 File Offset: 0x0021BAB0
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadClearAllSound_d__194()
			{
				Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "<ThreadClearAllSound>d__194");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr);
				MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, "<>1__state");
				MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, "<>2__current");
				MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Public_MidiSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, "<>4__this");
				MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr__idSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, "_idSession");
				MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_destroyAudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, "destroyAudioSource");
				MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, "<i>5__2");
				MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, 100679780);
				MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, 100679781);
				MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, 100679782);
				MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, 100679783);
				MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, 100679784);
				MidiSynth._ThreadClearAllSound_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadClearAllSound_d__194>.NativeClassPtr, 100679785);
			}

			// Token: 0x060063B1 RID: 25521 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadClearAllSound_d__194(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001269 RID: 4713
			// (get) Token: 0x060063B2 RID: 25522 RVA: 0x0021D9CC File Offset: 0x0021BBCC
			// (set) Token: 0x060063B3 RID: 25523 RVA: 0x0021D9F4 File Offset: 0x0021BBF4
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700126A RID: 4714
			// (get) Token: 0x060063B4 RID: 25524 RVA: 0x0021DA18 File Offset: 0x0021BC18
			// (set) Token: 0x060063B5 RID: 25525 RVA: 0x0021DA40 File Offset: 0x0021BC40
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x1700126B RID: 4715
			// (get) Token: 0x060063B6 RID: 25526 RVA: 0x0021DA64 File Offset: 0x0021BC64
			// (set) Token: 0x060063B7 RID: 25527 RVA: 0x0021DA98 File Offset: 0x0021BC98
			public unsafe MidiSynth field_Public_MidiSynth_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Public_MidiSynth_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_field_Public_MidiSynth_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700126C RID: 4716
			// (get) Token: 0x060063B8 RID: 25528 RVA: 0x0021DAC0 File Offset: 0x0021BCC0
			// (set) Token: 0x060063B9 RID: 25529 RVA: 0x0021DAE8 File Offset: 0x0021BCE8
			public unsafe int _idSession
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr__idSession);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr__idSession)) = value;
				}
			}

			// Token: 0x1700126D RID: 4717
			// (get) Token: 0x060063BA RID: 25530 RVA: 0x0021DB0C File Offset: 0x0021BD0C
			// (set) Token: 0x060063BB RID: 25531 RVA: 0x0021DB34 File Offset: 0x0021BD34
			public unsafe bool destroyAudioSource
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_destroyAudioSource);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr_destroyAudioSource)) = value;
				}
			}

			// Token: 0x1700126E RID: 4718
			// (get) Token: 0x060063BC RID: 25532 RVA: 0x0021DB58 File Offset: 0x0021BD58
			// (set) Token: 0x060063BD RID: 25533 RVA: 0x0021DB80 File Offset: 0x0021BD80
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadClearAllSound_d__194.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x0400528B RID: 21131
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400528C RID: 21132
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x0400528D RID: 21133
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSynth_0;

			// Token: 0x0400528E RID: 21134
			private static readonly IntPtr NativeFieldInfoPtr__idSession;

			// Token: 0x0400528F RID: 21135
			private static readonly IntPtr NativeFieldInfoPtr_destroyAudioSource;

			// Token: 0x04005290 RID: 21136
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x04005291 RID: 21137
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04005292 RID: 21138
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04005293 RID: 21139
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04005294 RID: 21140
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04005295 RID: 21141
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04005296 RID: 21142
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000215 RID: 533
		[ObfuscatedName("MidiPlayerTK.MidiSynth/<MPTK_WaitAllNotesOff>d__195")]
		public sealed class _MPTK_WaitAllNotesOff_d__195 : global::Il2CppSystem.Object
		{
			// Token: 0x060063BE RID: 25534 RVA: 0x0021DBA4 File Offset: 0x0021BDA4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _MPTK_WaitAllNotesOff_d__195(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060063BF RID: 25535 RVA: 0x0021DC04 File Offset: 0x0021BE04
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060063C0 RID: 25536 RVA: 0x0021DC48 File Offset: 0x0021BE48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230572, XrefRangeEnd = 230580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001277 RID: 4727
			// (get) Token: 0x060063C1 RID: 25537 RVA: 0x0021DC98 File Offset: 0x0021BE98
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060063C2 RID: 25538 RVA: 0x0021DCF0 File Offset: 0x0021BEF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230580, XrefRangeEnd = 230586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001278 RID: 4728
			// (get) Token: 0x060063C3 RID: 25539 RVA: 0x0021DD34 File Offset: 0x0021BF34
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060063C4 RID: 25540 RVA: 0x0021DD8C File Offset: 0x0021BF8C
			// Note: this type is marked as 'beforefieldinit'.
			static _MPTK_WaitAllNotesOff_d__195()
			{
				Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "<MPTK_WaitAllNotesOff>d__195");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr);
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, "<>1__state");
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, "<>2__current");
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Public_MidiSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, "<>4__this");
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__idSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, "_idSession");
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__count_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, "<count>5__2");
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__start_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, "<start>5__3");
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, 100679786);
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, 100679787);
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, 100679788);
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, 100679789);
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, 100679790);
				MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._MPTK_WaitAllNotesOff_d__195>.NativeClassPtr, 100679791);
			}

			// Token: 0x060063C5 RID: 25541 RVA: 0x00003C40 File Offset: 0x00001E40
			public _MPTK_WaitAllNotesOff_d__195(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001271 RID: 4721
			// (get) Token: 0x060063C6 RID: 25542 RVA: 0x0021DEA8 File Offset: 0x0021C0A8
			// (set) Token: 0x060063C7 RID: 25543 RVA: 0x0021DED0 File Offset: 0x0021C0D0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001272 RID: 4722
			// (get) Token: 0x060063C8 RID: 25544 RVA: 0x0021DEF4 File Offset: 0x0021C0F4
			// (set) Token: 0x060063C9 RID: 25545 RVA: 0x0021DF28 File Offset: 0x0021C128
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001273 RID: 4723
			// (get) Token: 0x060063CA RID: 25546 RVA: 0x0021DF50 File Offset: 0x0021C150
			// (set) Token: 0x060063CB RID: 25547 RVA: 0x0021DF84 File Offset: 0x0021C184
			public unsafe MidiSynth field_Public_MidiSynth_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Public_MidiSynth_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr_field_Public_MidiSynth_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001274 RID: 4724
			// (get) Token: 0x060063CC RID: 25548 RVA: 0x0021DFAC File Offset: 0x0021C1AC
			// (set) Token: 0x060063CD RID: 25549 RVA: 0x0021DFD4 File Offset: 0x0021C1D4
			public unsafe int _idSession
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__idSession);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__idSession)) = value;
				}
			}

			// Token: 0x17001275 RID: 4725
			// (get) Token: 0x060063CE RID: 25550 RVA: 0x0021DFF8 File Offset: 0x0021C1F8
			// (set) Token: 0x060063CF RID: 25551 RVA: 0x0021E020 File Offset: 0x0021C220
			public unsafe int _count_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__count_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__count_5__2)) = value;
				}
			}

			// Token: 0x17001276 RID: 4726
			// (get) Token: 0x060063D0 RID: 25552 RVA: 0x0021E044 File Offset: 0x0021C244
			// (set) Token: 0x060063D1 RID: 25553 RVA: 0x0021E06C File Offset: 0x0021C26C
			public unsafe DateTime _start_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__start_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._MPTK_WaitAllNotesOff_d__195.NativeFieldInfoPtr__start_5__3)) = value;
				}
			}

			// Token: 0x04005297 RID: 21143
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04005298 RID: 21144
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04005299 RID: 21145
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSynth_0;

			// Token: 0x0400529A RID: 21146
			private static readonly IntPtr NativeFieldInfoPtr__idSession;

			// Token: 0x0400529B RID: 21147
			private static readonly IntPtr NativeFieldInfoPtr__count_5__2;

			// Token: 0x0400529C RID: 21148
			private static readonly IntPtr NativeFieldInfoPtr__start_5__3;

			// Token: 0x0400529D RID: 21149
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400529E RID: 21150
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400529F RID: 21151
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040052A0 RID: 21152
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040052A1 RID: 21153
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040052A2 RID: 21154
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000216 RID: 534
		[ObfuscatedName("MidiPlayerTK.MidiSynth/<ThreadWaitAllStop>d__196")]
		public sealed class _ThreadWaitAllStop_d__196 : global::Il2CppSystem.Object
		{
			// Token: 0x060063D2 RID: 25554 RVA: 0x0021E090 File Offset: 0x0021C290
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadWaitAllStop_d__196(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060063D3 RID: 25555 RVA: 0x0021E0F0 File Offset: 0x0021C2F0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060063D4 RID: 25556 RVA: 0x0021E134 File Offset: 0x0021C334
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230586, XrefRangeEnd = 230593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700127F RID: 4735
			// (get) Token: 0x060063D5 RID: 25557 RVA: 0x0021E184 File Offset: 0x0021C384
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060063D6 RID: 25558 RVA: 0x0021E1D4 File Offset: 0x0021C3D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230593, XrefRangeEnd = 230599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001280 RID: 4736
			// (get) Token: 0x060063D7 RID: 25559 RVA: 0x0021E218 File Offset: 0x0021C418
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230599, XrefRangeEnd = 230602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060063D8 RID: 25560 RVA: 0x0021E270 File Offset: 0x0021C470
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadWaitAllStop_d__196()
			{
				Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "<ThreadWaitAllStop>d__196");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr);
				MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, "<>1__state");
				MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, "<>2__current");
				MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Public_MidiSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, "<>4__this");
				MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__idSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, "_idSession");
				MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__count_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, "<count>5__2");
				MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__start_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, "<start>5__3");
				MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, 100679792);
				MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, 100679793);
				MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, 100679794);
				MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, 100679795);
				MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, 100679796);
				MidiSynth._ThreadWaitAllStop_d__196.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadWaitAllStop_d__196>.NativeClassPtr, 100679797);
			}

			// Token: 0x060063D9 RID: 25561 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadWaitAllStop_d__196(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001279 RID: 4729
			// (get) Token: 0x060063DA RID: 25562 RVA: 0x0021E38C File Offset: 0x0021C58C
			// (set) Token: 0x060063DB RID: 25563 RVA: 0x0021E3B4 File Offset: 0x0021C5B4
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700127A RID: 4730
			// (get) Token: 0x060063DC RID: 25564 RVA: 0x0021E3D8 File Offset: 0x0021C5D8
			// (set) Token: 0x060063DD RID: 25565 RVA: 0x0021E400 File Offset: 0x0021C600
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x1700127B RID: 4731
			// (get) Token: 0x060063DE RID: 25566 RVA: 0x0021E424 File Offset: 0x0021C624
			// (set) Token: 0x060063DF RID: 25567 RVA: 0x0021E458 File Offset: 0x0021C658
			public unsafe MidiSynth field_Public_MidiSynth_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Public_MidiSynth_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr_field_Public_MidiSynth_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700127C RID: 4732
			// (get) Token: 0x060063E0 RID: 25568 RVA: 0x0021E480 File Offset: 0x0021C680
			// (set) Token: 0x060063E1 RID: 25569 RVA: 0x0021E4A8 File Offset: 0x0021C6A8
			public unsafe int _idSession
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__idSession);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__idSession)) = value;
				}
			}

			// Token: 0x1700127D RID: 4733
			// (get) Token: 0x060063E2 RID: 25570 RVA: 0x0021E4CC File Offset: 0x0021C6CC
			// (set) Token: 0x060063E3 RID: 25571 RVA: 0x0021E4F4 File Offset: 0x0021C6F4
			public unsafe int _count_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__count_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__count_5__2)) = value;
				}
			}

			// Token: 0x1700127E RID: 4734
			// (get) Token: 0x060063E4 RID: 25572 RVA: 0x0021E518 File Offset: 0x0021C718
			// (set) Token: 0x060063E5 RID: 25573 RVA: 0x0021E540 File Offset: 0x0021C740
			public unsafe DateTime _start_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__start_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadWaitAllStop_d__196.NativeFieldInfoPtr__start_5__3)) = value;
				}
			}

			// Token: 0x040052A3 RID: 21155
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040052A4 RID: 21156
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x040052A5 RID: 21157
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSynth_0;

			// Token: 0x040052A6 RID: 21158
			private static readonly IntPtr NativeFieldInfoPtr__idSession;

			// Token: 0x040052A7 RID: 21159
			private static readonly IntPtr NativeFieldInfoPtr__count_5__2;

			// Token: 0x040052A8 RID: 21160
			private static readonly IntPtr NativeFieldInfoPtr__start_5__3;

			// Token: 0x040052A9 RID: 21161
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040052AA RID: 21162
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040052AB RID: 21163
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040052AC RID: 21164
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x040052AD RID: 21165
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040052AE RID: 21166
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000217 RID: 535
		[ObfuscatedName("MidiPlayerTK.MidiSynth/<ThreadDestroyAllVoice>d__197")]
		public sealed class _ThreadDestroyAllVoice_d__197 : global::Il2CppSystem.Object
		{
			// Token: 0x060063E6 RID: 25574 RVA: 0x0021E564 File Offset: 0x0021C764
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadDestroyAllVoice_d__197(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060063E7 RID: 25575 RVA: 0x0021E5C4 File Offset: 0x0021C7C4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060063E8 RID: 25576 RVA: 0x0021E608 File Offset: 0x0021C808
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230602, XrefRangeEnd = 230637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001284 RID: 4740
			// (get) Token: 0x060063E9 RID: 25577 RVA: 0x0021E658 File Offset: 0x0021C858
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060063EA RID: 25578 RVA: 0x0021E6A8 File Offset: 0x0021C8A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230637, XrefRangeEnd = 230643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001285 RID: 4741
			// (get) Token: 0x060063EB RID: 25579 RVA: 0x0021E6EC File Offset: 0x0021C8EC
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 230643, XrefRangeEnd = 230646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060063EC RID: 25580 RVA: 0x0021E744 File Offset: 0x0021C944
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadDestroyAllVoice_d__197()
			{
				Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSynth>.NativeClassPtr, "<ThreadDestroyAllVoice>d__197");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr);
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, "<>1__state");
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, "<>2__current");
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Public_MidiSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, "<>4__this");
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, 100679798);
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, 100679799);
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, 100679800);
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, 100679801);
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, 100679802);
				MidiSynth._ThreadDestroyAllVoice_d__197.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSynth._ThreadDestroyAllVoice_d__197>.NativeClassPtr, 100679803);
			}

			// Token: 0x060063ED RID: 25581 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadDestroyAllVoice_d__197(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001281 RID: 4737
			// (get) Token: 0x060063EE RID: 25582 RVA: 0x0021E824 File Offset: 0x0021CA24
			// (set) Token: 0x060063EF RID: 25583 RVA: 0x0021E84C File Offset: 0x0021CA4C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001282 RID: 4738
			// (get) Token: 0x060063F0 RID: 25584 RVA: 0x0021E870 File Offset: 0x0021CA70
			// (set) Token: 0x060063F1 RID: 25585 RVA: 0x0021E898 File Offset: 0x0021CA98
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17001283 RID: 4739
			// (get) Token: 0x060063F2 RID: 25586 RVA: 0x0021E8BC File Offset: 0x0021CABC
			// (set) Token: 0x060063F3 RID: 25587 RVA: 0x0021E8F0 File Offset: 0x0021CAF0
			public unsafe MidiSynth field_Public_MidiSynth_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Public_MidiSynth_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSynth._ThreadDestroyAllVoice_d__197.NativeFieldInfoPtr_field_Public_MidiSynth_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040052AF RID: 21167
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040052B0 RID: 21168
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x040052B1 RID: 21169
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSynth_0;

			// Token: 0x040052B2 RID: 21170
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040052B3 RID: 21171
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040052B4 RID: 21172
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040052B5 RID: 21173
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x040052B6 RID: 21174
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040052B7 RID: 21175
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
