using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000C9 RID: 201
	public sealed class TreePrototype
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00003468 File Offset: 0x00001668
		public GameObject prefab
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x00003468 File Offset: 0x00001668
		public float bendFactor
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00003468 File Offset: 0x00001668
		public int navMeshLod
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00006A70 File Offset: 0x00004C70
		public override bool Equals(Object obj)
		{
			return this.Equals(obj.TryCast<TreePrototype>());
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00006A90 File Offset: 0x00004C90
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00006AA8 File Offset: 0x00004CA8
		public bool Equals(TreePrototype other)
		{
			bool flag = other == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = other == this;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = base.GetType() != other.GetType();
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = this.prefab == other.prefab && this.bendFactor == other.bendFactor && this.navMeshLod == other.navMeshLod;
						flag2 = flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00006B21 File Offset: 0x00004D21
		public bool Validate(out string errorMessage)
		{
			return TreePrototype.ValidateTreePrototype(this, out errorMessage);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00006B2C File Offset: 0x00004D2C
		public unsafe static bool ValidateTreePrototype(TreePrototype prototype, out string errorMessage)
		{
			TreePrototype.ValidateTreePrototypeDelegate validateTreePrototypeDelegateField = TreePrototype.ValidateTreePrototypeDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(prototype);
			IntPtr intPtr2 = IL2CPP.ManagedStringToIl2Cpp(errorMessage);
			return validateTreePrototypeDelegateField(intPtr, &intPtr2);
		}

		// Token: 0x0400010B RID: 267
		private static readonly TreePrototype.ValidateTreePrototypeDelegate ValidateTreePrototypeDelegateField = IL2CPP.ResolveICall<TreePrototype.ValidateTreePrototypeDelegate>("UnityEngine.TreePrototype::ValidateTreePrototype");

		// Token: 0x020000CA RID: 202
		// (Invoke) Token: 0x060002F1 RID: 753
		private delegate bool ValidateTreePrototypeDelegate(IntPtr prototype, [Out] IntPtr errorMessage);
	}
}
