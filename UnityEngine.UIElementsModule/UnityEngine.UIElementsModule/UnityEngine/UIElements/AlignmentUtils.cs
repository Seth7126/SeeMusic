using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000004 RID: 4
	public static class AlignmentUtils : Object
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002164 File Offset: 0x00000364
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 620405, RefRangeEnd = 620409, XrefRangeStart = 620404, XrefRangeEnd = 620405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float RoundToPixelGrid(float v, float pixelsPerPoint, float offset = 0.02f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AlignmentUtils.NativeMethodInfoPtr_RoundToPixelGrid_Internal_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E0 File Offset: 0x000003E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 620410, RefRangeEnd = 620412, XrefRangeStart = 620409, XrefRangeEnd = 620410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float CeilToPixelGrid(float v, float pixelsPerPoint, float offset = -0.02f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AlignmentUtils.NativeMethodInfoPtr_CeilToPixelGrid_Internal_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000225C File Offset: 0x0000045C
		// Note: this type is marked as 'beforefieldinit'.
		static AlignmentUtils()
		{
			Il2CppClassPointerStore<AlignmentUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "AlignmentUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AlignmentUtils>.NativeClassPtr);
			AlignmentUtils.NativeMethodInfoPtr_RoundToPixelGrid_Internal_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlignmentUtils>.NativeClassPtr, 100663299);
			AlignmentUtils.NativeMethodInfoPtr_CeilToPixelGrid_Internal_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlignmentUtils>.NativeClassPtr, 100663300);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022B4 File Offset: 0x000004B4
		public AlignmentUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022C0 File Offset: 0x000004C0
		public static float FloorToPixelGrid(float v, float pixelsPerPoint, [Optional] float offset)
		{
			return Mathf.Floor(v * pixelsPerPoint + offset) / pixelsPerPoint;
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_RoundToPixelGrid_Internal_Static_Single_Single_Single_Single_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_CeilToPixelGrid_Internal_Static_Single_Single_Single_Single_0;
	}
}
