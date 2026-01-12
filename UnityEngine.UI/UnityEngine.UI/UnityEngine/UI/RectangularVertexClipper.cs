using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UI
{
	// Token: 0x0200000E RID: 14
	public class RectangularVertexClipper : Object
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00004EA0 File Offset: 0x000030A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 988118, RefRangeEnd = 988119, XrefRangeStart = 988108, XrefRangeEnd = 988118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect GetCanvasRect(RectTransform t, Canvas c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectangularVertexClipper.NativeMethodInfoPtr_GetCanvasRect_Public_Rect_RectTransform_Canvas_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004F20 File Offset: 0x00003120
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 988127, RefRangeEnd = 988128, XrefRangeStart = 988119, XrefRangeEnd = 988127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectangularVertexClipper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RectangularVertexClipper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectangularVertexClipper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004F6C File Offset: 0x0000316C
		// Note: this type is marked as 'beforefieldinit'.
		static RectangularVertexClipper()
		{
			Il2CppClassPointerStore<RectangularVertexClipper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "RectangularVertexClipper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RectangularVertexClipper>.NativeClassPtr);
			RectangularVertexClipper.NativeFieldInfoPtr_m_WorldCorners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangularVertexClipper>.NativeClassPtr, "m_WorldCorners");
			RectangularVertexClipper.NativeFieldInfoPtr_m_CanvasCorners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangularVertexClipper>.NativeClassPtr, "m_CanvasCorners");
			RectangularVertexClipper.NativeMethodInfoPtr_GetCanvasRect_Public_Rect_RectTransform_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectangularVertexClipper>.NativeClassPtr, 100663383);
			RectangularVertexClipper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectangularVertexClipper>.NativeClassPtr, 100663384);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000025B8 File Offset: 0x000007B8
		public RectangularVertexClipper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004FEC File Offset: 0x000031EC
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00005020 File Offset: 0x00003220
		public unsafe Il2CppStructArray<Vector3> m_WorldCorners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectangularVertexClipper.NativeFieldInfoPtr_m_WorldCorners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectangularVertexClipper.NativeFieldInfoPtr_m_WorldCorners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005048 File Offset: 0x00003248
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000507C File Offset: 0x0000327C
		public unsafe Il2CppStructArray<Vector3> m_CanvasCorners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectangularVertexClipper.NativeFieldInfoPtr_m_CanvasCorners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectangularVertexClipper.NativeFieldInfoPtr_m_CanvasCorners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldCorners;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_m_CanvasCorners;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_GetCanvasRect_Public_Rect_RectTransform_Canvas_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
