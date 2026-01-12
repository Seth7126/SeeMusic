using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000083 RID: 131
	[StructLayout(2)]
	public struct RaycastHit2D
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00008B84 File Offset: 0x00006D84
		// (set) Token: 0x06000320 RID: 800 RVA: 0x00008DC6 File Offset: 0x00006FC6
		public unsafe Vector2 point
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 621220, RefRangeEnd = 621223, XrefRangeStart = 621220, XrefRangeEnd = 621223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit2D.NativeMethodInfoPtr_get_point_Public_get_Vector2_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Point = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00008BC8 File Offset: 0x00006DC8
		// (set) Token: 0x06000321 RID: 801 RVA: 0x00008DD0 File Offset: 0x00006FD0
		public unsafe Vector2 normal
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1177781, RefRangeEnd = 1177783, XrefRangeStart = 1177781, XrefRangeEnd = 1177781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit2D.NativeMethodInfoPtr_get_normal_Public_get_Vector2_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Normal = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00008C0C File Offset: 0x00006E0C
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00008DDA File Offset: 0x00006FDA
		public unsafe float distance
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 623884, RefRangeEnd = 623888, XrefRangeStart = 623884, XrefRangeEnd = 623888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit2D.NativeMethodInfoPtr_get_distance_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Distance = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00008C50 File Offset: 0x00006E50
		public unsafe Collider2D collider
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1177788, RefRangeEnd = 1177793, XrefRangeStart = 1177783, XrefRangeEnd = 1177788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit2D.NativeMethodInfoPtr_get_collider_Public_get_Collider2D_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Collider2D>(intPtr3) : null;
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00008C98 File Offset: 0x00006E98
		// Note: this type is marked as 'beforefieldinit'.
		static RaycastHit2D()
		{
			Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "RaycastHit2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr);
			RaycastHit2D.NativeFieldInfoPtr_m_Centroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, "m_Centroid");
			RaycastHit2D.NativeFieldInfoPtr_m_Point = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, "m_Point");
			RaycastHit2D.NativeFieldInfoPtr_m_Normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, "m_Normal");
			RaycastHit2D.NativeFieldInfoPtr_m_Distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, "m_Distance");
			RaycastHit2D.NativeFieldInfoPtr_m_Fraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, "m_Fraction");
			RaycastHit2D.NativeFieldInfoPtr_m_Collider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, "m_Collider");
			RaycastHit2D.NativeMethodInfoPtr_get_point_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, 100663341);
			RaycastHit2D.NativeMethodInfoPtr_get_normal_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, 100663342);
			RaycastHit2D.NativeMethodInfoPtr_get_distance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, 100663343);
			RaycastHit2D.NativeMethodInfoPtr_get_collider_Public_get_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, 100663344);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00008D90 File Offset: 0x00006F90
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RaycastHit2D>.NativeClassPtr, ref this));
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00008DA4 File Offset: 0x00006FA4
		// (set) Token: 0x0600031F RID: 799 RVA: 0x00008DBC File Offset: 0x00006FBC
		public Vector2 centroid
		{
			get
			{
				return this.m_Centroid;
			}
			set
			{
				this.m_Centroid = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00008DE4 File Offset: 0x00006FE4
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00008DFC File Offset: 0x00006FFC
		public float fraction
		{
			get
			{
				return this.m_Fraction;
			}
			set
			{
				this.m_Fraction = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00008E08 File Offset: 0x00007008
		public Rigidbody2D rigidbody
		{
			get
			{
				return (this.collider != null) ? this.collider.attachedRigidbody : null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00008E38 File Offset: 0x00007038
		public Transform transform
		{
			get
			{
				Rigidbody2D rigidbody = this.rigidbody;
				bool flag = rigidbody != null;
				Transform transform;
				if (flag)
				{
					transform = rigidbody.transform;
				}
				else
				{
					bool flag2 = this.collider != null;
					if (flag2)
					{
						transform = this.collider.transform;
					}
					else
					{
						transform = null;
					}
				}
				return transform;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00008E84 File Offset: 0x00007084
		public static implicit operator bool(RaycastHit2D hit)
		{
			return hit.collider != null;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00008EA4 File Offset: 0x000070A4
		public int CompareTo(RaycastHit2D other)
		{
			bool flag = this.collider == null;
			int num;
			if (flag)
			{
				num = 1;
			}
			else
			{
				bool flag2 = other.collider == null;
				if (flag2)
				{
					num = -1;
				}
				else
				{
					num = this.fraction.CompareTo(other.fraction);
				}
			}
			return num;
		}

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr_m_Centroid;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr_m_Point;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr_m_Normal;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr_m_Distance;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr_m_Fraction;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeFieldInfoPtr_m_Collider;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_get_point_Public_get_Vector2_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_get_normal_Public_get_Vector2_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_get_distance_Public_get_Single_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_get_collider_Public_get_Collider2D_0;

		// Token: 0x040000EB RID: 235
		[FieldOffset(0)]
		public Vector2 m_Centroid;

		// Token: 0x040000EC RID: 236
		[FieldOffset(8)]
		public Vector2 m_Point;

		// Token: 0x040000ED RID: 237
		[FieldOffset(16)]
		public Vector2 m_Normal;

		// Token: 0x040000EE RID: 238
		[FieldOffset(24)]
		public float m_Distance;

		// Token: 0x040000EF RID: 239
		[FieldOffset(28)]
		public float m_Fraction;

		// Token: 0x040000F0 RID: 240
		[FieldOffset(32)]
		public int m_Collider;
	}
}
