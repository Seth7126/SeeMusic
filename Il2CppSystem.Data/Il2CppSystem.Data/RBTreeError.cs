using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Data
{
	// Token: 0x02000079 RID: 121
	[OriginalName("System.Data.dll", "System.Data", "RBTreeError")]
	public enum RBTreeError
	{
		// Token: 0x04000879 RID: 2169
		InvalidPageSize = 1,
		// Token: 0x0400087A RID: 2170
		PagePositionInSlotInUse = 3,
		// Token: 0x0400087B RID: 2171
		NoFreeSlots,
		// Token: 0x0400087C RID: 2172
		InvalidStateinInsert,
		// Token: 0x0400087D RID: 2173
		InvalidNextSizeInDelete = 7,
		// Token: 0x0400087E RID: 2174
		InvalidStateinDelete,
		// Token: 0x0400087F RID: 2175
		InvalidNodeSizeinDelete,
		// Token: 0x04000880 RID: 2176
		InvalidStateinEndDelete,
		// Token: 0x04000881 RID: 2177
		CannotRotateInvalidsuccessorNodeinDelete,
		// Token: 0x04000882 RID: 2178
		IndexOutOFRangeinGetNodeByIndex = 13,
		// Token: 0x04000883 RID: 2179
		RBDeleteFixup,
		// Token: 0x04000884 RID: 2180
		UnsupportedAccessMethod1,
		// Token: 0x04000885 RID: 2181
		UnsupportedAccessMethod2,
		// Token: 0x04000886 RID: 2182
		UnsupportedAccessMethodInNonNillRootSubtree,
		// Token: 0x04000887 RID: 2183
		AttachedNodeWithZerorbTreeNodeId,
		// Token: 0x04000888 RID: 2184
		CompareNodeInDataRowTree,
		// Token: 0x04000889 RID: 2185
		CompareSateliteTreeNodeInDataRowTree,
		// Token: 0x0400088A RID: 2186
		NestedSatelliteTreeEnumerator
	}
}
