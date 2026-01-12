using System;
using System.Runtime.Serialization;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;

namespace UnityEngine.Serialization
{
	// Token: 0x02000C89 RID: 3209
	public class UnitySurrogateSelector
	{
		// Token: 0x06003CD8 RID: 15576 RVA: 0x0000386C File Offset: 0x00001A6C
		public ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x000B5577 File Offset: 0x000B3777
		public void ChainSelector(ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x000B5577 File Offset: 0x000B3777
		public ISurrogateSelector GetNextSelector()
		{
			throw new NotImplementedException();
		}
	}
}
