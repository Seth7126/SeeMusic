using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000A96 RID: 2710
	[Serializable]
	public struct Pose
	{
		// Token: 0x060036D3 RID: 14035 RVA: 0x000AF804 File Offset: 0x000ADA04
		public override string ToString()
		{
			string text = "({0}, {1})";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(2L);
			il2CppReferenceArray[0] = this.position.ToString();
			il2CppReferenceArray[1] = this.rotation.ToString();
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x000AF850 File Offset: 0x000ADA50
		public string ToString(string format)
		{
			string text = "({0}, {1})";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(2L);
			il2CppReferenceArray[0] = this.position.ToString(format);
			il2CppReferenceArray[1] = this.rotation.ToString(format);
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x000AF894 File Offset: 0x000ADA94
		public Pose GetTransformedBy(Pose lhs)
		{
			return new Pose
			{
				position = lhs.position + lhs.rotation * this.position,
				rotation = lhs.rotation * this.rotation
			};
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x000AF8EC File Offset: 0x000ADAEC
		public Pose GetTransformedBy(Transform lhs)
		{
			return new Pose
			{
				position = lhs.TransformPoint(this.position),
				rotation = lhs.rotation * this.rotation
			};
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060036D7 RID: 14039 RVA: 0x000AF934 File Offset: 0x000ADB34
		public Vector3 forward
		{
			get
			{
				return this.rotation * Vector3.forward;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x000AF958 File Offset: 0x000ADB58
		public Vector3 right
		{
			get
			{
				return this.rotation * Vector3.right;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060036D9 RID: 14041 RVA: 0x000AF97C File Offset: 0x000ADB7C
		public Vector3 up
		{
			get
			{
				return this.rotation * Vector3.up;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060036DA RID: 14042 RVA: 0x0000386C File Offset: 0x00001A6C
		public static Pose identity
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x000AF9A0 File Offset: 0x000ADBA0
		public override bool Equals(Object obj)
		{
			bool flag = !(obj is Pose);
			return !flag && this.Equals((Pose)obj);
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x000AF9D4 File Offset: 0x000ADBD4
		public bool Equals(Pose other)
		{
			return this.position == other.position && this.rotation == other.rotation;
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x000AFA10 File Offset: 0x000ADC10
		public override int GetHashCode()
		{
			return this.position.GetHashCode() ^ (this.rotation.GetHashCode() << 1);
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x000AFA48 File Offset: 0x000ADC48
		public static bool operator ==(Pose a, Pose b)
		{
			return a.Equals(b);
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x000AFA64 File Offset: 0x000ADC64
		public static bool operator !=(Pose a, Pose b)
		{
			return !(a == b);
		}

		// Token: 0x0400245B RID: 9307
		public Vector3 position;

		// Token: 0x0400245C RID: 9308
		public Quaternion rotation;
	}
}
