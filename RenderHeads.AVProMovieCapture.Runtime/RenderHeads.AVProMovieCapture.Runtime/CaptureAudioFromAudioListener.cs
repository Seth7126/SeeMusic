using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000009 RID: 9
	public class CaptureAudioFromAudioListener : UnityAudioCapture
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000499C File Offset: 0x00002B9C
		public unsafe Il2CppStructArray<float> Buffer
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_Buffer_Public_get_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000049F4 File Offset: 0x00002BF4
		public unsafe int BufferLength
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_BufferLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004A44 File Offset: 0x00002C44
		public unsafe IntPtr BufferPtr
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048324, XrefRangeEnd = 1048325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_BufferPtr_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00004A94 File Offset: 0x00002C94
		public unsafe override int OverflowCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_OverflowCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004AF0 File Offset: 0x00002CF0
		public unsafe override int SampleRate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048325, XrefRangeEnd = 1048326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_SampleRate_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00004B4C File Offset: 0x00002D4C
		public unsafe override int ChannelCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_ChannelCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004BA8 File Offset: 0x00002DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048326, XrefRangeEnd = 1048375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004BF8 File Offset: 0x00002DF8
		[CallerCount(0)]
		public unsafe override void StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_StartCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004C48 File Offset: 0x00002E48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048375, XrefRangeEnd = 1048383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StopCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_StopCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004C98 File Offset: 0x00002E98
		[CallerCount(0)]
		public unsafe override void PauseCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_PauseCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004CE8 File Offset: 0x00002EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048383, XrefRangeEnd = 1048387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResumeCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_ResumeCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004D38 File Offset: 0x00002F38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048387, XrefRangeEnd = 1048393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IntPtr ReadData(out int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_ReadData_Public_Virtual_IntPtr_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004DA8 File Offset: 0x00002FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048393, XrefRangeEnd = 1048397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FlushBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureAudioFromAudioListener.NativeMethodInfoPtr_FlushBuffer_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004DF8 File Offset: 0x00002FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048397, XrefRangeEnd = 1048419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioListener.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004E64 File Offset: 0x00003064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048419, XrefRangeEnd = 1048433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureAudioFromAudioListener()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureAudioFromAudioListener.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004EB0 File Offset: 0x000030B0
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureAudioFromAudioListener()
		{
			Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureAudioFromAudioListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr);
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__debugLogging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_debugLogging");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__muteAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_muteAudio");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr_BufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "BufferSize");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_buffer");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__readBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_readBuffer");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__bufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_bufferIndex");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__bufferHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_bufferHandle");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__numChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_numChannels");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__overflowCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_overflowCount");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__lockObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_lockObject");
			CaptureAudioFromAudioListener.NativeFieldInfoPtr__paused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, "_paused");
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_Buffer_Public_get_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663358);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_BufferLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663359);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_BufferPtr_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663360);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_OverflowCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663361);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_SampleRate_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663362);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_get_ChannelCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663363);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663364);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_StartCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663365);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_StopCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663366);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_PauseCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663367);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_ResumeCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663368);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_ReadData_Public_Virtual_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663369);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_FlushBuffer_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663370);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663371);
			CaptureAudioFromAudioListener.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureAudioFromAudioListener>.NativeClassPtr, 100663372);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000050E8 File Offset: 0x000032E8
		public CaptureAudioFromAudioListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000050F4 File Offset: 0x000032F4
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000511C File Offset: 0x0000331C
		public unsafe bool _debugLogging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__debugLogging);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__debugLogging)) = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005140 File Offset: 0x00003340
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005168 File Offset: 0x00003368
		public unsafe bool _muteAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__muteAudio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__muteAudio)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000518C File Offset: 0x0000338C
		// (set) Token: 0x060000AC RID: 172 RVA: 0x000051AA File Offset: 0x000033AA
		public unsafe static int BufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CaptureAudioFromAudioListener.NativeFieldInfoPtr_BufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureAudioFromAudioListener.NativeFieldInfoPtr_BufferSize, (void*)(&value));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000051BC File Offset: 0x000033BC
		// (set) Token: 0x060000AE RID: 174 RVA: 0x000051F0 File Offset: 0x000033F0
		public unsafe Il2CppStructArray<float> _buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00005218 File Offset: 0x00003418
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000524C File Offset: 0x0000344C
		public unsafe Il2CppStructArray<float> _readBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__readBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__readBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005274 File Offset: 0x00003474
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000529C File Offset: 0x0000349C
		public unsafe int _bufferIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__bufferIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__bufferIndex)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000052C0 File Offset: 0x000034C0
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x000052E8 File Offset: 0x000034E8
		public unsafe GCHandle _bufferHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__bufferHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__bufferHandle)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000530C File Offset: 0x0000350C
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005334 File Offset: 0x00003534
		public unsafe int _numChannels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__numChannels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__numChannels)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005358 File Offset: 0x00003558
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00005380 File Offset: 0x00003580
		public unsafe int _overflowCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__overflowCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__overflowCount)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000053A4 File Offset: 0x000035A4
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000053D8 File Offset: 0x000035D8
		public unsafe Object _lockObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__lockObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__lockObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005400 File Offset: 0x00003600
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005428 File Offset: 0x00003628
		public unsafe bool _paused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__paused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureAudioFromAudioListener.NativeFieldInfoPtr__paused)) = value;
			}
		}

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr__debugLogging;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr__muteAudio;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_BufferSize;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr__buffer;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr__readBuffer;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr__bufferIndex;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr__bufferHandle;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr__numChannels;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr__overflowCount;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr__lockObject;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr__paused;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_get_Buffer_Public_get_Il2CppStructArray_1_Single_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_get_BufferLength_Public_get_Int32_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_BufferPtr_Public_get_IntPtr_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_get_OverflowCount_Public_Virtual_get_Int32_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleRate_Public_Virtual_get_Int32_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Void_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Public_Virtual_Void_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Public_Virtual_Void_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_PauseCapture_Public_Virtual_Void_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_ResumeCapture_Public_Virtual_Void_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_ReadData_Public_Virtual_IntPtr_byref_Int32_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_FlushBuffer_Public_Virtual_Void_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
