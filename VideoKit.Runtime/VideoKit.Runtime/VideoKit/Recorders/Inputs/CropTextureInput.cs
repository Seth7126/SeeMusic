using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x02000076 RID: 118
	public sealed class CropTextureInput : TextureInput
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001B904 File Offset: 0x00019B04
		public unsafe override ValueTuple<int, int> frameSize
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 531960, RefRangeEnd = 531962, XrefRangeStart = 531960, XrefRangeEnd = 531962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropTextureInput.NativeMethodInfoPtr_get_frameSize_Public_Virtual_get_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001B950 File Offset: 0x00019B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112883, XrefRangeEnd = 1112893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CropTextureInput(MediaRecorder recorder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001B9B4 File Offset: 0x00019BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112893, XrefRangeEnd = 1112899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CropTextureInput(TextureInput input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001BA18 File Offset: 0x00019C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112899, XrefRangeEnd = 1112905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CommitFrame(Texture texture, long timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001BA84 File Offset: 0x00019C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112905, XrefRangeEnd = 1112907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001BAC8 File Offset: 0x00019CC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112907, XrefRangeEnd = 1112921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VideoKit_Recorders_Inputs_ITextureInput_CommitFrame(Texture source, RenderTexture destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CropTextureInput.NativeMethodInfoPtr_VideoKit_Recorders_Inputs_ITextureInput_CommitFrame_Private_Virtual_Final_New_Void_Texture_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001BB3C File Offset: 0x00019D3C
		// Note: this type is marked as 'beforefieldinit'.
		static CropTextureInput()
		{
			Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "CropTextureInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr);
			CropTextureInput.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, "rect");
			CropTextureInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, "input");
			CropTextureInput.NativeMethodInfoPtr_get_frameSize_Public_Virtual_get_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, 100663852);
			CropTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, 100663853);
			CropTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, 100663854);
			CropTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, 100663855);
			CropTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, 100663856);
			CropTextureInput.NativeMethodInfoPtr_VideoKit_Recorders_Inputs_ITextureInput_CommitFrame_Private_Virtual_Final_New_Void_Texture_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CropTextureInput>.NativeClassPtr, 100663857);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00018B3C File Offset: 0x00016D3C
		public CropTextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001BC0C File Offset: 0x00019E0C
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x0001BC34 File Offset: 0x00019E34
		public unsafe RectInt rect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropTextureInput.NativeFieldInfoPtr_rect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropTextureInput.NativeFieldInfoPtr_rect)) = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0001BC58 File Offset: 0x00019E58
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x0001BC8C File Offset: 0x00019E8C
		public unsafe TextureInput input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropTextureInput.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CropTextureInput.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeFieldInfoPtr_rect;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_get_frameSize_Public_Virtual_get_ValueTuple_2_Int32_Int32_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_VideoKit_Recorders_Inputs_ITextureInput_CommitFrame_Private_Virtual_Final_New_Void_Texture_RenderTexture_0;
	}
}
