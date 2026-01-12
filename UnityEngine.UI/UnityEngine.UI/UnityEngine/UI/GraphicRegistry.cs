using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UI.Collections;

namespace UnityEngine.UI
{
	// Token: 0x02000021 RID: 33
	public class GraphicRegistry : Object
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0000D148 File Offset: 0x0000B348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991543, XrefRangeEnd = 991581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicRegistry()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000D194 File Offset: 0x0000B394
		public unsafe static GraphicRegistry instance
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 991631, RefRangeEnd = 991648, XrefRangeStart = 991581, XrefRangeEnd = 991631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_get_instance_Public_Static_get_GraphicRegistry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GraphicRegistry>(intPtr3) : null;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 991679, RefRangeEnd = 991683, XrefRangeStart = 991648, XrefRangeEnd = 991679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterGraphicForCanvas(Canvas c, Graphic graphic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graphic);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_RegisterGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000D240 File Offset: 0x0000B440
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 991713, RefRangeEnd = 991716, XrefRangeStart = 991683, XrefRangeEnd = 991713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterRaycastGraphicForCanvas(Canvas c, Graphic graphic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graphic);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_RegisterRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000D2A4 File Offset: 0x0000B4A4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 991745, RefRangeEnd = 991751, XrefRangeStart = 991716, XrefRangeEnd = 991745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterGraphicForCanvas(Canvas c, Graphic graphic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graphic);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_UnregisterGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000D308 File Offset: 0x0000B508
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 991775, RefRangeEnd = 991777, XrefRangeStart = 991751, XrefRangeEnd = 991775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterRaycastGraphicForCanvas(Canvas c, Graphic graphic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graphic);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_UnregisterRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000D36C File Offset: 0x0000B56C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 991825, RefRangeEnd = 991826, XrefRangeStart = 991777, XrefRangeEnd = 991825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableGraphicForCanvas(Canvas c, Graphic graphic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graphic);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_DisableGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000D3D0 File Offset: 0x0000B5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991826, XrefRangeEnd = 991849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableRaycastGraphicForCanvas(Canvas c, Graphic graphic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graphic);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_DisableRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000D434 File Offset: 0x0000B634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991849, XrefRangeEnd = 991859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<Graphic> GetGraphicsForCanvas(Canvas canvas)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_GetGraphicsForCanvas_Public_Static_IList_1_Graphic_Canvas_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<Graphic>>(intPtr3) : null;
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000D494 File Offset: 0x0000B694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991859, XrefRangeEnd = 991869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<Graphic> GetRaycastableGraphicsForCanvas(Canvas canvas)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRegistry.NativeMethodInfoPtr_GetRaycastableGraphicsForCanvas_Public_Static_IList_1_Graphic_Canvas_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<Graphic>>(intPtr3) : null;
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000D4F4 File Offset: 0x0000B6F4
		// Note: this type is marked as 'beforefieldinit'.
		static GraphicRegistry()
		{
			Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "GraphicRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr);
			GraphicRegistry.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, "s_Instance");
			GraphicRegistry.NativeFieldInfoPtr_m_Graphics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, "m_Graphics");
			GraphicRegistry.NativeFieldInfoPtr_m_RaycastableGraphics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, "m_RaycastableGraphics");
			GraphicRegistry.NativeFieldInfoPtr_s_EmptyList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, "s_EmptyList");
			GraphicRegistry.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663599);
			GraphicRegistry.NativeMethodInfoPtr_get_instance_Public_Static_get_GraphicRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663600);
			GraphicRegistry.NativeMethodInfoPtr_RegisterGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663601);
			GraphicRegistry.NativeMethodInfoPtr_RegisterRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663602);
			GraphicRegistry.NativeMethodInfoPtr_UnregisterGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663603);
			GraphicRegistry.NativeMethodInfoPtr_UnregisterRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663604);
			GraphicRegistry.NativeMethodInfoPtr_DisableGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663605);
			GraphicRegistry.NativeMethodInfoPtr_DisableRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663606);
			GraphicRegistry.NativeMethodInfoPtr_GetGraphicsForCanvas_Public_Static_IList_1_Graphic_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663607);
			GraphicRegistry.NativeMethodInfoPtr_GetRaycastableGraphicsForCanvas_Public_Static_IList_1_Graphic_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRegistry>.NativeClassPtr, 100663608);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000025B8 File Offset: 0x000007B8
		public GraphicRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000D63C File Offset: 0x0000B83C
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000D667 File Offset: 0x0000B867
		public unsafe static GraphicRegistry s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GraphicRegistry.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicRegistry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GraphicRegistry.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000D67C File Offset: 0x0000B87C
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000D6B0 File Offset: 0x0000B8B0
		public unsafe Dictionary<Canvas, IndexedSet<Graphic>> m_Graphics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRegistry.NativeFieldInfoPtr_m_Graphics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Canvas, IndexedSet<Graphic>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRegistry.NativeFieldInfoPtr_m_Graphics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000D70C File Offset: 0x0000B90C
		public unsafe Dictionary<Canvas, IndexedSet<Graphic>> m_RaycastableGraphics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRegistry.NativeFieldInfoPtr_m_RaycastableGraphics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Canvas, IndexedSet<Graphic>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRegistry.NativeFieldInfoPtr_m_RaycastableGraphics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000D734 File Offset: 0x0000B934
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000D75F File Offset: 0x0000B95F
		public unsafe static List<Graphic> s_EmptyList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GraphicRegistry.NativeFieldInfoPtr_s_EmptyList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Graphic>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GraphicRegistry.NativeFieldInfoPtr_s_EmptyList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeFieldInfoPtr_m_Graphics;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeFieldInfoPtr_m_RaycastableGraphics;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeFieldInfoPtr_s_EmptyList;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_GraphicRegistry_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr_RegisterGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_DisableGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_DisableRaycastGraphicForCanvas_Public_Static_Void_Canvas_Graphic_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsForCanvas_Public_Static_IList_1_Graphic_Canvas_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_GetRaycastableGraphicsForCanvas_Public_Static_IList_1_Graphic_Canvas_0;
	}
}
