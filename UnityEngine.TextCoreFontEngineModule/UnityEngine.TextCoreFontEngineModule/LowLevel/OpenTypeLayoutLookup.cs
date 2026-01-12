using System;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public abstract class OpenTypeLayoutLookup
	{
		// Token: 0x06000218 RID: 536 RVA: 0x00008256 File Offset: 0x00006456
		public virtual void UpdateRecords(int lookupIndex, uint glyphIndex)
		{
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00008256 File Offset: 0x00006456
		public virtual void UpdateRecords(int lookupIndex, uint glyphIndex, float emScale)
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00008256 File Offset: 0x00006456
		public virtual void UpdateRecords(int lookupIndex, List<uint> glyphIndexes)
		{
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00008256 File Offset: 0x00006456
		public virtual void UpdateRecords(int lookupIndex, List<uint> glyphIndexes, float emScale)
		{
		}
	}
}
