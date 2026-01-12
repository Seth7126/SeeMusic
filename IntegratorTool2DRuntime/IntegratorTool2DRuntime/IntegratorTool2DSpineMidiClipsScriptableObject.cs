using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class IntegratorTool2DSpineMidiClipsScriptableObject : ScriptableObject
{
	// Token: 0x06000011 RID: 17 RVA: 0x000023E8 File Offset: 0x000005E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186149, XrefRangeEnd = 1186158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IntegratorTool2DSpineMidiClipsScriptableObject()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratorTool2DSpineMidiClipsScriptableObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002434 File Offset: 0x00000634
	// Note: this type is marked as 'beforefieldinit'.
	static IntegratorTool2DSpineMidiClipsScriptableObject()
	{
		Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("IntegratorTool2DRuntime.dll", "", "IntegratorTool2DSpineMidiClipsScriptableObject");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject>.NativeClassPtr);
		IntegratorTool2DSpineMidiClipsScriptableObject.NativeFieldInfoPtr_clips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject>.NativeClassPtr, "clips");
		IntegratorTool2DSpineMidiClipsScriptableObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject>.NativeClassPtr, 100663301);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000020F4 File Offset: 0x000002F4
	public IntegratorTool2DSpineMidiClipsScriptableObject(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000014 RID: 20 RVA: 0x0000248C File Offset: 0x0000068C
	// (set) Token: 0x06000015 RID: 21 RVA: 0x000024C0 File Offset: 0x000006C0
	public unsafe List<IntegratorTool2DSpineMidiClipsScriptableObject.Clip> clips
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.NativeFieldInfoPtr_clips);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.NativeFieldInfoPtr_clips), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000009 RID: 9
	private static readonly IntPtr NativeFieldInfoPtr_clips;

	// Token: 0x0400000A RID: 10
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000005 RID: 5
	[Serializable]
	public class Clip : global::Il2CppSystem.Object
	{
		// Token: 0x06000016 RID: 22 RVA: 0x000024E8 File Offset: 0x000006E8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Clip()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002534 File Offset: 0x00000734
		// Note: this type is marked as 'beforefieldinit'.
		static Clip()
		{
			Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject>.NativeClassPtr, "Clip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>.NativeClassPtr);
			IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_spineEventName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>.NativeClassPtr, "spineEventName");
			IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_spineAudioPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>.NativeClassPtr, "spineAudioPath");
			IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_midi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>.NativeClassPtr, "midi");
			IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratorTool2DSpineMidiClipsScriptableObject.Clip>.NativeClassPtr, 100663302);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000022E3 File Offset: 0x000004E3
		public Clip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000025B0 File Offset: 0x000007B0
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000025D9 File Offset: 0x000007D9
		public unsafe string spineEventName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_spineEventName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_spineEventName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002600 File Offset: 0x00000800
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002629 File Offset: 0x00000829
		public unsafe string spineAudioPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_spineAudioPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_spineAudioPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002650 File Offset: 0x00000850
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002684 File Offset: 0x00000884
		public unsafe TextAsset midi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_midi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratorTool2DSpineMidiClipsScriptableObject.Clip.NativeFieldInfoPtr_midi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_spineEventName;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_spineAudioPath;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_midi;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
