using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B1F RID: 2847
	public sealed class Flare : Object
	{
		// Token: 0x0600389D RID: 14493 RVA: 0x000B131A File Offset: 0x000AF51A
		public static void Internal_Create(Flare self)
		{
			Flare.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self));
		}

		// Token: 0x040024E2 RID: 9442
		private static readonly Flare.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<Flare.Internal_CreateDelegate>("UnityEngine.Flare::Internal_Create");

		// Token: 0x02000B20 RID: 2848
		// (Invoke) Token: 0x060038A0 RID: 14496
		private delegate void Internal_CreateDelegate(IntPtr self);
	}
}
