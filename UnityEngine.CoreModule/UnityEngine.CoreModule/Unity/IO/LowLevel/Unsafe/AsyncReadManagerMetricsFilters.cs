using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000066 RID: 102
	public class AsyncReadManagerMetricsFilters : Object
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00006C74 File Offset: 0x00004E74
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncReadManagerMetricsFilters()
		{
			Il2CppClassPointerStore<AsyncReadManagerMetricsFilters>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.IO.LowLevel.Unsafe", "AsyncReadManagerMetricsFilters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncReadManagerMetricsFilters>.NativeClassPtr);
			AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_TypeIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerMetricsFilters>.NativeClassPtr, "TypeIDs");
			AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_States = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerMetricsFilters>.NativeClassPtr, "States");
			AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_ReadTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerMetricsFilters>.NativeClassPtr, "ReadTypes");
			AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_PriorityLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerMetricsFilters>.NativeClassPtr, "PriorityLevels");
			AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_Subsystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerMetricsFilters>.NativeClassPtr, "Subsystems");
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000039F2 File Offset: 0x00001BF2
		public AsyncReadManagerMetricsFilters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00006D08 File Offset: 0x00004F08
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00006D3C File Offset: 0x00004F3C
		public unsafe Il2CppStructArray<ulong> TypeIDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_TypeIDs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_TypeIDs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00006D64 File Offset: 0x00004F64
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00006D98 File Offset: 0x00004F98
		public unsafe Il2CppStructArray<ProcessingState> States
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_States);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ProcessingState>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_States), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00006DC0 File Offset: 0x00004FC0
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00006DF4 File Offset: 0x00004FF4
		public unsafe Il2CppStructArray<FileReadType> ReadTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_ReadTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<FileReadType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_ReadTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00006E1C File Offset: 0x0000501C
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00006E50 File Offset: 0x00005050
		public unsafe Il2CppStructArray<Priority> PriorityLevels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_PriorityLevels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Priority>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_PriorityLevels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00006E78 File Offset: 0x00005078
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x00006EAC File Offset: 0x000050AC
		public unsafe Il2CppStructArray<AssetLoadingSubsystem> Subsystems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_Subsystems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AssetLoadingSubsystem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerMetricsFilters.NativeFieldInfoPtr_Subsystems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00006ED1 File Offset: 0x000050D1
		public void SetTypeIDFilter(Il2CppStructArray<ulong> _typeIDs)
		{
			this.TypeIDs = _typeIDs;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00006EDB File Offset: 0x000050DB
		public void SetStateFilter(Il2CppStructArray<ProcessingState> _states)
		{
			this.States = _states;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00006EE5 File Offset: 0x000050E5
		public void SetReadTypeFilter(Il2CppStructArray<FileReadType> _readTypes)
		{
			this.ReadTypes = _readTypes;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00006EEF File Offset: 0x000050EF
		public void SetPriorityFilter(Il2CppStructArray<Priority> _priorityLevels)
		{
			this.PriorityLevels = _priorityLevels;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00006EF9 File Offset: 0x000050F9
		public void SetSubsystemFilter(Il2CppStructArray<AssetLoadingSubsystem> _subsystems)
		{
			this.Subsystems = _subsystems;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00006F03 File Offset: 0x00005103
		public void SetTypeIDFilter(ulong _typeID)
		{
			this.TypeIDs = new ulong[] { _typeID };
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00006F16 File Offset: 0x00005116
		public void SetStateFilter(ProcessingState _state)
		{
			this.States = new ProcessingState[] { _state };
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00006F29 File Offset: 0x00005129
		public void SetReadTypeFilter(FileReadType _readType)
		{
			this.ReadTypes = new FileReadType[] { _readType };
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00006F3C File Offset: 0x0000513C
		public void SetPriorityFilter(Priority _priorityLevel)
		{
			this.PriorityLevels = new Priority[] { _priorityLevel };
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00006F4F File Offset: 0x0000514F
		public void SetSubsystemFilter(AssetLoadingSubsystem _subsystem)
		{
			this.Subsystems = new AssetLoadingSubsystem[] { _subsystem };
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00006F62 File Offset: 0x00005162
		public void RemoveTypeIDFilter()
		{
			this.TypeIDs = null;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00006F6C File Offset: 0x0000516C
		public void RemoveStateFilter()
		{
			this.States = null;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00006F76 File Offset: 0x00005176
		public void RemoveReadTypeFilter()
		{
			this.ReadTypes = null;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00006F80 File Offset: 0x00005180
		public void RemovePriorityFilter()
		{
			this.PriorityLevels = null;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00006F8A File Offset: 0x0000518A
		public void RemoveSubsystemFilter()
		{
			this.Subsystems = null;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00006F94 File Offset: 0x00005194
		public void ClearFilters()
		{
			this.RemoveTypeIDFilter();
			this.RemoveStateFilter();
			this.RemoveReadTypeFilter();
			this.RemovePriorityFilter();
			this.RemoveSubsystemFilter();
		}

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeFieldInfoPtr_TypeIDs;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeFieldInfoPtr_States;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr_ReadTypes;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_PriorityLevels;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr_Subsystems;
	}
}
