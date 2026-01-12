using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000075 RID: 117
	public class SliderState : Object
	{
		// Token: 0x06000636 RID: 1590 RVA: 0x0001BE5C File Offset: 0x0001A05C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SliderState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliderState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001BEA8 File Offset: 0x0001A0A8
		// Note: this type is marked as 'beforefieldinit'.
		static SliderState()
		{
			Il2CppClassPointerStore<SliderState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "SliderState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliderState>.NativeClassPtr);
			SliderState.NativeFieldInfoPtr_dragStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderState>.NativeClassPtr, "dragStartPos");
			SliderState.NativeFieldInfoPtr_dragStartValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderState>.NativeClassPtr, "dragStartValue");
			SliderState.NativeFieldInfoPtr_isDragging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderState>.NativeClassPtr, "isDragging");
			SliderState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderState>.NativeClassPtr, 100663893);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000036CA File Offset: 0x000018CA
		public SliderState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001BF28 File Offset: 0x0001A128
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0001BF50 File Offset: 0x0001A150
		public unsafe float dragStartPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderState.NativeFieldInfoPtr_dragStartPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderState.NativeFieldInfoPtr_dragStartPos)) = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001BF74 File Offset: 0x0001A174
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0001BF9C File Offset: 0x0001A19C
		public unsafe float dragStartValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderState.NativeFieldInfoPtr_dragStartValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderState.NativeFieldInfoPtr_dragStartValue)) = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001BFC0 File Offset: 0x0001A1C0
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001BFE8 File Offset: 0x0001A1E8
		public unsafe bool isDragging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderState.NativeFieldInfoPtr_isDragging);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderState.NativeFieldInfoPtr_isDragging)) = value;
			}
		}

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeFieldInfoPtr_dragStartPos;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeFieldInfoPtr_dragStartValue;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeFieldInfoPtr_isDragging;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
