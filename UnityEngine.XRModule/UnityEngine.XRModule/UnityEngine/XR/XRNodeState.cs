using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x02000010 RID: 16
	[StructLayout(2)]
	public struct XRNodeState
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002798 File Offset: 0x00000998
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002578 File Offset: 0x00000778
		public unsafe ulong uniqueID
		{
			get
			{
				return this.m_UniqueID;
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRNodeState.NativeMethodInfoPtr_set_uniqueID_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000027B0 File Offset: 0x000009B0
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000025C0 File Offset: 0x000007C0
		public unsafe XRNode nodeType
		{
			get
			{
				return this.m_Type;
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRNodeState.NativeMethodInfoPtr_set_nodeType_Public_set_Void_XRNode_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000027C8 File Offset: 0x000009C8
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002608 File Offset: 0x00000808
		public unsafe bool tracked
		{
			get
			{
				return this.m_Tracked == 1;
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRNodeState.NativeMethodInfoPtr_set_tracked_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002650 File Offset: 0x00000850
		// Note: this type is marked as 'beforefieldinit'.
		static XRNodeState()
		{
			Il2CppClassPointerStore<XRNodeState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "XRNodeState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr);
			XRNodeState.NativeFieldInfoPtr_m_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_Type");
			XRNodeState.NativeFieldInfoPtr_m_AvailableFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_AvailableFields");
			XRNodeState.NativeFieldInfoPtr_m_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_Position");
			XRNodeState.NativeFieldInfoPtr_m_Rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_Rotation");
			XRNodeState.NativeFieldInfoPtr_m_Velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_Velocity");
			XRNodeState.NativeFieldInfoPtr_m_AngularVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_AngularVelocity");
			XRNodeState.NativeFieldInfoPtr_m_Acceleration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_Acceleration");
			XRNodeState.NativeFieldInfoPtr_m_AngularAcceleration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_AngularAcceleration");
			XRNodeState.NativeFieldInfoPtr_m_Tracked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_Tracked");
			XRNodeState.NativeFieldInfoPtr_m_UniqueID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, "m_UniqueID");
			XRNodeState.NativeMethodInfoPtr_set_uniqueID_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, 100663301);
			XRNodeState.NativeMethodInfoPtr_set_nodeType_Public_set_Void_XRNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, 100663302);
			XRNodeState.NativeMethodInfoPtr_set_tracked_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, 100663303);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002784 File Offset: 0x00000984
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XRNodeState>.NativeClassPtr, ref this));
		}

		// Token: 0x17000009 RID: 9
		// (set) Token: 0x0600003E RID: 62 RVA: 0x000027E3 File Offset: 0x000009E3
		public Vector3 position
		{
			set
			{
				this.m_Position = value;
				this.m_AvailableFields |= AvailableTrackingData.PositionAvailable;
			}
		}

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000027FB File Offset: 0x000009FB
		public Quaternion rotation
		{
			set
			{
				this.m_Rotation = value;
				this.m_AvailableFields |= AvailableTrackingData.RotationAvailable;
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002813 File Offset: 0x00000A13
		public Vector3 velocity
		{
			set
			{
				this.m_Velocity = value;
				this.m_AvailableFields |= AvailableTrackingData.VelocityAvailable;
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000282B File Offset: 0x00000A2B
		public Vector3 angularVelocity
		{
			set
			{
				this.m_AngularVelocity = value;
				this.m_AvailableFields |= AvailableTrackingData.AngularVelocityAvailable;
			}
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002843 File Offset: 0x00000A43
		public Vector3 acceleration
		{
			set
			{
				this.m_Acceleration = value;
				this.m_AvailableFields |= AvailableTrackingData.AccelerationAvailable;
			}
		}

		// Token: 0x1700000E RID: 14
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000285C File Offset: 0x00000A5C
		public Vector3 angularAcceleration
		{
			set
			{
				this.m_AngularAcceleration = value;
				this.m_AvailableFields |= AvailableTrackingData.AngularAccelerationAvailable;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002878 File Offset: 0x00000A78
		public bool TryGetPosition(out Vector3 position)
		{
			return this.TryGet(this.m_Position, AvailableTrackingData.PositionAvailable, out position);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002898 File Offset: 0x00000A98
		public bool TryGetRotation(out Quaternion rotation)
		{
			return this.TryGet(this.m_Rotation, AvailableTrackingData.RotationAvailable, out rotation);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000028B8 File Offset: 0x00000AB8
		public bool TryGetVelocity(out Vector3 velocity)
		{
			return this.TryGet(this.m_Velocity, AvailableTrackingData.VelocityAvailable, out velocity);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000028D8 File Offset: 0x00000AD8
		public bool TryGetAngularVelocity(out Vector3 angularVelocity)
		{
			return this.TryGet(this.m_AngularVelocity, AvailableTrackingData.AngularVelocityAvailable, out angularVelocity);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000028F8 File Offset: 0x00000AF8
		public bool TryGetAcceleration(out Vector3 acceleration)
		{
			return this.TryGet(this.m_Acceleration, AvailableTrackingData.AccelerationAvailable, out acceleration);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000291C File Offset: 0x00000B1C
		public bool TryGetAngularAcceleration(out Vector3 angularAcceleration)
		{
			return this.TryGet(this.m_AngularAcceleration, AvailableTrackingData.AngularAccelerationAvailable, out angularAcceleration);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002940 File Offset: 0x00000B40
		public bool TryGet(Vector3 inValue, AvailableTrackingData availabilityFlag, out Vector3 outValue)
		{
			bool flag = (this.m_AvailableFields & availabilityFlag) > AvailableTrackingData.None;
			bool flag2;
			if (flag)
			{
				outValue = inValue;
				flag2 = true;
			}
			else
			{
				outValue = Vector3.zero;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000297C File Offset: 0x00000B7C
		public bool TryGet(Quaternion inValue, AvailableTrackingData availabilityFlag, out Quaternion outValue)
		{
			bool flag = (this.m_AvailableFields & availabilityFlag) > AvailableTrackingData.None;
			bool flag2;
			if (flag)
			{
				outValue = inValue;
				flag2 = true;
			}
			else
			{
				outValue = Quaternion.identity;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeFieldInfoPtr_m_Type;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr_m_AvailableFields;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_m_Position;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_m_Rotation;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_m_Velocity;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_m_AngularVelocity;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_m_Acceleration;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_m_AngularAcceleration;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_m_Tracked;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_m_UniqueID;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_set_uniqueID_Public_set_Void_UInt64_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_set_nodeType_Public_set_Void_XRNode_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_set_tracked_Public_set_Void_Boolean_0;

		// Token: 0x04000035 RID: 53
		[FieldOffset(0)]
		public XRNode m_Type;

		// Token: 0x04000036 RID: 54
		[FieldOffset(4)]
		public AvailableTrackingData m_AvailableFields;

		// Token: 0x04000037 RID: 55
		[FieldOffset(8)]
		public Vector3 m_Position;

		// Token: 0x04000038 RID: 56
		[FieldOffset(20)]
		public Quaternion m_Rotation;

		// Token: 0x04000039 RID: 57
		[FieldOffset(36)]
		public Vector3 m_Velocity;

		// Token: 0x0400003A RID: 58
		[FieldOffset(48)]
		public Vector3 m_AngularVelocity;

		// Token: 0x0400003B RID: 59
		[FieldOffset(60)]
		public Vector3 m_Acceleration;

		// Token: 0x0400003C RID: 60
		[FieldOffset(72)]
		public Vector3 m_AngularAcceleration;

		// Token: 0x0400003D RID: 61
		[FieldOffset(84)]
		public int m_Tracked;

		// Token: 0x0400003E RID: 62
		[FieldOffset(88)]
		public ulong m_UniqueID;
	}
}
