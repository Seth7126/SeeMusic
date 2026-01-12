using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000008 RID: 8
	public class CaptureAudioFromAudioClip : MonoBehaviour
	{
		// Token: 0x06000082 RID: 130 RVA: 0x0000451C File Offset: 0x0000271C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048284, XrefRangeEnd = 1048317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioClip.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004560 File Offset: 0x00002760
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioClip.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000045A4 File Offset: 0x000027A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048322, RefRangeEnd = 1048323, XrefRangeStart = 1048317, XrefRangeEnd = 1048322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitSamples(Il2CppStructArray<float> samples)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioClip.NativeMethodInfoPtr_CommitSamples_Public_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004600 File Offset: 0x00002800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048323, XrefRangeEnd = 1048324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureAudioFromAudioClip()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioClip.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000464C File Offset: 0x0000284C
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureAudioFromAudioClip()
		{
			Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureAudioFromAudioClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr);
			CaptureAudioFromAudioClip.NativeFieldInfoPtr__capture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, "_capture");
			CaptureAudioFromAudioClip.NativeFieldInfoPtr__audioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, "_audioClip");
			CaptureAudioFromAudioClip.NativeFieldInfoPtr__videoOffsetInSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, "_videoOffsetInSamples");
			CaptureAudioFromAudioClip.NativeFieldInfoPtr__committedFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, "_committedFrames");
			CaptureAudioFromAudioClip.NativeFieldInfoPtr___committedSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, "__committedSamples");
			CaptureAudioFromAudioClip.NativeFieldInfoPtr__last_committedSample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, "_last_committedSample");
			CaptureAudioFromAudioClip.NativeFieldInfoPtr__frameBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, "_frameBuffer");
			CaptureAudioFromAudioClip.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, 100663354);
			CaptureAudioFromAudioClip.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, 100663355);
			CaptureAudioFromAudioClip.NativeMethodInfoPtr_CommitSamples_Public_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, 100663356);
			CaptureAudioFromAudioClip.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioClip>.NativeClassPtr, 100663357);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002638 File Offset: 0x00000838
		public CaptureAudioFromAudioClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004758 File Offset: 0x00002958
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000478C File Offset: 0x0000298C
		public unsafe CaptureBase _capture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__capture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__capture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000047B4 File Offset: 0x000029B4
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000047E8 File Offset: 0x000029E8
		public unsafe AudioClip _audioClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__audioClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__audioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004810 File Offset: 0x00002A10
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00004838 File Offset: 0x00002A38
		public unsafe int _videoOffsetInSamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__videoOffsetInSamples);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__videoOffsetInSamples)) = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008E RID: 142 RVA: 0x0000485C File Offset: 0x00002A5C
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004884 File Offset: 0x00002A84
		public unsafe int _committedFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__committedFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__committedFrames)) = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000048A8 File Offset: 0x00002AA8
		// (set) Token: 0x06000091 RID: 145 RVA: 0x000048D0 File Offset: 0x00002AD0
		public unsafe int __committedSamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr___committedSamples);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr___committedSamples)) = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000048F4 File Offset: 0x00002AF4
		// (set) Token: 0x06000093 RID: 147 RVA: 0x0000491C File Offset: 0x00002B1C
		public unsafe int _last_committedSample
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__last_committedSample);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__last_committedSample)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004940 File Offset: 0x00002B40
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00004974 File Offset: 0x00002B74
		public unsafe Il2CppStructArray<float> _frameBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__frameBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioClip.NativeFieldInfoPtr__frameBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr__capture;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr__audioClip;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr__videoOffsetInSamples;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr__committedFrames;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr___committedSamples;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr__last_committedSample;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr__frameBuffer;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_CommitSamples_Public_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
