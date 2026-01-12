using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000082 RID: 130
	[StructLayout(2)]
	public struct ContactPoint2D
	{
		// Token: 0x0600030B RID: 779 RVA: 0x00008928 File Offset: 0x00006B28
		// Note: this type is marked as 'beforefieldinit'.
		static ContactPoint2D()
		{
			Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "ContactPoint2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr);
			ContactPoint2D.NativeFieldInfoPtr_m_Point = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_Point");
			ContactPoint2D.NativeFieldInfoPtr_m_Normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_Normal");
			ContactPoint2D.NativeFieldInfoPtr_m_RelativeVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_RelativeVelocity");
			ContactPoint2D.NativeFieldInfoPtr_m_Separation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_Separation");
			ContactPoint2D.NativeFieldInfoPtr_m_NormalImpulse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_NormalImpulse");
			ContactPoint2D.NativeFieldInfoPtr_m_TangentImpulse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_TangentImpulse");
			ContactPoint2D.NativeFieldInfoPtr_m_Collider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_Collider");
			ContactPoint2D.NativeFieldInfoPtr_m_OtherCollider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_OtherCollider");
			ContactPoint2D.NativeFieldInfoPtr_m_Rigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_Rigidbody");
			ContactPoint2D.NativeFieldInfoPtr_m_OtherRigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_OtherRigidbody");
			ContactPoint2D.NativeFieldInfoPtr_m_Enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, "m_Enabled");
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00008A34 File Offset: 0x00006C34
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ContactPoint2D>.NativeClassPtr, ref this));
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00008A48 File Offset: 0x00006C48
		public Vector2 point
		{
			get
			{
				return this.m_Point;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00008A60 File Offset: 0x00006C60
		public Vector2 normal
		{
			get
			{
				return this.m_Normal;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00008A78 File Offset: 0x00006C78
		public float separation
		{
			get
			{
				return this.m_Separation;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00008A90 File Offset: 0x00006C90
		public float normalImpulse
		{
			get
			{
				return this.m_NormalImpulse;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00008AA8 File Offset: 0x00006CA8
		public float tangentImpulse
		{
			get
			{
				return this.m_TangentImpulse;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00008AC0 File Offset: 0x00006CC0
		public Vector2 relativeVelocity
		{
			get
			{
				return this.m_RelativeVelocity;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00008AD8 File Offset: 0x00006CD8
		public Collider2D collider
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_Collider).TryCast<Collider2D>();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00008AFC File Offset: 0x00006CFC
		public Collider2D otherCollider
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_OtherCollider).TryCast<Collider2D>();
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00008B20 File Offset: 0x00006D20
		public Rigidbody2D rigidbody
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_Rigidbody).TryCast<Rigidbody2D>();
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00008B44 File Offset: 0x00006D44
		public Rigidbody2D otherRigidbody
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_OtherRigidbody).TryCast<Rigidbody2D>();
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00008B68 File Offset: 0x00006D68
		public bool enabled
		{
			get
			{
				return this.m_Enabled == 1;
			}
		}

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeFieldInfoPtr_m_Point;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr_m_Normal;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr_m_RelativeVelocity;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeFieldInfoPtr_m_Separation;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr_m_NormalImpulse;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr_m_TangentImpulse;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr_m_Collider;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_m_OtherCollider;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_m_Rigidbody;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeFieldInfoPtr_m_OtherRigidbody;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr_m_Enabled;

		// Token: 0x040000D6 RID: 214
		[FieldOffset(0)]
		public Vector2 m_Point;

		// Token: 0x040000D7 RID: 215
		[FieldOffset(8)]
		public Vector2 m_Normal;

		// Token: 0x040000D8 RID: 216
		[FieldOffset(16)]
		public Vector2 m_RelativeVelocity;

		// Token: 0x040000D9 RID: 217
		[FieldOffset(24)]
		public float m_Separation;

		// Token: 0x040000DA RID: 218
		[FieldOffset(28)]
		public float m_NormalImpulse;

		// Token: 0x040000DB RID: 219
		[FieldOffset(32)]
		public float m_TangentImpulse;

		// Token: 0x040000DC RID: 220
		[FieldOffset(36)]
		public int m_Collider;

		// Token: 0x040000DD RID: 221
		[FieldOffset(40)]
		public int m_OtherCollider;

		// Token: 0x040000DE RID: 222
		[FieldOffset(44)]
		public int m_Rigidbody;

		// Token: 0x040000DF RID: 223
		[FieldOffset(48)]
		public int m_OtherRigidbody;

		// Token: 0x040000E0 RID: 224
		[FieldOffset(52)]
		public int m_Enabled;
	}
}
