using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class OnAudioFilterReadWavRecorder : MonoBehaviour
{
	// Token: 0x0600005A RID: 90 RVA: 0x00003D38 File Offset: 0x00001F38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114497, XrefRangeEnd = 1114498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00003D7C File Offset: 0x00001F7C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114498, XrefRangeEnd = 1114501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00003DC0 File Offset: 0x00001FC0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1114511, RefRangeEnd = 1114512, XrefRangeStart = 1114501, XrefRangeEnd = 1114511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PrepareRecording(string filePath = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_PrepareRecording_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00003E1C File Offset: 0x0000201C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114512, XrefRangeEnd = 1114514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartRecording(string filePath = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_StartRecording_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00003E78 File Offset: 0x00002078
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopRecording()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_StopRecording_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00003EBC File Offset: 0x000020BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114514, XrefRangeEnd = 1114519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_Start_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00003F14 File Offset: 0x00002114
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114519, XrefRangeEnd = 1114522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00003F80 File Offset: 0x00002180
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114522, XrefRangeEnd = 1114527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe OnAudioFilterReadWavRecorder()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00003FCC File Offset: 0x000021CC
	// Note: this type is marked as 'beforefieldinit'.
	static OnAudioFilterReadWavRecorder()
	{
		Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "OnAudioFilterReadWavRecorder");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr);
		OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_outputRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, "outputRate");
		OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, "fileName");
		OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_recording = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, "recording");
		OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_canRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, "canRecord");
		OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_fileStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, "fileStream");
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663356);
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663357);
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_PrepareRecording_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663358);
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_StartRecording_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663359);
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_StopRecording_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663360);
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_Start_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663361);
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663362);
		OnAudioFilterReadWavRecorder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, 100663363);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00002C74 File Offset: 0x00000E74
	public OnAudioFilterReadWavRecorder(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000064 RID: 100 RVA: 0x00004100 File Offset: 0x00002300
	// (set) Token: 0x06000065 RID: 101 RVA: 0x00004128 File Offset: 0x00002328
	public unsafe int outputRate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_outputRate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_outputRate)) = value;
		}
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x06000066 RID: 102 RVA: 0x0000414C File Offset: 0x0000234C
	// (set) Token: 0x06000067 RID: 103 RVA: 0x00004175 File Offset: 0x00002375
	public unsafe string fileName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_fileName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000068 RID: 104 RVA: 0x0000419C File Offset: 0x0000239C
	// (set) Token: 0x06000069 RID: 105 RVA: 0x000041C4 File Offset: 0x000023C4
	public unsafe bool recording
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_recording);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_recording)) = value;
		}
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x0600006A RID: 106 RVA: 0x000041E8 File Offset: 0x000023E8
	// (set) Token: 0x0600006B RID: 107 RVA: 0x00004210 File Offset: 0x00002410
	public unsafe bool canRecord
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_canRecord);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_canRecord)) = value;
		}
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x0600006C RID: 108 RVA: 0x00004234 File Offset: 0x00002434
	// (set) Token: 0x0600006D RID: 109 RVA: 0x00004268 File Offset: 0x00002468
	public unsafe FileStream fileStream
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_fileStream);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder.NativeFieldInfoPtr_fileStream), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000049 RID: 73
	private static readonly IntPtr NativeFieldInfoPtr_outputRate;

	// Token: 0x0400004A RID: 74
	private static readonly IntPtr NativeFieldInfoPtr_fileName;

	// Token: 0x0400004B RID: 75
	private static readonly IntPtr NativeFieldInfoPtr_recording;

	// Token: 0x0400004C RID: 76
	private static readonly IntPtr NativeFieldInfoPtr_canRecord;

	// Token: 0x0400004D RID: 77
	private static readonly IntPtr NativeFieldInfoPtr_fileStream;

	// Token: 0x0400004E RID: 78
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x0400004F RID: 79
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000050 RID: 80
	private static readonly IntPtr NativeMethodInfoPtr_PrepareRecording_Public_Void_String_0;

	// Token: 0x04000051 RID: 81
	private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Void_String_0;

	// Token: 0x04000052 RID: 82
	private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Void_0;

	// Token: 0x04000053 RID: 83
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_IEnumerator_0;

	// Token: 0x04000054 RID: 84
	private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

	// Token: 0x04000055 RID: 85
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000005 RID: 5
	[ObfuscatedName("OnAudioFilterReadWavRecorder/<Start>d__10")]
	public sealed class _Start_d__10 : global::Il2CppSystem.Object
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00004290 File Offset: 0x00002490
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe _Start_d__10(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000042F0 File Offset: 0x000024F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004334 File Offset: 0x00002534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114490, XrefRangeEnd = 1114491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004384 File Offset: 0x00002584
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000043DC File Offset: 0x000025DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114491, XrefRangeEnd = 1114497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004420 File Offset: 0x00002620
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004478 File Offset: 0x00002678
		// Note: this type is marked as 'beforefieldinit'.
		static _Start_d__10()
		{
			Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder>.NativeClassPtr, "<Start>d__10");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr);
			OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, "<>1__state");
			OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, "<>2__current");
			OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Public_OnAudioFilterReadWavRecorder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, "<>4__this");
			OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, 100663364);
			OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, 100663365);
			OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, 100663366);
			OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, 100663367);
			OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, 100663368);
			OnAudioFilterReadWavRecorder._Start_d__10.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnAudioFilterReadWavRecorder._Start_d__10>.NativeClassPtr, 100663369);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004557 File Offset: 0x00002757
		public _Start_d__10(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004560 File Offset: 0x00002760
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00004588 File Offset: 0x00002788
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000045AC File Offset: 0x000027AC
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000045E0 File Offset: 0x000027E0
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00004608 File Offset: 0x00002808
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000463C File Offset: 0x0000283C
		public unsafe OnAudioFilterReadWavRecorder field_Public_OnAudioFilterReadWavRecorder_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Public_OnAudioFilterReadWavRecorder_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OnAudioFilterReadWavRecorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OnAudioFilterReadWavRecorder._Start_d__10.NativeFieldInfoPtr_field_Public_OnAudioFilterReadWavRecorder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_OnAudioFilterReadWavRecorder_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
