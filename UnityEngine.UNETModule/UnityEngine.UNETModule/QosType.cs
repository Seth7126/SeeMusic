using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000080 RID: 128
	public enum QosType
	{
		// Token: 0x04000080 RID: 128
		Unreliable,
		// Token: 0x04000081 RID: 129
		UnreliableFragmented,
		// Token: 0x04000082 RID: 130
		UnreliableSequenced,
		// Token: 0x04000083 RID: 131
		Reliable,
		// Token: 0x04000084 RID: 132
		ReliableFragmented,
		// Token: 0x04000085 RID: 133
		ReliableSequenced,
		// Token: 0x04000086 RID: 134
		StateUpdate,
		// Token: 0x04000087 RID: 135
		ReliableStateUpdate,
		// Token: 0x04000088 RID: 136
		AllCostDelivery,
		// Token: 0x04000089 RID: 137
		UnreliableFragmentedSequenced,
		// Token: 0x0400008A RID: 138
		ReliableFragmentedSequenced
	}
}
