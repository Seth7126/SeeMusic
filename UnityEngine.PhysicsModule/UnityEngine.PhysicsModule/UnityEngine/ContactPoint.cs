using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000B9 RID: 185
	[StructLayout(2)]
	public struct ContactPoint
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00008A90 File Offset: 0x00006C90
		public unsafe Vector3 point
		{
			[CallerCount(104)]
			[CachedScanResults(RefRangeStart = 758766, RefRangeEnd = 758870, XrefRangeStart = 758766, XrefRangeEnd = 758870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContactPoint.NativeMethodInfoPtr_get_point_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00008AD4 File Offset: 0x00006CD4
		public unsafe Vector3 normal
		{
			[CallerCount(84)]
			[CachedScanResults(RefRangeStart = 758953, RefRangeEnd = 759037, XrefRangeStart = 758953, XrefRangeEnd = 759037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContactPoint.NativeMethodInfoPtr_get_normal_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00008B18 File Offset: 0x00006D18
		// Note: this type is marked as 'beforefieldinit'.
		static ContactPoint()
		{
			Il2CppClassPointerStore<ContactPoint>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "ContactPoint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr);
			ContactPoint.NativeFieldInfoPtr_m_Point = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, "m_Point");
			ContactPoint.NativeFieldInfoPtr_m_Normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, "m_Normal");
			ContactPoint.NativeFieldInfoPtr_m_ThisColliderInstanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, "m_ThisColliderInstanceID");
			ContactPoint.NativeFieldInfoPtr_m_OtherColliderInstanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, "m_OtherColliderInstanceID");
			ContactPoint.NativeFieldInfoPtr_m_Separation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, "m_Separation");
			ContactPoint.NativeMethodInfoPtr_get_point_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, 100663374);
			ContactPoint.NativeMethodInfoPtr_get_normal_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, 100663375);
			ContactPoint.GetColliderByInstanceIDDelegateField = IL2CPP.ResolveICall<ContactPoint.GetColliderByInstanceIDDelegate>("UnityEngine.ContactPoint::GetColliderByInstanceID");
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00008BE3 File Offset: 0x00006DE3
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ContactPoint>.NativeClassPtr, ref this));
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00008BF8 File Offset: 0x00006DF8
		public Collider thisCollider
		{
			get
			{
				return ContactPoint.GetColliderByInstanceID(this.m_ThisColliderInstanceID);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00008C18 File Offset: 0x00006E18
		public Collider otherCollider
		{
			get
			{
				return ContactPoint.GetColliderByInstanceID(this.m_OtherColliderInstanceID);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00008C38 File Offset: 0x00006E38
		public float separation
		{
			get
			{
				return this.m_Separation;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00008C50 File Offset: 0x00006E50
		public static Collider GetColliderByInstanceID(int instanceID)
		{
			IntPtr intPtr = ContactPoint.GetColliderByInstanceIDDelegateField(instanceID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider>(intPtr2) : null;
		}

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_m_Point;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr_m_Normal;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr_m_ThisColliderInstanceID;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeFieldInfoPtr_m_OtherColliderInstanceID;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeFieldInfoPtr_m_Separation;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_get_point_Public_get_Vector3_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_get_normal_Public_get_Vector3_0;

		// Token: 0x0400013E RID: 318
		[FieldOffset(0)]
		public Vector3 m_Point;

		// Token: 0x0400013F RID: 319
		[FieldOffset(12)]
		public Vector3 m_Normal;

		// Token: 0x04000140 RID: 320
		[FieldOffset(24)]
		public int m_ThisColliderInstanceID;

		// Token: 0x04000141 RID: 321
		[FieldOffset(28)]
		public int m_OtherColliderInstanceID;

		// Token: 0x04000142 RID: 322
		[FieldOffset(32)]
		public float m_Separation;

		// Token: 0x04000143 RID: 323
		private static readonly ContactPoint.GetColliderByInstanceIDDelegate GetColliderByInstanceIDDelegateField;

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x060003A4 RID: 932
		private delegate IntPtr GetColliderByInstanceIDDelegate(int instanceID);
	}
}
