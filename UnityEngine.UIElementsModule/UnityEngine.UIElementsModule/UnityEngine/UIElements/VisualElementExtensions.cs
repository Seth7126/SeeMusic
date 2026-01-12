using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000EC RID: 236
	public static class VisualElementExtensions : Object
	{
		// Token: 0x06000B13 RID: 2835 RVA: 0x00038A54 File Offset: 0x00036C54
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 633701, RefRangeEnd = 633710, XrefRangeStart = 633698, XrefRangeEnd = 633701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddManipulator(this VisualElement ele, IManipulator manipulator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ele);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(manipulator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementExtensions.NativeMethodInfoPtr_AddManipulator_Public_Static_Void_VisualElement_IManipulator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00038AB8 File Offset: 0x00036CB8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 633713, RefRangeEnd = 633719, XrefRangeStart = 633710, XrefRangeEnd = 633713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveManipulator(this VisualElement ele, IManipulator manipulator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ele);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(manipulator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementExtensions.NativeMethodInfoPtr_RemoveManipulator_Public_Static_Void_VisualElement_IManipulator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00038B1C File Offset: 0x00036D1C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 633723, RefRangeEnd = 633730, XrefRangeStart = 633719, XrefRangeEnd = 633723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 WorldToLocal(this VisualElement ele, Vector2 p)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ele);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementExtensions.NativeMethodInfoPtr_WorldToLocal_Public_Static_Vector2_VisualElement_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00038B88 File Offset: 0x00036D88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633734, RefRangeEnd = 633735, XrefRangeStart = 633730, XrefRangeEnd = 633734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 LocalToWorld(this VisualElement ele, Vector2 p)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ele);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementExtensions.NativeMethodInfoPtr_LocalToWorld_Public_Static_Vector2_VisualElement_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00038BF4 File Offset: 0x00036DF4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 633740, RefRangeEnd = 633744, XrefRangeStart = 633735, XrefRangeEnd = 633740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect WorldToLocal(this VisualElement ele, Rect r)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ele);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementExtensions.NativeMethodInfoPtr_WorldToLocal_Public_Static_Rect_VisualElement_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00038C60 File Offset: 0x00036E60
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementExtensions()
		{
			Il2CppClassPointerStore<VisualElementExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementExtensions>.NativeClassPtr);
			VisualElementExtensions.NativeMethodInfoPtr_AddManipulator_Public_Static_Void_VisualElement_IManipulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementExtensions>.NativeClassPtr, 100664679);
			VisualElementExtensions.NativeMethodInfoPtr_RemoveManipulator_Public_Static_Void_VisualElement_IManipulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementExtensions>.NativeClassPtr, 100664680);
			VisualElementExtensions.NativeMethodInfoPtr_WorldToLocal_Public_Static_Vector2_VisualElement_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementExtensions>.NativeClassPtr, 100664681);
			VisualElementExtensions.NativeMethodInfoPtr_LocalToWorld_Public_Static_Vector2_VisualElement_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementExtensions>.NativeClassPtr, 100664682);
			VisualElementExtensions.NativeMethodInfoPtr_WorldToLocal_Public_Static_Rect_VisualElement_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementExtensions>.NativeClassPtr, 100664683);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualElementExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00038CF4 File Offset: 0x00036EF4
		public static Rect LocalToWorld(VisualElement ele, Rect r)
		{
			bool flag = ele == null;
			if (flag)
			{
				throw new ArgumentNullException("ele");
			}
			return VisualElement.CalculateConservativeRect(ele.worldTransformRef, r);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00038D28 File Offset: 0x00036F28
		public static Vector2 ChangeCoordinatesTo(VisualElement src, VisualElement dest, Vector2 point)
		{
			return dest.WorldToLocal(src.LocalToWorld(point));
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00038D48 File Offset: 0x00036F48
		public static Rect ChangeCoordinatesTo(VisualElement src, VisualElement dest, Rect rect)
		{
			return dest.WorldToLocal(VisualElementExtensions.LocalToWorld(src, rect));
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00003789 File Offset: 0x00001989
		public static void StretchToParentSize(VisualElement elem)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00003789 File Offset: 0x00001989
		public static void StretchToParentWidth(VisualElement elem)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400081E RID: 2078
		private static readonly IntPtr NativeMethodInfoPtr_AddManipulator_Public_Static_Void_VisualElement_IManipulator_0;

		// Token: 0x0400081F RID: 2079
		private static readonly IntPtr NativeMethodInfoPtr_RemoveManipulator_Public_Static_Void_VisualElement_IManipulator_0;

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeMethodInfoPtr_WorldToLocal_Public_Static_Vector2_VisualElement_Vector2_0;

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeMethodInfoPtr_LocalToWorld_Public_Static_Vector2_VisualElement_Vector2_0;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeMethodInfoPtr_WorldToLocal_Public_Static_Rect_VisualElement_Rect_0;
	}
}
