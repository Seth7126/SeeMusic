using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x020000D7 RID: 215
	public sealed class Tree : Component
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00006DF4 File Offset: 0x00004FF4
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00006E58 File Offset: 0x00005058
		public ScriptableObject data
		{
			get
			{
				IntPtr intPtr = Tree.get_dataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr2) : null;
			}
			set
			{
				Tree.set_dataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00006E73 File Offset: 0x00005073
		public bool hasSpeedTreeWind
		{
			get
			{
				return Tree.get_hasSpeedTreeWindDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x04000139 RID: 313
		private static readonly Tree.get_dataDelegate get_dataDelegateField = IL2CPP.ResolveICall<Tree.get_dataDelegate>("UnityEngine.Tree::get_data");

		// Token: 0x0400013A RID: 314
		private static readonly Tree.set_dataDelegate set_dataDelegateField = IL2CPP.ResolveICall<Tree.set_dataDelegate>("UnityEngine.Tree::set_data");

		// Token: 0x0400013B RID: 315
		private static readonly Tree.get_hasSpeedTreeWindDelegate get_hasSpeedTreeWindDelegateField = IL2CPP.ResolveICall<Tree.get_hasSpeedTreeWindDelegate>("UnityEngine.Tree::get_hasSpeedTreeWind");

		// Token: 0x020000D8 RID: 216
		// (Invoke) Token: 0x06000338 RID: 824
		private delegate IntPtr get_dataDelegate(IntPtr @this);

		// Token: 0x020000D9 RID: 217
		// (Invoke) Token: 0x0600033A RID: 826
		private delegate void set_dataDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000DA RID: 218
		// (Invoke) Token: 0x0600033C RID: 828
		private delegate bool get_hasSpeedTreeWindDelegate(IntPtr @this);
	}
}
