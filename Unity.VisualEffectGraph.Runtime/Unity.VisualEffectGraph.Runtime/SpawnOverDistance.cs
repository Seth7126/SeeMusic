using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x0200000D RID: 13
	public class SpawnOverDistance : VFXSpawnerCallbacks
	{
		// Token: 0x06000060 RID: 96 RVA: 0x0000391C File Offset: 0x00001B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136908, XrefRangeEnd = 1136913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPlay(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vfxValues);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vfxComponent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOverDistance.NativeMethodInfoPtr_OnPlay_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000039A8 File Offset: 0x00001BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136913, XrefRangeEnd = 1136944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnUpdate(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vfxValues);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vfxComponent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOverDistance.NativeMethodInfoPtr_OnUpdate_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003A34 File Offset: 0x00001C34
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStop(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vfxValues);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vfxComponent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOverDistance.NativeMethodInfoPtr_OnStop_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003AC0 File Offset: 0x00001CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpawnOverDistance()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOverDistance.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003B0C File Offset: 0x00001D0C
		// Note: this type is marked as 'beforefieldinit'.
		static SpawnOverDistance()
		{
			Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX", "SpawnOverDistance");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr);
			SpawnOverDistance.NativeFieldInfoPtr_m_OldPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "m_OldPosition");
			SpawnOverDistance.NativeFieldInfoPtr_positionPropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "positionPropertyId");
			SpawnOverDistance.NativeFieldInfoPtr_ratePerUnitPropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "ratePerUnitPropertyId");
			SpawnOverDistance.NativeFieldInfoPtr_velocityThresholdPropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "velocityThresholdPropertyId");
			SpawnOverDistance.NativeFieldInfoPtr_clampToOnePropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "clampToOnePropertyId");
			SpawnOverDistance.NativeFieldInfoPtr_positionAttributeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "positionAttributeId");
			SpawnOverDistance.NativeFieldInfoPtr_oldPositionAttributeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "oldPositionAttributeId");
			SpawnOverDistance.NativeMethodInfoPtr_OnPlay_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, 100663328);
			SpawnOverDistance.NativeMethodInfoPtr_OnUpdate_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, 100663329);
			SpawnOverDistance.NativeMethodInfoPtr_OnStop_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, 100663330);
			SpawnOverDistance.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, 100663331);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002EB4 File Offset: 0x000010B4
		public SpawnOverDistance(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003C18 File Offset: 0x00001E18
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003C40 File Offset: 0x00001E40
		public unsafe Vector3 m_OldPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.NativeFieldInfoPtr_m_OldPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.NativeFieldInfoPtr_m_OldPosition)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003C64 File Offset: 0x00001E64
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003C82 File Offset: 0x00001E82
		public unsafe static int positionPropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpawnOverDistance.NativeFieldInfoPtr_positionPropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpawnOverDistance.NativeFieldInfoPtr_positionPropertyId, (void*)(&value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003C94 File Offset: 0x00001E94
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003CB2 File Offset: 0x00001EB2
		public unsafe static int ratePerUnitPropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpawnOverDistance.NativeFieldInfoPtr_ratePerUnitPropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpawnOverDistance.NativeFieldInfoPtr_ratePerUnitPropertyId, (void*)(&value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003CC4 File Offset: 0x00001EC4
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00003CE2 File Offset: 0x00001EE2
		public unsafe static int velocityThresholdPropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpawnOverDistance.NativeFieldInfoPtr_velocityThresholdPropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpawnOverDistance.NativeFieldInfoPtr_velocityThresholdPropertyId, (void*)(&value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003CF4 File Offset: 0x00001EF4
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00003D12 File Offset: 0x00001F12
		public unsafe static int clampToOnePropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpawnOverDistance.NativeFieldInfoPtr_clampToOnePropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpawnOverDistance.NativeFieldInfoPtr_clampToOnePropertyId, (void*)(&value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003D24 File Offset: 0x00001F24
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00003D42 File Offset: 0x00001F42
		public unsafe static int positionAttributeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpawnOverDistance.NativeFieldInfoPtr_positionAttributeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpawnOverDistance.NativeFieldInfoPtr_positionAttributeId, (void*)(&value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00003D54 File Offset: 0x00001F54
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00003D72 File Offset: 0x00001F72
		public unsafe static int oldPositionAttributeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SpawnOverDistance.NativeFieldInfoPtr_oldPositionAttributeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpawnOverDistance.NativeFieldInfoPtr_oldPositionAttributeId, (void*)(&value));
			}
		}

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_m_OldPosition;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_positionPropertyId;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_ratePerUnitPropertyId;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_velocityThresholdPropertyId;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_clampToOnePropertyId;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_positionAttributeId;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_oldPositionAttributeId;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_OnPlay_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_OnUpdate_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_OnStop_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000E RID: 14
		public class InputProperties : Object
		{
			// Token: 0x06000074 RID: 116 RVA: 0x00003D84 File Offset: 0x00001F84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136905, XrefRangeEnd = 1136908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InputProperties()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOverDistance.InputProperties.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000075 RID: 117 RVA: 0x00003DD0 File Offset: 0x00001FD0
			// Note: this type is marked as 'beforefieldinit'.
			static InputProperties()
			{
				Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnOverDistance>.NativeClassPtr, "InputProperties");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr);
				SpawnOverDistance.InputProperties.NativeFieldInfoPtr_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr, "Position");
				SpawnOverDistance.InputProperties.NativeFieldInfoPtr_RatePerUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr, "RatePerUnit");
				SpawnOverDistance.InputProperties.NativeFieldInfoPtr_VelocityThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr, "VelocityThreshold");
				SpawnOverDistance.InputProperties.NativeFieldInfoPtr_ClampToOne = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr, "ClampToOne");
				SpawnOverDistance.InputProperties.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOverDistance.InputProperties>.NativeClassPtr, 100663333);
			}

			// Token: 0x06000076 RID: 118 RVA: 0x0000300B File Offset: 0x0000120B
			public InputProperties(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000077 RID: 119 RVA: 0x00003E60 File Offset: 0x00002060
			// (set) Token: 0x06000078 RID: 120 RVA: 0x00003E88 File Offset: 0x00002088
			public unsafe Vector3 Position
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_Position);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_Position)) = value;
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000079 RID: 121 RVA: 0x00003EAC File Offset: 0x000020AC
			// (set) Token: 0x0600007A RID: 122 RVA: 0x00003ED4 File Offset: 0x000020D4
			public unsafe float RatePerUnit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_RatePerUnit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_RatePerUnit)) = value;
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600007B RID: 123 RVA: 0x00003EF8 File Offset: 0x000020F8
			// (set) Token: 0x0600007C RID: 124 RVA: 0x00003F20 File Offset: 0x00002120
			public unsafe float VelocityThreshold
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_VelocityThreshold);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_VelocityThreshold)) = value;
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600007D RID: 125 RVA: 0x00003F44 File Offset: 0x00002144
			// (set) Token: 0x0600007E RID: 126 RVA: 0x00003F6C File Offset: 0x0000216C
			public unsafe bool ClampToOne
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_ClampToOne);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOverDistance.InputProperties.NativeFieldInfoPtr_ClampToOne)) = value;
				}
			}

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeFieldInfoPtr_Position;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeFieldInfoPtr_RatePerUnit;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeFieldInfoPtr_VelocityThreshold;

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr_ClampToOne;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
