using System;
using ForieroEngine.Collections.NonBlocking;
using ForieroEngine.MIDIUnified;
using ForieroEngine.MIDIUnified.Midi;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class MidiSeqKaraokeThreadedScript : MonoBehaviour
{
	// Token: 0x06000615 RID: 1557 RVA: 0x0001E1A8 File Offset: 0x0001C3A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947240, XrefRangeEnd = 947241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_CheckMusic_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x0001E1F8 File Offset: 0x0001C3F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947241, XrefRangeEnd = 947245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSeqKaraokeThreadedScript.StateAudioSource GetMusicState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetMusicState_Private_StateAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x0001E248 File Offset: 0x0001C448
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 947250, RefRangeEnd = 947251, XrefRangeStart = 947245, XrefRangeEnd = 947250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PlayMusic_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x0001E28C File Offset: 0x0001C48C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947251, XrefRangeEnd = 947256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_StopMusic_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x0001E2D0 File Offset: 0x0001C4D0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 947261, RefRangeEnd = 947263, XrefRangeStart = 947256, XrefRangeEnd = 947261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PauseMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PauseMusic_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x0001E314 File Offset: 0x0001C514
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947263, XrefRangeEnd = 947268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetMusicTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetMusicTime_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x0001E364 File Offset: 0x0001C564
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 947273, RefRangeEnd = 947274, XrefRangeStart = 947268, XrefRangeEnd = 947273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusicTime(double time)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicTime_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0001E3B8 File Offset: 0x0001C5B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947274, XrefRangeEnd = 947279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MuteMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_MuteMusic_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x0001E3FC File Offset: 0x0001C5FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947279, XrefRangeEnd = 947284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UnMuteMusic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_UnMuteMusic_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x0001E440 File Offset: 0x0001C640
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947284, XrefRangeEnd = 947289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusicVolume(float volume)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref volume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicVolume_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x0001E494 File Offset: 0x0001C694
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947289, XrefRangeEnd = 947294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetMusicVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetMusicVolume_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x0001E4E4 File Offset: 0x0001C6E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947294, XrefRangeEnd = 947299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusicClip(AudioClip clip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicClip_Private_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x0001E540 File Offset: 0x0001C740
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947299, XrefRangeEnd = 947309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusicSemitone(int semitone)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref semitone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicSemitone_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x0001E594 File Offset: 0x0001C794
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947309, XrefRangeEnd = 947314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusicSpeed(float speed)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref speed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicSpeed_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x0001E5E8 File Offset: 0x0001C7E8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 947315, RefRangeEnd = 947316, XrefRangeStart = 947314, XrefRangeEnd = 947315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckVocals()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_CheckVocals_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x0001E638 File Offset: 0x0001C838
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947316, XrefRangeEnd = 947320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSeqKaraokeThreadedScript.StateAudioSource GetVocalsState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetVocalsState_Private_StateAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x0001E688 File Offset: 0x0001C888
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 947325, RefRangeEnd = 947326, XrefRangeStart = 947320, XrefRangeEnd = 947325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayVocals()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PlayVocals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x0001E6CC File Offset: 0x0001C8CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947326, XrefRangeEnd = 947331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopVocals()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_StopVocals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x0001E710 File Offset: 0x0001C910
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 947336, RefRangeEnd = 947338, XrefRangeStart = 947331, XrefRangeEnd = 947336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PauseVocals()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PauseVocals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x0001E754 File Offset: 0x0001C954
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947338, XrefRangeEnd = 947343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetVocalsTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetVocalsTime_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x0001E7A4 File Offset: 0x0001C9A4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 947348, RefRangeEnd = 947349, XrefRangeStart = 947343, XrefRangeEnd = 947348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocalsTime(double time)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsTime_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x0001E7F8 File Offset: 0x0001C9F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947349, XrefRangeEnd = 947354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MuteVocals()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_MuteVocals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x0001E83C File Offset: 0x0001CA3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947354, XrefRangeEnd = 947359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UnMuteVocals()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_UnMuteVocals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x0001E880 File Offset: 0x0001CA80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947359, XrefRangeEnd = 947364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocalsVolume(float volume)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref volume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsVolume_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x0001E8D4 File Offset: 0x0001CAD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947364, XrefRangeEnd = 947369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetVocalVolume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetVocalVolume_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x0001E924 File Offset: 0x0001CB24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947369, XrefRangeEnd = 947374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocalsClip(AudioClip clip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsClip_Private_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x0001E980 File Offset: 0x0001CB80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947374, XrefRangeEnd = 947384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocalsSemitone(int semitone)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref semitone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsSemitone_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x0001E9D4 File Offset: 0x0001CBD4
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 947389, RefRangeEnd = 947393, XrefRangeStart = 947384, XrefRangeEnd = 947389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocalsSpeed(float speed)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref speed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsSpeed_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001EA28 File Offset: 0x0001CC28
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001EA74 File Offset: 0x0001CC74
	public unsafe MidiSeqKaraokeThreadedScript.MidiState state
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947393, XrefRangeEnd = 947394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_get_state_Public_get_MidiState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001EAC4 File Offset: 0x0001CCC4
	public unsafe float tempoTicks
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x0001EB14 File Offset: 0x0001CD14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947394, XrefRangeEnd = 947418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0001EB58 File Offset: 0x0001CD58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947418, XrefRangeEnd = 947423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Start_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x0001EBB0 File Offset: 0x0001CDB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947423, XrefRangeEnd = 947451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x0001EBF4 File Offset: 0x0001CDF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947451, XrefRangeEnd = 947460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x0001EC38 File Offset: 0x0001CE38
	[CallerCount(0)]
	public unsafe void Play(bool aPickUpBar)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aPickUpBar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Play_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x0001EC8C File Offset: 0x0001CE8C
	[CallerCount(0)]
	public unsafe void Continue()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Continue_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x0001ECD0 File Offset: 0x0001CED0
	[CallerCount(0)]
	public unsafe void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x0001ED14 File Offset: 0x0001CF14
	[CallerCount(0)]
	public unsafe void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x0001ED58 File Offset: 0x0001CF58
	[CallerCount(0)]
	public unsafe void Reset()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x0001ED9C File Offset: 0x0001CF9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947460, XrefRangeEnd = 947465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocals(bool v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocals_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x0001EDF0 File Offset: 0x0001CFF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947465, XrefRangeEnd = 947470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusic(bool m)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusic_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600063F RID: 1599 RVA: 0x0001EE44 File Offset: 0x0001D044
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947470, XrefRangeEnd = 947477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSpeed(float speed)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref speed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x0001EE98 File Offset: 0x0001D098
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947477, XrefRangeEnd = 947492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSemitone(int semitone)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref semitone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x0001EEEC File Offset: 0x0001D0EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947492, XrefRangeEnd = 947507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(TextAsset aMidiFile, AudioClip aVocalClip, AudioClip aMusicClip, Action<bool> onFinished)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(aMidiFile);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aVocalClip);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aMusicClip);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFinished);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_AudioClip_AudioClip_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x0001EF90 File Offset: 0x0001D190
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947507, XrefRangeEnd = 947521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> bytes, AudioClip vocalsClip, AudioClip musicClip, Action<bool> onFinished)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vocalsClip);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(musicClip);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFinished);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x0001F034 File Offset: 0x0001D234
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947521, XrefRangeEnd = 947522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSyncContext()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetSyncContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x0001F078 File Offset: 0x0001D278
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947522, XrefRangeEnd = 947526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000645 RID: 1605 RVA: 0x0001F0D4 File Offset: 0x0001D2D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947526, XrefRangeEnd = 947530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000646 RID: 1606 RVA: 0x0001F130 File Offset: 0x0001D330
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947530, XrefRangeEnd = 947534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnMidiLoaded_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x0001F18C File Offset: 0x0001D38C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947534, XrefRangeEnd = 947538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000648 RID: 1608 RVA: 0x0001F1E8 File Offset: 0x0001D3E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947538, XrefRangeEnd = 947543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnInitialized(Action<bool> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnInitialized_Public_add_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000649 RID: 1609 RVA: 0x0001F244 File Offset: 0x0001D444
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947543, XrefRangeEnd = 947548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnInitialized(Action<bool> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnInitialized_Public_rem_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x0001F2A0 File Offset: 0x0001D4A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947548, XrefRangeEnd = 947552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPlay_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x0001F2FC File Offset: 0x0001D4FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947552, XrefRangeEnd = 947556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPlay_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600064C RID: 1612 RVA: 0x0001F358 File Offset: 0x0001D558
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947556, XrefRangeEnd = 947560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnContinue(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnContinue_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600064D RID: 1613 RVA: 0x0001F3B4 File Offset: 0x0001D5B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947560, XrefRangeEnd = 947564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnContinue(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnContinue_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x0001F410 File Offset: 0x0001D610
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947564, XrefRangeEnd = 947568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnStop_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x0001F46C File Offset: 0x0001D66C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947568, XrefRangeEnd = 947572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnStop_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x0001F4C8 File Offset: 0x0001D6C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947572, XrefRangeEnd = 947576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPause_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x0001F524 File Offset: 0x0001D724
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947576, XrefRangeEnd = 947580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPause_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x0001F580 File Offset: 0x0001D780
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947580, XrefRangeEnd = 947584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnFinished_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x0001F5DC File Offset: 0x0001D7DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947584, XrefRangeEnd = 947588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnFinished_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x0001F638 File Offset: 0x0001D838
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947588, XrefRangeEnd = 947593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnRepeat_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x0001F694 File Offset: 0x0001D894
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947593, XrefRangeEnd = 947598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnRepeat_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x0001F6F0 File Offset: 0x0001D8F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947598, XrefRangeEnd = 947603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPickUpBar_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000657 RID: 1623 RVA: 0x0001F74C File Offset: 0x0001D94C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947603, XrefRangeEnd = 947608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPickUpBar_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x0001F7A8 File Offset: 0x0001D9A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947608, XrefRangeEnd = 947613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x0001F804 File Offset: 0x0001DA04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947613, XrefRangeEnd = 947618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0001F860 File Offset: 0x0001DA60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947618, XrefRangeEnd = 947622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x0001F8BC File Offset: 0x0001DABC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947622, XrefRangeEnd = 947626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x0001F918 File Offset: 0x0001DB18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947626, XrefRangeEnd = 947631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnWord(Action<MidiSeqKaraokeThreadedScript.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWord_Public_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x0001F974 File Offset: 0x0001DB74
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947631, XrefRangeEnd = 947636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnWord(Action<MidiSeqKaraokeThreadedScript.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWord_Public_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947636, XrefRangeEnd = 947640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWordFinished_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x0001FA2C File Offset: 0x0001DC2C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947640, XrefRangeEnd = 947644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWordFinished_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000660 RID: 1632 RVA: 0x0001FA88 File Offset: 0x0001DC88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947644, XrefRangeEnd = 947649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnWordOffset(Action<MidiSeqKaraokeThreadedScript.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWordOffset_Public_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x0001FAE4 File Offset: 0x0001DCE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947649, XrefRangeEnd = 947654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnWordOffset(Action<MidiSeqKaraokeThreadedScript.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWordOffset_Public_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x0001FB40 File Offset: 0x0001DD40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947654, XrefRangeEnd = 947658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x0001FB9C File Offset: 0x0001DD9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947658, XrefRangeEnd = 947662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x0001FBF8 File Offset: 0x0001DDF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947662, XrefRangeEnd = 947667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnSentence(Action<MidiSeqKaraokeThreadedScript.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnSentence_Public_add_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x0001FC54 File Offset: 0x0001DE54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947667, XrefRangeEnd = 947672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnSentence(Action<MidiSeqKaraokeThreadedScript.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnSentence_Public_rem_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x0001FCB0 File Offset: 0x0001DEB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947672, XrefRangeEnd = 947677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnVerse(Action<MidiSeqKaraokeThreadedScript.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnVerse_Public_add_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x0001FD0C File Offset: 0x0001DF0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947677, XrefRangeEnd = 947682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnVerse(Action<MidiSeqKaraokeThreadedScript.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnVerse_Public_rem_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x0001FD68 File Offset: 0x0001DF68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947682, XrefRangeEnd = 947687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnTempoChange_Public_add_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x0001FDC4 File Offset: 0x0001DFC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947687, XrefRangeEnd = 947692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnTempoChange_Public_rem_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x0001FE20 File Offset: 0x0001E020
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947692, XrefRangeEnd = 947697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSeqKaraokeThreadedScript()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0001FE6C File Offset: 0x0001E06C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947697, XrefRangeEnd = 947707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void _Start_b__82_1(bool b)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr__Start_b__82_1_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x0001FEC0 File Offset: 0x0001E0C0
	[CallerCount(0)]
	public unsafe void _Start_b__82_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr__Start_b__82_2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x0001FF04 File Offset: 0x0001E104
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSeqKaraokeThreadedScript()
	{
		Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSeqKaraokeThreadedScript");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr);
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "singleton");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "id");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "threaded");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_playOnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "playOnStart");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "delay");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "audioInput");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "synchronizationContext");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_midiFileTextAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "midiFileTextAsset");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_midiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "midiOut");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "synth");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_music = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "music");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "audioMusic");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_musicClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "musicClip");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_musicVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "musicVolume");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "vocals");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioVocals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "audioVocals");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocalsClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "vocalsClip");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocalsVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "vocalsVolume");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "speed");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_semitone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "semitone");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "ticks");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "time");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_totalTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "totalTime");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_beat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "beat");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_beatCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "beatCount");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_metronome = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "metronome");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_bar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "bar");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_barCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "barCount");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_pickUpBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "pickUpBar");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_pickUpBarOnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "pickUpBarOnRepeat");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_forceTrackAsChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "forceTrackAsChannel");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_timeSignatureNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "timeSignatureNumerator");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_timeSignatureDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "timeSignatureDenominator");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "PPQN");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_tempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "tempo");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_keyMajorMinor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "keyMajorMinor");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_keySharpsFlats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "keySharpsFlats");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_repeatBarSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "repeatBarSelection");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_startBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "startBar");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_endBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "endBar");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "lastSpeed");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastSemitone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "lastSemitone");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastThreaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "lastThreaded");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_syncContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "syncContext");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "ShortMessageEvent");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnMidiLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnMidiLoaded");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnInitialized");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnPlay");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnContinue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnContinue");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnStop");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnPause");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnFinished");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnRepeat");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickUpBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnPickUpBar");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickupBarBegin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnPickupBarBegin");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickupBarEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnPickupBarEnd");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnWord");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnWordFinished");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnWordOffset");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordOffsetFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnWordOffsetFinished");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnSentence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnSentence");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnVerse");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnTempoChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "OnTempoChange");
		MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_seq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "seq");
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_CheckMusic_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663992);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetMusicState_Private_StateAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663993);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PlayMusic_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663994);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_StopMusic_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663995);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PauseMusic_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663996);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetMusicTime_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663997);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicTime_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663998);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_MuteMusic_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100663999);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_UnMuteMusic_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664000);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicVolume_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664001);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetMusicVolume_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664002);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicClip_Private_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664003);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicSemitone_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664004);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusicSpeed_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664005);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_CheckVocals_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664006);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetVocalsState_Private_StateAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664007);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PlayVocals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664008);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_StopVocals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664009);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_PauseVocals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664010);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetVocalsTime_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664011);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsTime_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664012);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_MuteVocals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664013);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_UnMuteVocals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664014);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsVolume_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664015);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_GetVocalVolume_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664016);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsClip_Private_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664017);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsSemitone_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664018);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocalsSpeed_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664019);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664020);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_get_state_Public_get_MidiState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664021);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664022);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664023);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Start_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664024);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664025);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664026);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Play_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664027);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Continue_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664028);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664029);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664030);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664031);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetVocals_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664032);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetMusic_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664033);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664034);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664035);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_AudioClip_AudioClip_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664036);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664037);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_SetSyncContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664038);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664039);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664040);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnMidiLoaded_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664041);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664042);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnInitialized_Public_add_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664043);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnInitialized_Public_rem_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664044);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPlay_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664045);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPlay_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664046);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnContinue_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664047);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnContinue_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664048);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnStop_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664049);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnStop_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664050);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPause_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664051);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPause_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664052);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnFinished_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664053);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnFinished_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664054);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnRepeat_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664055);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnRepeat_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664056);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPickUpBar_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664057);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPickUpBar_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664058);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664059);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664060);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664061);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664062);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWord_Public_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664063);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWord_Public_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664064);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWordFinished_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664065);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWordFinished_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664066);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWordOffset_Public_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664067);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWordOffset_Public_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664068);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664069);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664070);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnSentence_Public_add_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664071);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnSentence_Public_rem_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664072);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnVerse_Public_add_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664073);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnVerse_Public_rem_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664074);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_add_OnTempoChange_Public_add_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664075);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr_remove_OnTempoChange_Public_rem_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664076);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664077);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr__Start_b__82_1_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664078);
		MidiSeqKaraokeThreadedScript.NativeMethodInfoPtr__Start_b__82_2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, 100664079);
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x00002160 File Offset: 0x00000360
	public MidiSeqKaraokeThreadedScript(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x0600066F RID: 1647 RVA: 0x00020B14 File Offset: 0x0001ED14
	// (set) Token: 0x06000670 RID: 1648 RVA: 0x00020B3F File Offset: 0x0001ED3F
	public unsafe static MidiSeqKaraokeThreadedScript singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000671 RID: 1649 RVA: 0x00020B54 File Offset: 0x0001ED54
	// (set) Token: 0x06000672 RID: 1650 RVA: 0x00020B7D File Offset: 0x0001ED7D
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000673 RID: 1651 RVA: 0x00020BA4 File Offset: 0x0001EDA4
	// (set) Token: 0x06000674 RID: 1652 RVA: 0x00020BCC File Offset: 0x0001EDCC
	public unsafe bool threaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_threaded);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_threaded)) = value;
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000675 RID: 1653 RVA: 0x00020BF0 File Offset: 0x0001EDF0
	// (set) Token: 0x06000676 RID: 1654 RVA: 0x00020C18 File Offset: 0x0001EE18
	public unsafe bool playOnStart
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_playOnStart);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_playOnStart)) = value;
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06000677 RID: 1655 RVA: 0x00020C3C File Offset: 0x0001EE3C
	// (set) Token: 0x06000678 RID: 1656 RVA: 0x00020C64 File Offset: 0x0001EE64
	public unsafe float delay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_delay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_delay)) = value;
		}
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06000679 RID: 1657 RVA: 0x00020C88 File Offset: 0x0001EE88
	// (set) Token: 0x0600067A RID: 1658 RVA: 0x00020CB0 File Offset: 0x0001EEB0
	public unsafe MidiSeqKaraokeThreadedScript.AudioInput audioInput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioInput);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioInput)) = value;
		}
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x0600067B RID: 1659 RVA: 0x00020CD4 File Offset: 0x0001EED4
	// (set) Token: 0x0600067C RID: 1660 RVA: 0x00020CFC File Offset: 0x0001EEFC
	public unsafe MidiSeqKaraokeThreadedScript.SynchronizationContext synchronizationContext
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_synchronizationContext);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_synchronizationContext)) = value;
		}
	}

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x0600067D RID: 1661 RVA: 0x00020D20 File Offset: 0x0001EF20
	// (set) Token: 0x0600067E RID: 1662 RVA: 0x00020D54 File Offset: 0x0001EF54
	public unsafe TextAsset midiFileTextAsset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_midiFileTextAsset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_midiFileTextAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x0600067F RID: 1663 RVA: 0x00020D7C File Offset: 0x0001EF7C
	// (set) Token: 0x06000680 RID: 1664 RVA: 0x00020DA4 File Offset: 0x0001EFA4
	public unsafe bool midiOut
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_midiOut);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_midiOut)) = value;
		}
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x06000681 RID: 1665 RVA: 0x00020DC8 File Offset: 0x0001EFC8
	// (set) Token: 0x06000682 RID: 1666 RVA: 0x00020DF0 File Offset: 0x0001EFF0
	public unsafe bool synth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_synth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_synth)) = value;
		}
	}

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x06000683 RID: 1667 RVA: 0x00020E14 File Offset: 0x0001F014
	// (set) Token: 0x06000684 RID: 1668 RVA: 0x00020E3C File Offset: 0x0001F03C
	public unsafe bool music
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_music);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_music)) = value;
		}
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06000685 RID: 1669 RVA: 0x00020E60 File Offset: 0x0001F060
	// (set) Token: 0x06000686 RID: 1670 RVA: 0x00020E94 File Offset: 0x0001F094
	public unsafe AudioSource audioMusic
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioMusic);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioMusic), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06000687 RID: 1671 RVA: 0x00020EBC File Offset: 0x0001F0BC
	// (set) Token: 0x06000688 RID: 1672 RVA: 0x00020EF0 File Offset: 0x0001F0F0
	public unsafe AudioClip musicClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_musicClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_musicClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06000689 RID: 1673 RVA: 0x00020F18 File Offset: 0x0001F118
	// (set) Token: 0x0600068A RID: 1674 RVA: 0x00020F40 File Offset: 0x0001F140
	public unsafe float musicVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_musicVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_musicVolume)) = value;
		}
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x0600068B RID: 1675 RVA: 0x00020F64 File Offset: 0x0001F164
	// (set) Token: 0x0600068C RID: 1676 RVA: 0x00020F8C File Offset: 0x0001F18C
	public unsafe bool vocals
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocals);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocals)) = value;
		}
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x0600068D RID: 1677 RVA: 0x00020FB0 File Offset: 0x0001F1B0
	// (set) Token: 0x0600068E RID: 1678 RVA: 0x00020FE4 File Offset: 0x0001F1E4
	public unsafe AudioSource audioVocals
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioVocals);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_audioVocals), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x0600068F RID: 1679 RVA: 0x0002100C File Offset: 0x0001F20C
	// (set) Token: 0x06000690 RID: 1680 RVA: 0x00021040 File Offset: 0x0001F240
	public unsafe AudioClip vocalsClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocalsClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocalsClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x06000691 RID: 1681 RVA: 0x00021068 File Offset: 0x0001F268
	// (set) Token: 0x06000692 RID: 1682 RVA: 0x00021090 File Offset: 0x0001F290
	public unsafe float vocalsVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocalsVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_vocalsVolume)) = value;
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06000693 RID: 1683 RVA: 0x000210B4 File Offset: 0x0001F2B4
	// (set) Token: 0x06000694 RID: 1684 RVA: 0x000210DC File Offset: 0x0001F2DC
	public unsafe float speed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_speed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_speed)) = value;
		}
	}

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x06000695 RID: 1685 RVA: 0x00021100 File Offset: 0x0001F300
	// (set) Token: 0x06000696 RID: 1686 RVA: 0x00021128 File Offset: 0x0001F328
	public unsafe int semitone
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_semitone);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_semitone)) = value;
		}
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06000697 RID: 1687 RVA: 0x0002114C File Offset: 0x0001F34C
	// (set) Token: 0x06000698 RID: 1688 RVA: 0x00021174 File Offset: 0x0001F374
	public unsafe double ticks
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_ticks);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_ticks)) = value;
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06000699 RID: 1689 RVA: 0x00021198 File Offset: 0x0001F398
	// (set) Token: 0x0600069A RID: 1690 RVA: 0x000211C0 File Offset: 0x0001F3C0
	public unsafe double time
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_time);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_time)) = value;
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x0600069B RID: 1691 RVA: 0x000211E4 File Offset: 0x0001F3E4
	// (set) Token: 0x0600069C RID: 1692 RVA: 0x0002120C File Offset: 0x0001F40C
	public unsafe double totalTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_totalTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_totalTime)) = value;
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x0600069D RID: 1693 RVA: 0x00021230 File Offset: 0x0001F430
	// (set) Token: 0x0600069E RID: 1694 RVA: 0x00021258 File Offset: 0x0001F458
	public unsafe int beat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_beat);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_beat)) = value;
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x0600069F RID: 1695 RVA: 0x0002127C File Offset: 0x0001F47C
	// (set) Token: 0x060006A0 RID: 1696 RVA: 0x000212A4 File Offset: 0x0001F4A4
	public unsafe int beatCount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_beatCount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_beatCount)) = value;
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x060006A1 RID: 1697 RVA: 0x000212C8 File Offset: 0x0001F4C8
	// (set) Token: 0x060006A2 RID: 1698 RVA: 0x000212F0 File Offset: 0x0001F4F0
	public unsafe bool metronome
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_metronome);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_metronome)) = value;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00021314 File Offset: 0x0001F514
	// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0002133C File Offset: 0x0001F53C
	public unsafe int bar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_bar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_bar)) = value;
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00021360 File Offset: 0x0001F560
	// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00021388 File Offset: 0x0001F588
	public unsafe int barCount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_barCount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_barCount)) = value;
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x060006A7 RID: 1703 RVA: 0x000213AC File Offset: 0x0001F5AC
	// (set) Token: 0x060006A8 RID: 1704 RVA: 0x000213D4 File Offset: 0x0001F5D4
	public unsafe bool pickUpBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_pickUpBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_pickUpBar)) = value;
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x060006A9 RID: 1705 RVA: 0x000213F8 File Offset: 0x0001F5F8
	// (set) Token: 0x060006AA RID: 1706 RVA: 0x00021420 File Offset: 0x0001F620
	public unsafe bool pickUpBarOnRepeat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_pickUpBarOnRepeat);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_pickUpBarOnRepeat)) = value;
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x060006AB RID: 1707 RVA: 0x00021444 File Offset: 0x0001F644
	// (set) Token: 0x060006AC RID: 1708 RVA: 0x0002146C File Offset: 0x0001F66C
	public unsafe bool forceTrackAsChannel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_forceTrackAsChannel);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_forceTrackAsChannel)) = value;
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x060006AD RID: 1709 RVA: 0x00021490 File Offset: 0x0001F690
	// (set) Token: 0x060006AE RID: 1710 RVA: 0x000214B8 File Offset: 0x0001F6B8
	public unsafe int timeSignatureNumerator
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_timeSignatureNumerator);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_timeSignatureNumerator)) = value;
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x060006AF RID: 1711 RVA: 0x000214DC File Offset: 0x0001F6DC
	// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00021504 File Offset: 0x0001F704
	public unsafe int timeSignatureDenominator
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_timeSignatureDenominator);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_timeSignatureDenominator)) = value;
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00021528 File Offset: 0x0001F728
	// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00021550 File Offset: 0x0001F750
	public unsafe int field_Public_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_field_Public_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00021574 File Offset: 0x0001F774
	// (set) Token: 0x060006B4 RID: 1716 RVA: 0x0002159C File Offset: 0x0001F79C
	public unsafe float tempo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_tempo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_tempo)) = value;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x060006B5 RID: 1717 RVA: 0x000215C0 File Offset: 0x0001F7C0
	// (set) Token: 0x060006B6 RID: 1718 RVA: 0x000215E8 File Offset: 0x0001F7E8
	public unsafe int keyMajorMinor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_keyMajorMinor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_keyMajorMinor)) = value;
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0002160C File Offset: 0x0001F80C
	// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00021634 File Offset: 0x0001F834
	public unsafe int keySharpsFlats
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_keySharpsFlats);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_keySharpsFlats)) = value;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00021658 File Offset: 0x0001F858
	// (set) Token: 0x060006BA RID: 1722 RVA: 0x00021680 File Offset: 0x0001F880
	public unsafe bool repeatBarSelection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_repeatBarSelection);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_repeatBarSelection)) = value;
		}
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x060006BB RID: 1723 RVA: 0x000216A4 File Offset: 0x0001F8A4
	// (set) Token: 0x060006BC RID: 1724 RVA: 0x000216CC File Offset: 0x0001F8CC
	public unsafe int startBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_startBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_startBar)) = value;
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x060006BD RID: 1725 RVA: 0x000216F0 File Offset: 0x0001F8F0
	// (set) Token: 0x060006BE RID: 1726 RVA: 0x00021718 File Offset: 0x0001F918
	public unsafe int endBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_endBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_endBar)) = value;
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x060006BF RID: 1727 RVA: 0x0002173C File Offset: 0x0001F93C
	// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00021764 File Offset: 0x0001F964
	public unsafe float lastSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastSpeed)) = value;
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00021788 File Offset: 0x0001F988
	// (set) Token: 0x060006C2 RID: 1730 RVA: 0x000217B0 File Offset: 0x0001F9B0
	public unsafe int lastSemitone
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastSemitone);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastSemitone)) = value;
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x060006C3 RID: 1731 RVA: 0x000217D4 File Offset: 0x0001F9D4
	// (set) Token: 0x060006C4 RID: 1732 RVA: 0x000217FC File Offset: 0x0001F9FC
	public unsafe bool lastThreaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastThreaded);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_lastThreaded)) = value;
		}
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00021820 File Offset: 0x0001FA20
	// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00021848 File Offset: 0x0001FA48
	public unsafe MidiSeqKaraokeThreadedScript.SynchronizationContext syncContext
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_syncContext);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_syncContext)) = value;
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0002186C File Offset: 0x0001FA6C
	// (set) Token: 0x060006C8 RID: 1736 RVA: 0x000218A0 File Offset: 0x0001FAA0
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x060006C9 RID: 1737 RVA: 0x000218C8 File Offset: 0x0001FAC8
	// (set) Token: 0x060006CA RID: 1738 RVA: 0x000218FC File Offset: 0x0001FAFC
	public unsafe Action OnMidiLoaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnMidiLoaded);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnMidiLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x060006CB RID: 1739 RVA: 0x00021924 File Offset: 0x0001FB24
	// (set) Token: 0x060006CC RID: 1740 RVA: 0x00021958 File Offset: 0x0001FB58
	public unsafe Action<bool> OnInitialized
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnInitialized);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnInitialized), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x060006CD RID: 1741 RVA: 0x00021980 File Offset: 0x0001FB80
	// (set) Token: 0x060006CE RID: 1742 RVA: 0x000219B4 File Offset: 0x0001FBB4
	public unsafe Action OnPlay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPlay);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPlay), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x060006CF RID: 1743 RVA: 0x000219DC File Offset: 0x0001FBDC
	// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00021A10 File Offset: 0x0001FC10
	public unsafe Action OnContinue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnContinue);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnContinue), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00021A38 File Offset: 0x0001FC38
	// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00021A6C File Offset: 0x0001FC6C
	public unsafe Action OnStop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnStop);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnStop), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00021A94 File Offset: 0x0001FC94
	// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00021AC8 File Offset: 0x0001FCC8
	public unsafe Action OnPause
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPause);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPause), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00021AF0 File Offset: 0x0001FCF0
	// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00021B24 File Offset: 0x0001FD24
	public unsafe Action OnFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00021B4C File Offset: 0x0001FD4C
	// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00021B80 File Offset: 0x0001FD80
	public unsafe Action<int> OnRepeat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnRepeat);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnRepeat), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00021BA8 File Offset: 0x0001FDA8
	// (set) Token: 0x060006DA RID: 1754 RVA: 0x00021BDC File Offset: 0x0001FDDC
	public unsafe Action<int> OnPickUpBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickUpBar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickUpBar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x060006DB RID: 1755 RVA: 0x00021C04 File Offset: 0x0001FE04
	// (set) Token: 0x060006DC RID: 1756 RVA: 0x00021C38 File Offset: 0x0001FE38
	public unsafe Action<int> OnPickupBarBegin
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickupBarBegin);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickupBarBegin), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x060006DD RID: 1757 RVA: 0x00021C60 File Offset: 0x0001FE60
	// (set) Token: 0x060006DE RID: 1758 RVA: 0x00021C94 File Offset: 0x0001FE94
	public unsafe Action OnPickupBarEnd
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickupBarEnd);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnPickupBarEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x060006DF RID: 1759 RVA: 0x00021CBC File Offset: 0x0001FEBC
	// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00021CF0 File Offset: 0x0001FEF0
	public unsafe Action<MidiSeqKaraokeThreadedScript.WordText> OnWord
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWord);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraokeThreadedScript.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWord), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00021D18 File Offset: 0x0001FF18
	// (set) Token: 0x060006E2 RID: 1762 RVA: 0x00021D4C File Offset: 0x0001FF4C
	public unsafe Action OnWordFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00021D74 File Offset: 0x0001FF74
	// (set) Token: 0x060006E4 RID: 1764 RVA: 0x00021DA8 File Offset: 0x0001FFA8
	public unsafe Action<MidiSeqKaraokeThreadedScript.WordText> OnWordOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordOffset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraokeThreadedScript.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordOffset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00021DD0 File Offset: 0x0001FFD0
	// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00021E04 File Offset: 0x00020004
	public unsafe Action OnWordOffsetFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordOffsetFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnWordOffsetFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00021E2C File Offset: 0x0002002C
	// (set) Token: 0x060006E8 RID: 1768 RVA: 0x00021E60 File Offset: 0x00020060
	public unsafe Action<MidiSeqKaraokeThreadedScript.SentenceText> OnSentence
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnSentence);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraokeThreadedScript.SentenceText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnSentence), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00021E88 File Offset: 0x00020088
	// (set) Token: 0x060006EA RID: 1770 RVA: 0x00021EBC File Offset: 0x000200BC
	public unsafe Action<MidiSeqKaraokeThreadedScript.MidiText> OnVerse
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnVerse);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraokeThreadedScript.MidiText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnVerse), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x060006EB RID: 1771 RVA: 0x00021EE4 File Offset: 0x000200E4
	// (set) Token: 0x060006EC RID: 1772 RVA: 0x00021F18 File Offset: 0x00020118
	public unsafe Action<float> OnTempoChange
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnTempoChange);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_OnTempoChange), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x060006ED RID: 1773 RVA: 0x00021F40 File Offset: 0x00020140
	// (set) Token: 0x060006EE RID: 1774 RVA: 0x00021F74 File Offset: 0x00020174
	public unsafe MidiSeqKaraokeThreadedScript.ThreadedSequencer seq
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_seq);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.NativeFieldInfoPtr_seq), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400044A RID: 1098
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x0400044B RID: 1099
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x0400044C RID: 1100
	private static readonly IntPtr NativeFieldInfoPtr_threaded;

	// Token: 0x0400044D RID: 1101
	private static readonly IntPtr NativeFieldInfoPtr_playOnStart;

	// Token: 0x0400044E RID: 1102
	private static readonly IntPtr NativeFieldInfoPtr_delay;

	// Token: 0x0400044F RID: 1103
	private static readonly IntPtr NativeFieldInfoPtr_audioInput;

	// Token: 0x04000450 RID: 1104
	private static readonly IntPtr NativeFieldInfoPtr_synchronizationContext;

	// Token: 0x04000451 RID: 1105
	private static readonly IntPtr NativeFieldInfoPtr_midiFileTextAsset;

	// Token: 0x04000452 RID: 1106
	private static readonly IntPtr NativeFieldInfoPtr_midiOut;

	// Token: 0x04000453 RID: 1107
	private static readonly IntPtr NativeFieldInfoPtr_synth;

	// Token: 0x04000454 RID: 1108
	private static readonly IntPtr NativeFieldInfoPtr_music;

	// Token: 0x04000455 RID: 1109
	private static readonly IntPtr NativeFieldInfoPtr_audioMusic;

	// Token: 0x04000456 RID: 1110
	private static readonly IntPtr NativeFieldInfoPtr_musicClip;

	// Token: 0x04000457 RID: 1111
	private static readonly IntPtr NativeFieldInfoPtr_musicVolume;

	// Token: 0x04000458 RID: 1112
	private static readonly IntPtr NativeFieldInfoPtr_vocals;

	// Token: 0x04000459 RID: 1113
	private static readonly IntPtr NativeFieldInfoPtr_audioVocals;

	// Token: 0x0400045A RID: 1114
	private static readonly IntPtr NativeFieldInfoPtr_vocalsClip;

	// Token: 0x0400045B RID: 1115
	private static readonly IntPtr NativeFieldInfoPtr_vocalsVolume;

	// Token: 0x0400045C RID: 1116
	private static readonly IntPtr NativeFieldInfoPtr_speed;

	// Token: 0x0400045D RID: 1117
	private static readonly IntPtr NativeFieldInfoPtr_semitone;

	// Token: 0x0400045E RID: 1118
	private static readonly IntPtr NativeFieldInfoPtr_ticks;

	// Token: 0x0400045F RID: 1119
	private static readonly IntPtr NativeFieldInfoPtr_time;

	// Token: 0x04000460 RID: 1120
	private static readonly IntPtr NativeFieldInfoPtr_totalTime;

	// Token: 0x04000461 RID: 1121
	private static readonly IntPtr NativeFieldInfoPtr_beat;

	// Token: 0x04000462 RID: 1122
	private static readonly IntPtr NativeFieldInfoPtr_beatCount;

	// Token: 0x04000463 RID: 1123
	private static readonly IntPtr NativeFieldInfoPtr_metronome;

	// Token: 0x04000464 RID: 1124
	private static readonly IntPtr NativeFieldInfoPtr_bar;

	// Token: 0x04000465 RID: 1125
	private static readonly IntPtr NativeFieldInfoPtr_barCount;

	// Token: 0x04000466 RID: 1126
	private static readonly IntPtr NativeFieldInfoPtr_pickUpBar;

	// Token: 0x04000467 RID: 1127
	private static readonly IntPtr NativeFieldInfoPtr_pickUpBarOnRepeat;

	// Token: 0x04000468 RID: 1128
	private static readonly IntPtr NativeFieldInfoPtr_forceTrackAsChannel;

	// Token: 0x04000469 RID: 1129
	private static readonly IntPtr NativeFieldInfoPtr_timeSignatureNumerator;

	// Token: 0x0400046A RID: 1130
	private static readonly IntPtr NativeFieldInfoPtr_timeSignatureDenominator;

	// Token: 0x0400046B RID: 1131
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

	// Token: 0x0400046C RID: 1132
	private static readonly IntPtr NativeFieldInfoPtr_tempo;

	// Token: 0x0400046D RID: 1133
	private static readonly IntPtr NativeFieldInfoPtr_keyMajorMinor;

	// Token: 0x0400046E RID: 1134
	private static readonly IntPtr NativeFieldInfoPtr_keySharpsFlats;

	// Token: 0x0400046F RID: 1135
	private static readonly IntPtr NativeFieldInfoPtr_repeatBarSelection;

	// Token: 0x04000470 RID: 1136
	private static readonly IntPtr NativeFieldInfoPtr_startBar;

	// Token: 0x04000471 RID: 1137
	private static readonly IntPtr NativeFieldInfoPtr_endBar;

	// Token: 0x04000472 RID: 1138
	private static readonly IntPtr NativeFieldInfoPtr_lastSpeed;

	// Token: 0x04000473 RID: 1139
	private static readonly IntPtr NativeFieldInfoPtr_lastSemitone;

	// Token: 0x04000474 RID: 1140
	private static readonly IntPtr NativeFieldInfoPtr_lastThreaded;

	// Token: 0x04000475 RID: 1141
	private static readonly IntPtr NativeFieldInfoPtr_syncContext;

	// Token: 0x04000476 RID: 1142
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x04000477 RID: 1143
	private static readonly IntPtr NativeFieldInfoPtr_OnMidiLoaded;

	// Token: 0x04000478 RID: 1144
	private static readonly IntPtr NativeFieldInfoPtr_OnInitialized;

	// Token: 0x04000479 RID: 1145
	private static readonly IntPtr NativeFieldInfoPtr_OnPlay;

	// Token: 0x0400047A RID: 1146
	private static readonly IntPtr NativeFieldInfoPtr_OnContinue;

	// Token: 0x0400047B RID: 1147
	private static readonly IntPtr NativeFieldInfoPtr_OnStop;

	// Token: 0x0400047C RID: 1148
	private static readonly IntPtr NativeFieldInfoPtr_OnPause;

	// Token: 0x0400047D RID: 1149
	private static readonly IntPtr NativeFieldInfoPtr_OnFinished;

	// Token: 0x0400047E RID: 1150
	private static readonly IntPtr NativeFieldInfoPtr_OnRepeat;

	// Token: 0x0400047F RID: 1151
	private static readonly IntPtr NativeFieldInfoPtr_OnPickUpBar;

	// Token: 0x04000480 RID: 1152
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarBegin;

	// Token: 0x04000481 RID: 1153
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarEnd;

	// Token: 0x04000482 RID: 1154
	private static readonly IntPtr NativeFieldInfoPtr_OnWord;

	// Token: 0x04000483 RID: 1155
	private static readonly IntPtr NativeFieldInfoPtr_OnWordFinished;

	// Token: 0x04000484 RID: 1156
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffset;

	// Token: 0x04000485 RID: 1157
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffsetFinished;

	// Token: 0x04000486 RID: 1158
	private static readonly IntPtr NativeFieldInfoPtr_OnSentence;

	// Token: 0x04000487 RID: 1159
	private static readonly IntPtr NativeFieldInfoPtr_OnVerse;

	// Token: 0x04000488 RID: 1160
	private static readonly IntPtr NativeFieldInfoPtr_OnTempoChange;

	// Token: 0x04000489 RID: 1161
	private static readonly IntPtr NativeFieldInfoPtr_seq;

	// Token: 0x0400048A RID: 1162
	private static readonly IntPtr NativeMethodInfoPtr_CheckMusic_Private_Boolean_0;

	// Token: 0x0400048B RID: 1163
	private static readonly IntPtr NativeMethodInfoPtr_GetMusicState_Private_StateAudioSource_0;

	// Token: 0x0400048C RID: 1164
	private static readonly IntPtr NativeMethodInfoPtr_PlayMusic_Private_Void_0;

	// Token: 0x0400048D RID: 1165
	private static readonly IntPtr NativeMethodInfoPtr_StopMusic_Private_Void_0;

	// Token: 0x0400048E RID: 1166
	private static readonly IntPtr NativeMethodInfoPtr_PauseMusic_Private_Void_0;

	// Token: 0x0400048F RID: 1167
	private static readonly IntPtr NativeMethodInfoPtr_GetMusicTime_Private_Double_0;

	// Token: 0x04000490 RID: 1168
	private static readonly IntPtr NativeMethodInfoPtr_SetMusicTime_Private_Void_Double_0;

	// Token: 0x04000491 RID: 1169
	private static readonly IntPtr NativeMethodInfoPtr_MuteMusic_Private_Void_0;

	// Token: 0x04000492 RID: 1170
	private static readonly IntPtr NativeMethodInfoPtr_UnMuteMusic_Private_Void_0;

	// Token: 0x04000493 RID: 1171
	private static readonly IntPtr NativeMethodInfoPtr_SetMusicVolume_Public_Void_Single_0;

	// Token: 0x04000494 RID: 1172
	private static readonly IntPtr NativeMethodInfoPtr_GetMusicVolume_Public_Single_0;

	// Token: 0x04000495 RID: 1173
	private static readonly IntPtr NativeMethodInfoPtr_SetMusicClip_Private_Void_AudioClip_0;

	// Token: 0x04000496 RID: 1174
	private static readonly IntPtr NativeMethodInfoPtr_SetMusicSemitone_Private_Void_Int32_0;

	// Token: 0x04000497 RID: 1175
	private static readonly IntPtr NativeMethodInfoPtr_SetMusicSpeed_Private_Void_Single_0;

	// Token: 0x04000498 RID: 1176
	private static readonly IntPtr NativeMethodInfoPtr_CheckVocals_Private_Boolean_0;

	// Token: 0x04000499 RID: 1177
	private static readonly IntPtr NativeMethodInfoPtr_GetVocalsState_Private_StateAudioSource_0;

	// Token: 0x0400049A RID: 1178
	private static readonly IntPtr NativeMethodInfoPtr_PlayVocals_Private_Void_0;

	// Token: 0x0400049B RID: 1179
	private static readonly IntPtr NativeMethodInfoPtr_StopVocals_Private_Void_0;

	// Token: 0x0400049C RID: 1180
	private static readonly IntPtr NativeMethodInfoPtr_PauseVocals_Private_Void_0;

	// Token: 0x0400049D RID: 1181
	private static readonly IntPtr NativeMethodInfoPtr_GetVocalsTime_Private_Double_0;

	// Token: 0x0400049E RID: 1182
	private static readonly IntPtr NativeMethodInfoPtr_SetVocalsTime_Private_Void_Double_0;

	// Token: 0x0400049F RID: 1183
	private static readonly IntPtr NativeMethodInfoPtr_MuteVocals_Private_Void_0;

	// Token: 0x040004A0 RID: 1184
	private static readonly IntPtr NativeMethodInfoPtr_UnMuteVocals_Private_Void_0;

	// Token: 0x040004A1 RID: 1185
	private static readonly IntPtr NativeMethodInfoPtr_SetVocalsVolume_Public_Void_Single_0;

	// Token: 0x040004A2 RID: 1186
	private static readonly IntPtr NativeMethodInfoPtr_GetVocalVolume_Public_Single_0;

	// Token: 0x040004A3 RID: 1187
	private static readonly IntPtr NativeMethodInfoPtr_SetVocalsClip_Private_Void_AudioClip_0;

	// Token: 0x040004A4 RID: 1188
	private static readonly IntPtr NativeMethodInfoPtr_SetVocalsSemitone_Private_Void_Int32_0;

	// Token: 0x040004A5 RID: 1189
	private static readonly IntPtr NativeMethodInfoPtr_SetVocalsSpeed_Private_Void_Single_0;

	// Token: 0x040004A6 RID: 1190
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x040004A7 RID: 1191
	private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_get_MidiState_0;

	// Token: 0x040004A8 RID: 1192
	private static readonly IntPtr NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0;

	// Token: 0x040004A9 RID: 1193
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040004AA RID: 1194
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_IEnumerator_0;

	// Token: 0x040004AB RID: 1195
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x040004AC RID: 1196
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x040004AD RID: 1197
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_Boolean_0;

	// Token: 0x040004AE RID: 1198
	private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Void_0;

	// Token: 0x040004AF RID: 1199
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

	// Token: 0x040004B0 RID: 1200
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

	// Token: 0x040004B1 RID: 1201
	private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

	// Token: 0x040004B2 RID: 1202
	private static readonly IntPtr NativeMethodInfoPtr_SetVocals_Public_Void_Boolean_0;

	// Token: 0x040004B3 RID: 1203
	private static readonly IntPtr NativeMethodInfoPtr_SetMusic_Public_Void_Boolean_0;

	// Token: 0x040004B4 RID: 1204
	private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0;

	// Token: 0x040004B5 RID: 1205
	private static readonly IntPtr NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0;

	// Token: 0x040004B6 RID: 1206
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_AudioClip_AudioClip_Action_1_Boolean_0;

	// Token: 0x040004B7 RID: 1207
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_Action_1_Boolean_0;

	// Token: 0x040004B8 RID: 1208
	private static readonly IntPtr NativeMethodInfoPtr_SetSyncContext_Private_Void_0;

	// Token: 0x040004B9 RID: 1209
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x040004BA RID: 1210
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x040004BB RID: 1211
	private static readonly IntPtr NativeMethodInfoPtr_add_OnMidiLoaded_Public_add_Void_Action_0;

	// Token: 0x040004BC RID: 1212
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnMidiLoaded_Public_rem_Void_Action_0;

	// Token: 0x040004BD RID: 1213
	private static readonly IntPtr NativeMethodInfoPtr_add_OnInitialized_Public_add_Void_Action_1_Boolean_0;

	// Token: 0x040004BE RID: 1214
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnInitialized_Public_rem_Void_Action_1_Boolean_0;

	// Token: 0x040004BF RID: 1215
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPlay_Public_add_Void_Action_0;

	// Token: 0x040004C0 RID: 1216
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPlay_Public_rem_Void_Action_0;

	// Token: 0x040004C1 RID: 1217
	private static readonly IntPtr NativeMethodInfoPtr_add_OnContinue_Public_add_Void_Action_0;

	// Token: 0x040004C2 RID: 1218
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnContinue_Public_rem_Void_Action_0;

	// Token: 0x040004C3 RID: 1219
	private static readonly IntPtr NativeMethodInfoPtr_add_OnStop_Public_add_Void_Action_0;

	// Token: 0x040004C4 RID: 1220
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnStop_Public_rem_Void_Action_0;

	// Token: 0x040004C5 RID: 1221
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPause_Public_add_Void_Action_0;

	// Token: 0x040004C6 RID: 1222
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPause_Public_rem_Void_Action_0;

	// Token: 0x040004C7 RID: 1223
	private static readonly IntPtr NativeMethodInfoPtr_add_OnFinished_Public_add_Void_Action_0;

	// Token: 0x040004C8 RID: 1224
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnFinished_Public_rem_Void_Action_0;

	// Token: 0x040004C9 RID: 1225
	private static readonly IntPtr NativeMethodInfoPtr_add_OnRepeat_Public_add_Void_Action_1_Int32_0;

	// Token: 0x040004CA RID: 1226
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnRepeat_Public_rem_Void_Action_1_Int32_0;

	// Token: 0x040004CB RID: 1227
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickUpBar_Public_add_Void_Action_1_Int32_0;

	// Token: 0x040004CC RID: 1228
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickUpBar_Public_rem_Void_Action_1_Int32_0;

	// Token: 0x040004CD RID: 1229
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarBegin_Public_add_Void_Action_1_Int32_0;

	// Token: 0x040004CE RID: 1230
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_rem_Void_Action_1_Int32_0;

	// Token: 0x040004CF RID: 1231
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarEnd_Public_add_Void_Action_0;

	// Token: 0x040004D0 RID: 1232
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_rem_Void_Action_0;

	// Token: 0x040004D1 RID: 1233
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWord_Public_add_Void_Action_1_WordText_0;

	// Token: 0x040004D2 RID: 1234
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWord_Public_rem_Void_Action_1_WordText_0;

	// Token: 0x040004D3 RID: 1235
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordFinished_Public_add_Void_Action_0;

	// Token: 0x040004D4 RID: 1236
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordFinished_Public_rem_Void_Action_0;

	// Token: 0x040004D5 RID: 1237
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffset_Public_add_Void_Action_1_WordText_0;

	// Token: 0x040004D6 RID: 1238
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffset_Public_rem_Void_Action_1_WordText_0;

	// Token: 0x040004D7 RID: 1239
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_add_Void_Action_0;

	// Token: 0x040004D8 RID: 1240
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_rem_Void_Action_0;

	// Token: 0x040004D9 RID: 1241
	private static readonly IntPtr NativeMethodInfoPtr_add_OnSentence_Public_add_Void_Action_1_SentenceText_0;

	// Token: 0x040004DA RID: 1242
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnSentence_Public_rem_Void_Action_1_SentenceText_0;

	// Token: 0x040004DB RID: 1243
	private static readonly IntPtr NativeMethodInfoPtr_add_OnVerse_Public_add_Void_Action_1_MidiText_0;

	// Token: 0x040004DC RID: 1244
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnVerse_Public_rem_Void_Action_1_MidiText_0;

	// Token: 0x040004DD RID: 1245
	private static readonly IntPtr NativeMethodInfoPtr_add_OnTempoChange_Public_add_Void_Action_1_Single_0;

	// Token: 0x040004DE RID: 1246
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnTempoChange_Public_rem_Void_Action_1_Single_0;

	// Token: 0x040004DF RID: 1247
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x040004E0 RID: 1248
	private static readonly IntPtr NativeMethodInfoPtr__Start_b__82_1_Private_Void_Boolean_0;

	// Token: 0x040004E1 RID: 1249
	private static readonly IntPtr NativeMethodInfoPtr__Start_b__82_2_Private_Void_0;

	// Token: 0x02000034 RID: 52
	public enum StateAudioSource
	{
		// Token: 0x040004E3 RID: 1251
		None,
		// Token: 0x040004E4 RID: 1252
		Playing,
		// Token: 0x040004E5 RID: 1253
		Paused,
		// Token: 0x040004E6 RID: 1254
		Finished
	}

	// Token: 0x02000035 RID: 53
	public enum MidiState
	{
		// Token: 0x040004E8 RID: 1256
		None,
		// Token: 0x040004E9 RID: 1257
		Loading,
		// Token: 0x040004EA RID: 1258
		PickUpBar,
		// Token: 0x040004EB RID: 1259
		Playing,
		// Token: 0x040004EC RID: 1260
		Pausing,
		// Token: 0x040004ED RID: 1261
		Finished
	}

	// Token: 0x02000036 RID: 54
	public enum SynchronizationContext
	{
		// Token: 0x040004EF RID: 1263
		Midi,
		// Token: 0x040004F0 RID: 1264
		Music,
		// Token: 0x040004F1 RID: 1265
		Vocal
	}

	// Token: 0x02000037 RID: 55
	public enum AudioInput
	{
		// Token: 0x040004F3 RID: 1267
		Unity,
		// Token: 0x040004F4 RID: 1268
		BASS24
	}

	// Token: 0x02000038 RID: 56
	public class ThreadedSequencer : global::Il2CppSystem.Object
	{
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00021F9C File Offset: 0x0002019C
		public unsafe MidiSeqKaraokeThreadedScript.MidiState state
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947156, XrefRangeEnd = 947157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_state_Public_get_MidiState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00021FEC File Offset: 0x000201EC
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0002203C File Offset: 0x0002023C
		public unsafe bool midiOut
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947157, XrefRangeEnd = 947158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947158, XrefRangeEnd = 947159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00022090 File Offset: 0x00020290
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x000220E0 File Offset: 0x000202E0
		public unsafe bool synth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947159, XrefRangeEnd = 947160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_synth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947160, XrefRangeEnd = 947161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_synth_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00022134 File Offset: 0x00020334
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x00022184 File Offset: 0x00020384
		public unsafe double speed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_speed_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_speed_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x000221D8 File Offset: 0x000203D8
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x00022228 File Offset: 0x00020428
		public unsafe int semitone
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947161, XrefRangeEnd = 947162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947162, XrefRangeEnd = 947163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_semitone_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0002227C File Offset: 0x0002047C
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x000222CC File Offset: 0x000204CC
		public unsafe bool threaded
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947163, XrefRangeEnd = 947164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_threaded_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947164, XrefRangeEnd = 947165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_threaded_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00022320 File Offset: 0x00020520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947165, XrefRangeEnd = 947167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Run()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Run_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00022364 File Offset: 0x00020564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947167, XrefRangeEnd = 947176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(Il2CppStructArray<byte> midiBytes, Action<bool> onFinished)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFinished);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000223D8 File Offset: 0x000205D8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play(bool aPickupBar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aPickupBar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Play_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0002242C File Offset: 0x0002062C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00022470 File Offset: 0x00020670
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000224B4 File Offset: 0x000206B4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Continue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Continue_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000224F8 File Offset: 0x000206F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0002253C File Offset: 0x0002073C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947176, XrefRangeEnd = 947180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Terminate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Terminate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00022580 File Offset: 0x00020780
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PickUpBar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_PickUpBar_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000225C4 File Offset: 0x000207C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947180, XrefRangeEnd = 947187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadedSequencer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00022610 File Offset: 0x00020810
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadedSequencer()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "ThreadedSequencer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, "thread");
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, "MicrosecondsPerMinute");
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, "MicrosecondsPerSecond");
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, "MicrosecondsPerMillisecond");
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_PPQNMinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, "PPQNMinValue");
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_state_Public_get_MidiState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664080);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664081);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664082);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_synth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664083);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_synth_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664084);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_speed_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664085);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_speed_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664086);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664087);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_semitone_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664088);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_get_threaded_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664089);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_set_threaded_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664090);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Run_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664091);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664092);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Play_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664093);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664094);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664095);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Continue_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664096);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664097);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_Terminate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664098);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr_PickUpBar_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664099);
			MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, 100664100);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000024BB File Offset: 0x000006BB
		public ThreadedSequencer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00022844 File Offset: 0x00020A44
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00022878 File Offset: 0x00020A78
		public unsafe MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread thread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_thread);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_thread), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000228A0 File Offset: 0x00020AA0
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x000228BE File Offset: 0x00020ABE
		public unsafe static int MicrosecondsPerMinute
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerMinute, (void*)(&value));
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000228D0 File Offset: 0x00020AD0
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x000228EE File Offset: 0x00020AEE
		public unsafe static int MicrosecondsPerSecond
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerSecond, (void*)(&value));
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x00022900 File Offset: 0x00020B00
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x0002291E File Offset: 0x00020B1E
		public unsafe static int MicrosecondsPerMillisecond
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerMillisecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_MicrosecondsPerMillisecond, (void*)(&value));
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x00022930 File Offset: 0x00020B30
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x0002294E File Offset: 0x00020B4E
		public unsafe static int PPQNMinValue
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_PPQNMinValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.NativeFieldInfoPtr_PPQNMinValue, (void*)(&value));
			}
		}

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeFieldInfoPtr_thread;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerMinute;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerSecond;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerMillisecond;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeFieldInfoPtr_PPQNMinValue;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_get_MidiState_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_get_synth_Public_get_Boolean_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_set_synth_Public_set_Void_Boolean_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_get_speed_Public_get_Double_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_set_speed_Public_set_Void_Double_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_get_semitone_Public_get_Int32_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_set_semitone_Public_set_Void_Int32_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_get_threaded_Public_get_Boolean_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_set_threaded_Public_set_Void_Boolean_0;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Void_0;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_Action_1_Boolean_0;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_Boolean_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Void_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_Terminate_Public_Void_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_PickUpBar_Private_Void_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000039 RID: 57
		public class SequencerThread : global::Il2CppSystem.Object
		{
			// Token: 0x06000710 RID: 1808 RVA: 0x00022960 File Offset: 0x00020B60
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Play(bool pickUp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref pickUp;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Play_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000711 RID: 1809 RVA: 0x000229B4 File Offset: 0x00020BB4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Play()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Play_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000712 RID: 1810 RVA: 0x000229F8 File Offset: 0x00020BF8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PlayWithPickupBar()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PlayWithPickupBar_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000713 RID: 1811 RVA: 0x00022A3C File Offset: 0x00020C3C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Stop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Stop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000714 RID: 1812 RVA: 0x00022A80 File Offset: 0x00020C80
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Pause()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Pause_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000715 RID: 1813 RVA: 0x00022AC4 File Offset: 0x00020CC4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 945883, RefRangeEnd = 945884, XrefRangeStart = 945880, XrefRangeEnd = 945883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000716 RID: 1814 RVA: 0x00022B08 File Offset: 0x00020D08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945884, XrefRangeEnd = 945890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StartPickupBar()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_StartPickupBar_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700026A RID: 618
			// (get) Token: 0x06000717 RID: 1815 RVA: 0x00022B4C File Offset: 0x00020D4C
			public unsafe bool initialized
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945890, XrefRangeEnd = 945891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000718 RID: 1816 RVA: 0x00022B9C File Offset: 0x00020D9C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 945986, RefRangeEnd = 945988, XrefRangeStart = 945891, XrefRangeEnd = 945986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SequencerThread()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000719 RID: 1817 RVA: 0x00022BE8 File Offset: 0x00020DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945988, XrefRangeEnd = 945993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ThreadRunner()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_ThreadRunner_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600071A RID: 1818 RVA: 0x00022C2C File Offset: 0x00020E2C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 946024, RefRangeEnd = 946027, XrefRangeStart = 945993, XrefRangeEnd = 946024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Run()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Run_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600071B RID: 1819 RVA: 0x00022C70 File Offset: 0x00020E70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946027, XrefRangeEnd = 946031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SendSignal(MidiSeqKaraokeThreadedScript.ThreadedSequencer.ThreadSignal aSignal)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aSignal;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SendSignal_Public_Void_ThreadSignal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600071C RID: 1820 RVA: 0x00022CC4 File Offset: 0x00020EC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946031, XrefRangeEnd = 946035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Terminate()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Terminate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600071D RID: 1821 RVA: 0x00022D08 File Offset: 0x00020F08
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 946270, RefRangeEnd = 946271, XrefRangeStart = 946035, XrefRangeEnd = 946270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool CallEvents()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_CallEvents_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600071E RID: 1822 RVA: 0x00022D58 File Offset: 0x00020F58
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 946576, RefRangeEnd = 946577, XrefRangeStart = 946271, XrefRangeEnd = 946576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Init()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Init_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600071F RID: 1823 RVA: 0x00022DA8 File Offset: 0x00020FA8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 946636, RefRangeEnd = 946637, XrefRangeStart = 946577, XrefRangeEnd = 946636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateBars()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_UpdateBars_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000720 RID: 1824 RVA: 0x00022DEC File Offset: 0x00020FEC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 946724, RefRangeEnd = 946725, XrefRangeStart = 946637, XrefRangeEnd = 946724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetBar(int aBarNr, bool play, bool pickUpBar = true)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aBarNr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref play;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pickUpBar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700026B RID: 619
			// (get) Token: 0x06000721 RID: 1825 RVA: 0x00022E68 File Offset: 0x00021068
			// (set) Token: 0x06000722 RID: 1826 RVA: 0x00022EB8 File Offset: 0x000210B8
			public unsafe double speed
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_speed_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_speed_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700026C RID: 620
			// (get) Token: 0x06000723 RID: 1827 RVA: 0x00022F0C File Offset: 0x0002110C
			// (set) Token: 0x06000724 RID: 1828 RVA: 0x00022F5C File Offset: 0x0002115C
			public unsafe int semitone
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946725, XrefRangeEnd = 946726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946726, XrefRangeEnd = 946727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_semitone_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700026D RID: 621
			// (get) Token: 0x06000725 RID: 1829 RVA: 0x00022FB0 File Offset: 0x000211B0
			// (set) Token: 0x06000726 RID: 1830 RVA: 0x00023000 File Offset: 0x00021200
			public unsafe bool forceTrackAsChannel
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946727, XrefRangeEnd = 946728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946728, XrefRangeEnd = 946729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000727 RID: 1831 RVA: 0x00023054 File Offset: 0x00021254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946729, XrefRangeEnd = 946731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdatePickuBar()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_UpdatePickuBar_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700026E RID: 622
			// (get) Token: 0x06000728 RID: 1832 RVA: 0x00023098 File Offset: 0x00021298
			// (set) Token: 0x06000729 RID: 1833 RVA: 0x000230E8 File Offset: 0x000212E8
			public unsafe MidiSeqKaraokeThreadedScript.MidiState state
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946731, XrefRangeEnd = 946732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_state_Public_get_MidiState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(10)]
				[CachedScanResults(RefRangeStart = 946751, RefRangeEnd = 946761, XrefRangeStart = 946732, XrefRangeEnd = 946751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_state_Public_set_Void_MidiState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600072A RID: 1834 RVA: 0x0002313C File Offset: 0x0002133C
			[CallerCount(0)]
			public unsafe double TimeToTicks(double aTime)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aTime;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600072B RID: 1835 RVA: 0x000231A0 File Offset: 0x000213A0
			[CallerCount(0)]
			public unsafe double TicksToTime(double ticks)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ticks;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600072C RID: 1836 RVA: 0x00023204 File Offset: 0x00021404
			[CallerCount(0)]
			public unsafe double TempoTicks()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_TempoTicks_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600072D RID: 1837 RVA: 0x00023254 File Offset: 0x00021454
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 946778, RefRangeEnd = 946779, XrefRangeStart = 946761, XrefRangeEnd = 946778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateTime()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_UpdateTime_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600072E RID: 1838 RVA: 0x00023298 File Offset: 0x00021498
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946779, XrefRangeEnd = 946791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnInitialized(bool b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnInitialized_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600072F RID: 1839 RVA: 0x000232EC File Offset: 0x000214EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946791, XrefRangeEnd = 946808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnMidiLoaded()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnMidiLoaded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000730 RID: 1840 RVA: 0x00023330 File Offset: 0x00021530
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946808, XrefRangeEnd = 946825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnFinished()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x00023374 File Offset: 0x00021574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946825, XrefRangeEnd = 946842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnPlay()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPlay_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000732 RID: 1842 RVA: 0x000233B8 File Offset: 0x000215B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946842, XrefRangeEnd = 946859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnContinue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnContinue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000733 RID: 1843 RVA: 0x000233FC File Offset: 0x000215FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946859, XrefRangeEnd = 946876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnStop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnStop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000734 RID: 1844 RVA: 0x00023440 File Offset: 0x00021640
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946876, XrefRangeEnd = 946893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnPause()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPause_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000735 RID: 1845 RVA: 0x00023484 File Offset: 0x00021684
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946893, XrefRangeEnd = 946906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnWord(MidiSeqKaraokeThreadedScript.WordText w)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWord_Private_Void_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000736 RID: 1846 RVA: 0x000234E0 File Offset: 0x000216E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946906, XrefRangeEnd = 946923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnWordFinished()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWordFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000737 RID: 1847 RVA: 0x00023524 File Offset: 0x00021724
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946923, XrefRangeEnd = 946936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnWordOffset(MidiSeqKaraokeThreadedScript.WordText w)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWordOffset_Private_Void_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000738 RID: 1848 RVA: 0x00023580 File Offset: 0x00021780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946936, XrefRangeEnd = 946953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnWordOffsetFinished()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWordOffsetFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000739 RID: 1849 RVA: 0x000235C4 File Offset: 0x000217C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946953, XrefRangeEnd = 946966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnSentence(MidiSeqKaraokeThreadedScript.SentenceText s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnSentence_Private_Void_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x00023620 File Offset: 0x00021820
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946966, XrefRangeEnd = 946979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnVerse(MidiSeqKaraokeThreadedScript.MidiText t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnVerse_Private_Void_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x0002367C File Offset: 0x0002187C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946979, XrefRangeEnd = 946991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnRepeat(int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnRepeat_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600073C RID: 1852 RVA: 0x000236D0 File Offset: 0x000218D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 946991, XrefRangeEnd = 947003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnPickUpBar(int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPickUpBar_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x00023724 File Offset: 0x00021924
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947003, XrefRangeEnd = 947015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnPickupBarBegin(int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPickupBarBegin_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600073E RID: 1854 RVA: 0x00023778 File Offset: 0x00021978
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947015, XrefRangeEnd = 947032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnPickupBarEnd()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPickupBarEnd_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600073F RID: 1855 RVA: 0x000237BC File Offset: 0x000219BC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 947044, RefRangeEnd = 947045, XrefRangeStart = 947032, XrefRangeEnd = 947044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnTempoChange(double t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnTempoChange_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x00023810 File Offset: 0x00021A10
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 947057, RefRangeEnd = 947058, XrefRangeStart = 947045, XrefRangeEnd = 947057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetMusicTime(double t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SetMusicTime_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x00023864 File Offset: 0x00021A64
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 947070, RefRangeEnd = 947071, XrefRangeStart = 947058, XrefRangeEnd = 947070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetVocalsTime(double t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SetVocalsTime_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000742 RID: 1858 RVA: 0x000238B8 File Offset: 0x00021AB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947071, XrefRangeEnd = 947088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PlayMusic()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PlayMusic_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000743 RID: 1859 RVA: 0x000238FC File Offset: 0x00021AFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947088, XrefRangeEnd = 947105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PlayVocals()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PlayVocals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000744 RID: 1860 RVA: 0x00023940 File Offset: 0x00021B40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947105, XrefRangeEnd = 947122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PauseMusic()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PauseMusic_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000745 RID: 1861 RVA: 0x00023984 File Offset: 0x00021B84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947122, XrefRangeEnd = 947139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PauseVocals()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PauseVocals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000746 RID: 1862 RVA: 0x000239C8 File Offset: 0x00021BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947139, XrefRangeEnd = 947144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Call(Action f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Call_Private_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000747 RID: 1863 RVA: 0x00023A24 File Offset: 0x00021C24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947144, XrefRangeEnd = 947156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Update()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000748 RID: 1864 RVA: 0x00023A68 File Offset: 0x00021C68
			// Note: this type is marked as 'beforefieldinit'.
			static SequencerThread()
			{
				Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer>.NativeClassPtr, "SequencerThread");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "_initialized");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_loading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "loading");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_signals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "signals");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_onFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "onFinished");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "thread");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_terminating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "terminating");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "threaded");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "events");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "bytes");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_lyrics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "lyrics");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "midi");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_pickupBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "pickupBar");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "_state");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "synchronizationContext");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "midiOut");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "synth");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_cancelUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "cancelUpdate");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midiFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "midiFinished");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_musicFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "musicFinished");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_vocalsFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "vocalsFinished");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "time");
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Play_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664101);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Play_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664102);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PlayWithPickupBar_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664103);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Stop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664104);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Pause_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664105);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664106);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_StartPickupBar_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664107);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664108);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664109);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_ThreadRunner_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664110);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Run_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664111);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SendSignal_Public_Void_ThreadSignal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664112);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Terminate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664113);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_CallEvents_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664114);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Init_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664115);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_UpdateBars_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664116);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664117);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_speed_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664118);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_speed_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664119);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664120);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_semitone_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664121);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664122);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664123);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_UpdatePickuBar_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664124);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_get_state_Public_get_MidiState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664125);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_set_state_Public_set_Void_MidiState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664126);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664127);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664128);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_TempoTicks_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664129);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_UpdateTime_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664130);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnInitialized_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664131);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnMidiLoaded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664132);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664133);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPlay_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664134);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnContinue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664135);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnStop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664136);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPause_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664137);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWord_Private_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664138);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWordFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664139);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWordOffset_Private_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664140);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnWordOffsetFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664141);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnSentence_Private_Void_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664142);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnVerse_Private_Void_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664143);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnRepeat_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664144);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPickUpBar_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664145);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPickupBarBegin_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664146);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnPickupBarEnd_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664147);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_OnTempoChange_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664148);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SetMusicTime_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664149);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_SetVocalsTime_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664150);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PlayMusic_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664151);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PlayVocals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664152);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PauseMusic_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664153);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_PauseVocals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664154);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Call_Private_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664155);
				MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, 100664156);
			}

			// Token: 0x06000749 RID: 1865 RVA: 0x000024BB File Offset: 0x000006BB
			public SequencerThread(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000255 RID: 597
			// (get) Token: 0x0600074A RID: 1866 RVA: 0x00024098 File Offset: 0x00022298
			// (set) Token: 0x0600074B RID: 1867 RVA: 0x000240C0 File Offset: 0x000222C0
			public unsafe bool _initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr__initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr__initialized)) = value;
				}
			}

			// Token: 0x17000256 RID: 598
			// (get) Token: 0x0600074C RID: 1868 RVA: 0x000240E4 File Offset: 0x000222E4
			// (set) Token: 0x0600074D RID: 1869 RVA: 0x0002410C File Offset: 0x0002230C
			public unsafe bool loading
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_loading);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_loading)) = value;
				}
			}

			// Token: 0x17000257 RID: 599
			// (get) Token: 0x0600074E RID: 1870 RVA: 0x00024130 File Offset: 0x00022330
			// (set) Token: 0x0600074F RID: 1871 RVA: 0x00024164 File Offset: 0x00022364
			public unsafe NonBlockingQueue<MidiSeqKaraokeThreadedScript.ThreadedSequencer.ThreadSignal> signals
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_signals);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<MidiSeqKaraokeThreadedScript.ThreadedSequencer.ThreadSignal>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_signals), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000258 RID: 600
			// (get) Token: 0x06000750 RID: 1872 RVA: 0x0002418C File Offset: 0x0002238C
			// (set) Token: 0x06000751 RID: 1873 RVA: 0x000241C0 File Offset: 0x000223C0
			public unsafe Action<bool> onFinished
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_onFinished);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_onFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000259 RID: 601
			// (get) Token: 0x06000752 RID: 1874 RVA: 0x000241E8 File Offset: 0x000223E8
			// (set) Token: 0x06000753 RID: 1875 RVA: 0x0002421C File Offset: 0x0002241C
			public unsafe Thread thread
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_thread);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_thread), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700025A RID: 602
			// (get) Token: 0x06000754 RID: 1876 RVA: 0x00024244 File Offset: 0x00022444
			// (set) Token: 0x06000755 RID: 1877 RVA: 0x0002426C File Offset: 0x0002246C
			public unsafe bool terminating
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_terminating);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_terminating)) = value;
				}
			}

			// Token: 0x1700025B RID: 603
			// (get) Token: 0x06000756 RID: 1878 RVA: 0x00024290 File Offset: 0x00022490
			// (set) Token: 0x06000757 RID: 1879 RVA: 0x000242B8 File Offset: 0x000224B8
			public unsafe bool threaded
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_threaded);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_threaded)) = value;
				}
			}

			// Token: 0x1700025C RID: 604
			// (get) Token: 0x06000758 RID: 1880 RVA: 0x000242DC File Offset: 0x000224DC
			// (set) Token: 0x06000759 RID: 1881 RVA: 0x00024310 File Offset: 0x00022510
			public unsafe MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events events
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_events);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_events), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700025D RID: 605
			// (get) Token: 0x0600075A RID: 1882 RVA: 0x00024338 File Offset: 0x00022538
			// (set) Token: 0x0600075B RID: 1883 RVA: 0x0002436C File Offset: 0x0002256C
			public unsafe Il2CppStructArray<byte> bytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_bytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700025E RID: 606
			// (get) Token: 0x0600075C RID: 1884 RVA: 0x00024394 File Offset: 0x00022594
			// (set) Token: 0x0600075D RID: 1885 RVA: 0x000243C8 File Offset: 0x000225C8
			public unsafe MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics lyrics
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_lyrics);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_lyrics), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700025F RID: 607
			// (get) Token: 0x0600075E RID: 1886 RVA: 0x000243F0 File Offset: 0x000225F0
			// (set) Token: 0x0600075F RID: 1887 RVA: 0x00024424 File Offset: 0x00022624
			public unsafe MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi midi
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midi);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midi), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000260 RID: 608
			// (get) Token: 0x06000760 RID: 1888 RVA: 0x0002444C File Offset: 0x0002264C
			// (set) Token: 0x06000761 RID: 1889 RVA: 0x00024480 File Offset: 0x00022680
			public unsafe MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar pickupBar
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_pickupBar);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_pickupBar), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000261 RID: 609
			// (get) Token: 0x06000762 RID: 1890 RVA: 0x000244A8 File Offset: 0x000226A8
			// (set) Token: 0x06000763 RID: 1891 RVA: 0x000244D0 File Offset: 0x000226D0
			public unsafe MidiSeqKaraokeThreadedScript.MidiState _state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr__state)) = value;
				}
			}

			// Token: 0x17000262 RID: 610
			// (get) Token: 0x06000764 RID: 1892 RVA: 0x000244F4 File Offset: 0x000226F4
			// (set) Token: 0x06000765 RID: 1893 RVA: 0x0002451C File Offset: 0x0002271C
			public unsafe MidiSeqKaraokeThreadedScript.SynchronizationContext synchronizationContext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_synchronizationContext);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_synchronizationContext)) = value;
				}
			}

			// Token: 0x17000263 RID: 611
			// (get) Token: 0x06000766 RID: 1894 RVA: 0x00024540 File Offset: 0x00022740
			// (set) Token: 0x06000767 RID: 1895 RVA: 0x00024568 File Offset: 0x00022768
			public unsafe bool midiOut
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midiOut);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midiOut)) = value;
				}
			}

			// Token: 0x17000264 RID: 612
			// (get) Token: 0x06000768 RID: 1896 RVA: 0x0002458C File Offset: 0x0002278C
			// (set) Token: 0x06000769 RID: 1897 RVA: 0x000245B4 File Offset: 0x000227B4
			public unsafe bool synth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_synth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_synth)) = value;
				}
			}

			// Token: 0x17000265 RID: 613
			// (get) Token: 0x0600076A RID: 1898 RVA: 0x000245D8 File Offset: 0x000227D8
			// (set) Token: 0x0600076B RID: 1899 RVA: 0x00024600 File Offset: 0x00022800
			public unsafe bool cancelUpdate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_cancelUpdate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_cancelUpdate)) = value;
				}
			}

			// Token: 0x17000266 RID: 614
			// (get) Token: 0x0600076C RID: 1900 RVA: 0x00024624 File Offset: 0x00022824
			// (set) Token: 0x0600076D RID: 1901 RVA: 0x0002464C File Offset: 0x0002284C
			public unsafe bool midiFinished
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midiFinished);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_midiFinished)) = value;
				}
			}

			// Token: 0x17000267 RID: 615
			// (get) Token: 0x0600076E RID: 1902 RVA: 0x00024670 File Offset: 0x00022870
			// (set) Token: 0x0600076F RID: 1903 RVA: 0x00024698 File Offset: 0x00022898
			public unsafe bool musicFinished
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_musicFinished);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_musicFinished)) = value;
				}
			}

			// Token: 0x17000268 RID: 616
			// (get) Token: 0x06000770 RID: 1904 RVA: 0x000246BC File Offset: 0x000228BC
			// (set) Token: 0x06000771 RID: 1905 RVA: 0x000246E4 File Offset: 0x000228E4
			public unsafe bool vocalsFinished
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_vocalsFinished);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_vocalsFinished)) = value;
				}
			}

			// Token: 0x17000269 RID: 617
			// (get) Token: 0x06000772 RID: 1906 RVA: 0x00024708 File Offset: 0x00022908
			// (set) Token: 0x06000773 RID: 1907 RVA: 0x0002473C File Offset: 0x0002293C
			public unsafe MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time time
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_time);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.NativeFieldInfoPtr_time), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400050F RID: 1295
			private static readonly IntPtr NativeFieldInfoPtr__initialized;

			// Token: 0x04000510 RID: 1296
			private static readonly IntPtr NativeFieldInfoPtr_loading;

			// Token: 0x04000511 RID: 1297
			private static readonly IntPtr NativeFieldInfoPtr_signals;

			// Token: 0x04000512 RID: 1298
			private static readonly IntPtr NativeFieldInfoPtr_onFinished;

			// Token: 0x04000513 RID: 1299
			private static readonly IntPtr NativeFieldInfoPtr_thread;

			// Token: 0x04000514 RID: 1300
			private static readonly IntPtr NativeFieldInfoPtr_terminating;

			// Token: 0x04000515 RID: 1301
			private static readonly IntPtr NativeFieldInfoPtr_threaded;

			// Token: 0x04000516 RID: 1302
			private static readonly IntPtr NativeFieldInfoPtr_events;

			// Token: 0x04000517 RID: 1303
			private static readonly IntPtr NativeFieldInfoPtr_bytes;

			// Token: 0x04000518 RID: 1304
			private static readonly IntPtr NativeFieldInfoPtr_lyrics;

			// Token: 0x04000519 RID: 1305
			private static readonly IntPtr NativeFieldInfoPtr_midi;

			// Token: 0x0400051A RID: 1306
			private static readonly IntPtr NativeFieldInfoPtr_pickupBar;

			// Token: 0x0400051B RID: 1307
			private static readonly IntPtr NativeFieldInfoPtr__state;

			// Token: 0x0400051C RID: 1308
			private static readonly IntPtr NativeFieldInfoPtr_synchronizationContext;

			// Token: 0x0400051D RID: 1309
			private static readonly IntPtr NativeFieldInfoPtr_midiOut;

			// Token: 0x0400051E RID: 1310
			private static readonly IntPtr NativeFieldInfoPtr_synth;

			// Token: 0x0400051F RID: 1311
			private static readonly IntPtr NativeFieldInfoPtr_cancelUpdate;

			// Token: 0x04000520 RID: 1312
			private static readonly IntPtr NativeFieldInfoPtr_midiFinished;

			// Token: 0x04000521 RID: 1313
			private static readonly IntPtr NativeFieldInfoPtr_musicFinished;

			// Token: 0x04000522 RID: 1314
			private static readonly IntPtr NativeFieldInfoPtr_vocalsFinished;

			// Token: 0x04000523 RID: 1315
			private static readonly IntPtr NativeFieldInfoPtr_time;

			// Token: 0x04000524 RID: 1316
			private static readonly IntPtr NativeMethodInfoPtr_Play_Private_Void_Boolean_0;

			// Token: 0x04000525 RID: 1317
			private static readonly IntPtr NativeMethodInfoPtr_Play_Private_Void_0;

			// Token: 0x04000526 RID: 1318
			private static readonly IntPtr NativeMethodInfoPtr_PlayWithPickupBar_Private_Void_0;

			// Token: 0x04000527 RID: 1319
			private static readonly IntPtr NativeMethodInfoPtr_Stop_Private_Void_0;

			// Token: 0x04000528 RID: 1320
			private static readonly IntPtr NativeMethodInfoPtr_Pause_Private_Void_0;

			// Token: 0x04000529 RID: 1321
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

			// Token: 0x0400052A RID: 1322
			private static readonly IntPtr NativeMethodInfoPtr_StartPickupBar_Private_Void_0;

			// Token: 0x0400052B RID: 1323
			private static readonly IntPtr NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0;

			// Token: 0x0400052C RID: 1324
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400052D RID: 1325
			private static readonly IntPtr NativeMethodInfoPtr_ThreadRunner_Private_Void_0;

			// Token: 0x0400052E RID: 1326
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Void_0;

			// Token: 0x0400052F RID: 1327
			private static readonly IntPtr NativeMethodInfoPtr_SendSignal_Public_Void_ThreadSignal_0;

			// Token: 0x04000530 RID: 1328
			private static readonly IntPtr NativeMethodInfoPtr_Terminate_Public_Void_0;

			// Token: 0x04000531 RID: 1329
			private static readonly IntPtr NativeMethodInfoPtr_CallEvents_Private_Boolean_0;

			// Token: 0x04000532 RID: 1330
			private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Boolean_0;

			// Token: 0x04000533 RID: 1331
			private static readonly IntPtr NativeMethodInfoPtr_UpdateBars_Private_Void_0;

			// Token: 0x04000534 RID: 1332
			private static readonly IntPtr NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0;

			// Token: 0x04000535 RID: 1333
			private static readonly IntPtr NativeMethodInfoPtr_get_speed_Public_get_Double_0;

			// Token: 0x04000536 RID: 1334
			private static readonly IntPtr NativeMethodInfoPtr_set_speed_Public_set_Void_Double_0;

			// Token: 0x04000537 RID: 1335
			private static readonly IntPtr NativeMethodInfoPtr_get_semitone_Public_get_Int32_0;

			// Token: 0x04000538 RID: 1336
			private static readonly IntPtr NativeMethodInfoPtr_set_semitone_Public_set_Void_Int32_0;

			// Token: 0x04000539 RID: 1337
			private static readonly IntPtr NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0;

			// Token: 0x0400053A RID: 1338
			private static readonly IntPtr NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0;

			// Token: 0x0400053B RID: 1339
			private static readonly IntPtr NativeMethodInfoPtr_UpdatePickuBar_Private_Void_0;

			// Token: 0x0400053C RID: 1340
			private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_get_MidiState_0;

			// Token: 0x0400053D RID: 1341
			private static readonly IntPtr NativeMethodInfoPtr_set_state_Public_set_Void_MidiState_0;

			// Token: 0x0400053E RID: 1342
			private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0;

			// Token: 0x0400053F RID: 1343
			private static readonly IntPtr NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0;

			// Token: 0x04000540 RID: 1344
			private static readonly IntPtr NativeMethodInfoPtr_TempoTicks_Public_Double_0;

			// Token: 0x04000541 RID: 1345
			private static readonly IntPtr NativeMethodInfoPtr_UpdateTime_Private_Void_0;

			// Token: 0x04000542 RID: 1346
			private static readonly IntPtr NativeMethodInfoPtr_OnInitialized_Private_Void_Boolean_0;

			// Token: 0x04000543 RID: 1347
			private static readonly IntPtr NativeMethodInfoPtr_OnMidiLoaded_Private_Void_0;

			// Token: 0x04000544 RID: 1348
			private static readonly IntPtr NativeMethodInfoPtr_OnFinished_Private_Void_0;

			// Token: 0x04000545 RID: 1349
			private static readonly IntPtr NativeMethodInfoPtr_OnPlay_Private_Void_0;

			// Token: 0x04000546 RID: 1350
			private static readonly IntPtr NativeMethodInfoPtr_OnContinue_Private_Void_0;

			// Token: 0x04000547 RID: 1351
			private static readonly IntPtr NativeMethodInfoPtr_OnStop_Private_Void_0;

			// Token: 0x04000548 RID: 1352
			private static readonly IntPtr NativeMethodInfoPtr_OnPause_Private_Void_0;

			// Token: 0x04000549 RID: 1353
			private static readonly IntPtr NativeMethodInfoPtr_OnWord_Private_Void_WordText_0;

			// Token: 0x0400054A RID: 1354
			private static readonly IntPtr NativeMethodInfoPtr_OnWordFinished_Private_Void_0;

			// Token: 0x0400054B RID: 1355
			private static readonly IntPtr NativeMethodInfoPtr_OnWordOffset_Private_Void_WordText_0;

			// Token: 0x0400054C RID: 1356
			private static readonly IntPtr NativeMethodInfoPtr_OnWordOffsetFinished_Private_Void_0;

			// Token: 0x0400054D RID: 1357
			private static readonly IntPtr NativeMethodInfoPtr_OnSentence_Private_Void_SentenceText_0;

			// Token: 0x0400054E RID: 1358
			private static readonly IntPtr NativeMethodInfoPtr_OnVerse_Private_Void_MidiText_0;

			// Token: 0x0400054F RID: 1359
			private static readonly IntPtr NativeMethodInfoPtr_OnRepeat_Private_Void_Int32_0;

			// Token: 0x04000550 RID: 1360
			private static readonly IntPtr NativeMethodInfoPtr_OnPickUpBar_Private_Void_Int32_0;

			// Token: 0x04000551 RID: 1361
			private static readonly IntPtr NativeMethodInfoPtr_OnPickupBarBegin_Private_Void_Int32_0;

			// Token: 0x04000552 RID: 1362
			private static readonly IntPtr NativeMethodInfoPtr_OnPickupBarEnd_Private_Void_0;

			// Token: 0x04000553 RID: 1363
			private static readonly IntPtr NativeMethodInfoPtr_OnTempoChange_Private_Void_Double_0;

			// Token: 0x04000554 RID: 1364
			private static readonly IntPtr NativeMethodInfoPtr_SetMusicTime_Private_Void_Double_0;

			// Token: 0x04000555 RID: 1365
			private static readonly IntPtr NativeMethodInfoPtr_SetVocalsTime_Private_Void_Double_0;

			// Token: 0x04000556 RID: 1366
			private static readonly IntPtr NativeMethodInfoPtr_PlayMusic_Private_Void_0;

			// Token: 0x04000557 RID: 1367
			private static readonly IntPtr NativeMethodInfoPtr_PlayVocals_Private_Void_0;

			// Token: 0x04000558 RID: 1368
			private static readonly IntPtr NativeMethodInfoPtr_PauseMusic_Private_Void_0;

			// Token: 0x04000559 RID: 1369
			private static readonly IntPtr NativeMethodInfoPtr_PauseVocals_Private_Void_0;

			// Token: 0x0400055A RID: 1370
			private static readonly IntPtr NativeMethodInfoPtr_Call_Private_Void_Action_0;

			// Token: 0x0400055B RID: 1371
			private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

			// Token: 0x0200003A RID: 58
			public class Events : global::Il2CppSystem.Object
			{
				// Token: 0x06000774 RID: 1908 RVA: 0x00024764 File Offset: 0x00022964
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Events()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000775 RID: 1909 RVA: 0x000247B0 File Offset: 0x000229B0
				// Note: this type is marked as 'beforefieldinit'.
				static Events()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "Events");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr, "command");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_data1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr, "data1");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_midiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr, "midiEvent");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_metaEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr, "metaEvent");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events>.NativeClassPtr, 100664157);
				}

				// Token: 0x06000776 RID: 1910 RVA: 0x000024BB File Offset: 0x000006BB
				public Events(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700026F RID: 623
				// (get) Token: 0x06000777 RID: 1911 RVA: 0x00024840 File Offset: 0x00022A40
				// (set) Token: 0x06000778 RID: 1912 RVA: 0x00024868 File Offset: 0x00022A68
				public unsafe MidiCommandCode command
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_command);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_command)) = value;
					}
				}

				// Token: 0x17000270 RID: 624
				// (get) Token: 0x06000779 RID: 1913 RVA: 0x0002488C File Offset: 0x00022A8C
				// (set) Token: 0x0600077A RID: 1914 RVA: 0x000248B4 File Offset: 0x00022AB4
				public unsafe int data1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_data1);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_data1)) = value;
					}
				}

				// Token: 0x17000271 RID: 625
				// (get) Token: 0x0600077B RID: 1915 RVA: 0x000248D8 File Offset: 0x00022AD8
				// (set) Token: 0x0600077C RID: 1916 RVA: 0x0002490C File Offset: 0x00022B0C
				public unsafe MidiEvent midiEvent
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_midiEvent);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_midiEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000272 RID: 626
				// (get) Token: 0x0600077D RID: 1917 RVA: 0x00024934 File Offset: 0x00022B34
				// (set) Token: 0x0600077E RID: 1918 RVA: 0x00024968 File Offset: 0x00022B68
				public unsafe MetaEvent metaEvent
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_metaEvent);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaEvent>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Events.NativeFieldInfoPtr_metaEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400055C RID: 1372
				private static readonly IntPtr NativeFieldInfoPtr_command;

				// Token: 0x0400055D RID: 1373
				private static readonly IntPtr NativeFieldInfoPtr_data1;

				// Token: 0x0400055E RID: 1374
				private static readonly IntPtr NativeFieldInfoPtr_midiEvent;

				// Token: 0x0400055F RID: 1375
				private static readonly IntPtr NativeFieldInfoPtr_metaEvent;

				// Token: 0x04000560 RID: 1376
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}

			// Token: 0x0200003B RID: 59
			public class Lyrics : global::Il2CppSystem.Object
			{
				// Token: 0x0600077F RID: 1919 RVA: 0x00024990 File Offset: 0x00022B90
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 945608, RefRangeEnd = 945612, XrefRangeStart = 945594, XrefRangeEnd = 945608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void ResetForPlaying()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeMethodInfoPtr_ResetForPlaying_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000780 RID: 1920 RVA: 0x000249D4 File Offset: 0x00022BD4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945612, XrefRangeEnd = 945635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void ResetForLoading()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeMethodInfoPtr_ResetForLoading_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000781 RID: 1921 RVA: 0x00024A18 File Offset: 0x00022C18
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945635, XrefRangeEnd = 945658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Lyrics()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000782 RID: 1922 RVA: 0x00024A64 File Offset: 0x00022C64
				// Note: this type is marked as 'beforefieldinit'.
				static Lyrics()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "Lyrics");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_lyricTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "lyricTrack");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "wordPos");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordOffsetPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "wordOffsetPos");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_words = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "words");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "wordTimeOffset");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordTimeFinishedOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "wordTimeFinishedOffset");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceSentences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "forceSentences");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceSentenceNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "forceSentenceNewLine");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceCommaNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "forceCommaNewLine");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_sentencePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "sentencePos");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_sentences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "sentences");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_senteceTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "senteceTimeOffset");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_versePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "versePos");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_verses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "verses");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_versetTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, "versetTimeOffset");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeMethodInfoPtr_ResetForPlaying_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, 100664158);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeMethodInfoPtr_ResetForLoading_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, 100664159);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics>.NativeClassPtr, 100664160);
				}

				// Token: 0x06000783 RID: 1923 RVA: 0x000024BB File Offset: 0x000006BB
				public Lyrics(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000273 RID: 627
				// (get) Token: 0x06000784 RID: 1924 RVA: 0x00024BF8 File Offset: 0x00022DF8
				// (set) Token: 0x06000785 RID: 1925 RVA: 0x00024C20 File Offset: 0x00022E20
				public unsafe int lyricTrack
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_lyricTrack);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_lyricTrack)) = value;
					}
				}

				// Token: 0x17000274 RID: 628
				// (get) Token: 0x06000786 RID: 1926 RVA: 0x00024C44 File Offset: 0x00022E44
				// (set) Token: 0x06000787 RID: 1927 RVA: 0x00024C6C File Offset: 0x00022E6C
				public unsafe int wordPos
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordPos);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordPos)) = value;
					}
				}

				// Token: 0x17000275 RID: 629
				// (get) Token: 0x06000788 RID: 1928 RVA: 0x00024C90 File Offset: 0x00022E90
				// (set) Token: 0x06000789 RID: 1929 RVA: 0x00024CB8 File Offset: 0x00022EB8
				public unsafe int wordOffsetPos
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordOffsetPos);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordOffsetPos)) = value;
					}
				}

				// Token: 0x17000276 RID: 630
				// (get) Token: 0x0600078A RID: 1930 RVA: 0x00024CDC File Offset: 0x00022EDC
				// (set) Token: 0x0600078B RID: 1931 RVA: 0x00024D10 File Offset: 0x00022F10
				public unsafe List<MidiSeqKaraokeThreadedScript.WordText> words
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_words);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraokeThreadedScript.WordText>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_words), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000277 RID: 631
				// (get) Token: 0x0600078C RID: 1932 RVA: 0x00024D38 File Offset: 0x00022F38
				// (set) Token: 0x0600078D RID: 1933 RVA: 0x00024D60 File Offset: 0x00022F60
				public unsafe float wordTimeOffset
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordTimeOffset);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordTimeOffset)) = value;
					}
				}

				// Token: 0x17000278 RID: 632
				// (get) Token: 0x0600078E RID: 1934 RVA: 0x00024D84 File Offset: 0x00022F84
				// (set) Token: 0x0600078F RID: 1935 RVA: 0x00024DAC File Offset: 0x00022FAC
				public unsafe float wordTimeFinishedOffset
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordTimeFinishedOffset);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_wordTimeFinishedOffset)) = value;
					}
				}

				// Token: 0x17000279 RID: 633
				// (get) Token: 0x06000790 RID: 1936 RVA: 0x00024DD0 File Offset: 0x00022FD0
				// (set) Token: 0x06000791 RID: 1937 RVA: 0x00024DF8 File Offset: 0x00022FF8
				public unsafe bool forceSentences
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceSentences);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceSentences)) = value;
					}
				}

				// Token: 0x1700027A RID: 634
				// (get) Token: 0x06000792 RID: 1938 RVA: 0x00024E1C File Offset: 0x0002301C
				// (set) Token: 0x06000793 RID: 1939 RVA: 0x00024E44 File Offset: 0x00023044
				public unsafe bool forceSentenceNewLine
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceSentenceNewLine);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceSentenceNewLine)) = value;
					}
				}

				// Token: 0x1700027B RID: 635
				// (get) Token: 0x06000794 RID: 1940 RVA: 0x00024E68 File Offset: 0x00023068
				// (set) Token: 0x06000795 RID: 1941 RVA: 0x00024E90 File Offset: 0x00023090
				public unsafe bool forceCommaNewLine
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceCommaNewLine);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_forceCommaNewLine)) = value;
					}
				}

				// Token: 0x1700027C RID: 636
				// (get) Token: 0x06000796 RID: 1942 RVA: 0x00024EB4 File Offset: 0x000230B4
				// (set) Token: 0x06000797 RID: 1943 RVA: 0x00024EDC File Offset: 0x000230DC
				public unsafe int sentencePos
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_sentencePos);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_sentencePos)) = value;
					}
				}

				// Token: 0x1700027D RID: 637
				// (get) Token: 0x06000798 RID: 1944 RVA: 0x00024F00 File Offset: 0x00023100
				// (set) Token: 0x06000799 RID: 1945 RVA: 0x00024F34 File Offset: 0x00023134
				public unsafe List<MidiSeqKaraokeThreadedScript.SentenceText> sentences
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_sentences);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraokeThreadedScript.SentenceText>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_sentences), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700027E RID: 638
				// (get) Token: 0x0600079A RID: 1946 RVA: 0x00024F5C File Offset: 0x0002315C
				// (set) Token: 0x0600079B RID: 1947 RVA: 0x00024F84 File Offset: 0x00023184
				public unsafe float senteceTimeOffset
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_senteceTimeOffset);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_senteceTimeOffset)) = value;
					}
				}

				// Token: 0x1700027F RID: 639
				// (get) Token: 0x0600079C RID: 1948 RVA: 0x00024FA8 File Offset: 0x000231A8
				// (set) Token: 0x0600079D RID: 1949 RVA: 0x00024FD0 File Offset: 0x000231D0
				public unsafe int versePos
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_versePos);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_versePos)) = value;
					}
				}

				// Token: 0x17000280 RID: 640
				// (get) Token: 0x0600079E RID: 1950 RVA: 0x00024FF4 File Offset: 0x000231F4
				// (set) Token: 0x0600079F RID: 1951 RVA: 0x00025028 File Offset: 0x00023228
				public unsafe List<MidiSeqKaraokeThreadedScript.MidiText> verses
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_verses);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraokeThreadedScript.MidiText>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_verses), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000281 RID: 641
				// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00025050 File Offset: 0x00023250
				// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00025078 File Offset: 0x00023278
				public unsafe float versetTimeOffset
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_versetTimeOffset);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Lyrics.NativeFieldInfoPtr_versetTimeOffset)) = value;
					}
				}

				// Token: 0x04000561 RID: 1377
				private static readonly IntPtr NativeFieldInfoPtr_lyricTrack;

				// Token: 0x04000562 RID: 1378
				private static readonly IntPtr NativeFieldInfoPtr_wordPos;

				// Token: 0x04000563 RID: 1379
				private static readonly IntPtr NativeFieldInfoPtr_wordOffsetPos;

				// Token: 0x04000564 RID: 1380
				private static readonly IntPtr NativeFieldInfoPtr_words;

				// Token: 0x04000565 RID: 1381
				private static readonly IntPtr NativeFieldInfoPtr_wordTimeOffset;

				// Token: 0x04000566 RID: 1382
				private static readonly IntPtr NativeFieldInfoPtr_wordTimeFinishedOffset;

				// Token: 0x04000567 RID: 1383
				private static readonly IntPtr NativeFieldInfoPtr_forceSentences;

				// Token: 0x04000568 RID: 1384
				private static readonly IntPtr NativeFieldInfoPtr_forceSentenceNewLine;

				// Token: 0x04000569 RID: 1385
				private static readonly IntPtr NativeFieldInfoPtr_forceCommaNewLine;

				// Token: 0x0400056A RID: 1386
				private static readonly IntPtr NativeFieldInfoPtr_sentencePos;

				// Token: 0x0400056B RID: 1387
				private static readonly IntPtr NativeFieldInfoPtr_sentences;

				// Token: 0x0400056C RID: 1388
				private static readonly IntPtr NativeFieldInfoPtr_senteceTimeOffset;

				// Token: 0x0400056D RID: 1389
				private static readonly IntPtr NativeFieldInfoPtr_versePos;

				// Token: 0x0400056E RID: 1390
				private static readonly IntPtr NativeFieldInfoPtr_verses;

				// Token: 0x0400056F RID: 1391
				private static readonly IntPtr NativeFieldInfoPtr_versetTimeOffset;

				// Token: 0x04000570 RID: 1392
				private static readonly IntPtr NativeMethodInfoPtr_ResetForPlaying_Public_Void_0;

				// Token: 0x04000571 RID: 1393
				private static readonly IntPtr NativeMethodInfoPtr_ResetForLoading_Public_Void_0;

				// Token: 0x04000572 RID: 1394
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}

			// Token: 0x0200003C RID: 60
			public class Midi : global::Il2CppSystem.Object
			{
				// Token: 0x060007A2 RID: 1954 RVA: 0x0002509C File Offset: 0x0002329C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945658, XrefRangeEnd = 945670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int GetTrackEventPosFromAbsoluteTicks(int aTrackIndex, double aAbsoluteTicks)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref aTrackIndex;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aAbsoluteTicks;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr_GetTrackEventPosFromAbsoluteTicks_Public_Int32_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007A3 RID: 1955 RVA: 0x00025114 File Offset: 0x00023314
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 945685, RefRangeEnd = 945688, XrefRangeStart = 945670, XrefRangeEnd = 945685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void ResetForPlaying()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr_ResetForPlaying_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007A4 RID: 1956 RVA: 0x00025158 File Offset: 0x00023358
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 945730, RefRangeEnd = 945731, XrefRangeStart = 945688, XrefRangeEnd = 945730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void ResetForLoading()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr_ResetForLoading_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007A5 RID: 1957 RVA: 0x0002519C File Offset: 0x0002339C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945731, XrefRangeEnd = 945759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Midi()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007A6 RID: 1958 RVA: 0x000251E8 File Offset: 0x000233E8
				// Note: this type is marked as 'beforefieldinit'.
				static Midi()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "Midi");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_midiFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "midiFile");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_forceTrackAsChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "forceTrackAsChannel");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_bars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "bars");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_keyMajorMinor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "keyMajorMinor");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_keySharpsFlats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "keySharpsFlats");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_timeSignatureNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "timeSignatureNumerator");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_timeSignatureDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "timeSignatureDenominator");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "PPQN");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_tempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "tempo");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "speed");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_semitone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "semitone");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_beat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "beat");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_beatCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "beatCount");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_bar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "bar");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_barTmp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "barTmp");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_barCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "barCount");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_pickupBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "pickupBar");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_pickUpBarOnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "pickUpBarOnRepeat");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_repeatBarSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "repeatBarSelection");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_startBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "startBar");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_endBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "endBar");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_tracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "tracks");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_eventPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "eventPos");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_endOfTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "endOfTrack");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_muteTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, "muteTrack");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr_GetTrackEventPosFromAbsoluteTicks_Public_Int32_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, 100664161);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr_ResetForPlaying_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, 100664162);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr_ResetForLoading_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, 100664163);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi>.NativeClassPtr, 100664164);
				}

				// Token: 0x060007A7 RID: 1959 RVA: 0x000024BB File Offset: 0x000006BB
				public Midi(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000282 RID: 642
				// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00025458 File Offset: 0x00023658
				// (set) Token: 0x060007A9 RID: 1961 RVA: 0x0002548C File Offset: 0x0002368C
				public unsafe MidiFile midiFile
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_midiFile);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFile>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_midiFile), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000283 RID: 643
				// (get) Token: 0x060007AA RID: 1962 RVA: 0x000254B4 File Offset: 0x000236B4
				// (set) Token: 0x060007AB RID: 1963 RVA: 0x000254DC File Offset: 0x000236DC
				public unsafe bool forceTrackAsChannel
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_forceTrackAsChannel);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_forceTrackAsChannel)) = value;
					}
				}

				// Token: 0x17000284 RID: 644
				// (get) Token: 0x060007AC RID: 1964 RVA: 0x00025500 File Offset: 0x00023700
				// (set) Token: 0x060007AD RID: 1965 RVA: 0x00025534 File Offset: 0x00023734
				public unsafe List<MidiSeqKaraokeThreadedScript.Bar> bars
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_bars);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraokeThreadedScript.Bar>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_bars), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000285 RID: 645
				// (get) Token: 0x060007AE RID: 1966 RVA: 0x0002555C File Offset: 0x0002375C
				// (set) Token: 0x060007AF RID: 1967 RVA: 0x00025584 File Offset: 0x00023784
				public unsafe int keyMajorMinor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_keyMajorMinor);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_keyMajorMinor)) = value;
					}
				}

				// Token: 0x17000286 RID: 646
				// (get) Token: 0x060007B0 RID: 1968 RVA: 0x000255A8 File Offset: 0x000237A8
				// (set) Token: 0x060007B1 RID: 1969 RVA: 0x000255D0 File Offset: 0x000237D0
				public unsafe int keySharpsFlats
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_keySharpsFlats);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_keySharpsFlats)) = value;
					}
				}

				// Token: 0x17000287 RID: 647
				// (get) Token: 0x060007B2 RID: 1970 RVA: 0x000255F4 File Offset: 0x000237F4
				// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0002561C File Offset: 0x0002381C
				public unsafe int timeSignatureNumerator
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_timeSignatureNumerator);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_timeSignatureNumerator)) = value;
					}
				}

				// Token: 0x17000288 RID: 648
				// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00025640 File Offset: 0x00023840
				// (set) Token: 0x060007B5 RID: 1973 RVA: 0x00025668 File Offset: 0x00023868
				public unsafe int timeSignatureDenominator
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_timeSignatureDenominator);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_timeSignatureDenominator)) = value;
					}
				}

				// Token: 0x17000289 RID: 649
				// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0002568C File Offset: 0x0002388C
				// (set) Token: 0x060007B7 RID: 1975 RVA: 0x000256B4 File Offset: 0x000238B4
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x1700028A RID: 650
				// (get) Token: 0x060007B8 RID: 1976 RVA: 0x000256D8 File Offset: 0x000238D8
				// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00025700 File Offset: 0x00023900
				public unsafe double tempo
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_tempo);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_tempo)) = value;
					}
				}

				// Token: 0x1700028B RID: 651
				// (get) Token: 0x060007BA RID: 1978 RVA: 0x00025724 File Offset: 0x00023924
				// (set) Token: 0x060007BB RID: 1979 RVA: 0x0002574C File Offset: 0x0002394C
				public unsafe double speed
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_speed);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_speed)) = value;
					}
				}

				// Token: 0x1700028C RID: 652
				// (get) Token: 0x060007BC RID: 1980 RVA: 0x00025770 File Offset: 0x00023970
				// (set) Token: 0x060007BD RID: 1981 RVA: 0x00025798 File Offset: 0x00023998
				public unsafe int semitone
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_semitone);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_semitone)) = value;
					}
				}

				// Token: 0x1700028D RID: 653
				// (get) Token: 0x060007BE RID: 1982 RVA: 0x000257BC File Offset: 0x000239BC
				// (set) Token: 0x060007BF RID: 1983 RVA: 0x000257E4 File Offset: 0x000239E4
				public unsafe int beat
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_beat);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_beat)) = value;
					}
				}

				// Token: 0x1700028E RID: 654
				// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00025808 File Offset: 0x00023A08
				// (set) Token: 0x060007C1 RID: 1985 RVA: 0x00025830 File Offset: 0x00023A30
				public unsafe int beatCount
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_beatCount);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_beatCount)) = value;
					}
				}

				// Token: 0x1700028F RID: 655
				// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00025854 File Offset: 0x00023A54
				// (set) Token: 0x060007C3 RID: 1987 RVA: 0x0002587C File Offset: 0x00023A7C
				public unsafe int bar
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_bar);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_bar)) = value;
					}
				}

				// Token: 0x17000290 RID: 656
				// (get) Token: 0x060007C4 RID: 1988 RVA: 0x000258A0 File Offset: 0x00023AA0
				// (set) Token: 0x060007C5 RID: 1989 RVA: 0x000258C8 File Offset: 0x00023AC8
				public unsafe int barTmp
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_barTmp);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_barTmp)) = value;
					}
				}

				// Token: 0x17000291 RID: 657
				// (get) Token: 0x060007C6 RID: 1990 RVA: 0x000258EC File Offset: 0x00023AEC
				// (set) Token: 0x060007C7 RID: 1991 RVA: 0x00025914 File Offset: 0x00023B14
				public unsafe int barCount
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_barCount);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_barCount)) = value;
					}
				}

				// Token: 0x17000292 RID: 658
				// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00025938 File Offset: 0x00023B38
				// (set) Token: 0x060007C9 RID: 1993 RVA: 0x00025960 File Offset: 0x00023B60
				public unsafe bool pickupBar
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_pickupBar);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_pickupBar)) = value;
					}
				}

				// Token: 0x17000293 RID: 659
				// (get) Token: 0x060007CA RID: 1994 RVA: 0x00025984 File Offset: 0x00023B84
				// (set) Token: 0x060007CB RID: 1995 RVA: 0x000259AC File Offset: 0x00023BAC
				public unsafe bool pickUpBarOnRepeat
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_pickUpBarOnRepeat);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_pickUpBarOnRepeat)) = value;
					}
				}

				// Token: 0x17000294 RID: 660
				// (get) Token: 0x060007CC RID: 1996 RVA: 0x000259D0 File Offset: 0x00023BD0
				// (set) Token: 0x060007CD RID: 1997 RVA: 0x000259F8 File Offset: 0x00023BF8
				public unsafe bool repeatBarSelection
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_repeatBarSelection);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_repeatBarSelection)) = value;
					}
				}

				// Token: 0x17000295 RID: 661
				// (get) Token: 0x060007CE RID: 1998 RVA: 0x00025A1C File Offset: 0x00023C1C
				// (set) Token: 0x060007CF RID: 1999 RVA: 0x00025A44 File Offset: 0x00023C44
				public unsafe int startBar
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_startBar);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_startBar)) = value;
					}
				}

				// Token: 0x17000296 RID: 662
				// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00025A68 File Offset: 0x00023C68
				// (set) Token: 0x060007D1 RID: 2001 RVA: 0x00025A90 File Offset: 0x00023C90
				public unsafe int endBar
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_endBar);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_endBar)) = value;
					}
				}

				// Token: 0x17000297 RID: 663
				// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00025AB4 File Offset: 0x00023CB4
				// (set) Token: 0x060007D3 RID: 2003 RVA: 0x00025AE8 File Offset: 0x00023CE8
				public unsafe List<IList<MidiEvent>> tracks
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_tracks);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IList<MidiEvent>>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_tracks), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000298 RID: 664
				// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00025B10 File Offset: 0x00023D10
				// (set) Token: 0x060007D5 RID: 2005 RVA: 0x00025B44 File Offset: 0x00023D44
				public unsafe Il2CppStructArray<int> eventPos
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_eventPos);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_eventPos), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000299 RID: 665
				// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00025B6C File Offset: 0x00023D6C
				// (set) Token: 0x060007D7 RID: 2007 RVA: 0x00025BA0 File Offset: 0x00023DA0
				public unsafe Il2CppStructArray<bool> endOfTrack
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_endOfTrack);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_endOfTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700029A RID: 666
				// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00025BC8 File Offset: 0x00023DC8
				// (set) Token: 0x060007D9 RID: 2009 RVA: 0x00025BFC File Offset: 0x00023DFC
				public unsafe Il2CppStructArray<bool> muteTrack
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_muteTrack);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Midi.NativeFieldInfoPtr_muteTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000573 RID: 1395
				private static readonly IntPtr NativeFieldInfoPtr_midiFile;

				// Token: 0x04000574 RID: 1396
				private static readonly IntPtr NativeFieldInfoPtr_forceTrackAsChannel;

				// Token: 0x04000575 RID: 1397
				private static readonly IntPtr NativeFieldInfoPtr_bars;

				// Token: 0x04000576 RID: 1398
				private static readonly IntPtr NativeFieldInfoPtr_keyMajorMinor;

				// Token: 0x04000577 RID: 1399
				private static readonly IntPtr NativeFieldInfoPtr_keySharpsFlats;

				// Token: 0x04000578 RID: 1400
				private static readonly IntPtr NativeFieldInfoPtr_timeSignatureNumerator;

				// Token: 0x04000579 RID: 1401
				private static readonly IntPtr NativeFieldInfoPtr_timeSignatureDenominator;

				// Token: 0x0400057A RID: 1402
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x0400057B RID: 1403
				private static readonly IntPtr NativeFieldInfoPtr_tempo;

				// Token: 0x0400057C RID: 1404
				private static readonly IntPtr NativeFieldInfoPtr_speed;

				// Token: 0x0400057D RID: 1405
				private static readonly IntPtr NativeFieldInfoPtr_semitone;

				// Token: 0x0400057E RID: 1406
				private static readonly IntPtr NativeFieldInfoPtr_beat;

				// Token: 0x0400057F RID: 1407
				private static readonly IntPtr NativeFieldInfoPtr_beatCount;

				// Token: 0x04000580 RID: 1408
				private static readonly IntPtr NativeFieldInfoPtr_bar;

				// Token: 0x04000581 RID: 1409
				private static readonly IntPtr NativeFieldInfoPtr_barTmp;

				// Token: 0x04000582 RID: 1410
				private static readonly IntPtr NativeFieldInfoPtr_barCount;

				// Token: 0x04000583 RID: 1411
				private static readonly IntPtr NativeFieldInfoPtr_pickupBar;

				// Token: 0x04000584 RID: 1412
				private static readonly IntPtr NativeFieldInfoPtr_pickUpBarOnRepeat;

				// Token: 0x04000585 RID: 1413
				private static readonly IntPtr NativeFieldInfoPtr_repeatBarSelection;

				// Token: 0x04000586 RID: 1414
				private static readonly IntPtr NativeFieldInfoPtr_startBar;

				// Token: 0x04000587 RID: 1415
				private static readonly IntPtr NativeFieldInfoPtr_endBar;

				// Token: 0x04000588 RID: 1416
				private static readonly IntPtr NativeFieldInfoPtr_tracks;

				// Token: 0x04000589 RID: 1417
				private static readonly IntPtr NativeFieldInfoPtr_eventPos;

				// Token: 0x0400058A RID: 1418
				private static readonly IntPtr NativeFieldInfoPtr_endOfTrack;

				// Token: 0x0400058B RID: 1419
				private static readonly IntPtr NativeFieldInfoPtr_muteTrack;

				// Token: 0x0400058C RID: 1420
				private static readonly IntPtr NativeMethodInfoPtr_GetTrackEventPosFromAbsoluteTicks_Public_Int32_Int32_Double_0;

				// Token: 0x0400058D RID: 1421
				private static readonly IntPtr NativeMethodInfoPtr_ResetForPlaying_Public_Void_0;

				// Token: 0x0400058E RID: 1422
				private static readonly IntPtr NativeMethodInfoPtr_ResetForLoading_Public_Void_0;

				// Token: 0x0400058F RID: 1423
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}

			// Token: 0x0200003D RID: 61
			public class PickupBar : global::Il2CppSystem.Object
			{
				// Token: 0x060007DA RID: 2010 RVA: 0x00025C24 File Offset: 0x00023E24
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945759, XrefRangeEnd = 945760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void Start(double beatTime, int timeSignatureNumerator)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref beatTime;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeSignatureNumerator;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeMethodInfoPtr_Start_Public_Void_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007DB RID: 2011 RVA: 0x00025C8C File Offset: 0x00023E8C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945760, XrefRangeEnd = 945761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PickupBar()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007DC RID: 2012 RVA: 0x00025CD8 File Offset: 0x00023ED8
				// Note: this type is marked as 'beforefieldinit'.
				static PickupBar()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "PickupBar");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_timeSignatureNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr, "timeSignatureNumerator");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_beatTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr, "beatTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_lastDspTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr, "lastDspTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr, "time");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_counter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr, "counter");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeMethodInfoPtr_Start_Public_Void_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr, 100664165);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar>.NativeClassPtr, 100664166);
				}

				// Token: 0x060007DD RID: 2013 RVA: 0x000024BB File Offset: 0x000006BB
				public PickupBar(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700029B RID: 667
				// (get) Token: 0x060007DE RID: 2014 RVA: 0x00025D90 File Offset: 0x00023F90
				// (set) Token: 0x060007DF RID: 2015 RVA: 0x00025DB8 File Offset: 0x00023FB8
				public unsafe int timeSignatureNumerator
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_timeSignatureNumerator);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_timeSignatureNumerator)) = value;
					}
				}

				// Token: 0x1700029C RID: 668
				// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00025DDC File Offset: 0x00023FDC
				// (set) Token: 0x060007E1 RID: 2017 RVA: 0x00025E04 File Offset: 0x00024004
				public unsafe double beatTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_beatTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_beatTime)) = value;
					}
				}

				// Token: 0x1700029D RID: 669
				// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00025E28 File Offset: 0x00024028
				// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00025E50 File Offset: 0x00024050
				public unsafe double lastDspTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_lastDspTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_lastDspTime)) = value;
					}
				}

				// Token: 0x1700029E RID: 670
				// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00025E74 File Offset: 0x00024074
				// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00025E9C File Offset: 0x0002409C
				public unsafe double time
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_time);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_time)) = value;
					}
				}

				// Token: 0x1700029F RID: 671
				// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00025EC0 File Offset: 0x000240C0
				// (set) Token: 0x060007E7 RID: 2023 RVA: 0x00025EE8 File Offset: 0x000240E8
				public unsafe int counter
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_counter);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.PickupBar.NativeFieldInfoPtr_counter)) = value;
					}
				}

				// Token: 0x04000590 RID: 1424
				private static readonly IntPtr NativeFieldInfoPtr_timeSignatureNumerator;

				// Token: 0x04000591 RID: 1425
				private static readonly IntPtr NativeFieldInfoPtr_beatTime;

				// Token: 0x04000592 RID: 1426
				private static readonly IntPtr NativeFieldInfoPtr_lastDspTime;

				// Token: 0x04000593 RID: 1427
				private static readonly IntPtr NativeFieldInfoPtr_time;

				// Token: 0x04000594 RID: 1428
				private static readonly IntPtr NativeFieldInfoPtr_counter;

				// Token: 0x04000595 RID: 1429
				private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_Double_Int32_0;

				// Token: 0x04000596 RID: 1430
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}

			// Token: 0x0200003E RID: 62
			public class Time : global::Il2CppSystem.Object
			{
				// Token: 0x060007E8 RID: 2024 RVA: 0x00025F0C File Offset: 0x0002410C
				[CallerCount(0)]
				public unsafe void ResetForPlaying()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeMethodInfoPtr_ResetForPlaying_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007E9 RID: 2025 RVA: 0x00025F50 File Offset: 0x00024150
				[CallerCount(0)]
				public unsafe void ResetForLoading()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeMethodInfoPtr_ResetForLoading_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007EA RID: 2026 RVA: 0x00025F94 File Offset: 0x00024194
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945761, XrefRangeEnd = 945762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Time()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007EB RID: 2027 RVA: 0x00025FE0 File Offset: 0x000241E0
				// Note: this type is marked as 'beforefieldinit'.
				static Time()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "Time");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "time");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "ticks");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_totalTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "totalTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "deltaTimeResolution");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "deltaTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_periodResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "periodResolution");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "deltaTicks");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeIterator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "deltaTimeIterator");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_fractionalTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "fractionalTicks");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "lastTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_dspTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "dspTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDspTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "lastDspTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDeltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "lastDeltaTime");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDeltaTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "lastDeltaTicks");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "deltaTimeNumerator");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeRest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, "deltaTimeRest");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeMethodInfoPtr_ResetForPlaying_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, 100664167);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeMethodInfoPtr_ResetForLoading_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, 100664168);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time>.NativeClassPtr, 100664169);
				}

				// Token: 0x060007EC RID: 2028 RVA: 0x000024BB File Offset: 0x000006BB
				public Time(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002A0 RID: 672
				// (get) Token: 0x060007ED RID: 2029 RVA: 0x00026188 File Offset: 0x00024388
				// (set) Token: 0x060007EE RID: 2030 RVA: 0x000261B0 File Offset: 0x000243B0
				public unsafe double time
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_time);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_time)) = value;
					}
				}

				// Token: 0x170002A1 RID: 673
				// (get) Token: 0x060007EF RID: 2031 RVA: 0x000261D4 File Offset: 0x000243D4
				// (set) Token: 0x060007F0 RID: 2032 RVA: 0x000261FC File Offset: 0x000243FC
				public unsafe double ticks
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_ticks);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_ticks)) = value;
					}
				}

				// Token: 0x170002A2 RID: 674
				// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00026220 File Offset: 0x00024420
				// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00026248 File Offset: 0x00024448
				public unsafe double totalTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_totalTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_totalTime)) = value;
					}
				}

				// Token: 0x170002A3 RID: 675
				// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0002626C File Offset: 0x0002446C
				// (set) Token: 0x060007F4 RID: 2036 RVA: 0x00026294 File Offset: 0x00024494
				public unsafe double deltaTimeResolution
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeResolution);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeResolution)) = value;
					}
				}

				// Token: 0x170002A4 RID: 676
				// (get) Token: 0x060007F5 RID: 2037 RVA: 0x000262B8 File Offset: 0x000244B8
				// (set) Token: 0x060007F6 RID: 2038 RVA: 0x000262E0 File Offset: 0x000244E0
				public unsafe double deltaTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTime)) = value;
					}
				}

				// Token: 0x170002A5 RID: 677
				// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00026304 File Offset: 0x00024504
				// (set) Token: 0x060007F8 RID: 2040 RVA: 0x0002632C File Offset: 0x0002452C
				public unsafe double periodResolution
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_periodResolution);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_periodResolution)) = value;
					}
				}

				// Token: 0x170002A6 RID: 678
				// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00026350 File Offset: 0x00024550
				// (set) Token: 0x060007FA RID: 2042 RVA: 0x00026378 File Offset: 0x00024578
				public unsafe double deltaTicks
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTicks);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTicks)) = value;
					}
				}

				// Token: 0x170002A7 RID: 679
				// (get) Token: 0x060007FB RID: 2043 RVA: 0x0002639C File Offset: 0x0002459C
				// (set) Token: 0x060007FC RID: 2044 RVA: 0x000263C4 File Offset: 0x000245C4
				public unsafe int deltaTimeIterator
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeIterator);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeIterator)) = value;
					}
				}

				// Token: 0x170002A8 RID: 680
				// (get) Token: 0x060007FD RID: 2045 RVA: 0x000263E8 File Offset: 0x000245E8
				// (set) Token: 0x060007FE RID: 2046 RVA: 0x00026410 File Offset: 0x00024610
				public unsafe double fractionalTicks
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_fractionalTicks);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_fractionalTicks)) = value;
					}
				}

				// Token: 0x170002A9 RID: 681
				// (get) Token: 0x060007FF RID: 2047 RVA: 0x00026434 File Offset: 0x00024634
				// (set) Token: 0x06000800 RID: 2048 RVA: 0x0002645C File Offset: 0x0002465C
				public unsafe double lastTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastTime)) = value;
					}
				}

				// Token: 0x170002AA RID: 682
				// (get) Token: 0x06000801 RID: 2049 RVA: 0x00026480 File Offset: 0x00024680
				// (set) Token: 0x06000802 RID: 2050 RVA: 0x000264A8 File Offset: 0x000246A8
				public unsafe double dspTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_dspTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_dspTime)) = value;
					}
				}

				// Token: 0x170002AB RID: 683
				// (get) Token: 0x06000803 RID: 2051 RVA: 0x000264CC File Offset: 0x000246CC
				// (set) Token: 0x06000804 RID: 2052 RVA: 0x000264F4 File Offset: 0x000246F4
				public unsafe double lastDspTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDspTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDspTime)) = value;
					}
				}

				// Token: 0x170002AC RID: 684
				// (get) Token: 0x06000805 RID: 2053 RVA: 0x00026518 File Offset: 0x00024718
				// (set) Token: 0x06000806 RID: 2054 RVA: 0x00026540 File Offset: 0x00024740
				public unsafe double lastDeltaTime
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDeltaTime);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDeltaTime)) = value;
					}
				}

				// Token: 0x170002AD RID: 685
				// (get) Token: 0x06000807 RID: 2055 RVA: 0x00026564 File Offset: 0x00024764
				// (set) Token: 0x06000808 RID: 2056 RVA: 0x0002658C File Offset: 0x0002478C
				public unsafe double lastDeltaTicks
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDeltaTicks);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_lastDeltaTicks)) = value;
					}
				}

				// Token: 0x170002AE RID: 686
				// (get) Token: 0x06000809 RID: 2057 RVA: 0x000265B0 File Offset: 0x000247B0
				// (set) Token: 0x0600080A RID: 2058 RVA: 0x000265D8 File Offset: 0x000247D8
				public unsafe double deltaTimeNumerator
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeNumerator);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeNumerator)) = value;
					}
				}

				// Token: 0x170002AF RID: 687
				// (get) Token: 0x0600080B RID: 2059 RVA: 0x000265FC File Offset: 0x000247FC
				// (set) Token: 0x0600080C RID: 2060 RVA: 0x00026624 File Offset: 0x00024824
				public unsafe double deltaTimeRest
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeRest);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.Time.NativeFieldInfoPtr_deltaTimeRest)) = value;
					}
				}

				// Token: 0x04000597 RID: 1431
				private static readonly IntPtr NativeFieldInfoPtr_time;

				// Token: 0x04000598 RID: 1432
				private static readonly IntPtr NativeFieldInfoPtr_ticks;

				// Token: 0x04000599 RID: 1433
				private static readonly IntPtr NativeFieldInfoPtr_totalTime;

				// Token: 0x0400059A RID: 1434
				private static readonly IntPtr NativeFieldInfoPtr_deltaTimeResolution;

				// Token: 0x0400059B RID: 1435
				private static readonly IntPtr NativeFieldInfoPtr_deltaTime;

				// Token: 0x0400059C RID: 1436
				private static readonly IntPtr NativeFieldInfoPtr_periodResolution;

				// Token: 0x0400059D RID: 1437
				private static readonly IntPtr NativeFieldInfoPtr_deltaTicks;

				// Token: 0x0400059E RID: 1438
				private static readonly IntPtr NativeFieldInfoPtr_deltaTimeIterator;

				// Token: 0x0400059F RID: 1439
				private static readonly IntPtr NativeFieldInfoPtr_fractionalTicks;

				// Token: 0x040005A0 RID: 1440
				private static readonly IntPtr NativeFieldInfoPtr_lastTime;

				// Token: 0x040005A1 RID: 1441
				private static readonly IntPtr NativeFieldInfoPtr_dspTime;

				// Token: 0x040005A2 RID: 1442
				private static readonly IntPtr NativeFieldInfoPtr_lastDspTime;

				// Token: 0x040005A3 RID: 1443
				private static readonly IntPtr NativeFieldInfoPtr_lastDeltaTime;

				// Token: 0x040005A4 RID: 1444
				private static readonly IntPtr NativeFieldInfoPtr_lastDeltaTicks;

				// Token: 0x040005A5 RID: 1445
				private static readonly IntPtr NativeFieldInfoPtr_deltaTimeNumerator;

				// Token: 0x040005A6 RID: 1446
				private static readonly IntPtr NativeFieldInfoPtr_deltaTimeRest;

				// Token: 0x040005A7 RID: 1447
				private static readonly IntPtr NativeMethodInfoPtr_ResetForPlaying_Public_Void_0;

				// Token: 0x040005A8 RID: 1448
				private static readonly IntPtr NativeMethodInfoPtr_ResetForLoading_Public_Void_0;

				// Token: 0x040005A9 RID: 1449
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}

			// Token: 0x0200003F RID: 63
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique : global::Il2CppSystem.Object
			{
				// Token: 0x0600080D RID: 2061 RVA: 0x00026648 File Offset: 0x00024848
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600080E RID: 2062 RVA: 0x00026694 File Offset: 0x00024894
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945762, XrefRangeEnd = 945764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool _Init_b__25_0(MidiEvent e)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__Init_b__25_0_Internal_Boolean_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0600080F RID: 2063 RVA: 0x000266FC File Offset: 0x000248FC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945764, XrefRangeEnd = 945767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnMidiLoaded_b__62_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnMidiLoaded_b__62_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000810 RID: 2064 RVA: 0x00026740 File Offset: 0x00024940
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945767, XrefRangeEnd = 945770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnFinished_b__63_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnFinished_b__63_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000811 RID: 2065 RVA: 0x00026784 File Offset: 0x00024984
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945770, XrefRangeEnd = 945773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnPlay_b__64_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnPlay_b__64_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000812 RID: 2066 RVA: 0x000267C8 File Offset: 0x000249C8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945773, XrefRangeEnd = 945776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnContinue_b__65_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnContinue_b__65_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000813 RID: 2067 RVA: 0x0002680C File Offset: 0x00024A0C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945776, XrefRangeEnd = 945779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnStop_b__66_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnStop_b__66_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000814 RID: 2068 RVA: 0x00026850 File Offset: 0x00024A50
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945779, XrefRangeEnd = 945782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnPause_b__67_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnPause_b__67_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000815 RID: 2069 RVA: 0x00026894 File Offset: 0x00024A94
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945782, XrefRangeEnd = 945785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnWordFinished_b__69_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnWordFinished_b__69_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000816 RID: 2070 RVA: 0x000268D8 File Offset: 0x00024AD8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945785, XrefRangeEnd = 945788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnWordOffsetFinished_b__71_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnWordOffsetFinished_b__71_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000817 RID: 2071 RVA: 0x0002691C File Offset: 0x00024B1C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945788, XrefRangeEnd = 945791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnPickupBarEnd_b__77_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnPickupBarEnd_b__77_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000818 RID: 2072 RVA: 0x00026960 File Offset: 0x00024B60
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945791, XrefRangeEnd = 945795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _PlayMusic_b__81_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PlayMusic_b__81_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000819 RID: 2073 RVA: 0x000269A4 File Offset: 0x00024BA4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945795, XrefRangeEnd = 945799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _PlayVocals_b__82_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PlayVocals_b__82_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600081A RID: 2074 RVA: 0x000269E8 File Offset: 0x00024BE8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945799, XrefRangeEnd = 945803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _PauseMusic_b__83_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PauseMusic_b__83_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600081B RID: 2075 RVA: 0x00026A2C File Offset: 0x00024C2C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945803, XrefRangeEnd = 945807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _PauseVocals_b__84_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PauseVocals_b__84_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600081C RID: 2076 RVA: 0x00026A70 File Offset: 0x00024C70
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__25_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__62_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__62_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__63_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__63_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__64_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__65_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__65_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__66_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__66_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__67_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__67_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__69_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__69_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__71_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__71_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__77_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__77_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__81_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__81_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__82_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__82_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__83_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__83_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__84_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, "<>9__84_0");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664171);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__Init_b__25_0_Internal_Boolean_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664172);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnMidiLoaded_b__62_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664173);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnFinished_b__63_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664174);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnPlay_b__64_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664175);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnContinue_b__65_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664176);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnStop_b__66_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664177);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnPause_b__67_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664178);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnWordFinished_b__69_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664179);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnWordOffsetFinished_b__71_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664180);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__OnPickupBarEnd_b__77_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664181);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PlayMusic_b__81_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664182);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PlayVocals_b__82_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664183);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PauseMusic_b__83_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664184);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeMethodInfoPtr__PauseVocals_b__84_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>.NativeClassPtr, 100664185);
				}

				// Token: 0x0600081D RID: 2077 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002B0 RID: 688
				// (get) Token: 0x0600081E RID: 2078 RVA: 0x00026CF4 File Offset: 0x00024EF4
				// (set) Token: 0x0600081F RID: 2079 RVA: 0x00026D1F File Offset: 0x00024F1F
				public unsafe static MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B1 RID: 689
				// (get) Token: 0x06000820 RID: 2080 RVA: 0x00026D34 File Offset: 0x00024F34
				// (set) Token: 0x06000821 RID: 2081 RVA: 0x00026D5F File Offset: 0x00024F5F
				public unsafe static Func<MidiEvent, bool> __9__25_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MidiEvent, bool>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B2 RID: 690
				// (get) Token: 0x06000822 RID: 2082 RVA: 0x00026D74 File Offset: 0x00024F74
				// (set) Token: 0x06000823 RID: 2083 RVA: 0x00026D9F File Offset: 0x00024F9F
				public unsafe static Action __9__62_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__62_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__62_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B3 RID: 691
				// (get) Token: 0x06000824 RID: 2084 RVA: 0x00026DB4 File Offset: 0x00024FB4
				// (set) Token: 0x06000825 RID: 2085 RVA: 0x00026DDF File Offset: 0x00024FDF
				public unsafe static Action __9__63_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__63_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__63_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B4 RID: 692
				// (get) Token: 0x06000826 RID: 2086 RVA: 0x00026DF4 File Offset: 0x00024FF4
				// (set) Token: 0x06000827 RID: 2087 RVA: 0x00026E1F File Offset: 0x0002501F
				public unsafe static Action __9__64_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__64_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__64_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B5 RID: 693
				// (get) Token: 0x06000828 RID: 2088 RVA: 0x00026E34 File Offset: 0x00025034
				// (set) Token: 0x06000829 RID: 2089 RVA: 0x00026E5F File Offset: 0x0002505F
				public unsafe static Action __9__65_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__65_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__65_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B6 RID: 694
				// (get) Token: 0x0600082A RID: 2090 RVA: 0x00026E74 File Offset: 0x00025074
				// (set) Token: 0x0600082B RID: 2091 RVA: 0x00026E9F File Offset: 0x0002509F
				public unsafe static Action __9__66_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__66_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__66_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B7 RID: 695
				// (get) Token: 0x0600082C RID: 2092 RVA: 0x00026EB4 File Offset: 0x000250B4
				// (set) Token: 0x0600082D RID: 2093 RVA: 0x00026EDF File Offset: 0x000250DF
				public unsafe static Action __9__67_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__67_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__67_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B8 RID: 696
				// (get) Token: 0x0600082E RID: 2094 RVA: 0x00026EF4 File Offset: 0x000250F4
				// (set) Token: 0x0600082F RID: 2095 RVA: 0x00026F1F File Offset: 0x0002511F
				public unsafe static Action __9__69_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__69_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__69_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002B9 RID: 697
				// (get) Token: 0x06000830 RID: 2096 RVA: 0x00026F34 File Offset: 0x00025134
				// (set) Token: 0x06000831 RID: 2097 RVA: 0x00026F5F File Offset: 0x0002515F
				public unsafe static Action __9__71_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__71_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__71_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002BA RID: 698
				// (get) Token: 0x06000832 RID: 2098 RVA: 0x00026F74 File Offset: 0x00025174
				// (set) Token: 0x06000833 RID: 2099 RVA: 0x00026F9F File Offset: 0x0002519F
				public unsafe static Action __9__77_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__77_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__77_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002BB RID: 699
				// (get) Token: 0x06000834 RID: 2100 RVA: 0x00026FB4 File Offset: 0x000251B4
				// (set) Token: 0x06000835 RID: 2101 RVA: 0x00026FDF File Offset: 0x000251DF
				public unsafe static Action __9__81_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__81_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__81_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002BC RID: 700
				// (get) Token: 0x06000836 RID: 2102 RVA: 0x00026FF4 File Offset: 0x000251F4
				// (set) Token: 0x06000837 RID: 2103 RVA: 0x0002701F File Offset: 0x0002521F
				public unsafe static Action __9__82_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__82_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__82_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002BD RID: 701
				// (get) Token: 0x06000838 RID: 2104 RVA: 0x00027034 File Offset: 0x00025234
				// (set) Token: 0x06000839 RID: 2105 RVA: 0x0002705F File Offset: 0x0002525F
				public unsafe static Action __9__83_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__83_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__83_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002BE RID: 702
				// (get) Token: 0x0600083A RID: 2106 RVA: 0x00027074 File Offset: 0x00025274
				// (set) Token: 0x0600083B RID: 2107 RVA: 0x0002709F File Offset: 0x0002529F
				public unsafe static Action __9__84_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__84_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedObFu2MiBoAcAcAcAcAcUnique.NativeFieldInfoPtr___9__84_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005AA RID: 1450
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040005AB RID: 1451
				private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

				// Token: 0x040005AC RID: 1452
				private static readonly IntPtr NativeFieldInfoPtr___9__62_0;

				// Token: 0x040005AD RID: 1453
				private static readonly IntPtr NativeFieldInfoPtr___9__63_0;

				// Token: 0x040005AE RID: 1454
				private static readonly IntPtr NativeFieldInfoPtr___9__64_0;

				// Token: 0x040005AF RID: 1455
				private static readonly IntPtr NativeFieldInfoPtr___9__65_0;

				// Token: 0x040005B0 RID: 1456
				private static readonly IntPtr NativeFieldInfoPtr___9__66_0;

				// Token: 0x040005B1 RID: 1457
				private static readonly IntPtr NativeFieldInfoPtr___9__67_0;

				// Token: 0x040005B2 RID: 1458
				private static readonly IntPtr NativeFieldInfoPtr___9__69_0;

				// Token: 0x040005B3 RID: 1459
				private static readonly IntPtr NativeFieldInfoPtr___9__71_0;

				// Token: 0x040005B4 RID: 1460
				private static readonly IntPtr NativeFieldInfoPtr___9__77_0;

				// Token: 0x040005B5 RID: 1461
				private static readonly IntPtr NativeFieldInfoPtr___9__81_0;

				// Token: 0x040005B6 RID: 1462
				private static readonly IntPtr NativeFieldInfoPtr___9__82_0;

				// Token: 0x040005B7 RID: 1463
				private static readonly IntPtr NativeFieldInfoPtr___9__83_0;

				// Token: 0x040005B8 RID: 1464
				private static readonly IntPtr NativeFieldInfoPtr___9__84_0;

				// Token: 0x040005B9 RID: 1465
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005BA RID: 1466
				private static readonly IntPtr NativeMethodInfoPtr__Init_b__25_0_Internal_Boolean_MidiEvent_0;

				// Token: 0x040005BB RID: 1467
				private static readonly IntPtr NativeMethodInfoPtr__OnMidiLoaded_b__62_0_Internal_Void_0;

				// Token: 0x040005BC RID: 1468
				private static readonly IntPtr NativeMethodInfoPtr__OnFinished_b__63_0_Internal_Void_0;

				// Token: 0x040005BD RID: 1469
				private static readonly IntPtr NativeMethodInfoPtr__OnPlay_b__64_0_Internal_Void_0;

				// Token: 0x040005BE RID: 1470
				private static readonly IntPtr NativeMethodInfoPtr__OnContinue_b__65_0_Internal_Void_0;

				// Token: 0x040005BF RID: 1471
				private static readonly IntPtr NativeMethodInfoPtr__OnStop_b__66_0_Internal_Void_0;

				// Token: 0x040005C0 RID: 1472
				private static readonly IntPtr NativeMethodInfoPtr__OnPause_b__67_0_Internal_Void_0;

				// Token: 0x040005C1 RID: 1473
				private static readonly IntPtr NativeMethodInfoPtr__OnWordFinished_b__69_0_Internal_Void_0;

				// Token: 0x040005C2 RID: 1474
				private static readonly IntPtr NativeMethodInfoPtr__OnWordOffsetFinished_b__71_0_Internal_Void_0;

				// Token: 0x040005C3 RID: 1475
				private static readonly IntPtr NativeMethodInfoPtr__OnPickupBarEnd_b__77_0_Internal_Void_0;

				// Token: 0x040005C4 RID: 1476
				private static readonly IntPtr NativeMethodInfoPtr__PlayMusic_b__81_0_Internal_Void_0;

				// Token: 0x040005C5 RID: 1477
				private static readonly IntPtr NativeMethodInfoPtr__PlayVocals_b__82_0_Internal_Void_0;

				// Token: 0x040005C6 RID: 1478
				private static readonly IntPtr NativeMethodInfoPtr__PauseMusic_b__83_0_Internal_Void_0;

				// Token: 0x040005C7 RID: 1479
				private static readonly IntPtr NativeMethodInfoPtr__PauseVocals_b__84_0_Internal_Void_0;
			}

			// Token: 0x02000040 RID: 64
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass61_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedBobUnique : global::Il2CppSystem.Object
			{
				// Token: 0x0600083C RID: 2108 RVA: 0x000270B4 File Offset: 0x000252B4
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedBobUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600083D RID: 2109 RVA: 0x00027100 File Offset: 0x00025300
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945807, XrefRangeEnd = 945810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnInitialized_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique.NativeMethodInfoPtr__OnInitialized_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600083E RID: 2110 RVA: 0x00027144 File Offset: 0x00025344
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedBobUnique()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass61_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique>.NativeClassPtr, "b");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique>.NativeClassPtr, 100664186);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique.NativeMethodInfoPtr__OnInitialized_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique>.NativeClassPtr, 100664187);
				}

				// Token: 0x0600083F RID: 2111 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedBobUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002BF RID: 703
				// (get) Token: 0x06000840 RID: 2112 RVA: 0x000271AC File Offset: 0x000253AC
				// (set) Token: 0x06000841 RID: 2113 RVA: 0x000271D4 File Offset: 0x000253D4
				public unsafe bool b
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique.NativeFieldInfoPtr_b);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedBobUnique.NativeFieldInfoPtr_b)) = value;
					}
				}

				// Token: 0x040005C8 RID: 1480
				private static readonly IntPtr NativeFieldInfoPtr_b;

				// Token: 0x040005C9 RID: 1481
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005CA RID: 1482
				private static readonly IntPtr NativeMethodInfoPtr__OnInitialized_b__0_Internal_Void_0;
			}

			// Token: 0x02000041 RID: 65
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass68_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedWowVoVo0 : global::Il2CppSystem.Object
			{
				// Token: 0x06000842 RID: 2114 RVA: 0x000271F8 File Offset: 0x000253F8
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedWowVoVo0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000843 RID: 2115 RVA: 0x00027244 File Offset: 0x00025444
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945810, XrefRangeEnd = 945813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnWord_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0.NativeMethodInfoPtr__OnWord_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000844 RID: 2116 RVA: 0x00027288 File Offset: 0x00025488
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedWowVoVo0()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass68_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0.NativeFieldInfoPtr_w = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0>.NativeClassPtr, "w");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0>.NativeClassPtr, 100664188);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0.NativeMethodInfoPtr__OnWord_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0>.NativeClassPtr, 100664189);
				}

				// Token: 0x06000845 RID: 2117 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedWowVoVo0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C0 RID: 704
				// (get) Token: 0x06000846 RID: 2118 RVA: 0x000272F0 File Offset: 0x000254F0
				// (set) Token: 0x06000847 RID: 2119 RVA: 0x00027324 File Offset: 0x00025524
				public unsafe MidiSeqKaraokeThreadedScript.WordText w
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0.NativeFieldInfoPtr_w);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.WordText>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo0.NativeFieldInfoPtr_w), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005CB RID: 1483
				private static readonly IntPtr NativeFieldInfoPtr_w;

				// Token: 0x040005CC RID: 1484
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005CD RID: 1485
				private static readonly IntPtr NativeMethodInfoPtr__OnWord_b__0_Internal_Void_0;
			}

			// Token: 0x02000042 RID: 66
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass70_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedWowVoVo1 : global::Il2CppSystem.Object
			{
				// Token: 0x06000848 RID: 2120 RVA: 0x0002734C File Offset: 0x0002554C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedWowVoVo1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000849 RID: 2121 RVA: 0x00027398 File Offset: 0x00025598
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945813, XrefRangeEnd = 945816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnWordOffset_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1.NativeMethodInfoPtr__OnWordOffset_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600084A RID: 2122 RVA: 0x000273DC File Offset: 0x000255DC
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedWowVoVo1()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass70_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1.NativeFieldInfoPtr_w = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1>.NativeClassPtr, "w");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1>.NativeClassPtr, 100664190);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1.NativeMethodInfoPtr__OnWordOffset_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1>.NativeClassPtr, 100664191);
				}

				// Token: 0x0600084B RID: 2123 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedWowVoVo1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C1 RID: 705
				// (get) Token: 0x0600084C RID: 2124 RVA: 0x00027444 File Offset: 0x00025644
				// (set) Token: 0x0600084D RID: 2125 RVA: 0x00027478 File Offset: 0x00025678
				public unsafe MidiSeqKaraokeThreadedScript.WordText w
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1.NativeFieldInfoPtr_w);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.WordText>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedWowVoVo1.NativeFieldInfoPtr_w), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005CE RID: 1486
				private static readonly IntPtr NativeFieldInfoPtr_w;

				// Token: 0x040005CF RID: 1487
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005D0 RID: 1488
				private static readonly IntPtr NativeMethodInfoPtr__OnWordOffset_b__0_Internal_Void_0;
			}

			// Token: 0x02000043 RID: 67
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass72_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedSesUnique : global::Il2CppSystem.Object
			{
				// Token: 0x0600084E RID: 2126 RVA: 0x000274A0 File Offset: 0x000256A0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedSesUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600084F RID: 2127 RVA: 0x000274EC File Offset: 0x000256EC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945816, XrefRangeEnd = 945819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnSentence_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique.NativeMethodInfoPtr__OnSentence_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000850 RID: 2128 RVA: 0x00027530 File Offset: 0x00025730
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedSesUnique()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass72_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique>.NativeClassPtr, "s");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique>.NativeClassPtr, 100664192);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique.NativeMethodInfoPtr__OnSentence_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique>.NativeClassPtr, 100664193);
				}

				// Token: 0x06000851 RID: 2129 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedSesUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C2 RID: 706
				// (get) Token: 0x06000852 RID: 2130 RVA: 0x00027598 File Offset: 0x00025798
				// (set) Token: 0x06000853 RID: 2131 RVA: 0x000275CC File Offset: 0x000257CC
				public unsafe MidiSeqKaraokeThreadedScript.SentenceText s
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique.NativeFieldInfoPtr_s);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.SentenceText>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedSesUnique.NativeFieldInfoPtr_s), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005D1 RID: 1489
				private static readonly IntPtr NativeFieldInfoPtr_s;

				// Token: 0x040005D2 RID: 1490
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005D3 RID: 1491
				private static readonly IntPtr NativeMethodInfoPtr__OnSentence_b__0_Internal_Void_0;
			}

			// Token: 0x02000044 RID: 68
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass73_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedMitUnique : global::Il2CppSystem.Object
			{
				// Token: 0x06000854 RID: 2132 RVA: 0x000275F4 File Offset: 0x000257F4
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedMitUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000855 RID: 2133 RVA: 0x00027640 File Offset: 0x00025840
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945819, XrefRangeEnd = 945822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnVerse_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique.NativeMethodInfoPtr__OnVerse_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000856 RID: 2134 RVA: 0x00027684 File Offset: 0x00025884
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedMitUnique()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass73_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique>.NativeClassPtr, "t");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique>.NativeClassPtr, 100664194);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique.NativeMethodInfoPtr__OnVerse_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique>.NativeClassPtr, 100664195);
				}

				// Token: 0x06000857 RID: 2135 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedMitUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C3 RID: 707
				// (get) Token: 0x06000858 RID: 2136 RVA: 0x000276EC File Offset: 0x000258EC
				// (set) Token: 0x06000859 RID: 2137 RVA: 0x00027720 File Offset: 0x00025920
				public unsafe MidiSeqKaraokeThreadedScript.MidiText t
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique.NativeFieldInfoPtr_t);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.MidiText>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedMitUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005D4 RID: 1492
				private static readonly IntPtr NativeFieldInfoPtr_t;

				// Token: 0x040005D5 RID: 1493
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005D6 RID: 1494
				private static readonly IntPtr NativeMethodInfoPtr__OnVerse_b__0_Internal_Void_0;
			}

			// Token: 0x02000045 RID: 69
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass74_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedInbVoVo0 : global::Il2CppSystem.Object
			{
				// Token: 0x0600085A RID: 2138 RVA: 0x00027748 File Offset: 0x00025948
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedInbVoVo0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600085B RID: 2139 RVA: 0x00027794 File Offset: 0x00025994
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945822, XrefRangeEnd = 945825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnRepeat_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0.NativeMethodInfoPtr__OnRepeat_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600085C RID: 2140 RVA: 0x000277D8 File Offset: 0x000259D8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedInbVoVo0()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass74_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0>.NativeClassPtr, "b");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0>.NativeClassPtr, 100664196);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0.NativeMethodInfoPtr__OnRepeat_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0>.NativeClassPtr, 100664197);
				}

				// Token: 0x0600085D RID: 2141 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedInbVoVo0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C4 RID: 708
				// (get) Token: 0x0600085E RID: 2142 RVA: 0x00027840 File Offset: 0x00025A40
				// (set) Token: 0x0600085F RID: 2143 RVA: 0x00027868 File Offset: 0x00025A68
				public unsafe int b
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0.NativeFieldInfoPtr_b);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo0.NativeFieldInfoPtr_b)) = value;
					}
				}

				// Token: 0x040005D7 RID: 1495
				private static readonly IntPtr NativeFieldInfoPtr_b;

				// Token: 0x040005D8 RID: 1496
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005D9 RID: 1497
				private static readonly IntPtr NativeMethodInfoPtr__OnRepeat_b__0_Internal_Void_0;
			}

			// Token: 0x02000046 RID: 70
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass75_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedInbVoVo1 : global::Il2CppSystem.Object
			{
				// Token: 0x06000860 RID: 2144 RVA: 0x0002788C File Offset: 0x00025A8C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedInbVoVo1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000861 RID: 2145 RVA: 0x000278D8 File Offset: 0x00025AD8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945825, XrefRangeEnd = 945828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnPickUpBar_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1.NativeMethodInfoPtr__OnPickUpBar_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000862 RID: 2146 RVA: 0x0002791C File Offset: 0x00025B1C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedInbVoVo1()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass75_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1>.NativeClassPtr, "b");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1>.NativeClassPtr, 100664198);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1.NativeMethodInfoPtr__OnPickUpBar_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1>.NativeClassPtr, 100664199);
				}

				// Token: 0x06000863 RID: 2147 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedInbVoVo1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C5 RID: 709
				// (get) Token: 0x06000864 RID: 2148 RVA: 0x00027984 File Offset: 0x00025B84
				// (set) Token: 0x06000865 RID: 2149 RVA: 0x000279AC File Offset: 0x00025BAC
				public unsafe int b
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1.NativeFieldInfoPtr_b);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo1.NativeFieldInfoPtr_b)) = value;
					}
				}

				// Token: 0x040005DA RID: 1498
				private static readonly IntPtr NativeFieldInfoPtr_b;

				// Token: 0x040005DB RID: 1499
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005DC RID: 1500
				private static readonly IntPtr NativeMethodInfoPtr__OnPickUpBar_b__0_Internal_Void_0;
			}

			// Token: 0x02000047 RID: 71
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass76_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedInbVoVo2 : global::Il2CppSystem.Object
			{
				// Token: 0x06000866 RID: 2150 RVA: 0x000279D0 File Offset: 0x00025BD0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedInbVoVo2()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000867 RID: 2151 RVA: 0x00027A1C File Offset: 0x00025C1C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945828, XrefRangeEnd = 945831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnPickupBarBegin_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2.NativeMethodInfoPtr__OnPickupBarBegin_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000868 RID: 2152 RVA: 0x00027A60 File Offset: 0x00025C60
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedInbVoVo2()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass76_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2>.NativeClassPtr, "b");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2>.NativeClassPtr, 100664200);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2.NativeMethodInfoPtr__OnPickupBarBegin_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2>.NativeClassPtr, 100664201);
				}

				// Token: 0x06000869 RID: 2153 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedInbVoVo2(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C6 RID: 710
				// (get) Token: 0x0600086A RID: 2154 RVA: 0x00027AC8 File Offset: 0x00025CC8
				// (set) Token: 0x0600086B RID: 2155 RVA: 0x00027AF0 File Offset: 0x00025CF0
				public unsafe int b
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2.NativeFieldInfoPtr_b);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedInbVoVo2.NativeFieldInfoPtr_b)) = value;
					}
				}

				// Token: 0x040005DD RID: 1501
				private static readonly IntPtr NativeFieldInfoPtr_b;

				// Token: 0x040005DE RID: 1502
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005DF RID: 1503
				private static readonly IntPtr NativeMethodInfoPtr__OnPickupBarBegin_b__0_Internal_Void_0;
			}

			// Token: 0x02000048 RID: 72
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass78_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDotVoVo0 : global::Il2CppSystem.Object
			{
				// Token: 0x0600086C RID: 2156 RVA: 0x00027B14 File Offset: 0x00025D14
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDotVoVo0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600086D RID: 2157 RVA: 0x00027B60 File Offset: 0x00025D60
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945831, XrefRangeEnd = 945834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnTempoChange_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0.NativeMethodInfoPtr__OnTempoChange_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600086E RID: 2158 RVA: 0x00027BA4 File Offset: 0x00025DA4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDotVoVo0()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass78_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0>.NativeClassPtr, "t");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0>.NativeClassPtr, 100664202);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0.NativeMethodInfoPtr__OnTempoChange_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0>.NativeClassPtr, 100664203);
				}

				// Token: 0x0600086F RID: 2159 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedDotVoVo0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C7 RID: 711
				// (get) Token: 0x06000870 RID: 2160 RVA: 0x00027C0C File Offset: 0x00025E0C
				// (set) Token: 0x06000871 RID: 2161 RVA: 0x00027C34 File Offset: 0x00025E34
				public unsafe double t
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0.NativeFieldInfoPtr_t);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo0.NativeFieldInfoPtr_t)) = value;
					}
				}

				// Token: 0x040005E0 RID: 1504
				private static readonly IntPtr NativeFieldInfoPtr_t;

				// Token: 0x040005E1 RID: 1505
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005E2 RID: 1506
				private static readonly IntPtr NativeMethodInfoPtr__OnTempoChange_b__0_Internal_Void_0;
			}

			// Token: 0x02000049 RID: 73
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass79_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDotVoVo1 : global::Il2CppSystem.Object
			{
				// Token: 0x06000872 RID: 2162 RVA: 0x00027C58 File Offset: 0x00025E58
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDotVoVo1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000873 RID: 2163 RVA: 0x00027CA4 File Offset: 0x00025EA4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945834, XrefRangeEnd = 945838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _SetMusicTime_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1.NativeMethodInfoPtr__SetMusicTime_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000874 RID: 2164 RVA: 0x00027CE8 File Offset: 0x00025EE8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDotVoVo1()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass79_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1>.NativeClassPtr, "t");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1>.NativeClassPtr, 100664204);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1.NativeMethodInfoPtr__SetMusicTime_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1>.NativeClassPtr, 100664205);
				}

				// Token: 0x06000875 RID: 2165 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedDotVoVo1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C8 RID: 712
				// (get) Token: 0x06000876 RID: 2166 RVA: 0x00027D50 File Offset: 0x00025F50
				// (set) Token: 0x06000877 RID: 2167 RVA: 0x00027D78 File Offset: 0x00025F78
				public unsafe double t
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1.NativeFieldInfoPtr_t);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo1.NativeFieldInfoPtr_t)) = value;
					}
				}

				// Token: 0x040005E3 RID: 1507
				private static readonly IntPtr NativeFieldInfoPtr_t;

				// Token: 0x040005E4 RID: 1508
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005E5 RID: 1509
				private static readonly IntPtr NativeMethodInfoPtr__SetMusicTime_b__0_Internal_Void_0;
			}

			// Token: 0x0200004A RID: 74
			[ObfuscatedName("MidiSeqKaraokeThreadedScript/ThreadedSequencer/SequencerThread/<>c__DisplayClass80_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDotVoVo2 : global::Il2CppSystem.Object
			{
				// Token: 0x06000878 RID: 2168 RVA: 0x00027D9C File Offset: 0x00025F9C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDotVoVo2()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000879 RID: 2169 RVA: 0x00027DE8 File Offset: 0x00025FE8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945838, XrefRangeEnd = 945880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _SetVocalsTime_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2.NativeMethodInfoPtr__SetVocalsTime_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600087A RID: 2170 RVA: 0x00027E2C File Offset: 0x0002602C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDotVoVo2()
				{
					Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread>.NativeClassPtr, "<>c__DisplayClass80_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2>.NativeClassPtr);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2>.NativeClassPtr, "t");
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2>.NativeClassPtr, 100664206);
					MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2.NativeMethodInfoPtr__SetVocalsTime_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2>.NativeClassPtr, 100664207);
				}

				// Token: 0x0600087B RID: 2171 RVA: 0x000024BB File Offset: 0x000006BB
				public ObjectCompilerGeneratedNPrivateSealedDotVoVo2(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C9 RID: 713
				// (get) Token: 0x0600087C RID: 2172 RVA: 0x00027E94 File Offset: 0x00026094
				// (set) Token: 0x0600087D RID: 2173 RVA: 0x00027EBC File Offset: 0x000260BC
				public unsafe double t
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2.NativeFieldInfoPtr_t);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.ThreadedSequencer.SequencerThread.ObjectCompilerGeneratedNPrivateSealedDotVoVo2.NativeFieldInfoPtr_t)) = value;
					}
				}

				// Token: 0x040005E6 RID: 1510
				private static readonly IntPtr NativeFieldInfoPtr_t;

				// Token: 0x040005E7 RID: 1511
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005E8 RID: 1512
				private static readonly IntPtr NativeMethodInfoPtr__SetVocalsTime_b__0_Internal_Void_0;
			}
		}

		// Token: 0x0200004B RID: 75
		public enum ThreadSignal
		{
			// Token: 0x040005EA RID: 1514
			None,
			// Token: 0x040005EB RID: 1515
			Init,
			// Token: 0x040005EC RID: 1516
			Play,
			// Token: 0x040005ED RID: 1517
			PlayWithPickupBar,
			// Token: 0x040005EE RID: 1518
			Stop,
			// Token: 0x040005EF RID: 1519
			Pause,
			// Token: 0x040005F0 RID: 1520
			Reset
		}
	}

	// Token: 0x0200004C RID: 76
	public class MidiText : global::Il2CppSystem.Object
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x00027EE0 File Offset: 0x000260E0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiText()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.MidiText.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00027F2C File Offset: 0x0002612C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiText()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "MidiText");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr);
			MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, "text");
			MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_absoluteStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, "absoluteStartTime");
			MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_absoluteEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, "absoluteEndTime");
			MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_deltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, "deltaTime");
			MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_finishFired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, "finishFired");
			MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_finishOffsetFired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, "finishOffsetFired");
			MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_commands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, "commands");
			MidiSeqKaraokeThreadedScript.MidiText.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.MidiText>.NativeClassPtr, 100664208);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiText(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00027FF8 File Offset: 0x000261F8
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00028021 File Offset: 0x00026221
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x00028048 File Offset: 0x00026248
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00028070 File Offset: 0x00026270
		public unsafe long absoluteStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_absoluteStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_absoluteStartTime)) = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00028094 File Offset: 0x00026294
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x000280BC File Offset: 0x000262BC
		public unsafe long absoluteEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_absoluteEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_absoluteEndTime)) = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x000280E0 File Offset: 0x000262E0
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x00028108 File Offset: 0x00026308
		public unsafe int deltaTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_deltaTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_deltaTime)) = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x0002812C File Offset: 0x0002632C
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x00028154 File Offset: 0x00026354
		public unsafe bool finishFired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_finishFired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_finishFired)) = value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00028178 File Offset: 0x00026378
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x000281A0 File Offset: 0x000263A0
		public unsafe bool finishOffsetFired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_finishOffsetFired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_finishOffsetFired)) = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x000281C4 File Offset: 0x000263C4
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x000281F8 File Offset: 0x000263F8
		public unsafe List<string> commands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_commands);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.MidiText.NativeFieldInfoPtr_commands), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeFieldInfoPtr_absoluteStartTime;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeFieldInfoPtr_absoluteEndTime;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeFieldInfoPtr_deltaTime;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeFieldInfoPtr_finishFired;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeFieldInfoPtr_finishOffsetFired;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeFieldInfoPtr_commands;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200004D RID: 77
	public class WordText : MidiSeqKaraokeThreadedScript.MidiText
	{
		// Token: 0x0600088F RID: 2191 RVA: 0x00028220 File Offset: 0x00026420
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WordText()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.WordText>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.WordText.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002826C File Offset: 0x0002646C
		// Note: this type is marked as 'beforefieldinit'.
		static WordText()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.WordText>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "WordText");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.WordText>.NativeClassPtr);
			MidiSeqKaraokeThreadedScript.WordText.NativeFieldInfoPtr_newSentence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.WordText>.NativeClassPtr, "newSentence");
			MidiSeqKaraokeThreadedScript.WordText.NativeFieldInfoPtr_newVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.WordText>.NativeClassPtr, "newVerse");
			MidiSeqKaraokeThreadedScript.WordText.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.WordText>.NativeClassPtr, 100664209);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x000282D3 File Offset: 0x000264D3
		public WordText(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x000282DC File Offset: 0x000264DC
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x00028304 File Offset: 0x00026504
		public unsafe bool newSentence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.WordText.NativeFieldInfoPtr_newSentence);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.WordText.NativeFieldInfoPtr_newSentence)) = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00028328 File Offset: 0x00026528
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00028350 File Offset: 0x00026550
		public unsafe bool newVerse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.WordText.NativeFieldInfoPtr_newVerse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.WordText.NativeFieldInfoPtr_newVerse)) = value;
			}
		}

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeFieldInfoPtr_newSentence;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeFieldInfoPtr_newVerse;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200004E RID: 78
	public class SentenceText : MidiSeqKaraokeThreadedScript.MidiText
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x00028374 File Offset: 0x00026574
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SentenceText()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.SentenceText>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.SentenceText.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x000283C0 File Offset: 0x000265C0
		// Note: this type is marked as 'beforefieldinit'.
		static SentenceText()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.SentenceText>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "SentenceText");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.SentenceText>.NativeClassPtr);
			MidiSeqKaraokeThreadedScript.SentenceText.NativeFieldInfoPtr_newVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.SentenceText>.NativeClassPtr, "newVerse");
			MidiSeqKaraokeThreadedScript.SentenceText.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.SentenceText>.NativeClassPtr, 100664210);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000282D3 File Offset: 0x000264D3
		public SentenceText(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x00028414 File Offset: 0x00026614
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x0002843C File Offset: 0x0002663C
		public unsafe bool newVerse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.SentenceText.NativeFieldInfoPtr_newVerse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.SentenceText.NativeFieldInfoPtr_newVerse)) = value;
			}
		}

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeFieldInfoPtr_newVerse;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200004F RID: 79
	public class Bar : global::Il2CppSystem.Object
	{
		// Token: 0x0600089B RID: 2203 RVA: 0x00028460 File Offset: 0x00026660
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Bar()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.Bar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x000284AC File Offset: 0x000266AC
		// Note: this type is marked as 'beforefieldinit'.
		static Bar()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "Bar");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr);
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "time");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "ticks");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "timeDuration");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_ticksDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "ticksDuration");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeSignatureNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "timeSignatureNumerator");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeSignatureDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "timeSignatureDenominator");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_majorMinor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "majorMinor");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_sharpsFlats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "sharpsFlats");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_tempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "tempo");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_eventPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "eventPos");
			MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_endOfTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, "endOfTrack");
			MidiSeqKaraokeThreadedScript.Bar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.Bar>.NativeClassPtr, 100664211);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x000024BB File Offset: 0x000006BB
		public Bar(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x000285C8 File Offset: 0x000267C8
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x000285F0 File Offset: 0x000267F0
		public unsafe double time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_time)) = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00028614 File Offset: 0x00026814
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0002863C File Offset: 0x0002683C
		public unsafe double ticks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_ticks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_ticks)) = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00028660 File Offset: 0x00026860
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x00028688 File Offset: 0x00026888
		public unsafe double timeDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeDuration)) = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x000286AC File Offset: 0x000268AC
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x000286D4 File Offset: 0x000268D4
		public unsafe double ticksDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_ticksDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_ticksDuration)) = value;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x000286F8 File Offset: 0x000268F8
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x00028720 File Offset: 0x00026920
		public unsafe int timeSignatureNumerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeSignatureNumerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeSignatureNumerator)) = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x00028744 File Offset: 0x00026944
		// (set) Token: 0x060008A9 RID: 2217 RVA: 0x0002876C File Offset: 0x0002696C
		public unsafe int timeSignatureDenominator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeSignatureDenominator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_timeSignatureDenominator)) = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x00028790 File Offset: 0x00026990
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x000287B8 File Offset: 0x000269B8
		public unsafe int majorMinor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_majorMinor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_majorMinor)) = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x000287DC File Offset: 0x000269DC
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x00028804 File Offset: 0x00026A04
		public unsafe int sharpsFlats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_sharpsFlats);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_sharpsFlats)) = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00028828 File Offset: 0x00026A28
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x00028850 File Offset: 0x00026A50
		public unsafe double tempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_tempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_tempo)) = value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00028874 File Offset: 0x00026A74
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x000288A8 File Offset: 0x00026AA8
		public unsafe Il2CppStructArray<int> eventPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_eventPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_eventPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x000288D0 File Offset: 0x00026AD0
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00028904 File Offset: 0x00026B04
		public unsafe Il2CppStructArray<bool> endOfTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_endOfTrack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript.Bar.NativeFieldInfoPtr_endOfTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeFieldInfoPtr_time;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeFieldInfoPtr_ticks;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeFieldInfoPtr_timeDuration;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeFieldInfoPtr_ticksDuration;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeFieldInfoPtr_timeSignatureNumerator;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeFieldInfoPtr_timeSignatureDenominator;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeFieldInfoPtr_majorMinor;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeFieldInfoPtr_sharpsFlats;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeFieldInfoPtr_tempo;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeFieldInfoPtr_eventPos;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeFieldInfoPtr_endOfTrack;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000050 RID: 80
	[ObfuscatedName("MidiSeqKaraokeThreadedScript/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060008B4 RID: 2228 RVA: 0x0002892C File Offset: 0x00026B2C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00028978 File Offset: 0x00026B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947187, XrefRangeEnd = 947191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _Start_b__82_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__82_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x000289C8 File Offset: 0x00026BC8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr);
			MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9");
			MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__82_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9__82_0");
			MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664213);
			MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__82_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664214);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x000024BB File Offset: 0x000006BB
		public ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00028A44 File Offset: 0x00026C44
		// (set) Token: 0x060008B9 RID: 2233 RVA: 0x00028A6F File Offset: 0x00026C6F
		public unsafe static MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00028A84 File Offset: 0x00026C84
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x00028AAF File Offset: 0x00026CAF
		public unsafe static Func<bool> __9__82_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__82_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeThreadedScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__82_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeFieldInfoPtr___9__82_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__82_0_Internal_Boolean_0;
	}

	// Token: 0x02000051 RID: 81
	[ObfuscatedName("MidiSeqKaraokeThreadedScript/<Start>d__82")]
	public sealed class _Start_d__82 : global::Il2CppSystem.Object
	{
		// Token: 0x060008BC RID: 2236 RVA: 0x00028AC4 File Offset: 0x00026CC4
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe _Start_d__82(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00028B24 File Offset: 0x00026D24
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00028B68 File Offset: 0x00026D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947191, XrefRangeEnd = 947234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00028BB8 File Offset: 0x00026DB8
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00028C10 File Offset: 0x00026E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947234, XrefRangeEnd = 947240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00028C54 File Offset: 0x00026E54
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00028CAC File Offset: 0x00026EAC
		// Note: this type is marked as 'beforefieldinit'.
		static _Start_d__82()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript>.NativeClassPtr, "<Start>d__82");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr);
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, "<>1__state");
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, "<>2__current");
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Public_MidiSeqKaraokeThreadedScript_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, "<>4__this");
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, 100664215);
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, 100664216);
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, 100664217);
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, 100664218);
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, 100664219);
			MidiSeqKaraokeThreadedScript._Start_d__82.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeThreadedScript._Start_d__82>.NativeClassPtr, 100664220);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000024BB File Offset: 0x000006BB
		public _Start_d__82(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x00028D8C File Offset: 0x00026F8C
		// (set) Token: 0x060008C5 RID: 2245 RVA: 0x00028DB4 File Offset: 0x00026FB4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00028DD8 File Offset: 0x00026FD8
		// (set) Token: 0x060008C7 RID: 2247 RVA: 0x00028E0C File Offset: 0x0002700C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00028E34 File Offset: 0x00027034
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x00028E68 File Offset: 0x00027068
		public unsafe MidiSeqKaraokeThreadedScript field_Public_MidiSeqKaraokeThreadedScript_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Public_MidiSeqKaraokeThreadedScript_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeThreadedScript>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeThreadedScript._Start_d__82.NativeFieldInfoPtr_field_Public_MidiSeqKaraokeThreadedScript_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSeqKaraokeThreadedScript_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
