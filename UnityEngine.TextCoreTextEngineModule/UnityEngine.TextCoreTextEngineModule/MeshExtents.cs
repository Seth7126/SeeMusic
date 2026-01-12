using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public struct MeshExtents
	{
		// Token: 0x06000638 RID: 1592 RVA: 0x0001ABB0 File Offset: 0x00018DB0
		public override string ToString()
		{
			Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(9L);
			il2CppReferenceArray[0] = "Min (";
			il2CppReferenceArray[1] = this.min.x.ToString("f2");
			il2CppReferenceArray[2] = ", ";
			il2CppReferenceArray[3] = this.min.y.ToString("f2");
			il2CppReferenceArray[4] = ")   Max (";
			il2CppReferenceArray[5] = this.max.x.ToString("f2");
			il2CppReferenceArray[6] = ", ";
			il2CppReferenceArray[7] = this.max.y.ToString("f2");
			il2CppReferenceArray[8] = ")";
			return string.Concat(il2CppReferenceArray);
		}

		// Token: 0x040004CC RID: 1228
		public Vector2 min;

		// Token: 0x040004CD RID: 1229
		public Vector2 max;
	}
}
