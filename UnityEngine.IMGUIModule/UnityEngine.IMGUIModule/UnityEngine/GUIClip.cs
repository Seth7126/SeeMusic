using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000028 RID: 40
	public sealed class GUIClip : Object
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000091B8 File Offset: 0x000073B8
		public unsafe static Rect visibleRect
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084476, XrefRangeEnd = 1084478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_get_visibleRect_Internal_Static_get_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000091FC File Offset: 0x000073FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084478, XrefRangeEnd = 1084480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scrollOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_Push_Internal_Static_Void_Rect_Vector2_Vector2_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000927C File Offset: 0x0000747C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1084482, RefRangeEnd = 1084483, XrefRangeStart = 1084480, XrefRangeEnd = 1084482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Pop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_Pop_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000092B0 File Offset: 0x000074B0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1084485, RefRangeEnd = 1084489, XrefRangeStart = 1084483, XrefRangeEnd = 1084485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_GetCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_GetCount_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000092F4 File Offset: 0x000074F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084489, XrefRangeEnd = 1084491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 Unclip_Vector2(Vector2 pos)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Unclip_Vector2_Private_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00009348 File Offset: 0x00007548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084491, XrefRangeEnd = 1084493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 UnclipToWindow_Vector2(Vector2 pos)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_UnclipToWindow_Vector2_Private_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000939C File Offset: 0x0000759C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084493, XrefRangeEnd = 1084495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 GetMatrix()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_GetMatrix_Internal_Static_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000093E0 File Offset: 0x000075E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084495, XrefRangeEnd = 1084497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMatrix(Matrix4x4 m)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref m;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_SetMatrix_Internal_Static_Void_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00009428 File Offset: 0x00007628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084497, XrefRangeEnd = 1084499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_PushParentClip(Matrix4x4 objectTransform, Rect clipRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectTransform;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_PushParentClip_Internal_Static_Void_Matrix4x4_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00009480 File Offset: 0x00007680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084499, XrefRangeEnd = 1084501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_PushParentClip(Matrix4x4 renderTransform, Matrix4x4 inputTransform, Rect clipRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderTransform;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputTransform;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_PushParentClip_Internal_Static_Void_Matrix4x4_Matrix4x4_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000094EC File Offset: 0x000076EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084501, XrefRangeEnd = 1084503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_PopParentClip()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_PopParentClip_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00009520 File Offset: 0x00007720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084503, XrefRangeEnd = 1084505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scrollOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Push_Internal_Static_Void_Rect_Vector2_Vector2_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000095A0 File Offset: 0x000077A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1084482, RefRangeEnd = 1084483, XrefRangeStart = 1084482, XrefRangeEnd = 1084483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Pop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Pop_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000095D4 File Offset: 0x000077D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1084507, RefRangeEnd = 1084508, XrefRangeStart = 1084505, XrefRangeEnd = 1084507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 Unclip(Vector2 pos)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Unclip_Public_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00009628 File Offset: 0x00007828
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1084510, RefRangeEnd = 1084511, XrefRangeStart = 1084508, XrefRangeEnd = 1084510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 UnclipToWindow(Vector2 pos)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_UnclipToWindow_Public_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000967C File Offset: 0x0000787C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084511, XrefRangeEnd = 1084513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_visibleRect_Injected(out Rect ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_get_visibleRect_Injected_Private_Static_Void_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000096C4 File Offset: 0x000078C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084513, XrefRangeEnd = 1084515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Push_Injected(ref Rect screenRect, ref Vector2 scrollOffset, ref Vector2 renderOffset, bool resetOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scrollOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_Push_Injected_Private_Static_Void_byref_Rect_byref_Vector2_byref_Vector2_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00009748 File Offset: 0x00007948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084515, XrefRangeEnd = 1084517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unclip_Vector2_Injected(ref Vector2 pos, out Vector2 ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Unclip_Vector2_Injected_Private_Static_Void_byref_Vector2_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000097A4 File Offset: 0x000079A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084517, XrefRangeEnd = 1084519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnclipToWindow_Vector2_Injected(ref Vector2 pos, out Vector2 ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_UnclipToWindow_Vector2_Injected_Private_Static_Void_byref_Vector2_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00009800 File Offset: 0x00007A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084519, XrefRangeEnd = 1084521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetMatrix_Injected(out Matrix4x4 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_GetMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00009848 File Offset: 0x00007A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084521, XrefRangeEnd = 1084523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMatrix_Injected(ref Matrix4x4 m)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &m;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_SetMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00009890 File Offset: 0x00007A90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084523, XrefRangeEnd = 1084525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_PushParentClip_Injected(ref Matrix4x4 renderTransform, ref Matrix4x4 inputTransform, ref Rect clipRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &renderTransform;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inputTransform;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &clipRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.NativeMethodInfoPtr_Internal_PushParentClip_Injected_Private_Static_Void_byref_Matrix4x4_byref_Matrix4x4_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009900 File Offset: 0x00007B00
		// Note: this type is marked as 'beforefieldinit'.
		static GUIClip()
		{
			Il2CppClassPointerStore<GUIClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIClip>.NativeClassPtr);
			GUIClip.NativeMethodInfoPtr_get_visibleRect_Internal_Static_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663464);
			GUIClip.NativeMethodInfoPtr_Internal_Push_Internal_Static_Void_Rect_Vector2_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663465);
			GUIClip.NativeMethodInfoPtr_Internal_Pop_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663466);
			GUIClip.NativeMethodInfoPtr_Internal_GetCount_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663467);
			GUIClip.NativeMethodInfoPtr_Unclip_Vector2_Private_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663468);
			GUIClip.NativeMethodInfoPtr_UnclipToWindow_Vector2_Private_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663469);
			GUIClip.NativeMethodInfoPtr_GetMatrix_Internal_Static_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663470);
			GUIClip.NativeMethodInfoPtr_SetMatrix_Internal_Static_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663471);
			GUIClip.NativeMethodInfoPtr_Internal_PushParentClip_Internal_Static_Void_Matrix4x4_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663472);
			GUIClip.NativeMethodInfoPtr_Internal_PushParentClip_Internal_Static_Void_Matrix4x4_Matrix4x4_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663473);
			GUIClip.NativeMethodInfoPtr_Internal_PopParentClip_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663474);
			GUIClip.NativeMethodInfoPtr_Push_Internal_Static_Void_Rect_Vector2_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663475);
			GUIClip.NativeMethodInfoPtr_Pop_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663476);
			GUIClip.NativeMethodInfoPtr_Unclip_Public_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663477);
			GUIClip.NativeMethodInfoPtr_UnclipToWindow_Public_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663478);
			GUIClip.NativeMethodInfoPtr_get_visibleRect_Injected_Private_Static_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663479);
			GUIClip.NativeMethodInfoPtr_Internal_Push_Injected_Private_Static_Void_byref_Rect_byref_Vector2_byref_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663480);
			GUIClip.NativeMethodInfoPtr_Unclip_Vector2_Injected_Private_Static_Void_byref_Vector2_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663481);
			GUIClip.NativeMethodInfoPtr_UnclipToWindow_Vector2_Injected_Private_Static_Void_byref_Vector2_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663482);
			GUIClip.NativeMethodInfoPtr_GetMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663483);
			GUIClip.NativeMethodInfoPtr_SetMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663484);
			GUIClip.NativeMethodInfoPtr_Internal_PushParentClip_Injected_Private_Static_Void_byref_Matrix4x4_byref_Matrix4x4_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, 100663485);
			GUIClip.get_enabledDelegateField = IL2CPP.ResolveICall<GUIClip.get_enabledDelegate>("UnityEngine.GUIClip::get_enabled");
			GUIClip.ReapplyDelegateField = IL2CPP.ResolveICall<GUIClip.ReapplyDelegate>("UnityEngine.GUIClip::Reapply");
			GUIClip.get_topmostRect_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.get_topmostRect_InjectedDelegate>("UnityEngine.GUIClip::get_topmostRect_Injected");
			GUIClip.GetTopRect_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.GetTopRect_InjectedDelegate>("UnityEngine.GUIClip::GetTopRect_Injected");
			GUIClip.Unclip_Rect_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.Unclip_Rect_InjectedDelegate>("UnityEngine.GUIClip::Unclip_Rect_Injected");
			GUIClip.Clip_Vector2_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.Clip_Vector2_InjectedDelegate>("UnityEngine.GUIClip::Clip_Vector2_Injected");
			GUIClip.Internal_Clip_Rect_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.Internal_Clip_Rect_InjectedDelegate>("UnityEngine.GUIClip::Internal_Clip_Rect_Injected");
			GUIClip.UnclipToWindow_Rect_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.UnclipToWindow_Rect_InjectedDelegate>("UnityEngine.GUIClip::UnclipToWindow_Rect_Injected");
			GUIClip.ClipToWindow_Vector2_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.ClipToWindow_Vector2_InjectedDelegate>("UnityEngine.GUIClip::ClipToWindow_Vector2_Injected");
			GUIClip.ClipToWindow_Rect_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.ClipToWindow_Rect_InjectedDelegate>("UnityEngine.GUIClip::ClipToWindow_Rect_Injected");
			GUIClip.Internal_GetAbsoluteMousePosition_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.Internal_GetAbsoluteMousePosition_InjectedDelegate>("UnityEngine.GUIClip::Internal_GetAbsoluteMousePosition_Injected");
			GUIClip.GetParentMatrix_InjectedDelegateField = IL2CPP.ResolveICall<GUIClip.GetParentMatrix_InjectedDelegate>("UnityEngine.GUIClip::GetParentMatrix_Injected");
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000036CA File Offset: 0x000018CA
		public GUIClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00009B9C File Offset: 0x00007D9C
		public static bool enabled
		{
			get
			{
				return GUIClip.get_enabledDelegateField();
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00009BA8 File Offset: 0x00007DA8
		public static Rect topmostRect
		{
			get
			{
				Rect rect;
				GUIClip.get_topmostRect_Injected(out rect);
				return rect;
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00009BC0 File Offset: 0x00007DC0
		public static Rect GetTopRect()
		{
			Rect rect;
			GUIClip.GetTopRect_Injected(out rect);
			return rect;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00009BD8 File Offset: 0x00007DD8
		public static Rect Unclip_Rect(Rect rect)
		{
			Rect rect2;
			GUIClip.Unclip_Rect_Injected(ref rect, out rect2);
			return rect2;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00009BF0 File Offset: 0x00007DF0
		public static Vector2 Clip_Vector2(Vector2 absolutePos)
		{
			Vector2 vector;
			GUIClip.Clip_Vector2_Injected(ref absolutePos, out vector);
			return vector;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00009C08 File Offset: 0x00007E08
		public static Rect Internal_Clip_Rect(Rect absoluteRect)
		{
			Rect rect;
			GUIClip.Internal_Clip_Rect_Injected(ref absoluteRect, out rect);
			return rect;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00009C20 File Offset: 0x00007E20
		public static Rect UnclipToWindow_Rect(Rect rect)
		{
			Rect rect2;
			GUIClip.UnclipToWindow_Rect_Injected(ref rect, out rect2);
			return rect2;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00009C38 File Offset: 0x00007E38
		public static Vector2 ClipToWindow_Vector2(Vector2 absolutePos)
		{
			Vector2 vector;
			GUIClip.ClipToWindow_Vector2_Injected(ref absolutePos, out vector);
			return vector;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00009C50 File Offset: 0x00007E50
		public static Rect ClipToWindow_Rect(Rect absoluteRect)
		{
			Rect rect;
			GUIClip.ClipToWindow_Rect_Injected(ref absoluteRect, out rect);
			return rect;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00009C68 File Offset: 0x00007E68
		public static Vector2 Internal_GetAbsoluteMousePosition()
		{
			Vector2 vector;
			GUIClip.Internal_GetAbsoluteMousePosition_Injected(out vector);
			return vector;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00009C7D File Offset: 0x00007E7D
		public static void Reapply()
		{
			GUIClip.ReapplyDelegateField();
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00009C8C File Offset: 0x00007E8C
		public static Matrix4x4 GetParentMatrix()
		{
			Matrix4x4 matrix4x;
			GUIClip.GetParentMatrix_Injected(out matrix4x);
			return matrix4x;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00009CA4 File Offset: 0x00007EA4
		public static Rect Unclip(Rect rect)
		{
			return GUIClip.Unclip_Rect(rect);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00009CBC File Offset: 0x00007EBC
		public static Vector2 Clip(Vector2 absolutePos)
		{
			return GUIClip.Clip_Vector2(absolutePos);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00009CD4 File Offset: 0x00007ED4
		public static Rect Clip(Rect absoluteRect)
		{
			return GUIClip.Internal_Clip_Rect(absoluteRect);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00009CEC File Offset: 0x00007EEC
		public static Rect UnclipToWindow(Rect rect)
		{
			return GUIClip.UnclipToWindow_Rect(rect);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00009D04 File Offset: 0x00007F04
		public static Vector2 ClipToWindow(Vector2 absolutePos)
		{
			return GUIClip.ClipToWindow_Vector2(absolutePos);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00009D1C File Offset: 0x00007F1C
		public static Rect ClipToWindow(Rect absoluteRect)
		{
			return GUIClip.ClipToWindow_Rect(absoluteRect);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00009D34 File Offset: 0x00007F34
		public static Vector2 GetAbsoluteMousePosition()
		{
			return GUIClip.Internal_GetAbsoluteMousePosition();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00009D4B File Offset: 0x00007F4B
		public static void get_topmostRect_Injected(out Rect ret)
		{
			GUIClip.get_topmostRect_InjectedDelegateField(out ret);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00009D5B File Offset: 0x00007F5B
		public static void GetTopRect_Injected(out Rect ret)
		{
			GUIClip.GetTopRect_InjectedDelegateField(out ret);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00009D6B File Offset: 0x00007F6B
		public static void Unclip_Rect_Injected(ref Rect rect, out Rect ret)
		{
			GUIClip.Unclip_Rect_InjectedDelegateField(ref rect, out ret);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00009D7F File Offset: 0x00007F7F
		public static void Clip_Vector2_Injected(ref Vector2 absolutePos, out Vector2 ret)
		{
			GUIClip.Clip_Vector2_InjectedDelegateField(ref absolutePos, out ret);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00009D93 File Offset: 0x00007F93
		public static void Internal_Clip_Rect_Injected(ref Rect absoluteRect, out Rect ret)
		{
			GUIClip.Internal_Clip_Rect_InjectedDelegateField(ref absoluteRect, out ret);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00009DA7 File Offset: 0x00007FA7
		public static void UnclipToWindow_Rect_Injected(ref Rect rect, out Rect ret)
		{
			GUIClip.UnclipToWindow_Rect_InjectedDelegateField(ref rect, out ret);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00009DBB File Offset: 0x00007FBB
		public static void ClipToWindow_Vector2_Injected(ref Vector2 absolutePos, out Vector2 ret)
		{
			GUIClip.ClipToWindow_Vector2_InjectedDelegateField(ref absolutePos, out ret);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00009DCF File Offset: 0x00007FCF
		public static void ClipToWindow_Rect_Injected(ref Rect absoluteRect, out Rect ret)
		{
			GUIClip.ClipToWindow_Rect_InjectedDelegateField(ref absoluteRect, out ret);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00009DE3 File Offset: 0x00007FE3
		public static void Internal_GetAbsoluteMousePosition_Injected(out Vector2 ret)
		{
			GUIClip.Internal_GetAbsoluteMousePosition_InjectedDelegateField(out ret);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00009DF3 File Offset: 0x00007FF3
		public static void GetParentMatrix_Injected(out Matrix4x4 ret)
		{
			GUIClip.GetParentMatrix_InjectedDelegateField(out ret);
		}

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_get_visibleRect_Internal_Static_get_Rect_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Push_Internal_Static_Void_Rect_Vector2_Vector2_Boolean_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Pop_Internal_Static_Void_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetCount_Internal_Static_Int32_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_Unclip_Vector2_Private_Static_Vector2_Vector2_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_UnclipToWindow_Vector2_Private_Static_Vector2_Vector2_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_GetMatrix_Internal_Static_Matrix4x4_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrix_Internal_Static_Void_Matrix4x4_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_Internal_PushParentClip_Internal_Static_Void_Matrix4x4_Rect_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_Internal_PushParentClip_Internal_Static_Void_Matrix4x4_Matrix4x4_Rect_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_Internal_PopParentClip_Internal_Static_Void_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_Push_Internal_Static_Void_Rect_Vector2_Vector2_Boolean_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Internal_Static_Void_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_Unclip_Public_Static_Vector2_Vector2_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_UnclipToWindow_Public_Static_Vector2_Vector2_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_get_visibleRect_Injected_Private_Static_Void_byref_Rect_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Push_Injected_Private_Static_Void_byref_Rect_byref_Vector2_byref_Vector2_Boolean_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_Unclip_Vector2_Injected_Private_Static_Void_byref_Vector2_byref_Vector2_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_UnclipToWindow_Vector2_Injected_Private_Static_Void_byref_Vector2_byref_Vector2_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_GetMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_SetMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_Internal_PushParentClip_Injected_Private_Static_Void_byref_Matrix4x4_byref_Matrix4x4_byref_Rect_0;

		// Token: 0x04000123 RID: 291
		private static readonly GUIClip.get_enabledDelegate get_enabledDelegateField;

		// Token: 0x04000124 RID: 292
		private static readonly GUIClip.ReapplyDelegate ReapplyDelegateField;

		// Token: 0x04000125 RID: 293
		private static readonly GUIClip.get_topmostRect_InjectedDelegate get_topmostRect_InjectedDelegateField;

		// Token: 0x04000126 RID: 294
		private static readonly GUIClip.GetTopRect_InjectedDelegate GetTopRect_InjectedDelegateField;

		// Token: 0x04000127 RID: 295
		private static readonly GUIClip.Unclip_Rect_InjectedDelegate Unclip_Rect_InjectedDelegateField;

		// Token: 0x04000128 RID: 296
		private static readonly GUIClip.Clip_Vector2_InjectedDelegate Clip_Vector2_InjectedDelegateField;

		// Token: 0x04000129 RID: 297
		private static readonly GUIClip.Internal_Clip_Rect_InjectedDelegate Internal_Clip_Rect_InjectedDelegateField;

		// Token: 0x0400012A RID: 298
		private static readonly GUIClip.UnclipToWindow_Rect_InjectedDelegate UnclipToWindow_Rect_InjectedDelegateField;

		// Token: 0x0400012B RID: 299
		private static readonly GUIClip.ClipToWindow_Vector2_InjectedDelegate ClipToWindow_Vector2_InjectedDelegateField;

		// Token: 0x0400012C RID: 300
		private static readonly GUIClip.ClipToWindow_Rect_InjectedDelegate ClipToWindow_Rect_InjectedDelegateField;

		// Token: 0x0400012D RID: 301
		private static readonly GUIClip.Internal_GetAbsoluteMousePosition_InjectedDelegate Internal_GetAbsoluteMousePosition_InjectedDelegateField;

		// Token: 0x0400012E RID: 302
		private static readonly GUIClip.GetParentMatrix_InjectedDelegate GetParentMatrix_InjectedDelegateField;

		// Token: 0x02000029 RID: 41
		[StructLayout(2)]
		public struct ParentClipScope
		{
			// Token: 0x060001C1 RID: 449 RVA: 0x00009E04 File Offset: 0x00008004
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1084468, RefRangeEnd = 1084470, XrefRangeStart = 1084466, XrefRangeEnd = 1084468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParentClipScope(Matrix4x4 objectTransform, Rect clipRect)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref objectTransform;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.ParentClipScope.NativeMethodInfoPtr__ctor_Public_Void_Matrix4x4_Rect_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C2 RID: 450 RVA: 0x00009E5C File Offset: 0x0000805C
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1084472, RefRangeEnd = 1084476, XrefRangeStart = 1084470, XrefRangeEnd = 1084472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIClip.ParentClipScope.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C3 RID: 451 RVA: 0x00009E90 File Offset: 0x00008090
			// Note: this type is marked as 'beforefieldinit'.
			static ParentClipScope()
			{
				Il2CppClassPointerStore<GUIClip.ParentClipScope>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUIClip>.NativeClassPtr, "ParentClipScope");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIClip.ParentClipScope>.NativeClassPtr);
				GUIClip.ParentClipScope.NativeFieldInfoPtr_m_Disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIClip.ParentClipScope>.NativeClassPtr, "m_Disposed");
				GUIClip.ParentClipScope.NativeMethodInfoPtr__ctor_Public_Void_Matrix4x4_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip.ParentClipScope>.NativeClassPtr, 100663486);
				GUIClip.ParentClipScope.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIClip.ParentClipScope>.NativeClassPtr, 100663487);
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x00009EF7 File Offset: 0x000080F7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GUIClip.ParentClipScope>.NativeClassPtr, ref this));
			}

			// Token: 0x0400012F RID: 303
			private static readonly IntPtr NativeFieldInfoPtr_m_Disposed;

			// Token: 0x04000130 RID: 304
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Matrix4x4_Rect_0;

			// Token: 0x04000131 RID: 305
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000132 RID: 306
			[FieldOffset(0)]
			[MarshalAs(4)]
			public bool m_Disposed;
		}

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060001C6 RID: 454
		private delegate bool get_enabledDelegate();

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060001C8 RID: 456
		private delegate void ReapplyDelegate();

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060001CA RID: 458
		private delegate void get_topmostRect_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060001CC RID: 460
		private delegate void GetTopRect_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060001CE RID: 462
		private delegate void Unclip_Rect_InjectedDelegate(IntPtr rect, [Out] IntPtr ret);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060001D0 RID: 464
		private delegate void Clip_Vector2_InjectedDelegate(IntPtr absolutePos, [Out] IntPtr ret);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060001D2 RID: 466
		private delegate void Internal_Clip_Rect_InjectedDelegate(IntPtr absoluteRect, [Out] IntPtr ret);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060001D4 RID: 468
		private delegate void UnclipToWindow_Rect_InjectedDelegate(IntPtr rect, [Out] IntPtr ret);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060001D6 RID: 470
		private delegate void ClipToWindow_Vector2_InjectedDelegate(IntPtr absolutePos, [Out] IntPtr ret);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x060001D8 RID: 472
		private delegate void ClipToWindow_Rect_InjectedDelegate(IntPtr absoluteRect, [Out] IntPtr ret);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x060001DA RID: 474
		private delegate void Internal_GetAbsoluteMousePosition_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x060001DC RID: 476
		private delegate void GetParentMatrix_InjectedDelegate([Out] IntPtr ret);
	}
}
