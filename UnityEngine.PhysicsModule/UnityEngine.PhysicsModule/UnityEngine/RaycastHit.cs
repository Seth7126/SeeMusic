using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000043 RID: 67
	[StructLayout(2)]
	public struct RaycastHit
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00006000 File Offset: 0x00004200
		public unsafe Collider collider
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1175605, RefRangeEnd = 1175614, XrefRangeStart = 1175600, XrefRangeEnd = 1175605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit.NativeMethodInfoPtr_get_collider_Public_get_Collider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Collider>(intPtr3) : null;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00006048 File Offset: 0x00004248
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00006318 File Offset: 0x00004518
		public unsafe Vector3 point
		{
			[CallerCount(104)]
			[CachedScanResults(RefRangeStart = 758766, RefRangeEnd = 758870, XrefRangeStart = 758766, XrefRangeEnd = 758870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit.NativeMethodInfoPtr_get_point_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Point = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000608C File Offset: 0x0000428C
		// (set) Token: 0x060001CA RID: 458 RVA: 0x00006322 File Offset: 0x00004522
		public unsafe Vector3 normal
		{
			[CallerCount(84)]
			[CachedScanResults(RefRangeStart = 758953, RefRangeEnd = 759037, XrefRangeStart = 758953, XrefRangeEnd = 759037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit.NativeMethodInfoPtr_get_normal_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Normal = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000060D0 File Offset: 0x000042D0
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00006385 File Offset: 0x00004585
		public unsafe float distance
		{
			[CallerCount(43)]
			[CachedScanResults(RefRangeStart = 1167611, RefRangeEnd = 1167654, XrefRangeStart = 1167611, XrefRangeEnd = 1167654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit.NativeMethodInfoPtr_get_distance_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Distance = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00006114 File Offset: 0x00004314
		public unsafe Transform transform
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1175623, RefRangeEnd = 1175633, XrefRangeStart = 1175614, XrefRangeEnd = 1175623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit.NativeMethodInfoPtr_get_transform_Public_get_Transform_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000615C File Offset: 0x0000435C
		public unsafe Rigidbody rigidbody
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175641, RefRangeEnd = 1175642, XrefRangeStart = 1175633, XrefRangeEnd = 1175641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastHit.NativeMethodInfoPtr_get_rigidbody_Public_get_Rigidbody_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr3) : null;
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000061A4 File Offset: 0x000043A4
		// Note: this type is marked as 'beforefieldinit'.
		static RaycastHit()
		{
			Il2CppClassPointerStore<RaycastHit>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "RaycastHit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr);
			RaycastHit.NativeFieldInfoPtr_m_Point = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, "m_Point");
			RaycastHit.NativeFieldInfoPtr_m_Normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, "m_Normal");
			RaycastHit.NativeFieldInfoPtr_m_FaceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, "m_FaceID");
			RaycastHit.NativeFieldInfoPtr_m_Distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, "m_Distance");
			RaycastHit.NativeFieldInfoPtr_m_UV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, "m_UV");
			RaycastHit.NativeFieldInfoPtr_m_Collider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, "m_Collider");
			RaycastHit.NativeMethodInfoPtr_get_collider_Public_get_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, 100663335);
			RaycastHit.NativeMethodInfoPtr_get_point_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, 100663336);
			RaycastHit.NativeMethodInfoPtr_get_normal_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, 100663337);
			RaycastHit.NativeMethodInfoPtr_get_distance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, 100663338);
			RaycastHit.NativeMethodInfoPtr_get_transform_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, 100663339);
			RaycastHit.NativeMethodInfoPtr_get_rigidbody_Public_get_Rigidbody_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, 100663340);
			RaycastHit.CalculateRaycastTexCoord_InjectedDelegateField = IL2CPP.ResolveICall<RaycastHit.CalculateRaycastTexCoord_InjectedDelegate>("UnityEngine.RaycastHit::CalculateRaycastTexCoord_Injected");
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000062D3 File Offset: 0x000044D3
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RaycastHit>.NativeClassPtr, ref this));
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x000062E8 File Offset: 0x000044E8
		public Vector2 textureCoord1
		{
			get
			{
				return this.textureCoord2;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00006300 File Offset: 0x00004500
		public int colliderInstanceID
		{
			get
			{
				return this.m_Collider;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000632C File Offset: 0x0000452C
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00006376 File Offset: 0x00004576
		public Vector3 barycentricCoordinate
		{
			get
			{
				return new Vector3(1f - (this.m_UV.y + this.m_UV.x), this.m_UV.x, this.m_UV.y);
			}
			set
			{
				this.m_UV = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00006390 File Offset: 0x00004590
		public int triangleIndex
		{
			get
			{
				return (int)this.m_FaceID;
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000063A8 File Offset: 0x000045A8
		public static Vector2 CalculateRaycastTexCoord(Collider collider, Vector2 uv, Vector3 pos, uint face, int textcoord)
		{
			Vector2 vector;
			RaycastHit.CalculateRaycastTexCoord_Injected(collider, ref uv, ref pos, face, textcoord, out vector);
			return vector;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x000063C8 File Offset: 0x000045C8
		public Vector2 textureCoord
		{
			get
			{
				return RaycastHit.CalculateRaycastTexCoord(this.collider, this.m_UV, this.m_Point, this.m_FaceID, 0);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x000063F8 File Offset: 0x000045F8
		public Vector2 textureCoord2
		{
			get
			{
				return RaycastHit.CalculateRaycastTexCoord(this.collider, this.m_UV, this.m_Point, this.m_FaceID, 1);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00006428 File Offset: 0x00004628
		public ArticulationBody articulationBody
		{
			get
			{
				return (this.collider != null) ? this.collider.attachedArticulationBody : null;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00002A37 File Offset: 0x00000C37
		public Vector2 lightmapCoord
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00006456 File Offset: 0x00004656
		public static void CalculateRaycastTexCoord_Injected(Collider collider, ref Vector2 uv, ref Vector3 pos, uint face, int textcoord, out Vector2 ret)
		{
			RaycastHit.CalculateRaycastTexCoord_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(collider), ref uv, ref pos, face, textcoord, out ret);
		}

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeFieldInfoPtr_m_Point;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeFieldInfoPtr_m_Normal;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeFieldInfoPtr_m_FaceID;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeFieldInfoPtr_m_Distance;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr_m_UV;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr_m_Collider;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_get_collider_Public_get_Collider_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_get_point_Public_get_Vector3_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_get_normal_Public_get_Vector3_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_get_distance_Public_get_Single_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_get_transform_Public_get_Transform_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_get_rigidbody_Public_get_Rigidbody_0;

		// Token: 0x040000A2 RID: 162
		[FieldOffset(0)]
		public Vector3 m_Point;

		// Token: 0x040000A3 RID: 163
		[FieldOffset(12)]
		public Vector3 m_Normal;

		// Token: 0x040000A4 RID: 164
		[FieldOffset(24)]
		public uint m_FaceID;

		// Token: 0x040000A5 RID: 165
		[FieldOffset(28)]
		public float m_Distance;

		// Token: 0x040000A6 RID: 166
		[FieldOffset(32)]
		public Vector2 m_UV;

		// Token: 0x040000A7 RID: 167
		[FieldOffset(40)]
		public int m_Collider;

		// Token: 0x040000A8 RID: 168
		private static readonly RaycastHit.CalculateRaycastTexCoord_InjectedDelegate CalculateRaycastTexCoord_InjectedDelegateField;

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x060001D6 RID: 470
		private delegate void CalculateRaycastTexCoord_InjectedDelegate(IntPtr collider, IntPtr uv, IntPtr pos, uint face, int textcoord, [Out] IntPtr ret);
	}
}
