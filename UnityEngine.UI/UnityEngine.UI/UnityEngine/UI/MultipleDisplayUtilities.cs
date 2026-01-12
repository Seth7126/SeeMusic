using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200005B RID: 91
	public static class MultipleDisplayUtilities : Object
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x0002054C File Offset: 0x0001E74C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 999288, RefRangeEnd = 999292, XrefRangeStart = 999286, XrefRangeEnd = 999288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetRelativeMousePositionForDrag(PointerEventData eventData, ref Vector2 position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultipleDisplayUtilities.NativeMethodInfoPtr_GetRelativeMousePositionForDrag_Public_Static_Boolean_PointerEventData_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000205B8 File Offset: 0x0001E7B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 999308, RefRangeEnd = 999311, XrefRangeStart = 999292, XrefRangeEnd = 999308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 RelativeMouseAtScaled(Vector2 position)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultipleDisplayUtilities.NativeMethodInfoPtr_RelativeMouseAtScaled_Public_Static_Vector3_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0002060C File Offset: 0x0001E80C
		// Note: this type is marked as 'beforefieldinit'.
		static MultipleDisplayUtilities()
		{
			Il2CppClassPointerStore<MultipleDisplayUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "MultipleDisplayUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultipleDisplayUtilities>.NativeClassPtr);
			MultipleDisplayUtilities.NativeMethodInfoPtr_GetRelativeMousePositionForDrag_Public_Static_Boolean_PointerEventData_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultipleDisplayUtilities>.NativeClassPtr, 100664157);
			MultipleDisplayUtilities.NativeMethodInfoPtr_RelativeMouseAtScaled_Public_Static_Vector3_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultipleDisplayUtilities>.NativeClassPtr, 100664158);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000025B8 File Offset: 0x000007B8
		public MultipleDisplayUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_GetRelativeMousePositionForDrag_Public_Static_Boolean_PointerEventData_byref_Vector2_0;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_RelativeMouseAtScaled_Public_Static_Vector3_Vector2_0;
	}
}
