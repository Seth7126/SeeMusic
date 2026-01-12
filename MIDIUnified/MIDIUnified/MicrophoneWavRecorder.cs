using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using UnityEngine;

// Token: 0x02000068 RID: 104
public class MicrophoneWavRecorder : MonoBehaviour
{
	// Token: 0x17000360 RID: 864
	// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00030434 File Offset: 0x0002E634
	// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00030484 File Offset: 0x0002E684
	public unsafe bool Recording
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr_get_Recording_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr_set_Recording_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x000304D8 File Offset: 0x0002E6D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949238, XrefRangeEnd = 949243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x0003051C File Offset: 0x0002E71C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949243, XrefRangeEnd = 949244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00030560 File Offset: 0x0002E760
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949244, XrefRangeEnd = 949245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x000305A4 File Offset: 0x0002E7A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949245, XrefRangeEnd = 949278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartRecording(string microphoneName = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(microphoneName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr_StartRecording_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x00030600 File Offset: 0x0002E800
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 949302, RefRangeEnd = 949304, XrefRangeStart = 949278, XrefRangeEnd = 949302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopRecording(string microphoneName = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(microphoneName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr_StopRecording_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x0003065C File Offset: 0x0002E85C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949304, XrefRangeEnd = 949309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MicrophoneWavRecorder()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MicrophoneWavRecorder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x000306A8 File Offset: 0x0002E8A8
	// Note: this type is marked as 'beforefieldinit'.
	static MicrophoneWavRecorder()
	{
		Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MicrophoneWavRecorder");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr);
		MicrophoneWavRecorder.NativeFieldInfoPtr_bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, "bufferSize");
		MicrophoneWavRecorder.NativeFieldInfoPtr_numBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, "numBuffers");
		MicrophoneWavRecorder.NativeFieldInfoPtr_outputSampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, "outputSampleRate");
		MicrophoneWavRecorder.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, "fileName");
		MicrophoneWavRecorder.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, "<Recording>k__BackingField");
		MicrophoneWavRecorder.NativeFieldInfoPtr_fileStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, "fileStream");
		MicrophoneWavRecorder.NativeFieldInfoPtr_audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, "audioSource");
		MicrophoneWavRecorder.NativeMethodInfoPtr_get_Recording_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664407);
		MicrophoneWavRecorder.NativeMethodInfoPtr_set_Recording_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664408);
		MicrophoneWavRecorder.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664409);
		MicrophoneWavRecorder.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664410);
		MicrophoneWavRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664411);
		MicrophoneWavRecorder.NativeMethodInfoPtr_StartRecording_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664412);
		MicrophoneWavRecorder.NativeMethodInfoPtr_StopRecording_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664413);
		MicrophoneWavRecorder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MicrophoneWavRecorder>.NativeClassPtr, 100664414);
	}

	// Token: 0x06000A80 RID: 2688 RVA: 0x00002160 File Offset: 0x00000360
	public MicrophoneWavRecorder(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00030804 File Offset: 0x0002EA04
	// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0003082C File Offset: 0x0002EA2C
	public unsafe int bufferSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_bufferSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_bufferSize)) = value;
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00030850 File Offset: 0x0002EA50
	// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00030878 File Offset: 0x0002EA78
	public unsafe int numBuffers
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_numBuffers);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_numBuffers)) = value;
		}
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x06000A85 RID: 2693 RVA: 0x0003089C File Offset: 0x0002EA9C
	// (set) Token: 0x06000A86 RID: 2694 RVA: 0x000308C4 File Offset: 0x0002EAC4
	public unsafe int outputSampleRate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_outputSampleRate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_outputSampleRate)) = value;
		}
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x06000A87 RID: 2695 RVA: 0x000308E8 File Offset: 0x0002EAE8
	// (set) Token: 0x06000A88 RID: 2696 RVA: 0x00030911 File Offset: 0x0002EB11
	public unsafe string fileName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_fileName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00030938 File Offset: 0x0002EB38
	// (set) Token: 0x06000A8A RID: 2698 RVA: 0x00030960 File Offset: 0x0002EB60
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00030984 File Offset: 0x0002EB84
	// (set) Token: 0x06000A8C RID: 2700 RVA: 0x000309B8 File Offset: 0x0002EBB8
	public unsafe FileStream fileStream
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_fileStream);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_fileStream), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700035F RID: 863
	// (get) Token: 0x06000A8D RID: 2701 RVA: 0x000309E0 File Offset: 0x0002EBE0
	// (set) Token: 0x06000A8E RID: 2702 RVA: 0x00030A14 File Offset: 0x0002EC14
	public unsafe AudioSource audioSource
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_audioSource);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MicrophoneWavRecorder.NativeFieldInfoPtr_audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000738 RID: 1848
	private static readonly IntPtr NativeFieldInfoPtr_bufferSize;

	// Token: 0x04000739 RID: 1849
	private static readonly IntPtr NativeFieldInfoPtr_numBuffers;

	// Token: 0x0400073A RID: 1850
	private static readonly IntPtr NativeFieldInfoPtr_outputSampleRate;

	// Token: 0x0400073B RID: 1851
	private static readonly IntPtr NativeFieldInfoPtr_fileName;

	// Token: 0x0400073C RID: 1852
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x0400073D RID: 1853
	private static readonly IntPtr NativeFieldInfoPtr_fileStream;

	// Token: 0x0400073E RID: 1854
	private static readonly IntPtr NativeFieldInfoPtr_audioSource;

	// Token: 0x0400073F RID: 1855
	private static readonly IntPtr NativeMethodInfoPtr_get_Recording_Public_get_Boolean_0;

	// Token: 0x04000740 RID: 1856
	private static readonly IntPtr NativeMethodInfoPtr_set_Recording_Private_set_Void_Boolean_0;

	// Token: 0x04000741 RID: 1857
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000742 RID: 1858
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000743 RID: 1859
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000744 RID: 1860
	private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Void_String_0;

	// Token: 0x04000745 RID: 1861
	private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Void_String_0;

	// Token: 0x04000746 RID: 1862
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
