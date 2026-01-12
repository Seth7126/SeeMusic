using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	// Token: 0x02000054 RID: 84
	public class MidiPlayerGlobal : MonoBehaviour
	{
		// Token: 0x06000FB4 RID: 4020 RVA: 0x0005E148 File Offset: 0x0005C348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51147, XrefRangeEnd = 51154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiPlayerGlobal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0005E194 File Offset: 0x0005C394
		public unsafe static MidiPlayerGlobal Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51154, XrefRangeEnd = 51158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_Instance_Public_Static_get_MidiPlayerGlobal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiPlayerGlobal>(intPtr3) : null;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0005E1DC File Offset: 0x0005C3DC
		public unsafe static string MPTK_PathToResources
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 51178, RefRangeEnd = 51184, XrefRangeStart = 51158, XrefRangeEnd = 51178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_PathToResources_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0005E218 File Offset: 0x0005C418
		public unsafe static TimeSpan MPTK_TimeToLoadSoundFont
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51184, XrefRangeEnd = 51188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_TimeToLoadSoundFont_Public_Static_get_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0005E25C File Offset: 0x0005C45C
		public unsafe static TimeSpan MPTK_TimeToLoadWave
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51188, XrefRangeEnd = 51192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_TimeToLoadWave_Public_Static_get_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0005E2A0 File Offset: 0x0005C4A0
		public unsafe static bool MPTK_SoundFontIsReady
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51192, XrefRangeEnd = 51205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_SoundFontIsReady_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0005E2E4 File Offset: 0x0005C4E4
		public unsafe static int MPTK_CountPresetLoaded
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 51221, RefRangeEnd = 51222, XrefRangeStart = 51205, XrefRangeEnd = 51221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_CountPresetLoaded_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0005E328 File Offset: 0x0005C528
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x0005E36C File Offset: 0x0005C56C
		public unsafe static bool MPTK_LoadSoundFontAtStartup
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51222, XrefRangeEnd = 51233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_LoadSoundFontAtStartup_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51233, XrefRangeEnd = 51250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_set_MPTK_LoadSoundFontAtStartup_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0005E3B4 File Offset: 0x0005C5B4
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0005E3F8 File Offset: 0x0005C5F8
		public unsafe static bool MPTK_LoadWaveAtStartup
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51250, XrefRangeEnd = 51261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_LoadWaveAtStartup_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51261, XrefRangeEnd = 51278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_set_MPTK_LoadWaveAtStartup_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0005E440 File Offset: 0x0005C640
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 51308, RefRangeEnd = 51312, XrefRangeStart = 51278, XrefRangeEnd = 51308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_FindMidi(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_FindMidi_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0005E498 File Offset: 0x0005C698
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 51336, RefRangeEnd = 51338, XrefRangeStart = 51312, XrefRangeEnd = 51336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float MPTK_DistanceToListener(Transform trf)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_DistanceToListener_Public_Static_Single_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0005E4F0 File Offset: 0x0005C6F0
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0005E538 File Offset: 0x0005C738
		public unsafe static UnityEvent OnEventPresetLoaded
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 51355, RefRangeEnd = 51359, XrefRangeStart = 51338, XrefRangeEnd = 51355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_OnEventPresetLoaded_Public_Static_get_UnityEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51359, XrefRangeEnd = 51368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_set_OnEventPresetLoaded_Public_Static_set_Void_UnityEvent_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0005E584 File Offset: 0x0005C784
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51392, RefRangeEnd = 51393, XrefRangeStart = 51368, XrefRangeEnd = 51392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitPath()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_InitPath_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0005E5B8 File Offset: 0x0005C7B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51393, XrefRangeEnd = 51467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0005E5FC File Offset: 0x0005C7FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51467, XrefRangeEnd = 51495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitInstance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_InitInstance_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0005E640 File Offset: 0x0005C840
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0005E684 File Offset: 0x0005C884
		public unsafe static List<string> MPTK_ListSoundFont
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51495, XrefRangeEnd = 51527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_ListSoundFont_Public_Static_get_List_1_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0005E6CC File Offset: 0x0005C8CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51527, XrefRangeEnd = 51545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MPTK_PresetName(int patch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref patch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_PresetName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0005E71C File Offset: 0x0005C91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51545, XrefRangeEnd = 51549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> InitThread()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_InitThread_Private_IEnumerator_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0005E774 File Offset: 0x0005C974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51549, XrefRangeEnd = 51560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_Stop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_Stop_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0005E7A8 File Offset: 0x0005C9A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51560, XrefRangeEnd = 51578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_Quit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_Quit_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0005E7DC File Offset: 0x0005C9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51578, XrefRangeEnd = 51593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MPTK_IsReady(float delay = 0.5f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_IsReady_Public_Static_Boolean_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0005E830 File Offset: 0x0005CA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51593, XrefRangeEnd = 51614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MPTK_SelectBankInstrument(int nbank)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nbank;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_SelectBankInstrument_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0005E884 File Offset: 0x0005CA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51614, XrefRangeEnd = 51635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MPTK_SelectBankDrum(int nbank)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nbank;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_SelectBankDrum_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0005E8D8 File Offset: 0x0005CAD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51635, XrefRangeEnd = 51655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MPTK_GetPatchName(int bank, int patch)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bank;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref patch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_GetPatchName_Public_Static_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0005E93C File Offset: 0x0005CB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51655, XrefRangeEnd = 51659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator<float> LoadSoundFontThread(bool restartPlayer = true)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref restartPlayer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_LoadSoundFontThread_Private_Static_IEnumerator_1_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0005E998 File Offset: 0x0005CB98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51659, XrefRangeEnd = 51725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadSoundFont()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_LoadSoundFont_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0005E9CC File Offset: 0x0005CBCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 51851, RefRangeEnd = 51853, XrefRangeStart = 51725, XrefRangeEnd = 51851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadCurrentSF()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_LoadCurrentSF_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0005EA00 File Offset: 0x0005CC00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51896, RefRangeEnd = 51897, XrefRangeStart = 51853, XrefRangeEnd = 51896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadAudioClip()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_LoadAudioClip_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0005EA34 File Offset: 0x0005CC34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51923, RefRangeEnd = 51924, XrefRangeStart = 51897, XrefRangeEnd = 51923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadWave()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_LoadWave_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0005EA68 File Offset: 0x0005CC68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51951, RefRangeEnd = 51952, XrefRangeStart = 51924, XrefRangeEnd = 51951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadWave(HiSample smpl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(smpl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_LoadWave_Public_Static_Void_HiSample_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0005EAB4 File Offset: 0x0005CCB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 52008, RefRangeEnd = 52010, XrefRangeStart = 51952, XrefRangeEnd = 52008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildBankList()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_BuildBankList_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0005EAE8 File Offset: 0x0005CCE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 52166, RefRangeEnd = 52170, XrefRangeStart = 52010, XrefRangeEnd = 52166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildPresetList(bool forInstrument)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forInstrument;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_BuildPresetList_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0005EB30 File Offset: 0x0005CD30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 52215, RefRangeEnd = 52216, XrefRangeStart = 52170, XrefRangeEnd = 52215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildMidiList()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_BuildMidiList_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0005EB64 File Offset: 0x0005CD64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 52247, RefRangeEnd = 52248, XrefRangeStart = 52216, XrefRangeEnd = 52247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadMidiSetFromRsc()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_LoadMidiSetFromRsc_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0005EB98 File Offset: 0x0005CD98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 52248, XrefRangeEnd = 52309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndLoadingSF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_EndLoadingSF_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0005EBDC File Offset: 0x0005CDDC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 52314, RefRangeEnd = 52427, XrefRangeStart = 52309, XrefRangeEnd = 52314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorDetail(Exception ex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_ErrorDetail_Public_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0005EC28 File Offset: 0x0005CE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 52427, XrefRangeEnd = 52443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_SelectSoundFont(string name, bool restartPlayer = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref restartPlayer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_SelectSoundFont_Public_Static_Void_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0005EC88 File Offset: 0x0005CE88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 52443, XrefRangeEnd = 52448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator<float> SelectSoundFontThread(string name, bool restartPlayer = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref restartPlayer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_SelectSoundFontThread_Private_Static_IEnumerator_1_Single_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0005ECFC File Offset: 0x0005CEFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 52474, RefRangeEnd = 52475, XrefRangeStart = 52448, XrefRangeEnd = 52474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SelectSoundFont(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_SelectSoundFont_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x0005ED48 File Offset: 0x0005CF48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 52522, RefRangeEnd = 52523, XrefRangeStart = 52475, XrefRangeEnd = 52522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MPTK_LoadLiveSF(string pPathSF = null, int defaultBank = -1, int drumBank = -1, bool restartPlayer = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pPathSF);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultBank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drumBank;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref restartPlayer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_LoadLiveSF_Public_Static_Boolean_String_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0005EDDC File Offset: 0x0005CFDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 52523, XrefRangeEnd = 52551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MPTK_MergeLiveSF(string pPathSF)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pPathSF);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_MergeLiveSF_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0005EE34 File Offset: 0x0005D034
		// Note: this type is marked as 'beforefieldinit'.
		static MidiPlayerGlobal()
		{
			Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiPlayerGlobal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr);
			MidiPlayerGlobal.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "instance");
			MidiPlayerGlobal.NativeFieldInfoPtr_SoundfontsDB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "SoundfontsDB");
			MidiPlayerGlobal.NativeFieldInfoPtr_MidiFilesDB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MidiFilesDB");
			MidiPlayerGlobal.NativeFieldInfoPtr_SongFilesDB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "SongFilesDB");
			MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionMidiFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "ExtensionMidiFile");
			MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionSoundFileDot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "ExtensionSoundFileDot");
			MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionSoundFileFileData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "ExtensionSoundFileFileData");
			MidiPlayerGlobal.NativeFieldInfoPtr_FilenameMidiSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "FilenameMidiSet");
			MidiPlayerGlobal.NativeFieldInfoPtr_PathSF2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "PathSF2");
			MidiPlayerGlobal.NativeFieldInfoPtr_PathToWave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "PathToWave");
			MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoSoundFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "ErrorNoSoundFont");
			MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "ErrorNoPreset");
			MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoMidiFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "ErrorNoMidiFile");
			MidiPlayerGlobal.NativeFieldInfoPtr_HelpDefSoundFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "HelpDefSoundFont");
			MidiPlayerGlobal.NativeFieldInfoPtr_PathToResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "PathToResources");
			MidiPlayerGlobal.NativeFieldInfoPtr_PathToSoundfonts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "PathToSoundfonts");
			MidiPlayerGlobal.NativeFieldInfoPtr_PathToMidiFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "PathToMidiFile");
			MidiPlayerGlobal.NativeFieldInfoPtr_PathToMidiSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "PathToMidiSet");
			MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_CountWaveLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MPTK_CountWaveLoaded");
			MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_SoundFontLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MPTK_SoundFontLoaded");
			MidiPlayerGlobal.NativeFieldInfoPtr_LoadSoundFontAtStartup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "LoadSoundFontAtStartup");
			MidiPlayerGlobal.NativeFieldInfoPtr_LoadWaveAtStartup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "LoadWaveAtStartup");
			MidiPlayerGlobal.NativeFieldInfoPtr_timeToLoadSoundFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "timeToLoadSoundFont");
			MidiPlayerGlobal.NativeFieldInfoPtr_timeToLoadWave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "timeToLoadWave");
			MidiPlayerGlobal.NativeFieldInfoPtr_ImSFCurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "ImSFCurrent");
			MidiPlayerGlobal.NativeFieldInfoPtr_InstanceOnEventPresetLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "InstanceOnEventPresetLoaded");
			MidiPlayerGlobal.NativeFieldInfoPtr_CurrentMidiSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "CurrentMidiSet");
			MidiPlayerGlobal.NativeFieldInfoPtr_WavePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "WavePath");
			MidiPlayerGlobal.NativeFieldInfoPtr_AudioListener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "AudioListener");
			MidiPlayerGlobal.NativeFieldInfoPtr_Initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "Initialized");
			MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MPTK_ListMidi");
			MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MPTK_ListPreset");
			MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MPTK_ListBank");
			MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListPresetDrum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MPTK_ListPresetDrum");
			MidiPlayerGlobal.NativeFieldInfoPtr_startupdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "startupdate");
			MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_LiveSoundFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "MPTK_LiveSoundFont");
			MidiPlayerGlobal.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666217);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_Instance_Public_Static_get_MidiPlayerGlobal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666218);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_PathToResources_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666219);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_TimeToLoadSoundFont_Public_Static_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666220);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_TimeToLoadWave_Public_Static_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666221);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_SoundFontIsReady_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666222);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_CountPresetLoaded_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666223);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_LoadSoundFontAtStartup_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666224);
			MidiPlayerGlobal.NativeMethodInfoPtr_set_MPTK_LoadSoundFontAtStartup_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666225);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_LoadWaveAtStartup_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666226);
			MidiPlayerGlobal.NativeMethodInfoPtr_set_MPTK_LoadWaveAtStartup_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666227);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_FindMidi_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666228);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_DistanceToListener_Public_Static_Single_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666229);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_OnEventPresetLoaded_Public_Static_get_UnityEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666230);
			MidiPlayerGlobal.NativeMethodInfoPtr_set_OnEventPresetLoaded_Public_Static_set_Void_UnityEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666231);
			MidiPlayerGlobal.NativeMethodInfoPtr_InitPath_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666232);
			MidiPlayerGlobal.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666233);
			MidiPlayerGlobal.NativeMethodInfoPtr_InitInstance_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666234);
			MidiPlayerGlobal.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666235);
			MidiPlayerGlobal.NativeMethodInfoPtr_get_MPTK_ListSoundFont_Public_Static_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666236);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_PresetName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666237);
			MidiPlayerGlobal.NativeMethodInfoPtr_InitThread_Private_IEnumerator_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666238);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_Stop_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666239);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_Quit_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666240);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_IsReady_Public_Static_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666241);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_SelectBankInstrument_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666242);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_SelectBankDrum_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666243);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_GetPatchName_Public_Static_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666244);
			MidiPlayerGlobal.NativeMethodInfoPtr_LoadSoundFontThread_Private_Static_IEnumerator_1_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666245);
			MidiPlayerGlobal.NativeMethodInfoPtr_LoadSoundFont_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666246);
			MidiPlayerGlobal.NativeMethodInfoPtr_LoadCurrentSF_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666247);
			MidiPlayerGlobal.NativeMethodInfoPtr_LoadAudioClip_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666248);
			MidiPlayerGlobal.NativeMethodInfoPtr_LoadWave_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666249);
			MidiPlayerGlobal.NativeMethodInfoPtr_LoadWave_Public_Static_Void_HiSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666250);
			MidiPlayerGlobal.NativeMethodInfoPtr_BuildBankList_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666251);
			MidiPlayerGlobal.NativeMethodInfoPtr_BuildPresetList_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666252);
			MidiPlayerGlobal.NativeMethodInfoPtr_BuildMidiList_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666253);
			MidiPlayerGlobal.NativeMethodInfoPtr_LoadMidiSetFromRsc_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666254);
			MidiPlayerGlobal.NativeMethodInfoPtr_EndLoadingSF_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666255);
			MidiPlayerGlobal.NativeMethodInfoPtr_ErrorDetail_Public_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666256);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_SelectSoundFont_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666257);
			MidiPlayerGlobal.NativeMethodInfoPtr_SelectSoundFontThread_Private_Static_IEnumerator_1_Single_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666258);
			MidiPlayerGlobal.NativeMethodInfoPtr_SelectSoundFont_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666259);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_LoadLiveSF_Public_Static_Boolean_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666260);
			MidiPlayerGlobal.NativeMethodInfoPtr_MPTK_MergeLiveSF_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, 100666261);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x000057FC File Offset: 0x000039FC
		public MidiPlayerGlobal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0005F4B8 File Offset: 0x0005D6B8
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x0005F4E3 File Offset: 0x0005D6E3
		public unsafe static MidiPlayerGlobal instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiPlayerGlobal>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0005F4F8 File Offset: 0x0005D6F8
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x0005F518 File Offset: 0x0005D718
		public unsafe static string SoundfontsDB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_SoundfontsDB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_SoundfontsDB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0005F530 File Offset: 0x0005D730
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x0005F550 File Offset: 0x0005D750
		public unsafe static string MidiFilesDB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_MidiFilesDB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_MidiFilesDB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0005F568 File Offset: 0x0005D768
		// (set) Token: 0x06000FEA RID: 4074 RVA: 0x0005F588 File Offset: 0x0005D788
		public unsafe static string SongFilesDB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_SongFilesDB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_SongFilesDB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0005F5A0 File Offset: 0x0005D7A0
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x0005F5C0 File Offset: 0x0005D7C0
		public unsafe static string ExtensionMidiFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionMidiFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionMidiFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0005F5D8 File Offset: 0x0005D7D8
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x0005F5F8 File Offset: 0x0005D7F8
		public unsafe static string ExtensionSoundFileDot
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionSoundFileDot, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionSoundFileDot, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0005F610 File Offset: 0x0005D810
		// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x0005F630 File Offset: 0x0005D830
		public unsafe static string ExtensionSoundFileFileData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionSoundFileFileData, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_ExtensionSoundFileFileData, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0005F648 File Offset: 0x0005D848
		// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x0005F668 File Offset: 0x0005D868
		public unsafe static string FilenameMidiSet
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_FilenameMidiSet, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_FilenameMidiSet, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0005F680 File Offset: 0x0005D880
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0005F6A0 File Offset: 0x0005D8A0
		public unsafe static string PathSF2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathSF2, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathSF2, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0005F6B8 File Offset: 0x0005D8B8
		// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0005F6D8 File Offset: 0x0005D8D8
		public unsafe static string PathToWave
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToWave, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToWave, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0005F6F0 File Offset: 0x0005D8F0
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x0005F710 File Offset: 0x0005D910
		public unsafe static string ErrorNoSoundFont
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoSoundFont, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoSoundFont, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0005F728 File Offset: 0x0005D928
		// (set) Token: 0x06000FFA RID: 4090 RVA: 0x0005F748 File Offset: 0x0005D948
		public unsafe static string ErrorNoPreset
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoPreset, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoPreset, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0005F760 File Offset: 0x0005D960
		// (set) Token: 0x06000FFC RID: 4092 RVA: 0x0005F780 File Offset: 0x0005D980
		public unsafe static string ErrorNoMidiFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoMidiFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_ErrorNoMidiFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x0005F798 File Offset: 0x0005D998
		// (set) Token: 0x06000FFE RID: 4094 RVA: 0x0005F7B8 File Offset: 0x0005D9B8
		public unsafe static string HelpDefSoundFont
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_HelpDefSoundFont, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_HelpDefSoundFont, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0005F7D0 File Offset: 0x0005D9D0
		// (set) Token: 0x06001000 RID: 4096 RVA: 0x0005F7F9 File Offset: 0x0005D9F9
		public unsafe string PathToResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_PathToResources);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_PathToResources), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x0005F820 File Offset: 0x0005DA20
		// (set) Token: 0x06001002 RID: 4098 RVA: 0x0005F840 File Offset: 0x0005DA40
		public unsafe static string PathToSoundfonts
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToSoundfonts, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToSoundfonts, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x0005F858 File Offset: 0x0005DA58
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x0005F878 File Offset: 0x0005DA78
		public unsafe static string PathToMidiFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToMidiFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToMidiFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x0005F890 File Offset: 0x0005DA90
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x0005F8B0 File Offset: 0x0005DAB0
		public unsafe static string PathToMidiSet
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToMidiSet, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_PathToMidiSet, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x0005F8C8 File Offset: 0x0005DAC8
		// (set) Token: 0x06001008 RID: 4104 RVA: 0x0005F8E6 File Offset: 0x0005DAE6
		public unsafe static int MPTK_CountWaveLoaded
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_CountWaveLoaded, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_CountWaveLoaded, (void*)(&value));
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0005F8F8 File Offset: 0x0005DAF8
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x0005F916 File Offset: 0x0005DB16
		public unsafe static bool MPTK_SoundFontLoaded
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_SoundFontLoaded, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_SoundFontLoaded, (void*)(&value));
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0005F928 File Offset: 0x0005DB28
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x0005F950 File Offset: 0x0005DB50
		public unsafe bool LoadSoundFontAtStartup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_LoadSoundFontAtStartup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_LoadSoundFontAtStartup)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0005F974 File Offset: 0x0005DB74
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x0005F99C File Offset: 0x0005DB9C
		public unsafe bool LoadWaveAtStartup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_LoadWaveAtStartup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_LoadWaveAtStartup)) = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0005F9C0 File Offset: 0x0005DBC0
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x0005F9DE File Offset: 0x0005DBDE
		public unsafe static TimeSpan timeToLoadSoundFont
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_timeToLoadSoundFont, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_timeToLoadSoundFont, (void*)(&value));
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0005F9F0 File Offset: 0x0005DBF0
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0005FA0E File Offset: 0x0005DC0E
		public unsafe static TimeSpan timeToLoadWave
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_timeToLoadWave, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_timeToLoadWave, (void*)(&value));
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0005FA20 File Offset: 0x0005DC20
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x0005FA4B File Offset: 0x0005DC4B
		public unsafe static ImSoundFont ImSFCurrent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_ImSFCurrent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ImSoundFont>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_ImSFCurrent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x0005FA60 File Offset: 0x0005DC60
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x0005FA94 File Offset: 0x0005DC94
		public unsafe UnityEvent InstanceOnEventPresetLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_InstanceOnEventPresetLoaded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_InstanceOnEventPresetLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0005FABC File Offset: 0x0005DCBC
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x0005FAE7 File Offset: 0x0005DCE7
		public unsafe static MidiSet CurrentMidiSet
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_CurrentMidiSet, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSet>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_CurrentMidiSet, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x0005FAFC File Offset: 0x0005DCFC
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x0005FB1C File Offset: 0x0005DD1C
		public unsafe static string WavePath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_WavePath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_WavePath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x0005FB34 File Offset: 0x0005DD34
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x0005FB5F File Offset: 0x0005DD5F
		public unsafe static AudioListener AudioListener
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_AudioListener, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioListener>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_AudioListener, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0005FB74 File Offset: 0x0005DD74
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x0005FB92 File Offset: 0x0005DD92
		public unsafe static bool Initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_Initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_Initialized, (void*)(&value));
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0005FBA4 File Offset: 0x0005DDA4
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x0005FBCF File Offset: 0x0005DDCF
		public unsafe static List<MPTKListItem> MPTK_ListMidi
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListMidi, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKListItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListMidi, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0005FBE4 File Offset: 0x0005DDE4
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x0005FC0F File Offset: 0x0005DE0F
		public unsafe static List<MPTKListItem> MPTK_ListPreset
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListPreset, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKListItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListPreset, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0005FC24 File Offset: 0x0005DE24
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x0005FC4F File Offset: 0x0005DE4F
		public unsafe static List<MPTKListItem> MPTK_ListBank
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListBank, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKListItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListBank, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0005FC64 File Offset: 0x0005DE64
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x0005FC8F File Offset: 0x0005DE8F
		public unsafe static List<MPTKListItem> MPTK_ListPresetDrum
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListPresetDrum, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKListItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_ListPresetDrum, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0005FCA4 File Offset: 0x0005DEA4
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x0005FCC2 File Offset: 0x0005DEC2
		public unsafe static float startupdate
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(MidiPlayerGlobal.NativeFieldInfoPtr_startupdate, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiPlayerGlobal.NativeFieldInfoPtr_startupdate, (void*)(&value));
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0005FCD4 File Offset: 0x0005DED4
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x0005FCFD File Offset: 0x0005DEFD
		public unsafe string MPTK_LiveSoundFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_LiveSoundFont);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.NativeFieldInfoPtr_MPTK_LiveSoundFont), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000D66 RID: 3430
		private static readonly IntPtr NativeFieldInfoPtr_SoundfontsDB;

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeFieldInfoPtr_MidiFilesDB;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeFieldInfoPtr_SongFilesDB;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeFieldInfoPtr_ExtensionMidiFile;

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeFieldInfoPtr_ExtensionSoundFileDot;

		// Token: 0x04000D6B RID: 3435
		private static readonly IntPtr NativeFieldInfoPtr_ExtensionSoundFileFileData;

		// Token: 0x04000D6C RID: 3436
		private static readonly IntPtr NativeFieldInfoPtr_FilenameMidiSet;

		// Token: 0x04000D6D RID: 3437
		private static readonly IntPtr NativeFieldInfoPtr_PathSF2;

		// Token: 0x04000D6E RID: 3438
		private static readonly IntPtr NativeFieldInfoPtr_PathToWave;

		// Token: 0x04000D6F RID: 3439
		private static readonly IntPtr NativeFieldInfoPtr_ErrorNoSoundFont;

		// Token: 0x04000D70 RID: 3440
		private static readonly IntPtr NativeFieldInfoPtr_ErrorNoPreset;

		// Token: 0x04000D71 RID: 3441
		private static readonly IntPtr NativeFieldInfoPtr_ErrorNoMidiFile;

		// Token: 0x04000D72 RID: 3442
		private static readonly IntPtr NativeFieldInfoPtr_HelpDefSoundFont;

		// Token: 0x04000D73 RID: 3443
		private static readonly IntPtr NativeFieldInfoPtr_PathToResources;

		// Token: 0x04000D74 RID: 3444
		private static readonly IntPtr NativeFieldInfoPtr_PathToSoundfonts;

		// Token: 0x04000D75 RID: 3445
		private static readonly IntPtr NativeFieldInfoPtr_PathToMidiFile;

		// Token: 0x04000D76 RID: 3446
		private static readonly IntPtr NativeFieldInfoPtr_PathToMidiSet;

		// Token: 0x04000D77 RID: 3447
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_CountWaveLoaded;

		// Token: 0x04000D78 RID: 3448
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_SoundFontLoaded;

		// Token: 0x04000D79 RID: 3449
		private static readonly IntPtr NativeFieldInfoPtr_LoadSoundFontAtStartup;

		// Token: 0x04000D7A RID: 3450
		private static readonly IntPtr NativeFieldInfoPtr_LoadWaveAtStartup;

		// Token: 0x04000D7B RID: 3451
		private static readonly IntPtr NativeFieldInfoPtr_timeToLoadSoundFont;

		// Token: 0x04000D7C RID: 3452
		private static readonly IntPtr NativeFieldInfoPtr_timeToLoadWave;

		// Token: 0x04000D7D RID: 3453
		private static readonly IntPtr NativeFieldInfoPtr_ImSFCurrent;

		// Token: 0x04000D7E RID: 3454
		private static readonly IntPtr NativeFieldInfoPtr_InstanceOnEventPresetLoaded;

		// Token: 0x04000D7F RID: 3455
		private static readonly IntPtr NativeFieldInfoPtr_CurrentMidiSet;

		// Token: 0x04000D80 RID: 3456
		private static readonly IntPtr NativeFieldInfoPtr_WavePath;

		// Token: 0x04000D81 RID: 3457
		private static readonly IntPtr NativeFieldInfoPtr_AudioListener;

		// Token: 0x04000D82 RID: 3458
		private static readonly IntPtr NativeFieldInfoPtr_Initialized;

		// Token: 0x04000D83 RID: 3459
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ListMidi;

		// Token: 0x04000D84 RID: 3460
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ListPreset;

		// Token: 0x04000D85 RID: 3461
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ListBank;

		// Token: 0x04000D86 RID: 3462
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_ListPresetDrum;

		// Token: 0x04000D87 RID: 3463
		private static readonly IntPtr NativeFieldInfoPtr_startupdate;

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LiveSoundFont;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_MidiPlayerGlobal_0;

		// Token: 0x04000D8B RID: 3467
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PathToResources_Public_Static_get_String_0;

		// Token: 0x04000D8C RID: 3468
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TimeToLoadSoundFont_Public_Static_get_TimeSpan_0;

		// Token: 0x04000D8D RID: 3469
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TimeToLoadWave_Public_Static_get_TimeSpan_0;

		// Token: 0x04000D8E RID: 3470
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_SoundFontIsReady_Public_Static_get_Boolean_0;

		// Token: 0x04000D8F RID: 3471
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_CountPresetLoaded_Public_Static_get_Int32_0;

		// Token: 0x04000D90 RID: 3472
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_LoadSoundFontAtStartup_Public_Static_get_Boolean_0;

		// Token: 0x04000D91 RID: 3473
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_LoadSoundFontAtStartup_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000D92 RID: 3474
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_LoadWaveAtStartup_Public_Static_get_Boolean_0;

		// Token: 0x04000D93 RID: 3475
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_LoadWaveAtStartup_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000D94 RID: 3476
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_FindMidi_Public_Static_Int32_String_0;

		// Token: 0x04000D95 RID: 3477
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_DistanceToListener_Public_Static_Single_Transform_0;

		// Token: 0x04000D96 RID: 3478
		private static readonly IntPtr NativeMethodInfoPtr_get_OnEventPresetLoaded_Public_Static_get_UnityEvent_0;

		// Token: 0x04000D97 RID: 3479
		private static readonly IntPtr NativeMethodInfoPtr_set_OnEventPresetLoaded_Public_Static_set_Void_UnityEvent_0;

		// Token: 0x04000D98 RID: 3480
		private static readonly IntPtr NativeMethodInfoPtr_InitPath_Public_Static_Void_0;

		// Token: 0x04000D99 RID: 3481
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000D9A RID: 3482
		private static readonly IntPtr NativeMethodInfoPtr_InitInstance_Public_Void_0;

		// Token: 0x04000D9B RID: 3483
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

		// Token: 0x04000D9C RID: 3484
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_ListSoundFont_Public_Static_get_List_1_String_0;

		// Token: 0x04000D9D RID: 3485
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PresetName_Public_Static_String_Int32_0;

		// Token: 0x04000D9E RID: 3486
		private static readonly IntPtr NativeMethodInfoPtr_InitThread_Private_IEnumerator_1_Single_0;

		// Token: 0x04000D9F RID: 3487
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Stop_Public_Static_Void_0;

		// Token: 0x04000DA0 RID: 3488
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Quit_Public_Static_Void_0;

		// Token: 0x04000DA1 RID: 3489
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_IsReady_Public_Static_Boolean_Single_0;

		// Token: 0x04000DA2 RID: 3490
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SelectBankInstrument_Public_Static_Boolean_Int32_0;

		// Token: 0x04000DA3 RID: 3491
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SelectBankDrum_Public_Static_Boolean_Int32_0;

		// Token: 0x04000DA4 RID: 3492
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_GetPatchName_Public_Static_String_Int32_Int32_0;

		// Token: 0x04000DA5 RID: 3493
		private static readonly IntPtr NativeMethodInfoPtr_LoadSoundFontThread_Private_Static_IEnumerator_1_Single_Boolean_0;

		// Token: 0x04000DA6 RID: 3494
		private static readonly IntPtr NativeMethodInfoPtr_LoadSoundFont_Private_Static_Void_0;

		// Token: 0x04000DA7 RID: 3495
		private static readonly IntPtr NativeMethodInfoPtr_LoadCurrentSF_Public_Static_Void_0;

		// Token: 0x04000DA8 RID: 3496
		private static readonly IntPtr NativeMethodInfoPtr_LoadAudioClip_Private_Static_Void_0;

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeMethodInfoPtr_LoadWave_Private_Static_Void_0;

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeMethodInfoPtr_LoadWave_Public_Static_Void_HiSample_0;

		// Token: 0x04000DAB RID: 3499
		private static readonly IntPtr NativeMethodInfoPtr_BuildBankList_Public_Static_Void_0;

		// Token: 0x04000DAC RID: 3500
		private static readonly IntPtr NativeMethodInfoPtr_BuildPresetList_Public_Static_Void_Boolean_0;

		// Token: 0x04000DAD RID: 3501
		private static readonly IntPtr NativeMethodInfoPtr_BuildMidiList_Public_Static_Void_0;

		// Token: 0x04000DAE RID: 3502
		private static readonly IntPtr NativeMethodInfoPtr_LoadMidiSetFromRsc_Private_Static_Void_0;

		// Token: 0x04000DAF RID: 3503
		private static readonly IntPtr NativeMethodInfoPtr_EndLoadingSF_Public_Void_0;

		// Token: 0x04000DB0 RID: 3504
		private static readonly IntPtr NativeMethodInfoPtr_ErrorDetail_Public_Static_Void_Exception_0;

		// Token: 0x04000DB1 RID: 3505
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SelectSoundFont_Public_Static_Void_String_Boolean_0;

		// Token: 0x04000DB2 RID: 3506
		private static readonly IntPtr NativeMethodInfoPtr_SelectSoundFontThread_Private_Static_IEnumerator_1_Single_String_Boolean_0;

		// Token: 0x04000DB3 RID: 3507
		private static readonly IntPtr NativeMethodInfoPtr_SelectSoundFont_Private_Static_Void_String_0;

		// Token: 0x04000DB4 RID: 3508
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_LoadLiveSF_Public_Static_Boolean_String_Int32_Int32_Boolean_0;

		// Token: 0x04000DB5 RID: 3509
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_MergeLiveSF_Public_Static_Boolean_String_0;

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("MidiPlayerTK.MidiPlayerGlobal/<>c__DisplayClass38_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600102B RID: 4139 RVA: 0x0005FD24 File Offset: 0x0005DF24
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600102C RID: 4140 RVA: 0x0005FD70 File Offset: 0x0005DF70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50957, XrefRangeEnd = 50958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MPTK_FindMidi_b__0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique.NativeMethodInfoPtr__MPTK_FindMidi_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600102D RID: 4141 RVA: 0x0005FDD8 File Offset: 0x0005DFD8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique()
			{
				Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "<>c__DisplayClass38_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique>.NativeClassPtr);
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique>.NativeClassPtr, "name");
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique>.NativeClassPtr, 100666263);
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique.NativeMethodInfoPtr__MPTK_FindMidi_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique>.NativeClassPtr, 100666264);
			}

			// Token: 0x0600102E RID: 4142 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000242 RID: 578
			// (get) Token: 0x0600102F RID: 4143 RVA: 0x0005FE40 File Offset: 0x0005E040
			// (set) Token: 0x06001030 RID: 4144 RVA: 0x0005FE69 File Offset: 0x0005E069
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosStUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000DB6 RID: 3510
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000DB7 RID: 3511
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000DB8 RID: 3512
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_FindMidi_b__0_Internal_Boolean_String_0;
		}

		// Token: 0x02000056 RID: 86
		[ObfuscatedName("MidiPlayerTK.MidiPlayerGlobal/<InitThread>d__65")]
		public sealed class _InitThread_d__65 : global::Il2CppSystem.Object
		{
			// Token: 0x06001031 RID: 4145 RVA: 0x0005FE90 File Offset: 0x0005E090
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _InitThread_d__65(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001032 RID: 4146 RVA: 0x0005FEF0 File Offset: 0x0005E0F0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001033 RID: 4147 RVA: 0x0005FF34 File Offset: 0x0005E134
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50958, XrefRangeEnd = 51047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000245 RID: 581
			// (get) Token: 0x06001034 RID: 4148 RVA: 0x0005FF84 File Offset: 0x0005E184
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001035 RID: 4149 RVA: 0x0005FFD4 File Offset: 0x0005E1D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51047, XrefRangeEnd = 51053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000246 RID: 582
			// (get) Token: 0x06001036 RID: 4150 RVA: 0x00060018 File Offset: 0x0005E218
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51053, XrefRangeEnd = 51056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001037 RID: 4151 RVA: 0x00060070 File Offset: 0x0005E270
			// Note: this type is marked as 'beforefieldinit'.
			static _InitThread_d__65()
			{
				Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "<InitThread>d__65");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr);
				MidiPlayerGlobal._InitThread_d__65.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, "<>1__state");
				MidiPlayerGlobal._InitThread_d__65.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, "<>2__current");
				MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, 100666265);
				MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, 100666266);
				MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, 100666267);
				MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, 100666268);
				MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, 100666269);
				MidiPlayerGlobal._InitThread_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._InitThread_d__65>.NativeClassPtr, 100666270);
			}

			// Token: 0x06001038 RID: 4152 RVA: 0x00003C40 File Offset: 0x00001E40
			public _InitThread_d__65(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000243 RID: 579
			// (get) Token: 0x06001039 RID: 4153 RVA: 0x0006013C File Offset: 0x0005E33C
			// (set) Token: 0x0600103A RID: 4154 RVA: 0x00060164 File Offset: 0x0005E364
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._InitThread_d__65.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._InitThread_d__65.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000244 RID: 580
			// (get) Token: 0x0600103B RID: 4155 RVA: 0x00060188 File Offset: 0x0005E388
			// (set) Token: 0x0600103C RID: 4156 RVA: 0x000601B0 File Offset: 0x0005E3B0
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._InitThread_d__65.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._InitThread_d__65.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x04000DB9 RID: 3513
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000DBA RID: 3514
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04000DBB RID: 3515
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000DBC RID: 3516
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000DBD RID: 3517
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000DBE RID: 3518
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04000DBF RID: 3519
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000DC0 RID: 3520
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("MidiPlayerTK.MidiPlayerGlobal/<LoadSoundFontThread>d__73")]
		public sealed class _LoadSoundFontThread_d__73 : global::Il2CppSystem.Object
		{
			// Token: 0x0600103D RID: 4157 RVA: 0x000601D4 File Offset: 0x0005E3D4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _LoadSoundFontThread_d__73(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600103E RID: 4158 RVA: 0x00060234 File Offset: 0x0005E434
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600103F RID: 4159 RVA: 0x00060278 File Offset: 0x0005E478
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51056, XrefRangeEnd = 51098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700024F RID: 591
			// (get) Token: 0x06001040 RID: 4160 RVA: 0x000602C8 File Offset: 0x0005E4C8
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001041 RID: 4161 RVA: 0x00060318 File Offset: 0x0005E518
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51098, XrefRangeEnd = 51104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000250 RID: 592
			// (get) Token: 0x06001042 RID: 4162 RVA: 0x0006035C File Offset: 0x0005E55C
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51104, XrefRangeEnd = 51107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001043 RID: 4163 RVA: 0x000603B4 File Offset: 0x0005E5B4
			// Note: this type is marked as 'beforefieldinit'.
			static _LoadSoundFontThread_d__73()
			{
				Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "<LoadSoundFontThread>d__73");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr);
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "<>1__state");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "<>2__current");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_restartPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "restartPlayer");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__synths_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "<synths>5__2");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__playerToRestart_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "<playerToRestart>5__3");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "<>7__wrap3");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr___7__wrap4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "<>7__wrap4");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__synth_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, "<synth>5__6");
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, 100666271);
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, 100666272);
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, 100666273);
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, 100666274);
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, 100666275);
				MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._LoadSoundFontThread_d__73>.NativeClassPtr, 100666276);
			}

			// Token: 0x06001044 RID: 4164 RVA: 0x00003C40 File Offset: 0x00001E40
			public _LoadSoundFontThread_d__73(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000247 RID: 583
			// (get) Token: 0x06001045 RID: 4165 RVA: 0x000604F8 File Offset: 0x0005E6F8
			// (set) Token: 0x06001046 RID: 4166 RVA: 0x00060520 File Offset: 0x0005E720
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000248 RID: 584
			// (get) Token: 0x06001047 RID: 4167 RVA: 0x00060544 File Offset: 0x0005E744
			// (set) Token: 0x06001048 RID: 4168 RVA: 0x0006056C File Offset: 0x0005E76C
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000249 RID: 585
			// (get) Token: 0x06001049 RID: 4169 RVA: 0x00060590 File Offset: 0x0005E790
			// (set) Token: 0x0600104A RID: 4170 RVA: 0x000605B8 File Offset: 0x0005E7B8
			public unsafe bool restartPlayer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_restartPlayer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr_restartPlayer)) = value;
				}
			}

			// Token: 0x1700024A RID: 586
			// (get) Token: 0x0600104B RID: 4171 RVA: 0x000605DC File Offset: 0x0005E7DC
			// (set) Token: 0x0600104C RID: 4172 RVA: 0x00060610 File Offset: 0x0005E810
			public unsafe Il2CppReferenceArray<MidiSynth> _synths_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__synths_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiSynth>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__synths_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700024B RID: 587
			// (get) Token: 0x0600104D RID: 4173 RVA: 0x00060638 File Offset: 0x0005E838
			// (set) Token: 0x0600104E RID: 4174 RVA: 0x0006066C File Offset: 0x0005E86C
			public unsafe List<MidiFilePlayer> _playerToRestart_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__playerToRestart_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiFilePlayer>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__playerToRestart_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700024C RID: 588
			// (get) Token: 0x0600104F RID: 4175 RVA: 0x00060694 File Offset: 0x0005E894
			// (set) Token: 0x06001050 RID: 4176 RVA: 0x000606C8 File Offset: 0x0005E8C8
			public unsafe Il2CppReferenceArray<MidiSynth> __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr___7__wrap3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiSynth>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr___7__wrap3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700024D RID: 589
			// (get) Token: 0x06001051 RID: 4177 RVA: 0x000606F0 File Offset: 0x0005E8F0
			// (set) Token: 0x06001052 RID: 4178 RVA: 0x00060718 File Offset: 0x0005E918
			public unsafe int __7__wrap4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr___7__wrap4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr___7__wrap4)) = value;
				}
			}

			// Token: 0x1700024E RID: 590
			// (get) Token: 0x06001053 RID: 4179 RVA: 0x0006073C File Offset: 0x0005E93C
			// (set) Token: 0x06001054 RID: 4180 RVA: 0x00060770 File Offset: 0x0005E970
			public unsafe MidiSynth _synth_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__synth_5__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._LoadSoundFontThread_d__73.NativeFieldInfoPtr__synth_5__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000DC1 RID: 3521
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000DC2 RID: 3522
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04000DC3 RID: 3523
			private static readonly IntPtr NativeFieldInfoPtr_restartPlayer;

			// Token: 0x04000DC4 RID: 3524
			private static readonly IntPtr NativeFieldInfoPtr__synths_5__2;

			// Token: 0x04000DC5 RID: 3525
			private static readonly IntPtr NativeFieldInfoPtr__playerToRestart_5__3;

			// Token: 0x04000DC6 RID: 3526
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x04000DC7 RID: 3527
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap4;

			// Token: 0x04000DC8 RID: 3528
			private static readonly IntPtr NativeFieldInfoPtr__synth_5__6;

			// Token: 0x04000DC9 RID: 3529
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000DCA RID: 3530
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000DCB RID: 3531
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000DCC RID: 3532
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04000DCD RID: 3533
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000DCE RID: 3534
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000058 RID: 88
		[ObfuscatedName("MidiPlayerTK.MidiPlayerGlobal/<>c__DisplayClass87_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0 : global::Il2CppSystem.Object
		{
			// Token: 0x06001055 RID: 4181 RVA: 0x00060798 File Offset: 0x0005E998
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001056 RID: 4182 RVA: 0x000607E4 File Offset: 0x0005E9E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51107, XrefRangeEnd = 51109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SelectSoundFontThread_b__0(SoundFontInfo s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0.NativeMethodInfoPtr__SelectSoundFontThread_b__0_Internal_Boolean_SoundFontInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001057 RID: 4183 RVA: 0x0006084C File Offset: 0x0005EA4C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0()
			{
				Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "<>c__DisplayClass87_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0>.NativeClassPtr);
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0>.NativeClassPtr, "name");
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0>.NativeClassPtr, 100666277);
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0.NativeMethodInfoPtr__SelectSoundFontThread_b__0_Internal_Boolean_SoundFontInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0>.NativeClassPtr, 100666278);
			}

			// Token: 0x06001058 RID: 4184 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000251 RID: 593
			// (get) Token: 0x06001059 RID: 4185 RVA: 0x000608B4 File Offset: 0x0005EAB4
			// (set) Token: 0x0600105A RID: 4186 RVA: 0x000608DD File Offset: 0x0005EADD
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo0.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000DCF RID: 3535
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000DD0 RID: 3536
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000DD1 RID: 3537
			private static readonly IntPtr NativeMethodInfoPtr__SelectSoundFontThread_b__0_Internal_Boolean_SoundFontInfo_0;
		}

		// Token: 0x02000059 RID: 89
		[ObfuscatedName("MidiPlayerTK.MidiPlayerGlobal/<SelectSoundFontThread>d__87")]
		public sealed class _SelectSoundFontThread_d__87 : global::Il2CppSystem.Object
		{
			// Token: 0x0600105B RID: 4187 RVA: 0x00060904 File Offset: 0x0005EB04
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SelectSoundFontThread_d__87(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600105C RID: 4188 RVA: 0x00060964 File Offset: 0x0005EB64
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600105D RID: 4189 RVA: 0x000609A8 File Offset: 0x0005EBA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51109, XrefRangeEnd = 51138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000256 RID: 598
			// (get) Token: 0x0600105E RID: 4190 RVA: 0x000609F8 File Offset: 0x0005EBF8
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600105F RID: 4191 RVA: 0x00060A48 File Offset: 0x0005EC48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51138, XrefRangeEnd = 51144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000257 RID: 599
			// (get) Token: 0x06001060 RID: 4192 RVA: 0x00060A8C File Offset: 0x0005EC8C
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51144, XrefRangeEnd = 51147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001061 RID: 4193 RVA: 0x00060AE4 File Offset: 0x0005ECE4
			// Note: this type is marked as 'beforefieldinit'.
			static _SelectSoundFontThread_d__87()
			{
				Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "<SelectSoundFontThread>d__87");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr);
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, "<>1__state");
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, "<>2__current");
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, "name");
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_restartPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, "restartPlayer");
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, 100666279);
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, 100666280);
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, 100666281);
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, 100666282);
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, 100666283);
				MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal._SelectSoundFontThread_d__87>.NativeClassPtr, 100666284);
			}

			// Token: 0x06001062 RID: 4194 RVA: 0x00003C40 File Offset: 0x00001E40
			public _SelectSoundFontThread_d__87(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000252 RID: 594
			// (get) Token: 0x06001063 RID: 4195 RVA: 0x00060BD8 File Offset: 0x0005EDD8
			// (set) Token: 0x06001064 RID: 4196 RVA: 0x00060C00 File Offset: 0x0005EE00
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000253 RID: 595
			// (get) Token: 0x06001065 RID: 4197 RVA: 0x00060C24 File Offset: 0x0005EE24
			// (set) Token: 0x06001066 RID: 4198 RVA: 0x00060C4C File Offset: 0x0005EE4C
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000254 RID: 596
			// (get) Token: 0x06001067 RID: 4199 RVA: 0x00060C70 File Offset: 0x0005EE70
			// (set) Token: 0x06001068 RID: 4200 RVA: 0x00060C99 File Offset: 0x0005EE99
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000255 RID: 597
			// (get) Token: 0x06001069 RID: 4201 RVA: 0x00060CC0 File Offset: 0x0005EEC0
			// (set) Token: 0x0600106A RID: 4202 RVA: 0x00060CE8 File Offset: 0x0005EEE8
			public unsafe bool restartPlayer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_restartPlayer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal._SelectSoundFontThread_d__87.NativeFieldInfoPtr_restartPlayer)) = value;
				}
			}

			// Token: 0x04000DD2 RID: 3538
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000DD3 RID: 3539
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04000DD4 RID: 3540
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000DD5 RID: 3541
			private static readonly IntPtr NativeFieldInfoPtr_restartPlayer;

			// Token: 0x04000DD6 RID: 3542
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000DD7 RID: 3543
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000DD8 RID: 3544
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000DD9 RID: 3545
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04000DDA RID: 3546
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000DDB RID: 3547
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200005A RID: 90
		[ObfuscatedName("MidiPlayerTK.MidiPlayerGlobal/<>c__DisplayClass88_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1 : global::Il2CppSystem.Object
		{
			// Token: 0x0600106B RID: 4203 RVA: 0x00060D0C File Offset: 0x0005EF0C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600106C RID: 4204 RVA: 0x00060D58 File Offset: 0x0005EF58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SelectSoundFont_b__0(SoundFontInfo s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1.NativeMethodInfoPtr__SelectSoundFont_b__0_Internal_Boolean_SoundFontInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600106D RID: 4205 RVA: 0x00060DC0 File Offset: 0x0005EFC0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1()
			{
				Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiPlayerGlobal>.NativeClassPtr, "<>c__DisplayClass88_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1>.NativeClassPtr);
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1>.NativeClassPtr, "name");
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1>.NativeClassPtr, 100666285);
				MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1.NativeMethodInfoPtr__SelectSoundFont_b__0_Internal_Boolean_SoundFontInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1>.NativeClassPtr, 100666286);
			}

			// Token: 0x0600106E RID: 4206 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000258 RID: 600
			// (get) Token: 0x0600106F RID: 4207 RVA: 0x00060E28 File Offset: 0x0005F028
			// (set) Token: 0x06001070 RID: 4208 RVA: 0x00060E51 File Offset: 0x0005F051
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayerGlobal.ObjectCompilerGeneratedNPrivateSealedStnaVoBosSo1.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000DDC RID: 3548
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000DDD RID: 3549
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000DDE RID: 3550
			private static readonly IntPtr NativeMethodInfoPtr__SelectSoundFont_b__0_Internal_Boolean_SoundFontInfo_0;
		}
	}
}
