using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class IntegratorTool2DSpineAudioClipsScriptableObject : ScriptableObject
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186140, XrefRangeEnd = 1186149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IntegratorTool2DSpineAudioClipsScriptableObject()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratorTool2DSpineAudioClipsScriptableObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0000209C File Offset: 0x0000029C
	// Note: this type is marked as 'beforefieldinit'.
	static IntegratorTool2DSpineAudioClipsScriptableObject()
	{
		Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("IntegratorTool2DRuntime.dll", "", "IntegratorTool2DSpineAudioClipsScriptableObject");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject>.NativeClassPtr);
		IntegratorTool2DSpineAudioClipsScriptableObject.NativeFieldInfoPtr_clips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject>.NativeClassPtr, "clips");
		IntegratorTool2DSpineAudioClipsScriptableObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject>.NativeClassPtr, 100663297);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000020F4 File Offset: 0x000002F4
	public IntegratorTool2DSpineAudioClipsScriptableObject(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000004 RID: 4 RVA: 0x00002100 File Offset: 0x00000300
	// (set) Token: 0x06000005 RID: 5 RVA: 0x00002134 File Offset: 0x00000334
	public unsafe List<IntegratorTool2DSpineAudioClipsScriptableObject.Clip> clips
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.NativeFieldInfoPtr_clips);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.NativeFieldInfoPtr_clips), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeFieldInfoPtr_clips;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000003 RID: 3
	[Serializable]
	public class Clip : global::Il2CppSystem.Object
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000215C File Offset: 0x0000035C
		public unsafe string FMODEventName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186128, XrefRangeEnd = 1186134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeMethodInfoPtr_get_FMODEventName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000021A8 File Offset: 0x000003A8
		public unsafe string WwiseEventName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186134, XrefRangeEnd = 1186140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeMethodInfoPtr_get_WwiseEventName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021F4 File Offset: 0x000003F4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Clip()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002240 File Offset: 0x00000440
		// Note: this type is marked as 'beforefieldinit'.
		static Clip()
		{
			Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject>.NativeClassPtr, "Clip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr);
			IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_spineEventName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr, "spineEventName");
			IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_spineAudioPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr, "spineAudioPath");
			IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_audioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr, "audioClip");
			IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeMethodInfoPtr_get_FMODEventName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr, 100663298);
			IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeMethodInfoPtr_get_WwiseEventName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr, 100663299);
			IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratorTool2DSpineAudioClipsScriptableObject.Clip>.NativeClassPtr, 100663300);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022E3 File Offset: 0x000004E3
		public Clip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000022EC File Offset: 0x000004EC
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002315 File Offset: 0x00000515
		public unsafe string spineEventName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_spineEventName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_spineEventName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000233C File Offset: 0x0000053C
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002365 File Offset: 0x00000565
		public unsafe string spineAudioPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_spineAudioPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_spineAudioPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000238C File Offset: 0x0000058C
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000023C0 File Offset: 0x000005C0
		public unsafe AudioClip audioClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_audioClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineAudioClipsScriptableObject.Clip.NativeFieldInfoPtr_audioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_spineEventName;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_spineAudioPath;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_audioClip;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_get_FMODEventName_Public_get_String_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_get_WwiseEventName_Public_get_String_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
