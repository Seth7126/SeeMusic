using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using NatML.API.Types;
using NatML.Types;
using Unity.Collections;
using UnityEngine;

namespace NatML.Features
{
	// Token: 0x02000036 RID: 54
	public sealed class MLImageFeature : MLFeature
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000E018 File Offset: 0x0000C218
		public unsafe int width
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1121924, RefRangeEnd = 1121940, XrefRangeStart = 1121921, XrefRangeEnd = 1121924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_get_width_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000E068 File Offset: 0x0000C268
		public unsafe int height
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1121943, RefRangeEnd = 1121959, XrefRangeStart = 1121940, XrefRangeEnd = 1121943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_get_height_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000E0B8 File Offset: 0x0000C2B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121959, XrefRangeEnd = 1121963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLImageFeature(int width, int height)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000E128 File Offset: 0x0000C328
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1121979, RefRangeEnd = 1121982, XrefRangeStart = 1121963, XrefRangeEnd = 1121979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLImageFeature(Texture2D texture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000E18C File Offset: 0x0000C38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121982, XrefRangeEnd = 1121990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLImageFeature(Il2CppStructArray<Color32> colorBuffer, int width, int height)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Color32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000E214 File Offset: 0x0000C414
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1122002, RefRangeEnd = 1122005, XrefRangeStart = 1121990, XrefRangeEnd = 1122002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLImageFeature(Il2CppStructArray<byte> pixelBuffer, int width, int height)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000E29C File Offset: 0x0000C49C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122005, XrefRangeEnd = 1122009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLImageFeature(NativeArray<byte> pixelBuffer, int width, int height)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000E324 File Offset: 0x0000C524
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1122019, RefRangeEnd = 1122022, XrefRangeStart = 1122009, XrefRangeEnd = 1122019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLImageFeature(void* pixelBuffer, int width, int height)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000E3AC File Offset: 0x0000C5AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122022, XrefRangeEnd = 1122064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLImageFeature(MLCloudFeature feature)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(feature));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000E414 File Offset: 0x0000C614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122064, XrefRangeEnd = 1122068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(MLImageFeature destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000E470 File Offset: 0x0000C670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122068, XrefRangeEnd = 1122078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(MLImageFeature destination, Rect rect, float rotation = 0f, Color32 background = default(Color32))
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref background;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_Rect_Single_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000E504 File Offset: 0x0000C704
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1122094, RefRangeEnd = 1122097, XrefRangeStart = 1122078, XrefRangeEnd = 1122094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(MLImageFeature destination, RectInt rect, float rotation = 0f, Color32 background = default(Color32))
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref background;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_RectInt_Single_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000E598 File Offset: 0x0000C798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1122117, RefRangeEnd = 1122118, XrefRangeStart = 1122097, XrefRangeEnd = 1122117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Texture2D destination, bool upload = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upload;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_Texture2D_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000E604 File Offset: 0x0000C804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122118, XrefRangeEnd = 1122125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture2D ToTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_ToTexture_Public_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000E65C File Offset: 0x0000C85C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1122143, RefRangeEnd = 1122145, XrefRangeStart = 1122125, XrefRangeEnd = 1122143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 TransformPoint(Vector2 point, MLImageType featureType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(featureType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_TransformPoint_Public_Vector2_Vector2_MLImageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000E6D8 File Offset: 0x0000C8D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122145, XrefRangeEnd = 1122150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect TransformRect(Rect rect, MLImageType featureType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(featureType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_TransformRect_Public_Rect_Rect_MLImageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000E754 File Offset: 0x0000C954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122150, XrefRangeEnd = 1122184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> NonMaxSuppression(IReadOnlyList<Rect> rects, IReadOnlyList<float> scores, float maxIoU)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scores);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxIoU;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_NonMaxSuppression_Public_Static_Il2CppStructArray_1_Int32_IReadOnlyList_1_Rect_IReadOnlyList_1_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000E7E0 File Offset: 0x0000C9E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1122199, RefRangeEnd = 1122200, XrefRangeStart = 1122184, XrefRangeEnd = 1122199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float IntersectionOverUnion(Rect a, Rect b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_IntersectionOverUnion_Public_Static_Single_Rect_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000E848 File Offset: 0x0000CA48
		[CallerCount(0)]
		public unsafe ref byte GetPinnableReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_GetPinnableReference_Public_byref_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref byte>(intPtr3) : null;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000E8A0 File Offset: 0x0000CAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122200, XrefRangeEnd = 1122210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLEdgeFeature NatML_Features_IMLEdgeFeature_Create(MLFeatureType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000E908 File Offset: 0x0000CB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122210, XrefRangeEnd = 1122238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLCloudFeature NatML_Features_IMLCloudFeature_Create(MLFeatureType _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MLCloudFeature(intPtr);
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000E96C File Offset: 0x0000CB6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1122244, RefRangeEnd = 1122246, XrefRangeStart = 1122238, XrefRangeEnd = 1122244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ToPixelBuffer(Il2CppStructArray<Color32> colorBuffer, int width, int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLImageFeature.NativeMethodInfoPtr_ToPixelBuffer_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Color32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
		// Note: this type is marked as 'beforefieldinit'.
		static MLImageFeature()
		{
			Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLImageFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr);
			MLImageFeature.NativeFieldInfoPtr_mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, "mean");
			MLImageFeature.NativeFieldInfoPtr_std = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, "std");
			MLImageFeature.NativeFieldInfoPtr_aspectMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, "aspectMode");
			MLImageFeature.NativeFieldInfoPtr_pixelBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, "pixelBuffer");
			MLImageFeature.NativeFieldInfoPtr_nativeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, "nativeBuffer");
			MLImageFeature.NativeMethodInfoPtr_get_width_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663566);
			MLImageFeature.NativeMethodInfoPtr_get_height_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663567);
			MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663568);
			MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663569);
			MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Color32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663570);
			MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663571);
			MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663572);
			MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663573);
			MLImageFeature.NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663574);
			MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663575);
			MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_Rect_Single_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663576);
			MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_RectInt_Single_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663577);
			MLImageFeature.NativeMethodInfoPtr_CopyTo_Public_Void_Texture2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663578);
			MLImageFeature.NativeMethodInfoPtr_ToTexture_Public_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663579);
			MLImageFeature.NativeMethodInfoPtr_TransformPoint_Public_Vector2_Vector2_MLImageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663580);
			MLImageFeature.NativeMethodInfoPtr_TransformRect_Public_Rect_Rect_MLImageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663581);
			MLImageFeature.NativeMethodInfoPtr_NonMaxSuppression_Public_Static_Il2CppStructArray_1_Int32_IReadOnlyList_1_Rect_IReadOnlyList_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663582);
			MLImageFeature.NativeMethodInfoPtr_IntersectionOverUnion_Public_Static_Single_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663583);
			MLImageFeature.NativeMethodInfoPtr_GetPinnableReference_Public_byref_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663584);
			MLImageFeature.NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663585);
			MLImageFeature.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663586);
			MLImageFeature.NativeMethodInfoPtr_ToPixelBuffer_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Color32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLImageFeature>.NativeClassPtr, 100663587);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000BB9B File Offset: 0x00009D9B
		public MLImageFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000EC64 File Offset: 0x0000CE64
		public unsafe Vector4 mean
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_mean);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_mean)) = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000EC88 File Offset: 0x0000CE88
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000ECB0 File Offset: 0x0000CEB0
		public unsafe Vector4 std
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_std);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_std)) = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000ECD4 File Offset: 0x0000CED4
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000ECFC File Offset: 0x0000CEFC
		public unsafe AspectMode aspectMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_aspectMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_aspectMode)) = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000ED20 File Offset: 0x0000CF20
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000ED54 File Offset: 0x0000CF54
		public unsafe Il2CppStructArray<byte> pixelBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_pixelBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_pixelBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000ED7C File Offset: 0x0000CF7C
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		public unsafe void* nativeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_nativeBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLImageFeature.NativeFieldInfoPtr_nativeBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeFieldInfoPtr_mean;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr_std;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_aspectMode;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr_pixelBuffer;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr_nativeBuffer;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Int32_0;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Int32_0;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Texture2D_0;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Color32_Int32_Int32_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_Int32_Int32_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_Rect_Single_Color32_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_MLImageFeature_RectInt_Single_Color32_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Texture2D_Boolean_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_ToTexture_Public_Texture2D_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_TransformPoint_Public_Vector2_Vector2_MLImageType_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_TransformRect_Public_Rect_Rect_MLImageType_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_NonMaxSuppression_Public_Static_Il2CppStructArray_1_Int32_IReadOnlyList_1_Rect_IReadOnlyList_1_Single_Single_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_IntersectionOverUnion_Public_Static_Single_Rect_Rect_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_GetPinnableReference_Public_byref_Byte_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_ToPixelBuffer_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Color32_Int32_Int32_0;
	}
}
