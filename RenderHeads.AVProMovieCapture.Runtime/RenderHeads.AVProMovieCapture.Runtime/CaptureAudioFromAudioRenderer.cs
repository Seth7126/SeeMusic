using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Unity.Collections;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200000A RID: 10
	public class CaptureAudioFromAudioRenderer : UnityAudioCapture
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000544C File Offset: 0x0000364C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000054A4 File Offset: 0x000036A4
		public unsafe CaptureBase Capture
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_get_Capture_Public_get_CaptureBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaptureBase>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_set_Capture_Public_set_Void_CaptureBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005500 File Offset: 0x00003700
		public unsafe override int SampleRate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_get_SampleRate_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000555C File Offset: 0x0000375C
		public unsafe override int ChannelCount
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_get_ChannelCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000055B8 File Offset: 0x000037B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048433, XrefRangeEnd = 1048434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005608 File Offset: 0x00003808
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1048452, RefRangeEnd = 1048454, XrefRangeStart = 1048434, XrefRangeEnd = 1048452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<float> GetAudioBufferOfLength(int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_GetAudioBufferOfLength_Private_NativeArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<float>(intPtr);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005668 File Offset: 0x00003868
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeAudioBuffer(NativeArray<float> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_DisposeAudioBuffer_Private_Void_NativeArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000056C8 File Offset: 0x000038C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048454, XrefRangeEnd = 1048468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_StartCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005718 File Offset: 0x00003918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048468, XrefRangeEnd = 1048472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StopCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_StopCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005768 File Offset: 0x00003968
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PauseCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_PauseCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000057B8 File Offset: 0x000039B8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResumeCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_ResumeCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005808 File Offset: 0x00003A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048472, XrefRangeEnd = 1048475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FlushBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_FlushBuffer_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005858 File Offset: 0x00003A58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048475, XrefRangeEnd = 1048483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000589C File Offset: 0x00003A9C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 105474, RefRangeEnd = 105482, XrefRangeStart = 105474, XrefRangeEnd = 105482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureAudioFromAudioRenderer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioRenderer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000058E8 File Offset: 0x00003AE8
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureAudioFromAudioRenderer()
		{
			Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureAudioFromAudioRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr);
			CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__capture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, "_capture");
			CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__unityAudioChannelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, "_unityAudioChannelCount");
			CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__isRendererRecording = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, "_isRendererRecording");
			CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__audioBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, "_audioBuffer");
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_get_Capture_Public_get_CaptureBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663373);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_set_Capture_Public_set_Void_CaptureBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663374);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_get_SampleRate_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663375);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_get_ChannelCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663376);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663377);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_GetAudioBufferOfLength_Private_NativeArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663378);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_DisposeAudioBuffer_Private_Void_NativeArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663379);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_StartCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663380);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_StopCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663381);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_PauseCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663382);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_ResumeCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663383);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_FlushBuffer_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663384);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663385);
			CaptureAudioFromAudioRenderer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioRenderer>.NativeClassPtr, 100663386);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000050E8 File Offset: 0x000032E8
		public CaptureAudioFromAudioRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005A80 File Offset: 0x00003C80
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00005AB4 File Offset: 0x00003CB4
		public unsafe CaptureBase _capture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__capture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__capture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005ADC File Offset: 0x00003CDC
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00005B04 File Offset: 0x00003D04
		public unsafe int _unityAudioChannelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__unityAudioChannelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__unityAudioChannelCount)) = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005B28 File Offset: 0x00003D28
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005B50 File Offset: 0x00003D50
		public unsafe bool _isRendererRecording
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__isRendererRecording);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__isRendererRecording)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005B74 File Offset: 0x00003D74
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005BA8 File Offset: 0x00003DA8
		public unsafe NativeArray<float> _audioBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__audioBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioRenderer.NativeFieldInfoPtr__audioBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr__capture;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr__unityAudioChannelCount;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeFieldInfoPtr__isRendererRecording;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr__audioBuffer;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_get_Capture_Public_get_CaptureBase_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_set_Capture_Public_set_Void_CaptureBase_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleRate_Public_Virtual_get_Int32_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Void_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioBufferOfLength_Private_NativeArray_1_Single_Int32_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_DisposeAudioBuffer_Private_Void_NativeArray_1_Single_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Public_Virtual_Void_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Public_Virtual_Void_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_PauseCapture_Public_Virtual_Void_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_ResumeCapture_Public_Virtual_Void_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_FlushBuffer_Public_Virtual_Void_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
