using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000074 RID: 116
	public class ScrollViewState : Object
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x0001B984 File Offset: 0x00019B84
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScrollViewState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollViewState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001B9D0 File Offset: 0x00019BD0
		// Note: this type is marked as 'beforefieldinit'.
		static ScrollViewState()
		{
			Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "ScrollViewState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr);
			ScrollViewState.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "position");
			ScrollViewState.NativeFieldInfoPtr_visibleRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "visibleRect");
			ScrollViewState.NativeFieldInfoPtr_viewRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "viewRect");
			ScrollViewState.NativeFieldInfoPtr_scrollPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "scrollPosition");
			ScrollViewState.NativeFieldInfoPtr_apply = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "apply");
			ScrollViewState.NativeFieldInfoPtr_isDuringTouchScroll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "isDuringTouchScroll");
			ScrollViewState.NativeFieldInfoPtr_touchScrollStartMousePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "touchScrollStartMousePosition");
			ScrollViewState.NativeFieldInfoPtr_touchScrollStartPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "touchScrollStartPosition");
			ScrollViewState.NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "velocity");
			ScrollViewState.NativeFieldInfoPtr_previousTimeSinceStartup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, "previousTimeSinceStartup");
			ScrollViewState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollViewState>.NativeClassPtr, 100663892);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000036CA File Offset: 0x000018CA
		public ScrollViewState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001BADC File Offset: 0x00019CDC
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0001BB04 File Offset: 0x00019D04
		public unsafe Rect position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001BB28 File Offset: 0x00019D28
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0001BB50 File Offset: 0x00019D50
		public unsafe Rect visibleRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_visibleRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_visibleRect)) = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001BB74 File Offset: 0x00019D74
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0001BB9C File Offset: 0x00019D9C
		public unsafe Rect viewRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_viewRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_viewRect)) = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001BBC0 File Offset: 0x00019DC0
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001BBE8 File Offset: 0x00019DE8
		public unsafe Vector2 scrollPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_scrollPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_scrollPosition)) = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0001BC0C File Offset: 0x00019E0C
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001BC34 File Offset: 0x00019E34
		public unsafe bool apply
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_apply);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_apply)) = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001BC58 File Offset: 0x00019E58
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001BC80 File Offset: 0x00019E80
		public unsafe bool isDuringTouchScroll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_isDuringTouchScroll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_isDuringTouchScroll)) = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001BCA4 File Offset: 0x00019EA4
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x0001BCCC File Offset: 0x00019ECC
		public unsafe Vector2 touchScrollStartMousePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_touchScrollStartMousePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_touchScrollStartMousePosition)) = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001BCF0 File Offset: 0x00019EF0
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0001BD18 File Offset: 0x00019F18
		public unsafe Vector2 touchScrollStartPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_touchScrollStartPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_touchScrollStartPosition)) = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001BD3C File Offset: 0x00019F3C
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0001BD64 File Offset: 0x00019F64
		public unsafe Vector2 velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_velocity)) = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001BD88 File Offset: 0x00019F88
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0001BDB0 File Offset: 0x00019FB0
		public unsafe float previousTimeSinceStartup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_previousTimeSinceStartup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollViewState.NativeFieldInfoPtr_previousTimeSinceStartup)) = value;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001BDD1 File Offset: 0x00019FD1
		public void ScrollTo(Rect pos)
		{
			this.ScrollTowards(pos, float.PositiveInfinity);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001BDE4 File Offset: 0x00019FE4
		public bool ScrollTowards(Rect pos, float maxDelta)
		{
			Vector2 vector = this.ScrollNeeded(pos);
			bool flag = vector.sqrMagnitude < 0.0001f;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = maxDelta == 0f;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = vector.magnitude > maxDelta;
					if (flag4)
					{
						vector = vector.normalized * maxDelta;
					}
					this.scrollPosition += vector;
					this.apply = true;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00003D16 File Offset: 0x00001F16
		public Vector2 ScrollNeeded(Rect pos)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeFieldInfoPtr_visibleRect;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeFieldInfoPtr_viewRect;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeFieldInfoPtr_scrollPosition;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeFieldInfoPtr_apply;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeFieldInfoPtr_isDuringTouchScroll;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeFieldInfoPtr_touchScrollStartMousePosition;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeFieldInfoPtr_touchScrollStartPosition;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeFieldInfoPtr_velocity;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeFieldInfoPtr_previousTimeSinceStartup;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
