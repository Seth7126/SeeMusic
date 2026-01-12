using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x0200000A RID: 10
	public class LoopAndDelay : VFXSpawnerCallbacks
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00003060 File Offset: 0x00001260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136875, XrefRangeEnd = 1136883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoopAndDelay.NativeMethodInfoPtr_OnPlay_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000030EC File Offset: 0x000012EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136883, XrefRangeEnd = 1136892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoopAndDelay.NativeMethodInfoPtr_OnUpdate_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003178 File Offset: 0x00001378
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoopAndDelay.NativeMethodInfoPtr_OnStop_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003204 File Offset: 0x00001404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LoopAndDelay()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoopAndDelay.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003250 File Offset: 0x00001450
		// Note: this type is marked as 'beforefieldinit'.
		static LoopAndDelay()
		{
			Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX", "LoopAndDelay");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr);
			LoopAndDelay.NativeFieldInfoPtr_m_LoopMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, "m_LoopMaxCount");
			LoopAndDelay.NativeFieldInfoPtr_m_LoopCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, "m_LoopCurrentIndex");
			LoopAndDelay.NativeFieldInfoPtr_m_WaitingForTotalTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, "m_WaitingForTotalTime");
			LoopAndDelay.NativeFieldInfoPtr_loopCountPropertyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, "loopCountPropertyID");
			LoopAndDelay.NativeFieldInfoPtr_loopDurationPropertyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, "loopDurationPropertyID");
			LoopAndDelay.NativeFieldInfoPtr_delayPropertyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, "delayPropertyID");
			LoopAndDelay.NativeMethodInfoPtr_OnPlay_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, 100663317);
			LoopAndDelay.NativeMethodInfoPtr_OnUpdate_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, 100663318);
			LoopAndDelay.NativeMethodInfoPtr_OnStop_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, 100663319);
			LoopAndDelay.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, 100663320);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002EB4 File Offset: 0x000010B4
		public LoopAndDelay(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003348 File Offset: 0x00001548
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003370 File Offset: 0x00001570
		public unsafe int m_LoopMaxCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.NativeFieldInfoPtr_m_LoopMaxCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.NativeFieldInfoPtr_m_LoopMaxCount)) = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003394 File Offset: 0x00001594
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000033BC File Offset: 0x000015BC
		public unsafe int m_LoopCurrentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.NativeFieldInfoPtr_m_LoopCurrentIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.NativeFieldInfoPtr_m_LoopCurrentIndex)) = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000033E0 File Offset: 0x000015E0
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003408 File Offset: 0x00001608
		public unsafe float m_WaitingForTotalTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.NativeFieldInfoPtr_m_WaitingForTotalTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.NativeFieldInfoPtr_m_WaitingForTotalTime)) = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000342C File Offset: 0x0000162C
		// (set) Token: 0x0600004A RID: 74 RVA: 0x0000344A File Offset: 0x0000164A
		public unsafe static int loopCountPropertyID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LoopAndDelay.NativeFieldInfoPtr_loopCountPropertyID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LoopAndDelay.NativeFieldInfoPtr_loopCountPropertyID, (void*)(&value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004B RID: 75 RVA: 0x0000345C File Offset: 0x0000165C
		// (set) Token: 0x0600004C RID: 76 RVA: 0x0000347A File Offset: 0x0000167A
		public unsafe static int loopDurationPropertyID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LoopAndDelay.NativeFieldInfoPtr_loopDurationPropertyID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LoopAndDelay.NativeFieldInfoPtr_loopDurationPropertyID, (void*)(&value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000348C File Offset: 0x0000168C
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000034AA File Offset: 0x000016AA
		public unsafe static int delayPropertyID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LoopAndDelay.NativeFieldInfoPtr_delayPropertyID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LoopAndDelay.NativeFieldInfoPtr_delayPropertyID, (void*)(&value));
			}
		}

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr_m_LoopMaxCount;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_m_LoopCurrentIndex;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_m_WaitingForTotalTime;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_loopCountPropertyID;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_loopDurationPropertyID;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_delayPropertyID;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_OnPlay_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_OnUpdate_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_OnStop_Public_Virtual_Final_Void_VFXSpawnerState_VFXExpressionValues_VisualEffect_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000B RID: 11
		public class InputProperties : Object
		{
			// Token: 0x0600004F RID: 79 RVA: 0x000034BC File Offset: 0x000016BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136874, XrefRangeEnd = 1136875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InputProperties()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LoopAndDelay.InputProperties>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoopAndDelay.InputProperties.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000050 RID: 80 RVA: 0x00003508 File Offset: 0x00001708
			// Note: this type is marked as 'beforefieldinit'.
			static InputProperties()
			{
				Il2CppClassPointerStore<LoopAndDelay.InputProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LoopAndDelay>.NativeClassPtr, "InputProperties");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LoopAndDelay.InputProperties>.NativeClassPtr);
				LoopAndDelay.InputProperties.NativeFieldInfoPtr_LoopCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay.InputProperties>.NativeClassPtr, "LoopCount");
				LoopAndDelay.InputProperties.NativeFieldInfoPtr_LoopDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay.InputProperties>.NativeClassPtr, "LoopDuration");
				LoopAndDelay.InputProperties.NativeFieldInfoPtr_Delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoopAndDelay.InputProperties>.NativeClassPtr, "Delay");
				LoopAndDelay.InputProperties.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoopAndDelay.InputProperties>.NativeClassPtr, 100663322);
			}

			// Token: 0x06000051 RID: 81 RVA: 0x0000300B File Offset: 0x0000120B
			public InputProperties(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000052 RID: 82 RVA: 0x00003584 File Offset: 0x00001784
			// (set) Token: 0x06000053 RID: 83 RVA: 0x000035AC File Offset: 0x000017AC
			public unsafe int LoopCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.InputProperties.NativeFieldInfoPtr_LoopCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.InputProperties.NativeFieldInfoPtr_LoopCount)) = value;
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000054 RID: 84 RVA: 0x000035D0 File Offset: 0x000017D0
			// (set) Token: 0x06000055 RID: 85 RVA: 0x000035F8 File Offset: 0x000017F8
			public unsafe float LoopDuration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.InputProperties.NativeFieldInfoPtr_LoopDuration);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.InputProperties.NativeFieldInfoPtr_LoopDuration)) = value;
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000056 RID: 86 RVA: 0x0000361C File Offset: 0x0000181C
			// (set) Token: 0x06000057 RID: 87 RVA: 0x00003644 File Offset: 0x00001844
			public unsafe float Delay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.InputProperties.NativeFieldInfoPtr_Delay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LoopAndDelay.InputProperties.NativeFieldInfoPtr_Delay)) = value;
				}
			}

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeFieldInfoPtr_LoopCount;

			// Token: 0x04000034 RID: 52
			private static readonly IntPtr NativeFieldInfoPtr_LoopDuration;

			// Token: 0x04000035 RID: 53
			private static readonly IntPtr NativeFieldInfoPtr_Delay;

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
