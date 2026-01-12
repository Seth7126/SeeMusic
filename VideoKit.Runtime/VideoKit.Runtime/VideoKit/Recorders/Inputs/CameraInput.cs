using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using VideoKit.Recorders.Clocks;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x02000072 RID: 114
	public class CameraInput : global::Il2CppSystem.Object
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x0001AA28 File Offset: 0x00018C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112807, XrefRangeEnd = 1112812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraInput(MediaRecorder recorder, IClock clock, Il2CppReferenceArray<Camera> cameras = null)
		{
			if (cameras == null)
			{
				cameras = new Il2CppReferenceArray<Camera>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraInput>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001AAD0 File Offset: 0x00018CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112812, XrefRangeEnd = 1112817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraInput(MediaRecorder recorder, Il2CppReferenceArray<Camera> cameras = null)
		{
			if (cameras == null)
			{
				cameras = new Il2CppReferenceArray<Camera>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraInput>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001AB60 File Offset: 0x00018D60
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1112858, RefRangeEnd = 1112862, XrefRangeStart = 1112817, XrefRangeEnd = 1112858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraInput(TextureInput input, IClock clock, Il2CppReferenceArray<Camera> cameras = null)
		{
			if (cameras == null)
			{
				cameras = new Il2CppReferenceArray<Camera>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraInput>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001AC08 File Offset: 0x00018E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112862, XrefRangeEnd = 1112863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraInput(TextureInput input, Il2CppReferenceArray<Camera> cameras = null)
		{
			if (cameras == null)
			{
				cameras = new Il2CppReferenceArray<Camera>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraInput>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001AC98 File Offset: 0x00018E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112863, XrefRangeEnd = 1112869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001ACDC File Offset: 0x00018EDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112869, XrefRangeEnd = 1112874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CommitFrames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001AD34 File Offset: 0x00018F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112874, XrefRangeEnd = 1112878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearFrame(RenderTexture renderTexture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderTexture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CameraInput.NativeMethodInfoPtr_ClearFrame_Protected_Virtual_New_Void_RenderTexture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001AD98 File Offset: 0x00018F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112878, XrefRangeEnd = 1112883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CommitFrame(Camera source, RenderTexture destination)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CameraInput.NativeMethodInfoPtr_CommitFrame_Protected_Virtual_New_Void_Camera_RenderTexture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001AE14 File Offset: 0x00019014
		public CameraInput(MediaRecorder recorder, IClock clock, params Camera[] cameras)
			: this(recorder, clock, new Il2CppReferenceArray<Camera>(cameras))
		{
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001AE2D File Offset: 0x0001902D
		public CameraInput(MediaRecorder recorder, params Camera[] cameras)
			: this(recorder, new Il2CppReferenceArray<Camera>(cameras))
		{
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001AE42 File Offset: 0x00019042
		public CameraInput(TextureInput input, IClock clock, params Camera[] cameras)
			: this(input, clock, new Il2CppReferenceArray<Camera>(cameras))
		{
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001AE5B File Offset: 0x0001905B
		public CameraInput(TextureInput input, params Camera[] cameras)
			: this(input, new Il2CppReferenceArray<Camera>(cameras))
		{
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001AE70 File Offset: 0x00019070
		// Note: this type is marked as 'beforefieldinit'.
		static CameraInput()
		{
			Il2CppClassPointerStore<CameraInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "CameraInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraInput>.NativeClassPtr);
			CameraInput.NativeFieldInfoPtr_cameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "cameras");
			CameraInput.NativeFieldInfoPtr_frameSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "frameSkip");
			CameraInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "input");
			CameraInput.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "clock");
			CameraInput.NativeFieldInfoPtr_descriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "descriptor");
			CameraInput.NativeFieldInfoPtr_attachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "attachment");
			CameraInput.NativeFieldInfoPtr_frameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "frameCount");
			CameraInput.NativeFieldInfoPtr_field_Public_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "HDR");
			CameraInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663834);
			CameraInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663835);
			CameraInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663836);
			CameraInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663837);
			CameraInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663838);
			CameraInput.NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663839);
			CameraInput.NativeMethodInfoPtr_ClearFrame_Protected_Virtual_New_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663840);
			CameraInput.NativeMethodInfoPtr_CommitFrame_Protected_Virtual_New_Void_Camera_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, 100663841);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000030C0 File Offset: 0x000012C0
		public CameraInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0001AFE0 File Offset: 0x000191E0
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0001B014 File Offset: 0x00019214
		public unsafe IReadOnlyList<Camera> cameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_cameras);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_cameras), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0001B03C File Offset: 0x0001923C
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0001B064 File Offset: 0x00019264
		public unsafe int frameSkip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_frameSkip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_frameSkip)) = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001B088 File Offset: 0x00019288
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0001B0BC File Offset: 0x000192BC
		public unsafe TextureInput input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001B0E4 File Offset: 0x000192E4
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0001B118 File Offset: 0x00019318
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0001B140 File Offset: 0x00019340
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0001B168 File Offset: 0x00019368
		public unsafe RenderTextureDescriptor descriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_descriptor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_descriptor)) = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0001B18C File Offset: 0x0001938C
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0001B1C0 File Offset: 0x000193C0
		public unsafe CameraInput.CameraInputAttachment attachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_attachment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraInput.CameraInputAttachment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_attachment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001B1E8 File Offset: 0x000193E8
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001B210 File Offset: 0x00019410
		public unsafe int frameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_frameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_frameCount)) = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001B234 File Offset: 0x00019434
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001B25C File Offset: 0x0001945C
		public unsafe bool field_Public_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_field_Public_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput.NativeFieldInfoPtr_field_Public_Boolean_0)) = value;
			}
		}

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeFieldInfoPtr_cameras;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeFieldInfoPtr_frameSkip;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr_descriptor;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr_attachment;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeFieldInfoPtr_frameCount;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Boolean_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrames_Private_IEnumerator_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_ClearFrame_Protected_Virtual_New_Void_RenderTexture_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Protected_Virtual_New_Void_Camera_RenderTexture_0;

		// Token: 0x02000073 RID: 115
		public sealed class CameraInputAttachment : MonoBehaviour
		{
			// Token: 0x06000587 RID: 1415 RVA: 0x0001B280 File Offset: 0x00019480
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CameraInputAttachment()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraInput.CameraInputAttachment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.CameraInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000588 RID: 1416 RVA: 0x0001B2CB File Offset: 0x000194CB
			// Note: this type is marked as 'beforefieldinit'.
			static CameraInputAttachment()
			{
				Il2CppClassPointerStore<CameraInput.CameraInputAttachment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "CameraInputAttachment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraInput.CameraInputAttachment>.NativeClassPtr);
				CameraInput.CameraInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput.CameraInputAttachment>.NativeClassPtr, 100663842);
			}

			// Token: 0x06000589 RID: 1417 RVA: 0x00005DA7 File Offset: 0x00003FA7
			public CameraInputAttachment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000417 RID: 1047
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000074 RID: 116
		[ObfuscatedName("VideoKit.Recorders.Inputs.CameraInput/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600058A RID: 1418 RVA: 0x0001B300 File Offset: 0x00019500
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600058B RID: 1419 RVA: 0x0001B34C File Offset: 0x0001954C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112777, XrefRangeEnd = 1112779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int __ctor_b__4_0(Camera a, Camera b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_Int32_Camera_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600058C RID: 1420 RVA: 0x0001B3CC File Offset: 0x000195CC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique()
			{
				Il2CppClassPointerStore<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr);
				CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, "<>9");
				CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, "<>9__4_0");
				CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, 100663844);
				CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_Int32_Camera_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, 100663845);
			}

			// Token: 0x0600058D RID: 1421 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000197 RID: 407
			// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001B448 File Offset: 0x00019648
			// (set) Token: 0x0600058F RID: 1423 RVA: 0x0001B473 File Offset: 0x00019673
			public unsafe static CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001B488 File Offset: 0x00019688
			// (set) Token: 0x06000591 RID: 1425 RVA: 0x0001B4B3 File Offset: 0x000196B3
			public unsafe static Comparison<Camera> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Camera>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CameraInput.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000418 RID: 1048
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000419 RID: 1049
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x0400041A RID: 1050
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400041B RID: 1051
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__4_0_Internal_Int32_Camera_Camera_0;
		}

		// Token: 0x02000075 RID: 117
		[ObfuscatedName("VideoKit.Recorders.Inputs.CameraInput/<CommitFrames>d__12")]
		public sealed class _CommitFrames_d__12 : global::Il2CppSystem.Object
		{
			// Token: 0x06000592 RID: 1426 RVA: 0x0001B4C8 File Offset: 0x000196C8
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CommitFrames_d__12(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput._CommitFrames_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000593 RID: 1427 RVA: 0x0001B528 File Offset: 0x00019728
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000594 RID: 1428 RVA: 0x0001B56C File Offset: 0x0001976C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112779, XrefRangeEnd = 1112801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700019D RID: 413
			// (get) Token: 0x06000595 RID: 1429 RVA: 0x0001B5BC File Offset: 0x000197BC
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000596 RID: 1430 RVA: 0x0001B614 File Offset: 0x00019814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112801, XrefRangeEnd = 1112807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001B658 File Offset: 0x00019858
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000598 RID: 1432 RVA: 0x0001B6B0 File Offset: 0x000198B0
			// Note: this type is marked as 'beforefieldinit'.
			static _CommitFrames_d__12()
			{
				Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraInput>.NativeClassPtr, "<CommitFrames>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr);
				CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, "<>1__state");
				CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, "<>2__current");
				CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Public_CameraInput_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, "<>4__this");
				CameraInput._CommitFrames_d__12.NativeFieldInfoPtr__yielder_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, "<yielder>5__2");
				CameraInput._CommitFrames_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, 100663846);
				CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, 100663847);
				CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, 100663848);
				CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, 100663849);
				CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, 100663850);
				CameraInput._CommitFrames_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraInput._CommitFrames_d__12>.NativeClassPtr, 100663851);
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x000030C0 File Offset: 0x000012C0
			public _CommitFrames_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x0600059A RID: 1434 RVA: 0x0001B7A4 File Offset: 0x000199A4
			// (set) Token: 0x0600059B RID: 1435 RVA: 0x0001B7CC File Offset: 0x000199CC
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x0600059C RID: 1436 RVA: 0x0001B7F0 File Offset: 0x000199F0
			// (set) Token: 0x0600059D RID: 1437 RVA: 0x0001B824 File Offset: 0x00019A24
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001B84C File Offset: 0x00019A4C
			// (set) Token: 0x0600059F RID: 1439 RVA: 0x0001B880 File Offset: 0x00019A80
			public unsafe CameraInput field_Public_CameraInput_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Public_CameraInput_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraInput>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr_field_Public_CameraInput_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019C RID: 412
			// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0001B8A8 File Offset: 0x00019AA8
			// (set) Token: 0x060005A1 RID: 1441 RVA: 0x0001B8DC File Offset: 0x00019ADC
			public unsafe WaitForEndOfFrame _yielder_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr__yielder_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitForEndOfFrame>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraInput._CommitFrames_d__12.NativeFieldInfoPtr__yielder_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400041C RID: 1052
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400041D RID: 1053
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400041E RID: 1054
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CameraInput_0;

			// Token: 0x0400041F RID: 1055
			private static readonly IntPtr NativeFieldInfoPtr__yielder_5__2;

			// Token: 0x04000420 RID: 1056
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000421 RID: 1057
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000422 RID: 1058
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000423 RID: 1059
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000424 RID: 1060
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000425 RID: 1061
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
