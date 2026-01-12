using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x02000708 RID: 1800
	public sealed class PhotoCaptureFrame : Object
	{
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x00076AA4 File Offset: 0x00074CA4
		// (set) Token: 0x0600258F RID: 9615 RVA: 0x00076AF4 File Offset: 0x00074CF4
		public unsafe int dataLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_get_dataLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_set_dataLength_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06002590 RID: 9616 RVA: 0x00076B48 File Offset: 0x00074D48
		public unsafe bool hasLocationData
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_set_hasLocationData_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06002591 RID: 9617 RVA: 0x00076B9C File Offset: 0x00074D9C
		public unsafe CapturePixelFormat pixelFormat
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_set_pixelFormat_Private_set_Void_CapturePixelFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x00076BF0 File Offset: 0x00074DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837114, XrefRangeEnd = 837116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDataLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_GetDataLength_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x00076C40 File Offset: 0x00074E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837116, XrefRangeEnd = 837129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetHasLocationData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_GetHasLocationData_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x00076C90 File Offset: 0x00074E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837129, XrefRangeEnd = 837131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CapturePixelFormat GetCapturePixelFormat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_GetCapturePixelFormat_Private_CapturePixelFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x00076CE0 File Offset: 0x00074EE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 837141, RefRangeEnd = 837143, XrefRangeStart = 837131, XrefRangeEnd = 837141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_Cleanup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x00076D24 File Offset: 0x00074F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837143, XrefRangeEnd = 837145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose_Internal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_Dispose_Internal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x00076D68 File Offset: 0x00074F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837145, XrefRangeEnd = 837150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x00076DAC File Offset: 0x00074FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837150, XrefRangeEnd = 837154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCaptureFrame.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x00076DF0 File Offset: 0x00074FF0
		// Note: this type is marked as 'beforefieldinit'.
		static PhotoCaptureFrame()
		{
			Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Windows.WebCam", "PhotoCaptureFrame");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr);
			PhotoCaptureFrame.NativeFieldInfoPtr_m_NativePtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, "m_NativePtr");
			PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, "<dataLength>k__BackingField");
			PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, "<hasLocationData>k__BackingField");
			PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_CapturePixelFormat_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, "<pixelFormat>k__BackingField");
			PhotoCaptureFrame.NativeMethodInfoPtr_get_dataLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666064);
			PhotoCaptureFrame.NativeMethodInfoPtr_set_dataLength_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666065);
			PhotoCaptureFrame.NativeMethodInfoPtr_set_hasLocationData_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666066);
			PhotoCaptureFrame.NativeMethodInfoPtr_set_pixelFormat_Private_set_Void_CapturePixelFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666067);
			PhotoCaptureFrame.NativeMethodInfoPtr_GetDataLength_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666068);
			PhotoCaptureFrame.NativeMethodInfoPtr_GetHasLocationData_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666069);
			PhotoCaptureFrame.NativeMethodInfoPtr_GetCapturePixelFormat_Private_CapturePixelFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666070);
			PhotoCaptureFrame.NativeMethodInfoPtr_Cleanup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666072);
			PhotoCaptureFrame.NativeMethodInfoPtr_Dispose_Internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666073);
			PhotoCaptureFrame.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666074);
			PhotoCaptureFrame.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCaptureFrame>.NativeClassPtr, 100666075);
			PhotoCaptureFrame.UploadImageDataToTexture_InternalDelegateField = IL2CPP.ResolveICall<PhotoCaptureFrame.UploadImageDataToTexture_InternalDelegate>("UnityEngine.Windows.WebCam.PhotoCaptureFrame::UploadImageDataToTexture_Internal");
			PhotoCaptureFrame.GetUnsafePointerToBufferDelegateField = IL2CPP.ResolveICall<PhotoCaptureFrame.GetUnsafePointerToBufferDelegate>("UnityEngine.Windows.WebCam.PhotoCaptureFrame::GetUnsafePointerToBuffer");
			PhotoCaptureFrame.CopyRawImageDataIntoBuffer_InternalDelegateField = IL2CPP.ResolveICall<PhotoCaptureFrame.CopyRawImageDataIntoBuffer_InternalDelegate>("UnityEngine.Windows.WebCam.PhotoCaptureFrame::CopyRawImageDataIntoBuffer_Internal");
			PhotoCaptureFrame.GetCameraToWorldMatrix_InjectedDelegateField = IL2CPP.ResolveICall<PhotoCaptureFrame.GetCameraToWorldMatrix_InjectedDelegate>("UnityEngine.Windows.WebCam.PhotoCaptureFrame::GetCameraToWorldMatrix_Injected");
			PhotoCaptureFrame.GetProjection_InjectedDelegateField = IL2CPP.ResolveICall<PhotoCaptureFrame.GetProjection_InjectedDelegate>("UnityEngine.Windows.WebCam.PhotoCaptureFrame::GetProjection_Injected");
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PhotoCaptureFrame(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x00076F98 File Offset: 0x00075198
		// (set) Token: 0x0600259C RID: 9628 RVA: 0x00076FC0 File Offset: 0x000751C0
		public unsafe IntPtr m_NativePtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_m_NativePtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_m_NativePtr)) = value;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x00076FE4 File Offset: 0x000751E4
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x0007700C File Offset: 0x0007520C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x00077030 File Offset: 0x00075230
		// (set) Token: 0x060025A0 RID: 9632 RVA: 0x00077058 File Offset: 0x00075258
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x0007707C File Offset: 0x0007527C
		// (set) Token: 0x060025A2 RID: 9634 RVA: 0x000770A4 File Offset: 0x000752A4
		public unsafe CapturePixelFormat field_Private_CapturePixelFormat_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_CapturePixelFormat_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCaptureFrame.NativeFieldInfoPtr_field_Private_CapturePixelFormat_0)) = value;
			}
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x000770C8 File Offset: 0x000752C8
		public bool TryGetCameraToWorldMatrix(out Matrix4x4 cameraToWorldMatrix)
		{
			cameraToWorldMatrix = Matrix4x4.identity;
			return false;
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x000770E8 File Offset: 0x000752E8
		public Matrix4x4 GetCameraToWorldMatrix()
		{
			Matrix4x4 matrix4x;
			this.GetCameraToWorldMatrix_Injected(out matrix4x);
			return matrix4x;
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x00077100 File Offset: 0x00075300
		public bool TryGetProjectionMatrix(out Matrix4x4 projectionMatrix)
		{
			projectionMatrix = Matrix4x4.identity;
			return false;
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x00077120 File Offset: 0x00075320
		public bool TryGetProjectionMatrix(float nearClipPlane, float farClipPlane, out Matrix4x4 projectionMatrix)
		{
			bool hasLocationData = this.hasLocationData;
			bool flag3;
			if (hasLocationData)
			{
				float num = 0.01f;
				bool flag = nearClipPlane < num;
				if (flag)
				{
					nearClipPlane = num;
				}
				bool flag2 = farClipPlane < nearClipPlane + num;
				if (flag2)
				{
					farClipPlane = nearClipPlane + num;
				}
				projectionMatrix = this.GetProjection();
				float num2 = 1f / (farClipPlane - nearClipPlane);
				float num3 = -(farClipPlane + nearClipPlane) * num2;
				float num4 = -(2f * farClipPlane * nearClipPlane) * num2;
				projectionMatrix.m22 = num3;
				projectionMatrix.m23 = num4;
				flag3 = true;
			}
			else
			{
				projectionMatrix = Matrix4x4.identity;
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x000771B4 File Offset: 0x000753B4
		public Matrix4x4 GetProjection()
		{
			Matrix4x4 matrix4x;
			this.GetProjection_Injected(out matrix4x);
			return matrix4x;
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x000771CC File Offset: 0x000753CC
		public void UploadImageDataToTexture(Texture2D targetTexture)
		{
			bool flag = targetTexture == null;
			if (flag)
			{
				throw new ArgumentNullException("targetTexture");
			}
			bool flag2 = this.pixelFormat > CapturePixelFormat.BGRA32;
			if (flag2)
			{
				throw new ArgumentException("Uploading PhotoCaptureFrame to a texture is only supported with BGRA32 CameraFrameFormat!");
			}
			this.UploadImageDataToTexture_Internal(targetTexture);
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x00077212 File Offset: 0x00075412
		public void UploadImageDataToTexture_Internal(Texture2D targetTexture)
		{
			PhotoCaptureFrame.UploadImageDataToTexture_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targetTexture));
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x0007722D File Offset: 0x0007542D
		public IntPtr GetUnsafePointerToBuffer()
		{
			return PhotoCaptureFrame.GetUnsafePointerToBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x0000854F File Offset: 0x0000674F
		public void CopyRawImageDataIntoBuffer(List<byte> byteBuffer)
		{
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x0007723F File Offset: 0x0007543F
		public void CopyRawImageDataIntoBuffer_Internal([Out] Il2CppStructArray<byte> byteArray)
		{
			PhotoCaptureFrame.CopyRawImageDataIntoBuffer_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(byteArray));
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x0007725A File Offset: 0x0007545A
		public void GetCameraToWorldMatrix_Injected(out Matrix4x4 ret)
		{
			PhotoCaptureFrame.GetCameraToWorldMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x00077270 File Offset: 0x00075470
		public void GetProjection_Injected(out Matrix4x4 ret)
		{
			PhotoCaptureFrame.GetProjection_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x040016CE RID: 5838
		private static readonly IntPtr NativeFieldInfoPtr_m_NativePtr;

		// Token: 0x040016CF RID: 5839
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040016D0 RID: 5840
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040016D1 RID: 5841
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CapturePixelFormat_0;

		// Token: 0x040016D2 RID: 5842
		private static readonly IntPtr NativeMethodInfoPtr_get_dataLength_Public_get_Int32_0;

		// Token: 0x040016D3 RID: 5843
		private static readonly IntPtr NativeMethodInfoPtr_set_dataLength_Private_set_Void_Int32_0;

		// Token: 0x040016D4 RID: 5844
		private static readonly IntPtr NativeMethodInfoPtr_set_hasLocationData_Private_set_Void_Boolean_0;

		// Token: 0x040016D5 RID: 5845
		private static readonly IntPtr NativeMethodInfoPtr_set_pixelFormat_Private_set_Void_CapturePixelFormat_0;

		// Token: 0x040016D6 RID: 5846
		private static readonly IntPtr NativeMethodInfoPtr_GetDataLength_Private_Int32_0;

		// Token: 0x040016D7 RID: 5847
		private static readonly IntPtr NativeMethodInfoPtr_GetHasLocationData_Private_Boolean_0;

		// Token: 0x040016D8 RID: 5848
		private static readonly IntPtr NativeMethodInfoPtr_GetCapturePixelFormat_Private_CapturePixelFormat_0;

		// Token: 0x040016D9 RID: 5849
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Private_Void_0;

		// Token: 0x040016DA RID: 5850
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Internal_Private_Void_0;

		// Token: 0x040016DB RID: 5851
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040016DC RID: 5852
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040016DD RID: 5853
		private static readonly PhotoCaptureFrame.UploadImageDataToTexture_InternalDelegate UploadImageDataToTexture_InternalDelegateField;

		// Token: 0x040016DE RID: 5854
		private static readonly PhotoCaptureFrame.GetUnsafePointerToBufferDelegate GetUnsafePointerToBufferDelegateField;

		// Token: 0x040016DF RID: 5855
		private static readonly PhotoCaptureFrame.CopyRawImageDataIntoBuffer_InternalDelegate CopyRawImageDataIntoBuffer_InternalDelegateField;

		// Token: 0x040016E0 RID: 5856
		private static readonly PhotoCaptureFrame.GetCameraToWorldMatrix_InjectedDelegate GetCameraToWorldMatrix_InjectedDelegateField;

		// Token: 0x040016E1 RID: 5857
		private static readonly PhotoCaptureFrame.GetProjection_InjectedDelegate GetProjection_InjectedDelegateField;

		// Token: 0x02000709 RID: 1801
		// (Invoke) Token: 0x060025B2 RID: 9650
		private delegate void UploadImageDataToTexture_InternalDelegate(IntPtr @this, IntPtr targetTexture);

		// Token: 0x0200070A RID: 1802
		// (Invoke) Token: 0x060025B4 RID: 9652
		private delegate IntPtr GetUnsafePointerToBufferDelegate(IntPtr @this);

		// Token: 0x0200070B RID: 1803
		// (Invoke) Token: 0x060025B6 RID: 9654
		private delegate void CopyRawImageDataIntoBuffer_InternalDelegate(IntPtr @this, [Out] IntPtr byteArray);

		// Token: 0x0200070C RID: 1804
		// (Invoke) Token: 0x060025B8 RID: 9656
		private delegate void GetCameraToWorldMatrix_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200070D RID: 1805
		// (Invoke) Token: 0x060025BA RID: 9658
		private delegate void GetProjection_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
