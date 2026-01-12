using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x02000083 RID: 131
	public sealed class WatermarkTextureInput : TextureInput
	{
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001E184 File Offset: 0x0001C384
		public unsafe override ValueTuple<int, int> frameSize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113281, XrefRangeEnd = 1113284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WatermarkTextureInput.NativeMethodInfoPtr_get_frameSize_Public_Virtual_get_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001E1D0 File Offset: 0x0001C3D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113284, XrefRangeEnd = 1113294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WatermarkTextureInput(MediaRecorder recorder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WatermarkTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001E234 File Offset: 0x0001C434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1113300, RefRangeEnd = 1113301, XrefRangeStart = 1113294, XrefRangeEnd = 1113300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WatermarkTextureInput(TextureInput input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WatermarkTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001E298 File Offset: 0x0001C498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113301, XrefRangeEnd = 1113307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WatermarkTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001E304 File Offset: 0x0001C504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113307, XrefRangeEnd = 1113312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WatermarkTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001E348 File Offset: 0x0001C548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113312, XrefRangeEnd = 1113334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WatermarkTextureInput.NativeMethodInfoPtr_VideoKit_Recorders_Inputs_ITextureInput_CommitFrame_Private_Virtual_Final_New_Void_Texture_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0001E3BC File Offset: 0x0001C5BC
		// Note: this type is marked as 'beforefieldinit'.
		static WatermarkTextureInput()
		{
			Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "WatermarkTextureInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr);
			WatermarkTextureInput.NativeFieldInfoPtr_watermark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, "watermark");
			WatermarkTextureInput.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, "rect");
			WatermarkTextureInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, "input");
			WatermarkTextureInput.NativeMethodInfoPtr_get_frameSize_Public_Virtual_get_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, 100663907);
			WatermarkTextureInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, 100663908);
			WatermarkTextureInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, 100663909);
			WatermarkTextureInput.NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, 100663910);
			WatermarkTextureInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, 100663911);
			WatermarkTextureInput.NativeMethodInfoPtr_VideoKit_Recorders_Inputs_ITextureInput_CommitFrame_Private_Virtual_Final_New_Void_Texture_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WatermarkTextureInput>.NativeClassPtr, 100663912);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00018B3C File Offset: 0x00016D3C
		public WatermarkTextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0001E4A0 File Offset: 0x0001C6A0
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0001E4D4 File Offset: 0x0001C6D4
		public unsafe Texture watermark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WatermarkTextureInput.NativeFieldInfoPtr_watermark);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WatermarkTextureInput.NativeFieldInfoPtr_watermark), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0001E4FC File Offset: 0x0001C6FC
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x0001E524 File Offset: 0x0001C724
		public unsafe RectInt rect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WatermarkTextureInput.NativeFieldInfoPtr_rect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WatermarkTextureInput.NativeFieldInfoPtr_rect)) = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0001E548 File Offset: 0x0001C748
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0001E57C File Offset: 0x0001C77C
		public unsafe TextureInput input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WatermarkTextureInput.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WatermarkTextureInput.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeFieldInfoPtr_watermark;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeFieldInfoPtr_rect;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_get_frameSize_Public_Virtual_get_ValueTuple_2_Int32_Int32_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Virtual_Void_Texture_Int64_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_VideoKit_Recorders_Inputs_ITextureInput_CommitFrame_Private_Virtual_Final_New_Void_Texture_RenderTexture_0;
	}
}
