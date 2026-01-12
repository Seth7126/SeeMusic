using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x02000008 RID: 8
	public class IncrementStripIndexOnStart : VFXSpawnerCallbacks
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002BF0 File Offset: 0x00000DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136851, XrefRangeEnd = 1136873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IncrementStripIndexOnStart.NativeMethodInfoPtr_OnPlay_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002C84 File Offset: 0x00000E84
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IncrementStripIndexOnStart.NativeMethodInfoPtr_OnStop_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002D18 File Offset: 0x00000F18
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IncrementStripIndexOnStart.NativeMethodInfoPtr_OnUpdate_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002DAC File Offset: 0x00000FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136873, XrefRangeEnd = 1136874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IncrementStripIndexOnStart()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementStripIndexOnStart.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002DF8 File Offset: 0x00000FF8
		// Note: this type is marked as 'beforefieldinit'.
		static IncrementStripIndexOnStart()
		{
			Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX", "IncrementStripIndexOnStart");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr);
			IncrementStripIndexOnStart.NativeFieldInfoPtr_stripMaxCountID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, "stripMaxCountID");
			IncrementStripIndexOnStart.NativeFieldInfoPtr_stripIndexID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, "stripIndexID");
			IncrementStripIndexOnStart.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, "m_Index");
			IncrementStripIndexOnStart.NativeMethodInfoPtr_OnPlay_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, 100663311);
			IncrementStripIndexOnStart.NativeMethodInfoPtr_OnStop_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, 100663312);
			IncrementStripIndexOnStart.NativeMethodInfoPtr_OnUpdate_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, 100663313);
			IncrementStripIndexOnStart.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, 100663314);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002EB4 File Offset: 0x000010B4
		public IncrementStripIndexOnStart(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002EC0 File Offset: 0x000010C0
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002EDE File Offset: 0x000010DE
		public unsafe static int stripMaxCountID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(IncrementStripIndexOnStart.NativeFieldInfoPtr_stripMaxCountID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementStripIndexOnStart.NativeFieldInfoPtr_stripMaxCountID, (void*)(&value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002EF0 File Offset: 0x000010F0
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002F0E File Offset: 0x0000110E
		public unsafe static int stripIndexID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(IncrementStripIndexOnStart.NativeFieldInfoPtr_stripIndexID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementStripIndexOnStart.NativeFieldInfoPtr_stripIndexID, (void*)(&value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002F20 File Offset: 0x00001120
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002F48 File Offset: 0x00001148
		public unsafe uint m_Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IncrementStripIndexOnStart.NativeFieldInfoPtr_m_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IncrementStripIndexOnStart.NativeFieldInfoPtr_m_Index)) = value;
			}
		}

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr_stripMaxCountID;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_stripIndexID;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_OnPlay_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_OnStop_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_OnUpdate_Public_Virtual_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000009 RID: 9
		public class InputProperties : Object
		{
			// Token: 0x06000038 RID: 56 RVA: 0x00002F6C File Offset: 0x0000116C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136850, XrefRangeEnd = 1136851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InputProperties()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementStripIndexOnStart.InputProperties>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementStripIndexOnStart.InputProperties.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000039 RID: 57 RVA: 0x00002FB8 File Offset: 0x000011B8
			// Note: this type is marked as 'beforefieldinit'.
			static InputProperties()
			{
				Il2CppClassPointerStore<IncrementStripIndexOnStart.InputProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementStripIndexOnStart>.NativeClassPtr, "InputProperties");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementStripIndexOnStart.InputProperties>.NativeClassPtr);
				IncrementStripIndexOnStart.InputProperties.NativeFieldInfoPtr_StripMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementStripIndexOnStart.InputProperties>.NativeClassPtr, "StripMaxCount");
				IncrementStripIndexOnStart.InputProperties.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementStripIndexOnStart.InputProperties>.NativeClassPtr, 100663316);
			}

			// Token: 0x0600003A RID: 58 RVA: 0x0000300B File Offset: 0x0000120B
			public InputProperties(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600003B RID: 59 RVA: 0x00003014 File Offset: 0x00001214
			// (set) Token: 0x0600003C RID: 60 RVA: 0x0000303C File Offset: 0x0000123C
			public unsafe uint StripMaxCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IncrementStripIndexOnStart.InputProperties.NativeFieldInfoPtr_StripMaxCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IncrementStripIndexOnStart.InputProperties.NativeFieldInfoPtr_StripMaxCount)) = value;
				}
			}

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeFieldInfoPtr_StripMaxCount;

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
