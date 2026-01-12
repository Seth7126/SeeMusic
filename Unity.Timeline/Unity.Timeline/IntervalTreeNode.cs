using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x02000027 RID: 39
	[StructLayout(2)]
	public struct IntervalTreeNode
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x00010AD8 File Offset: 0x0000ECD8
		// Note: this type is marked as 'beforefieldinit'.
		static IntervalTreeNode()
		{
			Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "IntervalTreeNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr);
			IntervalTreeNode.NativeFieldInfoPtr_center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr, "center");
			IntervalTreeNode.NativeFieldInfoPtr_first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr, "first");
			IntervalTreeNode.NativeFieldInfoPtr_last = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr, "last");
			IntervalTreeNode.NativeFieldInfoPtr_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr, "left");
			IntervalTreeNode.NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr, "right");
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00010B6C File Offset: 0x0000ED6C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<IntervalTreeNode>.NativeClassPtr, ref this));
		}

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeFieldInfoPtr_center;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeFieldInfoPtr_first;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeFieldInfoPtr_last;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeFieldInfoPtr_left;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeFieldInfoPtr_right;

		// Token: 0x04000262 RID: 610
		[FieldOffset(0)]
		public long center;

		// Token: 0x04000263 RID: 611
		[FieldOffset(8)]
		public int first;

		// Token: 0x04000264 RID: 612
		[FieldOffset(12)]
		public int last;

		// Token: 0x04000265 RID: 613
		[FieldOffset(16)]
		public int left;

		// Token: 0x04000266 RID: 614
		[FieldOffset(20)]
		public int right;
	}
}
