using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;
using VideoKit.Utilities;

namespace VideoKit.Devices.Outputs
{
	// Token: 0x02000065 RID: 101
	public sealed class RenderTextureOutput : CameraOutput
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x0001731C File Offset: 0x0001551C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112106, XrefRangeEnd = 1112111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnFrame(Action<RenderTextureOutput> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_add_OnFrame_Public_add_Void_Action_1_RenderTextureOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00017378 File Offset: 0x00015578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112111, XrefRangeEnd = 1112116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnFrame(Action<RenderTextureOutput> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_remove_OnFrame_Public_rem_Void_Action_1_RenderTextureOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000173D4 File Offset: 0x000155D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1112209, RefRangeEnd = 1112210, XrefRangeStart = 1112116, XrefRangeEnd = 1112209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTextureOutput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00017420 File Offset: 0x00015620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112210, XrefRangeEnd = 1112211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update(CameraImage image)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00017480 File Offset: 0x00015680
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1112234, RefRangeEnd = 1112235, XrefRangeStart = 1112211, XrefRangeEnd = 1112234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(CameraImage image, RenderTextureOutput.ConversionOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000174F8 File Offset: 0x000156F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112235, XrefRangeEnd = 1112236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<RenderTexture> NextFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_NextFrame_Public_Task_1_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<RenderTexture>>(intPtr3) : null;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00017550 File Offset: 0x00015750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112236, XrefRangeEnd = 1112255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00017594 File Offset: 0x00015794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112255, XrefRangeEnd = 1112339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnImageBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_OnImageBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000175D8 File Offset: 0x000157D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112339, XrefRangeEnd = 1112341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyImage([In] ref CameraImage image, Il2CppStructArray<byte> buffer, Il2CppStructArray<int> offset, Il2CppStructArray<int> stride)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(image);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(offset);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stride);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_CopyImage_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001766C File Offset: 0x0001586C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112341, XrefRangeEnd = 1112345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyImageRGBA8888([In] ref CameraImage image, Il2CppStructArray<byte> buffer, Il2CppStructArray<int> offset, Il2CppStructArray<int> stride)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(image);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(offset);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stride);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_CopyImageRGBA8888_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00017700 File Offset: 0x00015900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112345, XrefRangeEnd = 1112353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyImageYUV420p([In] ref CameraImage image, Il2CppStructArray<byte> buffer, Il2CppStructArray<int> offset, Il2CppStructArray<int> stride)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(image);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(offset);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stride);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_CopyImageYUV420p_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00017794 File Offset: 0x00015994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112353, XrefRangeEnd = 1112367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyImageYUV420sp([In] ref CameraImage image, Il2CppStructArray<byte> buffer, Il2CppStructArray<int> offset, Il2CppStructArray<int> stride)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(image);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(offset);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stride);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_CopyImageYUV420sp_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00017828 File Offset: 0x00015A28
		public unsafe static ScreenOrientation DefaultOrientation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112367, XrefRangeEnd = 1112368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_get_DefaultOrientation_Private_Static_get_ScreenOrientation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001786C File Offset: 0x00015A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112368, XrefRangeEnd = 1112369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScreenOrientation GetAdjustedOrientation([In] ref RenderTextureOutput.ImageBuffer imageBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(imageBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.NativeMethodInfoPtr_GetAdjustedOrientation_Private_Static_ScreenOrientation_byref_ImageBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000178C8 File Offset: 0x00015AC8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderTextureOutput()
		{
			Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices.Outputs", "RenderTextureOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr);
			RenderTextureOutput.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "texture");
			RenderTextureOutput.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "orientation");
			RenderTextureOutput.NativeFieldInfoPtr_OnFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "OnFrame");
			RenderTextureOutput.NativeFieldInfoPtr_shader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "shader");
			RenderTextureOutput.NativeFieldInfoPtr_lifecycleHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "lifecycleHelper");
			RenderTextureOutput.NativeFieldInfoPtr_conversionKernelMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "conversionKernelMap");
			RenderTextureOutput.NativeFieldInfoPtr_rotationKernelMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "rotationKernelMap");
			RenderTextureOutput.NativeFieldInfoPtr_conversionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "conversionOffset");
			RenderTextureOutput.NativeFieldInfoPtr_conversionStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "conversionStride");
			RenderTextureOutput.NativeFieldInfoPtr_taskCompletionSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "taskCompletionSource");
			RenderTextureOutput.NativeFieldInfoPtr_fence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "fence");
			RenderTextureOutput.NativeFieldInfoPtr_pixelBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "pixelBuffer");
			RenderTextureOutput.NativeFieldInfoPtr_imageBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "imageBuffer");
			RenderTextureOutput.NativeFieldInfoPtr_conversionBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "conversionBuffer");
			RenderTextureOutput.NativeMethodInfoPtr_add_OnFrame_Public_add_Void_Action_1_RenderTextureOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663771);
			RenderTextureOutput.NativeMethodInfoPtr_remove_OnFrame_Public_rem_Void_Action_1_RenderTextureOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663772);
			RenderTextureOutput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663773);
			RenderTextureOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663774);
			RenderTextureOutput.NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663775);
			RenderTextureOutput.NativeMethodInfoPtr_NextFrame_Public_Task_1_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663776);
			RenderTextureOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663777);
			RenderTextureOutput.NativeMethodInfoPtr_OnImageBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663778);
			RenderTextureOutput.NativeMethodInfoPtr_CopyImage_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663779);
			RenderTextureOutput.NativeMethodInfoPtr_CopyImageRGBA8888_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663780);
			RenderTextureOutput.NativeMethodInfoPtr_CopyImageYUV420p_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663781);
			RenderTextureOutput.NativeMethodInfoPtr_CopyImageYUV420sp_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663782);
			RenderTextureOutput.NativeMethodInfoPtr_get_DefaultOrientation_Private_Static_get_ScreenOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663783);
			RenderTextureOutput.NativeMethodInfoPtr_GetAdjustedOrientation_Private_Static_ScreenOrientation_byref_ImageBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, 100663784);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00016F18 File Offset: 0x00015118
		public RenderTextureOutput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00017B28 File Offset: 0x00015D28
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x00017B5C File Offset: 0x00015D5C
		public unsafe RenderTexture texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00017B84 File Offset: 0x00015D84
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00017BAC File Offset: 0x00015DAC
		public unsafe ScreenOrientation orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_orientation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_orientation)) = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00017BD0 File Offset: 0x00015DD0
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x00017C04 File Offset: 0x00015E04
		public unsafe Action<RenderTextureOutput> OnFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_OnFrame);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<RenderTextureOutput>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_OnFrame), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00017C2C File Offset: 0x00015E2C
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00017C60 File Offset: 0x00015E60
		public unsafe ComputeShader shader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_shader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_shader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00017C88 File Offset: 0x00015E88
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x00017CBC File Offset: 0x00015EBC
		public unsafe LifecycleHelper lifecycleHelper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_lifecycleHelper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LifecycleHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_lifecycleHelper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00017CE4 File Offset: 0x00015EE4
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x00017D18 File Offset: 0x00015F18
		public unsafe IReadOnlyDictionary<CameraImage.Format, int> conversionKernelMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionKernelMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<CameraImage.Format, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionKernelMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00017D40 File Offset: 0x00015F40
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x00017D74 File Offset: 0x00015F74
		public unsafe IReadOnlyDictionary<ScreenOrientation, int> rotationKernelMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_rotationKernelMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<ScreenOrientation, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_rotationKernelMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x00017D9C File Offset: 0x00015F9C
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x00017DD0 File Offset: 0x00015FD0
		public unsafe Il2CppStructArray<int> conversionOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionOffset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionOffset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00017DF8 File Offset: 0x00015FF8
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x00017E2C File Offset: 0x0001602C
		public unsafe Il2CppStructArray<int> conversionStride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionStride);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionStride), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00017E54 File Offset: 0x00016054
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x00017E88 File Offset: 0x00016088
		public unsafe TaskCompletionSource<RenderTexture> taskCompletionSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_taskCompletionSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<RenderTexture>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_taskCompletionSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00017EB0 File Offset: 0x000160B0
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x00017EE4 File Offset: 0x000160E4
		public unsafe global::Il2CppSystem.Object fence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_fence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_fence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00017F0C File Offset: 0x0001610C
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x00017F40 File Offset: 0x00016140
		public unsafe Il2CppStructArray<byte> pixelBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_pixelBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_pixelBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00017F68 File Offset: 0x00016168
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x00017F9A File Offset: 0x0001619A
		public RenderTextureOutput.ImageBuffer imageBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_imageBuffer);
				return new RenderTextureOutput.ImageBuffer(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_imageBuffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00017FD0 File Offset: 0x000161D0
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00018004 File Offset: 0x00016204
		public unsafe ComputeBuffer conversionBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.NativeFieldInfoPtr_conversionBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeFieldInfoPtr_texture;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeFieldInfoPtr_OnFrame;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeFieldInfoPtr_shader;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeFieldInfoPtr_lifecycleHelper;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeFieldInfoPtr_conversionKernelMap;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeFieldInfoPtr_rotationKernelMap;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeFieldInfoPtr_conversionOffset;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeFieldInfoPtr_conversionStride;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeFieldInfoPtr_taskCompletionSource;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeFieldInfoPtr_fence;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeFieldInfoPtr_pixelBuffer;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeFieldInfoPtr_imageBuffer;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeFieldInfoPtr_conversionBuffer;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_add_OnFrame_Public_add_Void_Action_1_RenderTextureOutput_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnFrame_Public_rem_Void_Action_1_RenderTextureOutput_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_NextFrame_Public_Task_1_RenderTexture_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_OnImageBuffer_Private_Void_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_CopyImage_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_CopyImageRGBA8888_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_CopyImageYUV420p_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_CopyImageYUV420sp_Private_Static_Void_byref_CameraImage_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultOrientation_Private_Static_get_ScreenOrientation_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_GetAdjustedOrientation_Private_Static_ScreenOrientation_byref_ImageBuffer_0;

		// Token: 0x02000066 RID: 102
		public sealed class ConversionOptions : PixelBufferOutput.ConversionOptions
		{
			// Token: 0x060004CF RID: 1231 RVA: 0x0001802C File Offset: 0x0001622C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConversionOptions()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderTextureOutput.ConversionOptions>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTextureOutput.ConversionOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004D0 RID: 1232 RVA: 0x00018077 File Offset: 0x00016277
			// Note: this type is marked as 'beforefieldinit'.
			static ConversionOptions()
			{
				Il2CppClassPointerStore<RenderTextureOutput.ConversionOptions>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "ConversionOptions");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTextureOutput.ConversionOptions>.NativeClassPtr);
				RenderTextureOutput.ConversionOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTextureOutput.ConversionOptions>.NativeClassPtr, 100663785);
			}

			// Token: 0x060004D1 RID: 1233 RVA: 0x000180AB File Offset: 0x000162AB
			public ConversionOptions(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040003AE RID: 942
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000067 RID: 103
		public sealed class ImageBuffer : ValueType
		{
			// Token: 0x060004D2 RID: 1234 RVA: 0x000180B4 File Offset: 0x000162B4
			// Note: this type is marked as 'beforefieldinit'.
			static ImageBuffer()
			{
				Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderTextureOutput>.NativeClassPtr, "ImageBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr);
				RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr, "image");
				RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_pixelBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr, "pixelBuffer");
				RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_mirror = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr, "mirror");
				RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr, "orientation");
			}

			// Token: 0x060004D3 RID: 1235 RVA: 0x000033EF File Offset: 0x000015EF
			public ImageBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060004D4 RID: 1236 RVA: 0x0001812F File Offset: 0x0001632F
			public ImageBuffer()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderTextureOutput.ImageBuffer>.NativeClassPtr))
			{
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00018144 File Offset: 0x00016344
			// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00018176 File Offset: 0x00016376
			public CameraImage image
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_image);
					return new CameraImage(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_image), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x060004D7 RID: 1239 RVA: 0x000181AC File Offset: 0x000163AC
			// (set) Token: 0x060004D8 RID: 1240 RVA: 0x000181E0 File Offset: 0x000163E0
			public unsafe Il2CppStructArray<byte> pixelBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_pixelBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_pixelBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00018208 File Offset: 0x00016408
			// (set) Token: 0x060004DA RID: 1242 RVA: 0x00018230 File Offset: 0x00016430
			public unsafe bool mirror
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_mirror);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_mirror)) = value;
				}
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x060004DB RID: 1243 RVA: 0x00018254 File Offset: 0x00016454
			// (set) Token: 0x060004DC RID: 1244 RVA: 0x0001827C File Offset: 0x0001647C
			public unsafe ScreenOrientation orientation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_orientation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTextureOutput.ImageBuffer.NativeFieldInfoPtr_orientation)) = value;
				}
			}

			// Token: 0x040003AF RID: 943
			private static readonly IntPtr NativeFieldInfoPtr_image;

			// Token: 0x040003B0 RID: 944
			private static readonly IntPtr NativeFieldInfoPtr_pixelBuffer;

			// Token: 0x040003B1 RID: 945
			private static readonly IntPtr NativeFieldInfoPtr_mirror;

			// Token: 0x040003B2 RID: 946
			private static readonly IntPtr NativeFieldInfoPtr_orientation;
		}
	}
}
