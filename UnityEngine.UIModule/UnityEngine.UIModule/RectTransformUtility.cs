using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	public sealed class RectTransformUtility : Object
	{
		// Token: 0x0600005A RID: 90 RVA: 0x000038F4 File Offset: 0x00001AF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1176056, RefRangeEnd = 1176057, XrefRangeStart = 1176051, XrefRangeEnd = 1176056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PixelAdjustPoint(Vector2 point, Transform elementTransform, Canvas canvas)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementTransform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_PixelAdjustPoint_Public_Static_Vector2_Vector2_Transform_Canvas_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003978 File Offset: 0x00001B78
		[CallerCount(78)]
		[CachedScanResults(RefRangeStart = 1176062, RefRangeEnd = 1176140, XrefRangeStart = 1176057, XrefRangeEnd = 1176062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect PixelAdjustRect(RectTransform rectTransform, Canvas canvas)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rectTransform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_PixelAdjustRect_Public_Static_Rect_RectTransform_Canvas_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000039E8 File Offset: 0x00001BE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176140, XrefRangeEnd = 1176145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PointInRectangle(Vector2 screenPoint, RectTransform rect, Camera cam, Vector4 offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenPoint;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rect);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_PointInRectangle_Private_Static_Boolean_Vector2_RectTransform_Camera_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003A80 File Offset: 0x00001C80
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1176158, RefRangeEnd = 1176166, XrefRangeStart = 1176145, XrefRangeEnd = 1176158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenPoint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_RectangleContainsScreenPoint_Public_Static_Boolean_RectTransform_Vector2_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003B04 File Offset: 0x00001D04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176174, RefRangeEnd = 1176176, XrefRangeStart = 1176166, XrefRangeEnd = 1176174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam, Vector4 offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenPoint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_RectangleContainsScreenPoint_Public_Static_Boolean_RectTransform_Vector2_Camera_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003B9C File Offset: 0x00001D9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176208, RefRangeEnd = 1176210, XrefRangeStart = 1176176, XrefRangeEnd = 1176208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ScreenPointToWorldPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector3 worldPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenPoint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &worldPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_ScreenPointToWorldPointInRectangle_Public_Static_Boolean_RectTransform_Vector2_Camera_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003C34 File Offset: 0x00001E34
		[CallerCount(60)]
		[CachedScanResults(RefRangeStart = 1176216, RefRangeEnd = 1176276, XrefRangeStart = 1176210, XrefRangeEnd = 1176216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ScreenPointToLocalPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector2 localPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenPoint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &localPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_ScreenPointToLocalPointInRectangle_Public_Static_Boolean_RectTransform_Vector2_Camera_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003CCC File Offset: 0x00001ECC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1176285, RefRangeEnd = 1176286, XrefRangeStart = 1176276, XrefRangeEnd = 1176285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Ray ScreenPointToRay(Camera cam, Vector2 screenPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_ScreenPointToRay_Public_Static_Ray_Camera_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003D38 File Offset: 0x00001F38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176291, RefRangeEnd = 1176293, XrefRangeStart = 1176286, XrefRangeEnd = 1176291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 WorldToScreenPoint(Camera cam, Vector3 worldPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_WorldToScreenPoint_Public_Static_Vector2_Camera_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003DA4 File Offset: 0x00001FA4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1176320, RefRangeEnd = 1176325, XrefRangeStart = 1176293, XrefRangeEnd = 1176320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlipLayoutOnAxis(RectTransform rect, int axis, bool keepPositioning, bool recursive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepPositioning;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recursive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_FlipLayoutOnAxis_Public_Static_Void_RectTransform_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003E28 File Offset: 0x00002028
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1176355, RefRangeEnd = 1176358, XrefRangeStart = 1176325, XrefRangeEnd = 1176355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlipLayoutAxes(RectTransform rect, bool keepPositioning, bool recursive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepPositioning;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recursive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_FlipLayoutAxes_Public_Static_Void_RectTransform_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003E98 File Offset: 0x00002098
		[CallerCount(0)]
		public unsafe static Vector2 GetTransposed(Vector2 input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_GetTransposed_Private_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003EEC File Offset: 0x000020EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176358, XrefRangeEnd = 1176360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PixelAdjustPoint_Injected(ref Vector2 point, Transform elementTransform, Canvas canvas, out Vector2 ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &point;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementTransform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_PixelAdjustPoint_Injected_Private_Static_Void_byref_Vector2_Transform_Canvas_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003F78 File Offset: 0x00002178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176360, XrefRangeEnd = 1176362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PixelAdjustRect_Injected(RectTransform rectTransform, Canvas canvas, out Rect ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rectTransform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_PixelAdjustRect_Injected_Private_Static_Void_RectTransform_Canvas_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003FF0 File Offset: 0x000021F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176362, XrefRangeEnd = 1176364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PointInRectangle_Injected(ref Vector2 screenPoint, RectTransform rect, Camera cam, ref Vector4 offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &screenPoint;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rect);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectTransformUtility.NativeMethodInfoPtr_PointInRectangle_Injected_Private_Static_Boolean_byref_Vector2_RectTransform_Camera_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004088 File Offset: 0x00002288
		// Note: this type is marked as 'beforefieldinit'.
		static RectTransformUtility()
		{
			Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIModule.dll", "UnityEngine", "RectTransformUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr);
			RectTransformUtility.NativeFieldInfoPtr_s_Corners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, "s_Corners");
			RectTransformUtility.NativeMethodInfoPtr_PixelAdjustPoint_Public_Static_Vector2_Vector2_Transform_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663338);
			RectTransformUtility.NativeMethodInfoPtr_PixelAdjustRect_Public_Static_Rect_RectTransform_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663339);
			RectTransformUtility.NativeMethodInfoPtr_PointInRectangle_Private_Static_Boolean_Vector2_RectTransform_Camera_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663340);
			RectTransformUtility.NativeMethodInfoPtr_RectangleContainsScreenPoint_Public_Static_Boolean_RectTransform_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663341);
			RectTransformUtility.NativeMethodInfoPtr_RectangleContainsScreenPoint_Public_Static_Boolean_RectTransform_Vector2_Camera_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663342);
			RectTransformUtility.NativeMethodInfoPtr_ScreenPointToWorldPointInRectangle_Public_Static_Boolean_RectTransform_Vector2_Camera_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663343);
			RectTransformUtility.NativeMethodInfoPtr_ScreenPointToLocalPointInRectangle_Public_Static_Boolean_RectTransform_Vector2_Camera_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663344);
			RectTransformUtility.NativeMethodInfoPtr_ScreenPointToRay_Public_Static_Ray_Camera_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663345);
			RectTransformUtility.NativeMethodInfoPtr_WorldToScreenPoint_Public_Static_Vector2_Camera_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663346);
			RectTransformUtility.NativeMethodInfoPtr_FlipLayoutOnAxis_Public_Static_Void_RectTransform_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663347);
			RectTransformUtility.NativeMethodInfoPtr_FlipLayoutAxes_Public_Static_Void_RectTransform_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663348);
			RectTransformUtility.NativeMethodInfoPtr_GetTransposed_Private_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663349);
			RectTransformUtility.NativeMethodInfoPtr_PixelAdjustPoint_Injected_Private_Static_Void_byref_Vector2_Transform_Canvas_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663351);
			RectTransformUtility.NativeMethodInfoPtr_PixelAdjustRect_Injected_Private_Static_Void_RectTransform_Canvas_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663352);
			RectTransformUtility.NativeMethodInfoPtr_PointInRectangle_Injected_Private_Static_Boolean_byref_Vector2_RectTransform_Camera_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectTransformUtility>.NativeClassPtr, 100663353);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000041F8 File Offset: 0x000023F8
		public RectTransformUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00004204 File Offset: 0x00002404
		// (set) Token: 0x0600006C RID: 108 RVA: 0x0000422F File Offset: 0x0000242F
		public unsafe static Il2CppStructArray<Vector3> s_Corners
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RectTransformUtility.NativeFieldInfoPtr_s_Corners, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RectTransformUtility.NativeFieldInfoPtr_s_Corners, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004244 File Offset: 0x00002444
		public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, null);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000037A1 File Offset: 0x000019A1
		public static Bounds CalculateRelativeRectTransformBounds(Transform root, Transform child)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004260 File Offset: 0x00002460
		public static Bounds CalculateRelativeRectTransformBounds(Transform trans)
		{
			return RectTransformUtility.CalculateRelativeRectTransformBounds(trans, trans);
		}

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_s_Corners;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_PixelAdjustPoint_Public_Static_Vector2_Vector2_Transform_Canvas_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_PixelAdjustRect_Public_Static_Rect_RectTransform_Canvas_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_PointInRectangle_Private_Static_Boolean_Vector2_RectTransform_Camera_Vector4_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_RectangleContainsScreenPoint_Public_Static_Boolean_RectTransform_Vector2_Camera_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_RectangleContainsScreenPoint_Public_Static_Boolean_RectTransform_Vector2_Camera_Vector4_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_ScreenPointToWorldPointInRectangle_Public_Static_Boolean_RectTransform_Vector2_Camera_byref_Vector3_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_ScreenPointToLocalPointInRectangle_Public_Static_Boolean_RectTransform_Vector2_Camera_byref_Vector2_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_ScreenPointToRay_Public_Static_Ray_Camera_Vector2_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_WorldToScreenPoint_Public_Static_Vector2_Camera_Vector3_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_FlipLayoutOnAxis_Public_Static_Void_RectTransform_Int32_Boolean_Boolean_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_FlipLayoutAxes_Public_Static_Void_RectTransform_Boolean_Boolean_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_GetTransposed_Private_Static_Vector2_Vector2_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_PixelAdjustPoint_Injected_Private_Static_Void_byref_Vector2_Transform_Canvas_byref_Vector2_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_PixelAdjustRect_Injected_Private_Static_Void_RectTransform_Canvas_byref_Rect_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_PointInRectangle_Injected_Private_Static_Boolean_byref_Vector2_RectTransform_Camera_byref_Vector4_0;
	}
}
