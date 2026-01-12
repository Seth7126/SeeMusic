using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Networking
{
	// Token: 0x02000028 RID: 40
	public class ConnectionSimulatorConfigInternal
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00002050 File Offset: 0x00000250
		public virtual void Dispose(bool disposing)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000025E0 File Offset: 0x000007E0
		public override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		public void Dispose()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000025F6 File Offset: 0x000007F6
		public static IntPtr InternalCreate(int outMinDelay, int outAvgDelay, int inMinDelay, int inAvgDelay, float packetLossPercentage)
		{
			return ConnectionSimulatorConfigInternal.InternalCreateDelegateField(outMinDelay, outAvgDelay, inMinDelay, inAvgDelay, packetLossPercentage);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002636 File Offset: 0x00000836
		public static void InternalDestroy(IntPtr ptr)
		{
			ConnectionSimulatorConfigInternal.InternalDestroyDelegateField(ptr);
		}

		// Token: 0x04000025 RID: 37
		private static readonly ConnectionSimulatorConfigInternal.InternalCreateDelegate InternalCreateDelegateField = IL2CPP.ResolveICall<ConnectionSimulatorConfigInternal.InternalCreateDelegate>("UnityEngine.Networking.ConnectionSimulatorConfigInternal::InternalCreate");

		// Token: 0x04000026 RID: 38
		private static readonly ConnectionSimulatorConfigInternal.InternalDestroyDelegate InternalDestroyDelegateField = IL2CPP.ResolveICall<ConnectionSimulatorConfigInternal.InternalDestroyDelegate>("UnityEngine.Networking.ConnectionSimulatorConfigInternal::InternalDestroy");

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x0600007C RID: 124
		private delegate IntPtr InternalCreateDelegate(int outMinDelay, int outAvgDelay, int inMinDelay, int inAvgDelay, float packetLossPercentage);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x0600007E RID: 126
		private delegate void InternalDestroyDelegate(IntPtr ptr);
	}
}
